using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class AdamantiteChisel : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 2, 76);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 50;
            Item.useTime = 50;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 124;
            Item.crit = 20;
            Item.knockBack = 7;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<AdamantiteChisel_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 120;
            Item.Redemption().TechnicallySkewer = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<CrackedDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AdamantiteBar, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class AdamantiteChisel_Slash : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[2];
        public Vector2 PlayerCenter => Owner.RotatedRelativePoint(Owner.MountedCenter);
        public Vector2 positionVector;
        public Vector2 startVector;
        public float startRotation;
        public float progress;
        public float maxLength = 50;
        public float maxRange = 400;

        public override bool ShouldUpdatePosition() => false;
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
            base.SendExtraAI(writer);
            writer.Write(startRotation);
            writer.WriteVector2(startVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            startRotation = reader.ReadSingle();
            startVector = reader.ReadVector2();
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

            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (Timer == 0)
            {
                startVector = Projectile.velocity.SafeNormalize(default);
                startRotation = MathHelper.ToRadians(Main.rand.NextFloat(-5, 5));
                Projectile.netUpdate = true;
            }
            if (progress <= 1)
            {
                float x = EaseFunction.EaseQuinticOut.Ease(progress);
                float modifiedProgress = BaseUtility.MultiLerp(x, 1, 1, 0);
                float Length = MathF.Max(15, maxLength * modifiedProgress);
                positionVector = startVector.RotatedBy(startRotation) * Length;
                Projectile.scale = MathHelper.Lerp(1, 1.5f, modifiedProgress);

                float trailProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                float trailLength = MathF.Max(15, maxLength * trailProgress);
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
            Projectile.Center = PlayerCenter + positionVector;
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            Vector2 lineStart = Vector2.Lerp(PlayerCenter, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(PlayerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(PlayerCenter, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(PlayerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                Color c = Color.Red;
                RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2f, c.WithAlpha(0), -1, 12);
                RedeParticleManager.CreateSlashParticle(drawPos, startVector.RotatedByRandom(0.2f) * 70, 1f, c, 8);
                for (int i = 0; i < 4; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                    float randomVel = Main.rand.NextFloat(2f, 4f);
                    Vector2 direction = lineStart.DirectionTo(lineEnd);
                    RedeParticleManager.CreateSpeedParticle(drawPos, direction.RotatedBy(randomRotation) * randomVel * 22, 1.2f, Color.Red.WithAlpha(0), 0.81f, 14);
                }
                return true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact with { Volume = 1f, Pitch = -0.5f }, Projectile.position);
            if (Owner.GetModPlayer<RitualistPlayer>().daggerEffect > 0)
            {
                SoundEngine.PlaySound(CustomSounds.SwordClash with { Volume = 1f, Pitch = -1f }, Projectile.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 8;
                RedeDraw.SpawnWarningSign(target.Center, Color.Salmon, Vector2.Zero);
                RedeParticleManager.CreateSlashParticle(target.Center, startVector.RotatedBy(1.57f).RotateRandom(0.2f) * 120, 2f, Color.Salmon, 16);
                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(target.Center, 1, 1, DustType<GlowDust>(), Scale: 1);
                    Main.dust[dust].velocity *= 3;
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].color = Color.Salmon with { A = 0 };
                }
                target.AddBuff(BuffType<CrackedDebuff>(), 600);
                Owner.GetModPlayer<RitualistPlayer>().daggerEffect--;
            }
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
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/HM/Ritualist/AdamantiteChisel").Value;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawPos = Projectile.Center;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
        }
        #region draw trail
        public Vector2 trailPositionVector;
        public Vector2 trailAnchorPoint;
        private List<Vector2> trailCache = new();
        private DanTrail trail;
        private int NumPoints = 30;
        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float widthFunction = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(mult), 14, 12);
                return widthFunction;
            },
            factor =>
            {
                Color baseColor = new(120, 20, 20, 255);
                Color endColor = new(80, 10, 10, 255);

                float cp = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                Color lerpColor = BaseUtility.MultiLerpColor(cp, baseColor, baseColor, endColor);

                float opacity = 1;
                float fadeOut = 0.1f;
                if (factor.X <= fadeOut)
                    opacity = factor.X / fadeOut;

                return lerpColor * opacity;
            });
        }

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
            trailAnchorPoint = PlayerCenter + trailPositionVector;

            Vector2 dir = Projectile.velocity.SafeNormalize(default).RotatedBy(startRotation);
            float width = maxRange - maxLength;

            trailCache = new List<Vector2>();

            for (int i = 0; i < NumPoints; i++)
            {
                trailCache.Add(trailAnchorPoint);
            }
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = EaseFunction.Linear.Ease(internalDiv);
                float widthFunction = 0 * MathF.Cos(modifiedProgress * MathHelper.Pi);
                Vector2 offset = dir.RotatedBy(-0.87f * Projectile.spriteDirection) * widthFunction;
                Vector2 result = dir * width * internalDiv + offset;

                trailCache.Add(trailAnchorPoint + result);
            }
            while (trailCache.Count > NumPoints)
            {
                trailCache.RemoveAt(0);
            }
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

            Vector2 p = new(1, MathHelper.Clamp(-0f + progress * 3f, 0, 1));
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