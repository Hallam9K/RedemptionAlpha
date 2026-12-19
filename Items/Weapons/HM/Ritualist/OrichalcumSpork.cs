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
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class OrichalcumSpork : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 36;
            Item.height = 36;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 2, 53);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 54;
            Item.knockBack = 6;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<OrichalcumSpork_Stab>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 90;
            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.1f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.OrichalcumBar, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class OrichalcumSpork_Stab : ModProjectile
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

        public float maxLength = 50;

        public float maxRange = 300;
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
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / maxTime * Projectile.MaxUpdates;
            if (Timer == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);

                startVector = Projectile.velocity.SafeNormalize(default);
                Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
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
                float trailLength = MathF.Max(15, maxLength * trailProgress);
                trailPositionVector = startVector.RotatedBy(startRotation) * trailLength;

                Projectile.friendly = x < 0.98f;
            }
            else
            {
                Owner.direction = Main.MouseWorld.X > playerCenter.X ? 1 : -1;
                Vector2 velocity = playerCenter.DirectionTo(Main.MouseWorld);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), playerCenter, velocity, ProjectileType<OrichalcumSpork_Slash>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                Projectile.Kill();
            }
            Owner.itemRotation -= MathHelper.ToRadians(-15f * Owner.direction);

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
            Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2f, Color.BlueViolet.WithAlpha(0));

                Vector2 dir = positionVector.SafeNormalize(default);
                Vector2 orthoDir = dir.RotatedBy(1.57f);
                orthoDir = orthoDir.RotatedByRandom(0.2f);
                RedeParticleManager.CreateSlashParticle(drawPos, dir * 70, .6f, Color.BlueViolet, 8);
                for (int i = 0; i < 4; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                    float randomVel = Main.rand.NextFloat(32f, 48f);
                    Vector2 direction = orthoDir * (i > 1 ? 1 : -1);
                    RedeParticleManager.CreateSpeedParticle(drawPos - direction * 20, direction.RotatedBy(randomRotation) * randomVel, 0.75f, Color.BlueViolet.WithAlpha(0), 0.91f, 14);
                }
                return true;
            }
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Owner.GetModPlayer<RitualistPlayer>().daggerEffect > 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, -RedeHelper.PolarVector(Main.rand.NextFloat(8, 12), Main.rand.NextFloat(MathHelper.ToRadians(70), MathHelper.ToRadians(110))), ProjectileType<OrichalcumSpork_Petal>(), Projectile.damage, 0, Main.myPlayer);
                }
                Owner.GetModPlayer<RitualistPlayer>().daggerEffect--;
            }
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= (1 - damageReduction);
            damageReduction += 0.05f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawDagger(ref lightColor);
            DrawTrail();
            return false;
        }
        public void DrawSlash()
        {
        }
        private void DrawDagger(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Item[ItemType<OrichalcumSpork>()].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;

            float rotation = (Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4);
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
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
            trailAnchorPoint = playerCenter + trailPositionVector;

            Vector2 dir = Projectile.velocity.SafeNormalize(default).RotatedBy(startRotation);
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
                Vector2 offset = dir.RotatedBy(-MathF.PI * 0.5f * Projectile.spriteDirection) * 6;
                Vector2 result = dir * width * internalDiv + offset;
                trailCache.Add(trailAnchorPoint + result);

                offset = dir.RotatedBy(MathF.PI * 0.5f * Projectile.spriteDirection) * 6;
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
                float widthFunction = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(mult), 8, 2);
                return widthFunction;
            },
            factor =>
            {
                Color baseColor = new(255, 98, 255, 255);
                Color endColor = new(108, 50, 100, 255);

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
                float widthFunction = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(mult), 8, 2);
                return widthFunction;
            },
            factor =>
            {
                Color baseColor = new(255, 98, 255, 255);
                Color endColor = new(108, 50, 100, 255);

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

            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["noiseTexture"].SetValue(noise);
            effect.Parameters["flip"].SetValue(Owner.direction);

            Vector2 p = new(1, MathHelper.Clamp(-0f + progress * 2f, 0, 1));
            effect.Parameters["progress"].SetValue(p);
            effect.Parameters["sharpness"].SetValue(2);
            effect.Parameters["outlineWidth"].SetValue(1);
            effect.Parameters["opacityBorder"].SetValue(0.5f);
            effect.Parameters["noiseRepeat"].SetValue(new Vector2(0.5f, 0.5f));
            effect.Parameters["lineColor"].SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);
            effect.Parameters["flip"].SetValue(-Owner.direction);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        #endregion
    }
    public class OrichalcumSpork_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/OrichalcumSpork";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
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

            Projectile.penetrate = 5;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            trailVector = new Vector2[trailLength];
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
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (progress == 0)
            {
                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                SoundEngine.PlaySound(SoundID.Item1, Owner.position);
                SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, Owner.position);
            }
            if (progress <= 1)
            {
                swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                float initialRotation = 0.3f;
                float angle = (swingProgress * -0.6f + initialRotation) * MathHelper.TwoPi;

                Vector2 ellipse = new(200 * MathF.Cos(angle), 150 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Projectile.spriteDirection;
                positionVector = ellipse;

                if (swingProgress < 0.99f)
                {
                    Vector2 velocity = positionVector;
                    Vector2 drawPos = Projectile.Center + positionVector * -0.1f;
                    Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.PinkTorch, velocity * 0.01f, 0, Color.White, 1.5f);
                    dust1.noGravity = true;
                }
            }
            if (progress >= 1)
            {
                Projectile.Kill();
            }
            Projectile.friendly = swingProgress < 1;
            TrailSetUp();

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(0));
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
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f) + Main.rand.NextVector2Square(-10, 0);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1f, Color.Turquoise.WithAlpha(0), 156);

            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);
            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 90, 1f, Color.Turquoise, 12);
            for (int i = 0; i < 4; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(32f, 48f);
                Vector2 direction = orthoDir * (i > 1 ? 1 : -1);
                RedeParticleManager.CreateSpeedParticle(drawPos - direction * 20, direction.RotatedBy(randomRotation) * randomVel, 0.75f, Color.Turquoise.WithAlpha(0), 0.91f, 14);
            }

            if (Owner.GetModPlayer<RitualistPlayer>().daggerEffect > 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, -RedeHelper.PolarVector(Main.rand.NextFloat(8, 12), Main.rand.NextFloat(MathHelper.ToRadians(70), MathHelper.ToRadians(110))), ProjectileType<OrichalcumSpork_Petal>(), Projectile.damage, 0, Main.myPlayer);
                }
                Owner.GetModPlayer<RitualistPlayer>().daggerEffect--;
            }
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= (1 - damageReduction);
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
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 36;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private int trailLength = 10;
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
            trail = new Ellipse(RedeGraphics.Instance.Primitives, factor => 1,
            factor =>
            {
                Color color = new Color(255, 100, 255);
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

            Effect effect = Request<Effect>("Redemption/Effects/HikariteDaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_2").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(0.5f);
            effect.Parameters["squishToEdgeFactor"].SetValue(5);
            effect.Parameters["squishPowerInverse"].SetValue(1);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.8f);
            effect.Parameters["interpolantEnd"].SetValue(0.9f);
            effect.Parameters["intensity"].SetValue(10);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion

    }
}