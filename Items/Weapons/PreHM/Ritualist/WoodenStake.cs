using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class WoodenStake : ModItem
    {
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(copper: 20);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 24;
            Item.useTime = 24;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 7;
            Item.knockBack = 4;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<WoodenStake_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.3f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 7)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
    public class WoodenStake_Slash : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/WoodenStake";

        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[1];
        public ref float StartRotation => ref Projectile.ai[2];
        public float Progress => Timer / maxTime;

        public Vector2 PlayerCenter => Owner.RotatedRelativePoint(Owner.MountedCenter);

        public Vector2 positionVector;

        public float maxLength = 60;

        public float maxRange = 120;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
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

            Projectile.width = 16;
            Projectile.height = 16;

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
            Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX * Owner.direction);

            if (maxTime <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);

                if (Main.myPlayer == Projectile.owner)
                {
                    Owner.direction = Main.MouseWorld.X > PlayerCenter.X ? 1 : -1;
                    Owner.SyncControls();
                }

                Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
                Projectile.spriteDirection = Owner.direction;

                maxTime = Owner.TotalUseTime;

                Projectile.netUpdate = true;
            }
            
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            if (Progress <= 1)
            {
                var x = EaseFunction.EaseQuinticOut.Ease(Progress);
                float modifiedProgress = BaseUtility.MultiLerp(x, 1, 1, 0);
                float Length = MathF.Max(15, maxLength * modifiedProgress);
                positionVector = Projectile.velocity.RotatedBy(StartRotation) * Length;
                Projectile.scale = MathHelper.Lerp(1, 1.5f, modifiedProgress);

                var trailProgress = EaseFunction.EaseQuinticOut.Ease(Progress);
                float trailLength = MathF.Max(15, maxLength * (0.9f + 0.1f * trailProgress));
                trailPositionVector = Projectile.velocity.RotatedBy(StartRotation) * trailLength;

                Projectile.friendly = x < 0.98f;
            }
            else
            {
                Projectile.Kill();
            }
            Owner.itemRotation -= MathHelper.ToRadians(-15f * Owner.direction);

            if (Timer++ > 0)
                Projectile.alpha = 0;

            TrailSetUp();

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = PlayerCenter + positionVector;
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            var lineStart = Vector2.Lerp(PlayerCenter, Projectile.Center, 0.1f);
            var lineEnd = Vector2.Lerp(PlayerCenter, Projectile.Center, maxRange / maxLength);
            Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            var lineStart = Vector2.Lerp(PlayerCenter, Projectile.Center, 0.1f);
            var lineEnd = Vector2.Lerp(PlayerCenter, Projectile.Center, maxRange / maxLength);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                RedeParticleManager.CreateSlashParticle(drawPos, Projectile.velocity.RotatedByRandom(0.2f) * 30, 1f, Color.SaddleBrown, 8);
                for (int i = 0; i < 4; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                    float randomVel = Main.rand.NextFloat(2f, 4f);
                    Vector2 direction = lineStart.DirectionTo(lineEnd);
                    RedeParticleManager.CreateSpeedParticle(drawPos, direction.RotatedBy(randomRotation) * randomVel * 12, 0.8f, Color.SaddleBrown.WithAlpha(0), 0.91f, 14);
                }
                return true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.type is NPCID.Vampire or NPCID.VampireBat)
                modifiers.FlatBonusDamage += 100;

            modifiers.FinalDamage *= 1 - damageReduction;
            damageReduction += 0.1f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DaggerDraw(ref lightColor);
            return false;
        }
        public void DaggerDraw(ref Color lightColor)
        {
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = texture.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture.Value, drawPos, null, Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, effects, 0);
        }
        #region draw trail
        public Vector2 trailPositionVector;

        public Vector2 trailAnchorPoint;

        public List<Vector2> trailCache = new();

        public DanTrail trail;

        public List<Vector2> trailCache2 = new();

        public DanTrail trail2;

        public int NumPoints = 30;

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

            var dir = Projectile.velocity.SafeNormalize(default).RotatedBy(StartRotation);
            float width = maxRange - maxLength;

            trailCache = new List<Vector2>();
            trailCache2 = new List<Vector2>();

            for (int i = 0; i < NumPoints; i++)
            {
                trailCache.Add(trailAnchorPoint);
                trailCache2.Add(trailAnchorPoint);
            }
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = EaseFunction.Linear.Ease(internalDiv);
                Vector2 offset = dir.RotatedBy(-0.87f * Projectile.spriteDirection) * 3;
                Vector2 result = dir * width * internalDiv + offset;
                trailCache.Add(trailAnchorPoint + result);

                offset = dir.RotatedBy(0.87f * Projectile.spriteDirection) * 3;
                result = dir * width * internalDiv + offset;
                trailCache2.Add(trailAnchorPoint + result);
            }
            while (trailCache.Count > NumPoints)
            {
                trailCache.RemoveAt(0);
                trailCache2.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float widthFunction = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(mult), 6, 0);
                return widthFunction;
            },
            factor =>
            {
                Color baseColor = new(141, 98, 75, 255);
                Color endColor = new(153, 138, 113, 255);

                float cp = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                Color lerpColor = BaseUtility.MultiLerpColor(cp, baseColor * 2, baseColor, endColor);

                float opacity = 1;
                float fadeOut = 0.1f;
                if (factor.X <= fadeOut)
                    opacity = factor.X / fadeOut;

                return lerpColor * opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float widthFunction = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(mult), 6, 0);
                return widthFunction;
            },
            factor =>
            {
                Color baseColor = new(141, 98, 75, 255);
                Color endColor = new(153, 138, 113, 255);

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
            trail2.SetPositions(trailCache2.ToArray(), Projectile.Center);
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

            Vector2 p = new(1, MathHelper.Clamp(-0f + Progress * 2f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(2);
            effect.Parameters["outlineWidth"]?.SetValue(1);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(0.5f, 0.5f));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);
            effect.Parameters["flip"]?.SetValue(-Owner.direction);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        #endregion

    }
}