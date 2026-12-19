using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Redemption.Effects.Trails;
using Redemption.Globals.Players;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Redemption.Globals.Projectiles;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class GlassCutter : ModItem
    {
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 50;
            Item.height = 48;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(0, 1, 50);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 24;
            Item.useTime = 24;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().SpiritScale = 66;
            Item.Redemption().RitDagger = true;
            Item.damage = 55;
            Item.crit = 4;
            Item.knockBack = 4;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<GlassCutter_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
    }
    public class GlassCutter_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/GlassCutter";
        public override bool ShouldUpdatePosition() => false;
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
            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;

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
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            Projectile.localNPCHitCooldown = (int)(maxTime * Projectile.MaxUpdates / 3);
            progress = Timer / (maxTime * Projectile.MaxUpdates);

            switch (SwingType)
            {
                case 0: //windup
                    if (progress == 0)
                    {
                        Owner.ChangeDir(playerCenter.X > Projectile.Center.X - Projectile.velocity.X ? -1 : 1);
                        startRotation = Projectile.spriteDirection == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        swingProgress = MathF.Pow(progress, 0.2f);
                        float angle = (0.35f * swingProgress + 0.1f) * MathHelper.TwoPi;
                        float x = MathF.Cos(angle);
                        float y = MathF.Sin(angle);
                        Vector2 ellipse = new(x, y);
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Projectile.spriteDirection;
                        positionVector = ellipse;
                    }
                    else
                    {
                        Timer = -1;
                        SwingType = 1;
                    }
                    break;
                case 1:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .5f }, Owner.position);

                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                            Projectile.netUpdate = true;
                        }

                        startRotation = Projectile.spriteDirection == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        swingProgress = MathF.Min(3.5f * progress, 2.35f);
                        float angle = (0.65f * -swingProgress + 0.3f) * MathHelper.TwoPi;
                        float x = 200 * MathF.Cos(angle);
                        float y = 50 * MathF.Sin(angle);
                        Vector2 ellipse = new(x, y);
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Projectile.spriteDirection;
                        positionVector = ellipse;
                    }
                    if (progress > 1)
                    {
                        Projectile.Kill();
                    }
                    Owner.ChangeDir(playerCenter.X > Projectile.Center.X ? -1 : 1);
                    Projectile.friendly = swingProgress < 2.5f;
                    TrailSetUp();
                    break;
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90 + Owner.direction * 20));
            Timer++;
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
            //SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = 0.4f, Volume = 1 }, Projectile.position);
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 drawPos2 = Vector2.Lerp(target.Center, Projectile.Center, 0.05f);
            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(0f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);

            RedeParticleManager.CreateSlashParticle(drawPos2, orthoDir * 70, .6f, new(139, 255, 139, 255), 12);

            int num = 6;
            for (int i = 0; i < num; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(40, 60);
                Vector2 direction = orthoDir * (i >= num / 2 ? 1 : -1);
                RedeParticleManager.CreateSpeedParticle(drawPos2 - direction * 20, direction.RotatedBy(randomRotation) * randomVel, 1, new Color(139, 255, 139, 255).WithAlpha(0), 0.91f, 14);
            }

        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 1 - damageReduction;
            damageReduction += 0.05f;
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
        private List<Vector2> trailCache = new();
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
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);

            for (int i = trailVector.Length - 1; i > 0; i--)
            {
                trailVector[i] = trailVector[i - 1];
            }
            trailVector[0] = positionVector;

            trailCache = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(playerCenter + trailVector[i]);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new(200, 252, 200, 255);
                float opacity = MathHelper.Clamp(2 - 2 * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/DaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["squishToEdge"].SetValue(1.5f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.8f);
            effect.Parameters["interpolantEnd"].SetValue(0.9f);
            effect.Parameters["intensity"].SetValue(1);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}

