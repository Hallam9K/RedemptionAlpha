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
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class UnicornShank : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 4);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 24;
            Item.useTime = 24;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 70;
            Item.crit = 4;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<UnicornShank_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 90;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.1f);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.UnicornHorn, 3)
                .AddIngredient(ItemID.PixieDust, 20)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class UnicornShank_Slash : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public Player Owner => Main.player[Projectile.owner];
        public ref float AttackState => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];

        public Vector2 playerCenter;

        public Vector2 positionVector;

        public Vector2 startVector;

        public float startRotation;

        public float progress;

        public float maxLength = 100;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().IsSpear = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.alpha = 255;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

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
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            if (Timer < maxTime)
                Owner.itemRotation -= MathHelper.ToRadians(-15f * Owner.direction);

            playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (Timer == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                maxLength = MathHelper.Lerp(50, 100, Owner.velocity.Length() / 10);
                startVector = Projectile.velocity.SafeNormalize(default);
                startRotation = MathHelper.ToRadians(Main.rand.NextFloat(-5, 5));
            }
            if (progress <= 1)
            {
                float x = EaseFunction.EaseQuinticOut.Ease(progress);
                float modifiedProgress = BaseUtility.MultiLerp(x, 1, 1, 0);
                float Length = MathF.Max(15, maxLength * modifiedProgress);
                positionVector = startVector.RotatedBy(startRotation) * Length;
                Projectile.scale = MathHelper.Lerp(1, 1.5f, modifiedProgress);

                float trailProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                float trailLength = MathF.Max(0, maxLength * trailProgress);
                trailPositionVector = startVector.RotatedBy(startRotation) * trailLength;

                Projectile.friendly = x < 0.98f;
            }
            else
            {
                Projectile.Kill();
            }

            TrailSetUp();

            if (Timer++ > 1)
                Projectile.alpha = 0;

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, 4);
            Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, 4f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                Vector2 direction = positionVector.SafeNormalize(default);
                RedeParticleManager.CreateDaggerSlashParticle(drawPos, Vector2.Zero, 1f, Color.BlueViolet, DustID.CrystalPulse);
                RedeParticleManager.CreateSlashParticle(drawPos, direction.RotatedBy(0) * 50 * (1 + maxLength / 300), 1f, Color.BlueViolet, 12);
                for (int i = 0; i < 4; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                    float randomVel = Main.rand.NextFloat(2f, 4f) * 12 * (1 + maxLength / 400);
                    RedeParticleManager.CreateSpeedParticle(drawPos, direction.RotatedBy(randomRotation) * randomVel, 0.8f, Color.BlueViolet.WithAlpha(0), 0.91f, 14);
                }
                return true;
            }
            return false;
        }
        public float damageReduction;
        public bool firstHit;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!firstHit)
            {
                float scaleIncrease = 1 + (Owner.velocity.Length() / 10);
                scaleIncrease = MathHelper.Min(scaleIncrease, 4);
                Projectile.Redemption().SpiritScale *= scaleIncrease;
                firstHit = true;
            }
            modifiers.SourceDamage *= 1 + (Owner.velocity.Length() / 10);

            modifiers.FinalDamage *= 1 - damageReduction;
            damageReduction += 0.1f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DaggerDraw(ref lightColor);
            if (Timer > 2)
            {
                DrawTrail();
            }
            return false;
        }
        public void DaggerDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Item[ItemType<UnicornShank>()].Value;
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center;
            Color c = Projectile.GetAlpha(lightColor) * EaseFunction.EaseCubicOut.Ease(1 - progress);
            float rotation = Projectile.spriteDirection == -1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, null, c, rotation, origin, Projectile.scale, effects, 0);
        }
        #region draw trail
        public Vector2 trailPositionVector;

        public Vector2 trailAnchorPoint;

        private List<Vector2> trailCache = new();

        private DanTrail trail;

        private int NumPoints = 30;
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
            trailAnchorPoint = playerCenter + trailPositionVector;

            Vector2 dir = Projectile.velocity.SafeNormalize(default).RotatedBy(startRotation);

            trailCache = new List<Vector2>();

            for (int i = 0; i < NumPoints; i++)
            {
                trailCache.Add(trailAnchorPoint);
            }
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = EaseFunction.Linear.Ease(internalDiv);
                float length = maxLength * 3;
                Vector2 offset = dir.RotatedBy(-0.87f * Projectile.spriteDirection);
                Vector2 result = dir * length * modifiedProgress + offset;

                trailCache.Add(trailAnchorPoint + result);
            }
            while (trailCache.Count > NumPoints)
            {
                trailCache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float widthFunction = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(mult), 18, 1);
                return widthFunction * 0.75f;
            },
            factor =>
            {
                Color baseColor = new(210, 70, 210, 255);
                Color endColor = new(150, 50, 150, 255);

                float cp = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                Color lerpColor = BaseUtility.MultiLerpColor(cp, baseColor * 2, baseColor, endColor);

                float opacity = 1;
                float fadeOut = 0.1f;
                if (factor.X <= fadeOut)
                    opacity = factor.X / fadeOut;

                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(trailCache.ToArray(), Projectile.Center);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/TrailNoisyFadeInOut").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/waterNoise").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Owner.direction);

            Vector2 p = new(1, MathHelper.Clamp(-0f + progress * 1.5f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(2);
            effect.Parameters["outlineWidth"]?.SetValue(1);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(0.5f, 0.5f));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["flip"]?.SetValue(-Owner.direction);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}