using Microsoft.Xna.Framework.Graphics;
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
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class HookedDaggerfish : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 46;
            Item.height = 36;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4, 50);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 22;
            Item.useTime = 22;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 120;
            Item.damage = 40;
            Item.crit = 8;
            Item.knockBack = 4;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<HookedDaggerfish_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
    }
    public class HookedDaggerfish_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[2];

        private float progress;

        public float swingProgress;

        private float startRotation;

        private int directionLock;

        private Vector2 positionVector;

        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/HookedDaggerfish";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjPoison[Type] = true;
            ElementID.ProjWater[Type] = true;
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

            Projectile.width = 90;
            Projectile.height = 90;
            Projectile.penetrate = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 2;

            InitializeTrail();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                directionLock = Owner.direction;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.direction = directionLock;

            Projectile.spriteDirection = Owner.direction;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            if (Main.myPlayer == Projectile.owner)
            {
                switch (Projectile.ai[0])
                {
                    case 0: //windup
                        progress = Timer * 2 / (maxTime * Projectile.MaxUpdates);
                        if (Timer++ == 0)
                        {
                            startRotation = MathHelper.ToRadians(-60);
                        }
                        else if (progress <= 1)
                        {
                            float modifiedProgress = MathF.Pow(progress, 0.2f) * 0.25f;
                            float angle = -1 * modifiedProgress * MathHelper.TwoPi;
                            float x = 50 * MathF.Cos(angle);
                            float y = 50 * MathF.Sin(angle);
                            Vector2 ellipse = new(x, y);
                            Vector2 result = ellipse.RotatedBy(startRotation);
                            result.X *= Projectile.spriteDirection;

                            positionVector = result;
                            Owner.itemRotation = angle * Projectile.spriteDirection;
                        }
                        else
                        {
                            Projectile.ai[0] = 1;
                            Timer = 0;
                        }
                        break;
                    case 1: //slash down
                        TrailSetUp();
                        progress = Timer / (maxTime * Projectile.MaxUpdates);
                        if (Timer++ == 0)
                        {
                            Projectile.friendly = true;
                            SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                            startRotation = MathHelper.ToRadians(-170);
                        }
                        if (progress <= 1)
                        {
                            swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                            float initialRotation = 0;
                            float angle = (swingProgress * 0.7f + initialRotation) * MathHelper.TwoPi;

                            Vector2 ellipse = new(120 * MathF.Cos(angle), 120 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Owner.direction;

                            positionVector = ellipse;
                            Owner.itemRotation = angle * Projectile.spriteDirection;

                            if (Projectile.localAI[1]++ == 0)
                            {
                                for (int i = 0; i < 4; i++)
                                {
                                    Vector2 direction = (i / 4f * 2 - 0.5f).ToRotationVector2();
                                    direction.X *= Projectile.spriteDirection;
                                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), playerCenter + direction * 50, direction * 6, ProjectileType<HookedDaggerfish_Bubble>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                                }
                            }
                            if (progress > 0.01f && swingProgress < 0.96f)
                            {
                                Vector2 velocity = positionVector.SafeNormalize(default);
                                for (int i = 0; i < 2; i++)
                                {
                                    Vector2 drawPos = Projectile.Center + velocity * 25 + new Vector2(Main.rand.NextFloat(-25, 25), Main.rand.NextFloat(-25, 25));
                                    Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.JungleGrass, velocity * 2f, 0, Color.White, Main.rand.NextFloat(0.75f, 1f));
                                    dust1.noGravity = false;
                                    dust1.fadeIn = 0.2f;
                                }
                            }

                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - 1.57f);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1.35f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 30 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(CustomSounds.Slash2.WithVolumeScale(0.5f), Projectile.position);
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 direction = positionVector.SafeNormalize(default);
            Vector2 velocity = direction.RotatedBy(1.57f);
            velocity = velocity.RotatedByRandom(0.2f);

            Vector2 drawPos = target.Center;
            RedeParticleManager.CreateSlashParticle(drawPos, velocity * 90, 2, new(10, 40, 10), 8, 255);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset;
            Vector2 handleOffset = positionVector.SafeNormalize(default).RotatedBy(MathHelper.PiOver2 * Owner.direction) * 6;
            Vector2 drawPos = drawAnchor + dirOffset + handleOffset + positionVector.SafeNormalize(default) * 50;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            Color alphaColor = Timer >= 1f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 200;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true) + new Vector2(Owner.direction * 20, 0);
            float xLength = 120;
            float yLength = 120;
            float rotationRatio = 0.55f;
            float initialRotation = 0.15f;

            cache = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv + EaseFunction.EaseCubicOut.Ease(progress) * .75f - .75f;
                float angle = (initialRotation + modifiedProgress * rotationRatio) * MathHelper.TwoPi;

                Vector2 ellipse = new(xLength * MathF.Cos(angle), yLength * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Projectile.spriteDirection;

                cache.Add(armCenter + ellipse);
            }
        }

        public void InitializeTrail()
        {
            float thickness = 120;
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float p = EaseFunction.Linear.Ease(mult);
                float widthFunction = p * (1 - p);
                return widthFunction * thickness;
            },
            factor =>
            {
                Color color1 = Color.DarkOliveGreen;
                Color color2 = Color.DarkOliveGreen;

                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);

                float cp = 1 - factor.X;
                float tp = BaseUtility.MultiLerp(swingProgress, 0, 2, 2);
                Color resultColor = BaseUtility.MultiLerpColor(tp + cp - 1f, Color.Transparent, lerpColor);

                float opacity = 1;
                return resultColor * opacity;
            });
        }

        public void ManageTrail()
        {
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true) + new Vector2(Owner.direction * 20, 0);
            trail.SetPositions(cache.ToArray(), armCenter);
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

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Projectile.spriteDirection);

            Vector2 p = new(1, MathHelper.Clamp(-0.25f + progress * 1.25f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(1);
            effect.Parameters["outlineWidth"]?.SetValue(1);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class HookedDaggerfish_Bubble : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_523";
        public override void SetStaticDefaults()
        {
            ElementID.ProjPoison[Type] = true;
            ElementID.ProjWater[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();

            Projectile.tileCollide = true;
            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.penetrate = 1;
            Projectile.alpha = 255;
            Projectile.width = 32;
            Projectile.height = 32;

            Projectile.timeLeft = 300;
        }
        public override void AI()
        {
            if (Projectile.timeLeft < 300)
            {
                Projectile.friendly = true;
                Projectile.alpha -= 10;
                Projectile.velocity.Y -= 0.1f;
                Projectile.velocity.X *= 0.98f;
            }
            if (Projectile.velocity.Y < -10)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 300);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item54, Projectile.position);
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Main.rand.NextVector2FromRectangle(Projectile.getRect()), 2, 2, DustID.JunglePlants, Scale: 2);
                d.noGravity = true;
                d.velocity *= 1f;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() / 2;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), 0, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
