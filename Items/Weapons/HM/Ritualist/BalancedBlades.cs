using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PreHM;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class BalancedBlades : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.HolyS, ElementID.ShadowS);

        public bool alt;
        public override void SetStaticDefaults()
        {
            ElementID.ItemHoly[Type] = true;
            ElementID.ItemShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 54;
            Item.height = 54;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4, 50);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 24;
            Item.useTime = 24;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 80;
            Item.damage = 84;
            Item.knockBack = 4;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<BalancedBlades_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().HideElementTooltip[ElementID.Holy] = true;
            Item.Redemption().HideElementTooltip[ElementID.Shadow] = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool MeleePrefix() => false;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LightShard)
                .AddIngredient(ItemID.DarkShard)
                .AddIngredient<LostSoul>(2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class BalancedBlades_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingDir => ref Projectile.ai[0];
        private ref float SwingType => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private float progress;

        private float startRotation;

        private float swingProgress;

        private Vector2 positionVector;

        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ElementID.ProjPsychic[Type] = true;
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
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.MaxUpdates = 3;

            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;

                if (SwingDir == -1)
                    Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Holy] = 1;
                else
                    Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Shadow] = 1;

                Projectile.netUpdate = true;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Projectile.spriteDirection = Owner.direction;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            if (Main.myPlayer == Projectile.owner)
            {
                progress = Timer / (maxTime * Projectile.MaxUpdates);
                if (Timer == 0)
                {
                    Projectile.friendly = true;
                    startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                }
                if (progress <= 1)
                {
                    swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                    float angle = (-0.5f + swingProgress * 0.75f) * MathHelper.TwoPi;
                    Vector2 ellipse = new(140 * MathF.Cos(angle * SwingDir), 140 * MathF.Sin(angle * SwingDir));
                    ellipse = ellipse.RotatedBy(startRotation);
                    ellipse.X *= Projectile.spriteDirection;
                    positionVector = ellipse;

                    if (swingProgress >= .9f && SwingType == 0 && SwingDir == -1)
                    {
                        SwingType = 1;
                        Projectile.alpha = 255;
                        SoundEngine.PlaySound(SoundID.Item1, Owner.Center);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), playerCenter, Projectile.velocity, ProjectileType<BalancedBlades_Slash>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, 1);
                    }
                }
                if (progress >= 1)
                {
                    Projectile.Kill();
                }
                TrailSetUp();
            }
            Projectile.friendly = Timer != 0 && swingProgress > 0.1f && swingProgress < 1;
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(0));
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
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
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1.25f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 30 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            if (target.RedemptionNPCBuff().yinYang == -(int)SwingDir)
            {
                DrawParticles(target);
                DrawParticles(target);
                DrawParticles(target);
                RitualistPlayer.SpawnRitSpirit(Mod, target, Owner, 1f);
                target.RedemptionNPCBuff().yinYang = 0;
            }
            else
            {
                target.RedemptionNPCBuff().yinYang = (int)SwingDir;
            }

            float rotation = Owner.direction * SwingDir == 1 ? MathHelper.ToRadians(25) : MathHelper.ToRadians(-25);
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Color c = SwingDir is -1 ? Color.GhostWhite with { A = 0 } : Color.Black;
            for (int i = 0; i < 6; i++)
            {
                float dir = i >= 3 ? 1 : -1;
                float randRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                float randVelocity = Main.rand.Next(24, 48) * dir;
                Vector2 p = drawPos - direction.RotatedBy(-rotation + randRotation) * 30 * dir;
                int duration = Main.rand.Next(14, 22);
                RedeParticleManager.CreateSharpParticle(p, direction.RotatedBy(-rotation + randRotation) * randVelocity, 1.25f, c, duration, 0.81f, 20);
            }
            Vector2 randVel = direction.RotatedBy(rotation + Main.rand.NextFloat(-0.2f, 0.2f));
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 120, 1.15f, c, 8, c.A);
            for (int i = 0; i < 3; i++)
            {
                Vector2 pos = drawPos + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                RedeParticleManager.CreateDevilsPactParticle(pos, Vector2.Zero, 2, c);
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
            DrawDagger();
            return false;
        }
        private void DrawDagger()
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection * SwingDir == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 2, 0, SwingDir == -1 ? 0 : 1);
            Vector2 origin = rect.Size() / 2f;
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 40;

            float rotation = Projectile.spriteDirection * SwingDir == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            Color alphaColor = Timer >= 1f ? Projectile.GetAlpha(Color.White) : Color.Transparent;
            Main.EntitySpriteDraw(texture.Value, drawPos - Main.screenPosition, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        private static void DrawParticles(NPC target)
        {
            Vector2 pos = target.Center + RedeHelper.PolarVector(Main.rand.Next(0, 10), MathHelper.ToRadians(Main.rand.Next(0, 360)));
            Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(3, 6), MathHelper.ToRadians(Main.rand.Next(0, 360)));
            float scale = Main.rand.NextFloat(0.15f, 0.3f);
            float opacity = Main.rand.NextFloat(0.7f, 8f);
            float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
            int maxTime = Main.rand.Next(40, 60);
            RedeParticleManager.CreateSimpleStarParticle(pos, direction.RotateRandom(0.1f), scale, Color.PaleVioletRed.WithAlpha(0), opacity, slowdown, maxTime);
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 200;

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = EaseFunction.Linear.Ease(factor);
                float widthFunction = 4 * mult * (1 - mult);

                float thickness = 45;
                return widthFunction * thickness;
            },
            factor =>
            {
                Color color1 = new(255, 255, 255);
                Color color2 = new(255, 255, 255);

                if (SwingDir is 1)
                {
                    color1 = new(1, 1, 1);
                    color2 = new(1, 1, 1);
                }

                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);

                float cp = 1 - factor.X;
                float tp = BaseUtility.MultiLerp(progress, 0, 1, 2);
                Color resultColor = BaseUtility.MultiLerpColor(tp + cp - 1f, Color.Transparent, lerpColor);

                float opacity = 1;
                return resultColor * opacity;
            });
        }

        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                ManageTrail();
            }
        }
        public void ManageCache()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);

            float xLength = 140;
            float yLength = 140;
            float startOffset = -0.5f;
            float rotationRatio = 0.75f;

            cache = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float angleRatio = startOffset + internalDiv * rotationRatio;
                float x = xLength * MathF.Cos(angleRatio * MathHelper.TwoPi * SwingDir);
                float y = yLength * MathF.Sin(angleRatio * MathHelper.TwoPi * SwingDir);
                Vector2 ellipse = new(x, y);
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Projectile.spriteDirection;

                cache.Add(playerCenter + ellipse);
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);
            trail.SetPositions(cache.ToArray(), playerCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/TrailNoisyFadeInOut").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_2").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Projectile.spriteDirection * SwingDir);

            Vector2 p = new(1, MathHelper.Clamp(-0.25f + progress * 1.25f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(2);
            effect.Parameters["outlineWidth"]?.SetValue(0.5f);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}