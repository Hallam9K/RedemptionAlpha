using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using System.IO;
using Redemption.Globals.Players;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class InfectedBoneSaw : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<PortableHoloProjector>();
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 50;
            Item.height = 48;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 20);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 250;
            Item.damage = 400;
            Item.crit = 12;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<InfectedBoneSaw_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<GreenRashesDebuff>());
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<GlowingPustulesDebuff>());
        }
        public override bool WeaponPrefix() => true;
    }
    public class InfectedBoneSaw_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingLength => ref Projectile.ai[0];
        private ref float RotationSpeed => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;

        private float soundTimer;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/InfectedBoneSaw";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;

            Projectile.penetrate = -1;
            Projectile.MaxUpdates = 5;

            trailVector = new Vector2[trailLength];
        }
        private int maxTime;

        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
            }
            
            Projectile.timeLeft = 2;
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active || !Owner.channel)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            if (Owner.selectItemOnNextUse)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            Projectile.idStaticNPCHitCooldown = maxTime * Projectile.MaxUpdates / 3;
            progress = Timer / (maxTime * Projectile.MaxUpdates);

            if(soundTimer >= (int)(maxTime * Projectile.MaxUpdates / RotationSpeed))
            {
                soundTimer = 0;
                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -1f, MaxInstances = 0 }, Owner.position);
            }

            if (Projectile.OwnedLocally)
            {
                SwingLength = MathHelper.Lerp(SwingLength, MathHelper.Clamp(playerCenter.Distance(Main.MouseWorld), 200, 400), 0.2f);

                var rot = Projectile.velocity.ToRotation();
                rot.SlowRotation(playerCenter.DirectionTo(Main.MouseWorld).ToRotation(), 0.02f);
                Projectile.velocity = rot.ToRotationVector2();

                Projectile.netUpdate = true;
            }
            
            RotationSpeed = MathHelper.Lerp(RotationSpeed, 2 + Utils.GetLerpValue(400, 200, SwingLength, true), 0.08f);
            startRotation = Projectile.spriteDirection == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

            swingProgress = progress;
            float angle = (-swingProgress) * MathHelper.TwoPi;
            float x = SwingLength * MathF.Cos(angle);
            float y = 70 * MathF.Sin(angle);
            Vector2 ellipse = new(x, y);
            ellipse = ellipse.RotatedBy(startRotation);
            ellipse.X *= Projectile.spriteDirection;
            positionVector = ellipse;

            Owner.ChangeDir(playerCenter.X > Projectile.Center.X ? -1 : 1);
            Projectile.friendly = Timer != 0;
            TrailSetUp();

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90 + Projectile.spriteDirection * 20));
            Timer += RotationSpeed;
            soundTimer++;
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
                Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1f);
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 1f, Volume = 2f }, Projectile.position);
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffType<GreenRashesDebuff>(), 300);
            target.AddBuff(BuffType<GlowingPustulesDebuff>(), 300);

            Vector2 drawPos2 = target.Center;
            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);
            Color c = new(139, 255, 139, 255);
            RedeParticleManager.CreateSlashParticle(drawPos2, orthoDir * 110, .6f, c, 8);

            for (int i = 0; i < 6; i++)
            {
                float randRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                float randVelocity = Main.rand.Next(40, 80) * 0.5f;
                Vector2 direction = orthoDir * (i >= 3 ? 1 : -1);
                Vector2 p = drawPos2 - direction * 20;
                int duration = Main.rand.Next(14, 18);
                RedeParticleManager.CreateSharpParticle(p, direction.RotatedBy(randRotation) * randVelocity, 1, c with { A = 0 }, duration, 0.85f, 20);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawDagger(lightColor);
            return false;
        }
        private void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset;
            Vector2 handleOffset = positionVector.SafeNormalize(default).RotatedBy(MathHelper.PiOver2 * Owner.direction) * 2;
            Vector2 drawPos = drawAnchor + handleOffset + positionVector.SafeNormalize(default) * 55;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Color alphaColor = Timer >= 2f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, rect, alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        #region draw trail
        private Ellipse trail;
        private Ellipse trail2;
        private List<Vector2> trailCache = new();
        private List<Vector2> trailCache2 = new();
        private Vector2[] trailVector;
        private int trailLength = 30;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                if (trailCache.Count > 3)
                    ManageTrail();
            }
        }
        public void ManageCache()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            trailCache = new List<Vector2>();
            trailCache2 = new List<Vector2>();

            for (float i = 0; i < trailLength; i++)
            {
                float internalDiv = 1 - i / (trailLength - 1);
                float angle = (internalDiv * 0.35f + swingProgress - 0.35f) * -1 * MathHelper.TwoPi;
                float x = SwingLength * MathF.Cos(angle);
                float y = 70 * MathF.Sin(angle);
                Vector2 ellipse = new(x, y);
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Projectile.spriteDirection;

                trailCache.Add(playerCenter + ellipse);
                trailCache2.Add(playerCenter + ellipse * 0.75f);
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new(20, 50, 20, 0);
                float opacity = 1; // MathHelper.Clamp(2 - 2 * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);

            trail2 = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new(20, 50, 20, 255);
                float opacity = 1; // MathHelper.Clamp(2 - 2 * progress, 0, 1);
                return color * opacity;
            });
            trail2.SetPositions(trailCache2.ToArray(), playerCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/HikariteDaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_2").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(2);
            effect.Parameters["squishToEdgeFactor"].SetValue(2);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.9f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(6);
            trail?.Render(effect);

            effect.Parameters["minimumDistanceFromCenter"].SetValue(1);
            effect.Parameters["squishToEdgeFactor"].SetValue(1);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.95f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(10);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
