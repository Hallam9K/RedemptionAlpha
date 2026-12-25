using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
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
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Items.Weapons.PreHM.Melee
{
    public class AnglonicHalberd_Proj : TrueMeleeProjectile
    {
        private float startRotation;
        public ref float Timer => ref Projectile.localAI[0];
        public ref float ArmRange => ref Projectile.localAI[1];
        private Player Owner => Main.player[Projectile.owner];
        public float progress;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 40;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        public override void SetSafeDefaults()
        {
            Projectile.aiStyle = -1;
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.friendly = false;
            Projectile.penetrate = 30;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;
            Projectile.usesOwnerMeleeHitCD = true;
            Projectile.extraUpdates = 4;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.Redemption().IsAxe = true;

            InitializeTrail();
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(startRotation);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            startRotation = reader.ReadSingle();
        }

        private bool parried;
        private bool stabbed;
        const short PRESWING = 0, SWING = 1, STAB = 2, IMPACTED = 3;
        public int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
            }
            if ((int)Projectile.ai[0] == STAB)
            {
                Projectile.Redemption().IsAxe = false;
                Projectile.Redemption().IsSpear = true;
            }
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.heldProj = Projectile.whoAmI;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            bool parryActive = false;
            Projectile.spriteDirection = Owner.direction;

            switch ((int)Projectile.ai[0])
            {
                case PRESWING:
                    progress = Timer / (maxTime / 2 * Projectile.MaxUpdates);
                    if (Timer++ == 0)
                    {
                        startRotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? -MathHelper.Pi : 0);
                        Projectile.scale *= Projectile.ai[2];
                    }
                    if (progress < 1f)
                    {
                        Projectile.rotation = startRotation - MathHelper.Lerp(MathHelper.ToRadians(0) * Owner.direction, MathHelper.ToRadians(120) * Owner.direction, EaseFunction.EaseCubicOut.Ease(progress));

                        ArmRange = MathHelper.Lerp(20, 60, EaseFunction.EaseQuinticOut.Ease(progress));
                    }
                    else
                    {
                        Projectile.ai[0] = SWING;
                        Timer = 0;
                    }
                    break;
                case SWING:
                    progress = Timer / (maxTime / 2 * Projectile.MaxUpdates);
                    if (Timer++ == 0)
                    {
                        startRotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? -MathHelper.Pi : 0);
                    }
                    if (progress < 1f)
                    {
                        Projectile.rotation = startRotation - MathHelper.Lerp(MathHelper.ToRadians(120) * Owner.direction, MathHelper.ToRadians(-200) * Projectile.spriteDirection, EaseFunction.EaseCubicOut.Ease(progress));
                        ArmRange = MathHelper.Lerp(60, 30, EaseFunction.EaseCubicIn.Ease(progress));
                    }
                    else
                        Projectile.Kill();

                    if (progress > 0.1f && progress < 0.3f)
                    {
                        parryActive = true;
                        ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
                    }

                    if (Timer == 10)
                    {
                        Owner.velocity.X += 2 * Owner.direction;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Slice5 with { Pitch = .1f, PitchVariance = .3f, Volume = .3f }, Owner.position);
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Pitch = -.5f }, Owner.position);
                    }
                    if (progress > .1f && progress < .6f && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                    {
                        startRotation = Projectile.rotation;
                        Projectile.ai[0] = IMPACTED;
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, Projectile.position);
                        Owner.RedemptionScreen().ScreenShakeIntensity += 3;

                        Vector2 velocity = (Projectile.velocity.ToRotation() + (MathHelper.PiOver2 * Owner.direction)).ToRotationVector2() * 10;
                        for (int i = 0; i < 20; i++)
                            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Iron, -velocity.X * 0.3f, -velocity.Y * 0.3f);
                        for (int i = 0; i < 20; i++)
                            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Iron);
                        for (int i = 0; i < 10; i++)
                        {
                            float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                            float randomVel = Main.rand.NextFloat(2f, 3f);
                            RedeParticleManager.CreateSpeedParticle(Projectile.Center, -velocity.RotatedBy(randomRotation) * randomVel, .2f, Color.White.WithAlpha(0));
                        }
                        Collision.HitTiles(Projectile.position, -velocity, Projectile.width, Projectile.height);
                    }

                    Projectile.friendly = progress < 0.6f;
                    break;
                case STAB:
                    progress = Timer / (maxTime / 2 * Projectile.MaxUpdates);
                    if (Timer++ == 0)
                    {
                        if (Projectile.OwnedLocally)
                        {
                            startRotation = Projectile.velocity.ToRotation() + (MathHelper.PiOver4 * Projectile.spriteDirection) + (Projectile.spriteDirection == -1 ? -MathHelper.Pi : 0);
                            Projectile.netUpdate = true;
                        }

                        Projectile.scale *= Projectile.ai[2];
                    }
                    if (progress < 1f)
                    {
                        Projectile.rotation = startRotation;
                        if (progress < .5f)
                            ArmRange = MathHelper.Lerp(10, -20, EaseFunction.EaseCircularInOut.Ease(progress)) * 2;
                        else
                            ArmRange = MathHelper.Lerp(10, 50, EaseFunction.EaseCircularOut.Ease(progress) - .5f) * 2;
                    }
                    else
                        Projectile.Kill();

                    if (Timer == 30)
                    {
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -.5f }, Owner.position);
                    }
                    if (!stabbed && progress > .5f)
                    {
                        stabbed = true;
                        Owner.velocity.X += 2 * Owner.direction;
                        RedeParticleManager.CreateSlashParticle(Owner.Center + Projectile.velocity.SafeNormalize(default) * 80 * Projectile.scale, Projectile.velocity * 10, 1f, Color.White, 8);

                        SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 1f, Volume = .5f, PitchVariance = .3f }, Owner.position);
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Pitch = .5f }, Owner.position);
                    }
                    Projectile.friendly = progress >= 0.5f && progress < 0.8f;
                    break;
                case IMPACTED:
                    Projectile.rotation = startRotation;
                    progress = Timer++ / (maxTime / 2 * Projectile.MaxUpdates);
                    if (progress > 1f)
                        Projectile.Kill();

                    Projectile.friendly = false;
                    break;
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);
            Projectile.Center = armCenter + RedeHelper.OffsetWithRotation(Projectile, 10 + ArmRange, -10 - ArmRange) * Projectile.scale;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            Vector2 tipOffset = RedeHelper.OffsetWithRotation(Projectile, 10 + ArmRange, -10 - ArmRange);

            if (Timer == 1)
            {
                for (int i = 0; i < oldDirVector.Length; i++)
                    oldDirVector.SetValue(tipOffset, i);
            }

            for (int k = oldDirVector.Length - 1; k > 0; k--)
            {
                oldDirVector[k] = oldDirVector[k - 1];
            }
            oldDirVector[0] = tipOffset;

            if (Projectile.ai[0] == IMPACTED)
                opacity = 1;
            else
            {
                opacity = BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), 0, 1, 0);
            }

            if (Main.netMode != NetmodeID.Server)
            {
                if (Projectile.ai[0] is SWING or IMPACTED)
                {
                    TrailHelper.ManageSwordTrailPosition(oldDirVector.Length, armCenter, oldDirVector, ref directionVectorCache, ref positionCache, Projectile.scale);
                    ManageTrail();
                }
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (hitPole)
                modifiers.SourceDamage *= .75f;

            modifiers.HitDirectionOverride = target.RightOfDir(Owner);
        }
        bool hitPole;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            hitPole = false;
            float point = 0f;

            int width = 18;
            Vector2 lineStart = Owner.Center;
            Vector2 lineEnd = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 10, -10);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, width * Projectile.scale, ref point))
            {
                if (!targetHitbox.Intersects(projHitbox))
                    hitPole = true;
                return true;
            }
            return null;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hitPole)
                return;
            Player player = Main.player[Projectile.owner];
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .3f, Volume = .5f, PitchVariance = .3f }, target.Center);

            Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 60, .75f, Color.White, 10);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1f, Color.White.WithAlpha(0), 307);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(player.Center);
                Vector2 position = target.Center - direction * 10;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, .8f, Color.White.WithAlpha(0));
            }

            if ((int)Projectile.ai[0] != STAB)
                ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit, 80);
        }

        #region draw trail
        private readonly Vector2[] oldDirVector = new Vector2[40];
        private List<Vector2> directionVectorCache = new();
        private List<Vector2> positionCache = new();
        private DanTrail trail;
        private Color baseColor = Color.White;
        private Color endColor = Color.White;
        private readonly float thickness = 12f;
        private float opacity;

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float delay = 0;
                if (mult < 0.98f)
                    delay = 1;
                return thickness * MathF.Pow(mult, 0.2f) * Projectile.scale * delay;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(positionCache.ToArray(), Projectile.Center);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["uTime"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(-1);
            effect.Parameters["verticalFlip"]?.SetValue(Owner.direction == -1);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion

        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true) + new Vector2(-Owner.direction * 2, -2);
            Vector2 dir = RedeHelper.PolarVector(1, (armCenter - Projectile.Center).ToRotation());
            Vector2 Center = Projectile.Center + dir * 40;

            DrawTrail();

            Main.EntitySpriteDraw(texture.Value, Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            //Main.spriteBatch.Draw(TextureAssets.BlackTile.Value, Projectile.Hitbox.TopLeft() - Main.screenPosition, Projectile.Hitbox, Color.Red * .5f);
            return false;
        }
    }
}