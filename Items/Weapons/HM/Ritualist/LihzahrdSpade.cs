using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class LihzahrdSpade : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 46;
            Item.height = 46;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 7);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 24;
            Item.useTime = 24;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 70;
            Item.damage = 64;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 1f;
            Item.shoot = ProjectileType<LihzahrdSpade_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity.RotatedBy(.25f), type, damage, knockback, player.whoAmI, 1);
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(source, position, velocity.RotatedBy(-.25f), type, damage, knockback, player.whoAmI, 1);
            return false;
        }
    }
    public class LihzahrdSpade_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SlashType => ref Projectile.ai[0];
        private ref float ProjType => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 anchorVector;

        private Vector2 positionVector;

        private float swingProgress;

        private float progress;

        private float startRotation;

        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/LihzahrdSpade";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;

            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.extraUpdates = 1;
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
                Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
                anchorVector = Owner.RotatedRelativePoint(Owner.MountedCenter);
                Projectile.alpha = SlashType == 0 ? 0 : 255;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            if (Timer < maxTime)
                Owner.itemRotation -= MathHelper.ToRadians(-7.5f * Owner.direction);

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (progress == 0)
            {
                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
            }
            if (progress <= 1)
            {
                swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                float angle = (-0.4f + 0.8f * swingProgress) * MathHelper.TwoPi;
                Vector2 ellipse = new(50 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Owner.direction;

                positionVector = ellipse;
            }
            if (progress > 1)
            {
                Projectile.Kill();
            }
            Projectile.friendly = swingProgress < 0.98f;
            TrailSetUp();

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = anchorVector + Projectile.velocity * (200 * swingProgress);
            Timer++;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(anchorVector, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(anchorVector, Projectile.Center, 1.45f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 200, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 120, 2f, Color.Orange);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 3, Color.Orange);
            for (int i = 0; i < 3; i++)
            {
                float dir = 1;
                float randomRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                float randomVel = Main.rand.NextFloat(2f, 4f) * dir * 10;
                RedeParticleManager.CreateSharpParticle(drawPos - direction.RotatedBy(randomRotation) * 60 * dir, direction.RotatedBy(randomRotation) * randomVel, 1f, Color.Orange.WithAlpha(0), 14, 0.91f, 20);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset - Main.screenPosition;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 50;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(Color.White), rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 100;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 anchor = Projectile.Center + Projectile.velocity * -50;
            float swingDir = 1;

            cache = new List<Vector2>();
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv + EaseFunction.EaseQuinticOut.Ease(progress) * 0 - 0;
                float angle = (-0.4f + modifiedProgress * 0.8f) * MathHelper.TwoPi * swingDir;

                Vector2 ellipse = new(150 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Owner.direction;

                cache.Add(anchor + ellipse * 0.75f);
            }
            while (cache.Count > NumPoints)
            {
                cache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float p = EaseFunction.EaseCubicInOut.Ease(mult);
                float widthFunction = p * (1 - p);
                float thickness = 300;
                return widthFunction * thickness;
            },
            factor =>
            {
                Color color1 = new(255, 125, 10);
                Color color2 = new(255, 125, 10);

                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);

                float cp = 1 - factor.X;
                float tp = BaseUtility.MultiLerp(swingProgress, 0, 2, 2);
                Color resultColor = BaseUtility.MultiLerpColor(tp + cp - 1f, Color.Transparent, lerpColor);

                float opacity = BaseUtility.MultiLerp(factor.X, 0, 1, 1, 0);
                return resultColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center);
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

            float swingDir = 1;
            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Projectile.spriteDirection * swingDir);

            Vector2 p = new(1, MathHelper.Clamp(progress * 1, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(3);
            effect.Parameters["outlineWidth"]?.SetValue(0.65f);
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
