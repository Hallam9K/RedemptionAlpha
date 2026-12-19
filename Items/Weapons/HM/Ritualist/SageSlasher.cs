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
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class SageSlasher : ModItem
    {
        private int timer;
        private int combo;

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 44;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 3);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 16;
            Item.useTime = 16;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 70;
            Item.damage = 50;
            Item.knockBack = 4;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<SageSlasher_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override void UpdateInventory(Player player)
        {
            if (timer < 0)
            {
                combo = 0;
                return;
            }
            timer--;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (timer >= 0)
            {
                switch (combo)
                {
                    case 0:
                        Projectile.NewProjectile(source, position, velocity, ProjectileType<SageSlasher_Slash>(), damage, knockback, player.whoAmI, 0);
                        combo++;
                        break;
                    case 1:
                        Projectile.NewProjectile(source, position, velocity, ProjectileType<SageSlasher_Slash>(), damage, knockback, player.whoAmI, 1);
                        combo++;
                        break;
                    case 2:
                        Projectile.NewProjectile(source, position, velocity, ProjectileType<SageSlasher_Slash>(), damage * 2, knockback, player.whoAmI, 2);
                        combo = 0;
                        return false;
                }
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<SageSlasher_Slash>(), damage, knockback, player.whoAmI, 0);
                combo++;
            }

            timer = 40;
            return false;
        }
    }
    public class SageSlasher_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public ref float Offset => ref Projectile.localAI[0];

        private Vector2 positionVector;

        private Vector2 anchorPoint;

        private float Timer;

        public float swingProgress;

        private float progress;

        private float startRotation;

        private int combo;

        private int strike;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/SageSlasher";
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.penetrate = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 4;

            InitializeTrail();
            trailVector = new Vector2[trailLength];
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                combo = (int)Projectile.ai[0];
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Projectile.spriteDirection = Owner.direction;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            anchorPoint = playerCenter;

            if (Projectile.OwnedLocally)
            {
                switch (combo)
                {
                    case 0:
                        TrailSetUp();
                        progress = Timer / (maxTime * Projectile.MaxUpdates);
                        if (Timer++ == 0)
                        {
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (progress <= 1)
                        {
                            swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                            float initialRotation = -0.3f;
                            float angle = (swingProgress * 0.55f + initialRotation) * MathHelper.TwoPi;
                            Vector2 ellipse = new(120 * MathF.Cos(angle), 90 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse * 1.5f;

                            if (progress > 0.01f && swingProgress < 0.96f && Timer % Projectile.MaxUpdates == 0)
                            {
                                Vector2 pos = Projectile.Center + RedeHelper.PolarVector(Main.rand.Next(0, 10), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                                Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(2, 4), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                                float scale = Main.rand.NextFloat(0.15f, 0.3f);
                                float opacity = Main.rand.NextFloat(0.7f, 8f);
                                float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                                int maxTime = Main.rand.Next(40, 60);
                                RedeParticleManager.CreateSimpleStarParticle(pos, direction.RotateRandom(0.1f), scale, Color.PaleVioletRed.WithAlpha(0), opacity, slowdown, maxTime);

                            }
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        break;
                    case 1:
                        TrailSetUp();
                        progress = Timer / (maxTime * Projectile.MaxUpdates);
                        if (Timer++ == 0)
                        {
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (progress <= 1)
                        {
                            swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                            float initialRotation = 0.3f;
                            float angle = (swingProgress * -0.55f + initialRotation) * MathHelper.TwoPi;
                            Vector2 ellipse = new(120 * MathF.Cos(angle), 90 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse * 1.5f;

                            if (progress > 0.01f && swingProgress < 0.96f && Timer % Projectile.MaxUpdates == 0)
                            {
                                Vector2 pos = Projectile.Center + RedeHelper.PolarVector(Main.rand.Next(0, 10), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                                Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(2, 4), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                                float scale = Main.rand.NextFloat(0.15f, 0.3f);
                                float opacity = Main.rand.NextFloat(0.7f, 8f);
                                float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                                int maxTime = Main.rand.Next(40, 60);
                                RedeParticleManager.CreateSimpleStarParticle(pos, direction.RotateRandom(0.1f), scale, Color.PaleVioletRed.WithAlpha(0), opacity, slowdown, maxTime);

                            }
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        break;
                    case 2:
                        TrailSetUp();
                        progress = Timer / (maxTime * Projectile.MaxUpdates);
                        if (Timer++ == 0)
                        {
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (progress <= 1)
                        {
                            swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                            float initialRotation = -0.4f;
                            float angle = (swingProgress * 0.7f + initialRotation) * MathHelper.TwoPi;
                            Vector2 ellipse = new(150 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse * 1.5f;

                            if (progress > 0.01f && swingProgress < 0.96f && Timer % Projectile.MaxUpdates == 0)
                            {
                                Vector2 pos = Projectile.Center + RedeHelper.PolarVector(Main.rand.Next(0, 10), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                                Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(2, 4), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                                float scale = Main.rand.NextFloat(0.15f, 0.3f);
                                float opacity = Main.rand.NextFloat(0.7f, 8f);
                                float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                                int maxTime = Main.rand.Next(40, 60);
                                RedeParticleManager.CreateSimpleStarParticle(pos, direction.RotateRandom(0.1f), scale, Color.PaleVioletRed.WithAlpha(0), opacity, slowdown, maxTime);
                            }
                        }
                        else
                            Projectile.friendly = false;

                        if (progress >= 2f)
                        {
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Projectile.Center = playerCenter + positionVector;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = positionVector.ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = positionVector.ToRotation() + 3 * MathHelper.PiOver4;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() + MathHelper.ToRadians(90) * -1);

            if (strike == 1)
            {
                strike = 2;
                Owner.GetModPlayer<SageSlasher_Player>().dodgeChargeCount++;
            }
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
                Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1.05f);
                Utils.PlotTileLine(lineStart, lineEnd, 30 * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1.025f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 30 * Projectile.scale, ref point))
            {
                float rotationDir = combo is 1 ? -1 : 1;
                float length = combo is 2 ? 120 : 80;
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                Vector2 direction = positionVector.SafeNormalize(default).RotatedBy(1.25f * rotationDir * Owner.direction);

                RedeParticleManager.CreateSlashParticle(drawPos - Vector2.UnitX * 2, direction.RotatedBy(-0.025f * rotationDir) * length, 1.5f, Color.Silver, 12);
                RedeParticleManager.CreateSlashParticle(drawPos + Vector2.UnitX * 2, direction.RotatedBy(0.025f * rotationDir) * length, 1.5f, Color.Silver, 12);
                RedeParticleManager.CreateSlashParticle(drawPos, direction * length, 1.5f, Color.Silver, 12);

                for (int i = 0; i < 3; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                    float velocityMult = combo is 2 ? 1.5f : 1;
                    float randomVel = Main.rand.NextFloat(2f, 3f) * velocityMult;
                    Vector2 dir = lineStart.DirectionTo(lineEnd);
                    RedeParticleManager.CreateSpeedParticle(drawPos - dir * 30, dir.RotatedBy(randomRotation) * randomVel * 24, 1f, Color.Silver.WithAlpha(0), 0.85f, 14, 12, 40);
                }
                return true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            strike = 1;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail_E();
            DrawTrail();

            int flip = Projectile.ai[0] is 1 ? -1 : 1;
            SpriteEffects spriteEffects = Projectile.spriteDirection == flip ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 40;

            float rotation = flip is -1 ? Projectile.rotation + MathHelper.PiOver2 * Projectile.spriteDirection : Projectile.rotation;
            Color alphaColor = Timer >= 1f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, rect, alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 200;
        public void ManageCache()
        {
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + Projectile.velocity * Offset;
            float swingDir = combo is 1 ? -1 : 1;
            float xLength = combo is 2 ? 150 : 120;
            float yLength = combo is 2 ? 100 : 90;
            float initialRotation = combo is 2 ? -0.2f : -0.1f;
            float rotationRatio = combo is 2 ? 0.5f : 0.35f;

            cache = new List<Vector2>();
            for (int i = 0; i < NumPoints; i++)
            {
                cache.Add(armCenter);
            }
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv + EaseFunction.EaseQuinticOut.Ease(progress) * .75f - .75f;
                float angle = (initialRotation + modifiedProgress * rotationRatio) * MathHelper.TwoPi;

                Vector2 ellipse = new(xLength * MathF.Cos(swingDir * angle), yLength * MathF.Sin(swingDir * angle));
                ellipse = ellipse.RotatedBy(startRotation) * 1.25f;
                ellipse.X *= Projectile.spriteDirection;

                cache.Add(armCenter + ellipse);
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
                float p = EaseFunction.Linear.Ease(mult);
                float widthFunction = p * (1 - p) * 1.5f;
                float thickness = combo is 2 ? 70 : 50;
                return widthFunction * thickness;
            },
            factor =>
            {
                Color color1 = new Color(159, 152, 147, 255);
                Color color2 = new Color(159, 152, 147, 255);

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

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            float swingDir = combo is 1 ? -1 : 1;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["noiseTexture"].SetValue(noise);
            effect.Parameters["flip"].SetValue(Projectile.spriteDirection * swingDir);

            Vector2 p = new(1, MathHelper.Clamp(-0.25f + progress * 1.25f, 0, 1));
            effect.Parameters["progress"].SetValue(p);
            effect.Parameters["sharpness"].SetValue(2);
            effect.Parameters["outlineWidth"].SetValue(1);
            effect.Parameters["opacityBorder"].SetValue(0.5f);
            effect.Parameters["noiseRepeat"].SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"].SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }

        private Ellipse trail2;
        private List<Vector2> trailCache2 = new();
        private Vector2[] trailVector;
        private int trailLength = 20;
        public void ManageCache_E()
        {
            for (int i = trailVector.Length - 1; i > 0; i--)
            {
                trailVector[i] = trailVector[i - 1];
            }
            trailVector[0] = positionVector;

            trailCache2 = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache2.Add(anchorPoint + trailVector[i] * 0.9f);
                }
            }
        }
        public void ManageTrail_E()
        {
            trail2 = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new Color(159, 152, 147, 255);
                var opacity = MathHelper.Clamp(2 - 2 * progress, 0, 1);
                return color * opacity;
            });
            trail2.SetPositions(trailCache2.ToArray(), anchorPoint);
        }
        public void DrawTrail_E()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/HikariteDaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(0);
            effect.Parameters["squishToEdgeFactor"].SetValue(2.5f);
            effect.Parameters["squishPowerInverse"].SetValue(0.25f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.8f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(0);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                ManageTrail();

                ManageCache_E();
                if (trailCache2.Count > 3)
                    ManageTrail_E();
            }
        }
        #endregion
    }
    public class SageSlasher_Player : ModPlayer
    {
        public int dodgeChargeCount;

        public bool dodgeCharged;
        public override void ResetEffects()
        {
        }
        public override void PreUpdate()
        {
            if (dodgeChargeCount >= 10)
                dodgeCharged = true;
        }
        public override void PostUpdate()
        {
            if (dodgeCharged)
            {
                if (Main.rand.NextBool())
                {
                    int dust = Dust.NewDust(Player.position, Player.width, Player.height, DustID.Cloud, 0f, 0f, 100, default, 2f);
                    Main.dust[dust].position.X += Main.rand.Next(-5, 6);
                    Main.dust[dust].position.Y += Main.rand.Next(-5, 6);
                    Main.dust[dust].velocity *= 0.2f;
                    Main.dust[dust].noGravity = true;
                }
            }
        }
        public override bool ConsumableDodge(Player.HurtInfo info)
        {
            if (dodgeCharged)
            {
                dodgeChargeCount = 0;
                dodgeCharged = false;
                Player.immune = true;
                Player.immuneTime = (int)MathHelper.Max(Player.immuneTime, 30);
                return true;
            }
            return false;
        }
        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            dodgeChargeCount = 0;
            dodgeCharged = false;
        }
        public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
        {
            dodgeChargeCount = 0;
            dodgeCharged = false;
        }
    }
}
