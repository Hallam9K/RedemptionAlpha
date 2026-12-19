using ParticleLibrary.Core.V3.Particles;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using System;
using System.Threading;
using Terraria;
using SystemVector2 = System.Numerics.Vector2;

namespace Redemption.Particles
{
    public static class ParticleBehaviors
    {
        [Flags]
        public enum ParticleFlags
        {
            Basic = 1,
            Fading = 2,
            Quad = 4,
            Ember = 8,
            EmberBurst = 16,
            Charge = 32,
            Spirit = 64,
            Rainbow = 128,
            SimpleStar = 256,
            Custom = 512,
            ColorTransition = 1024,
            Speed = 2048,
            Feather = 4096,
            OSDust = 8192,
            // So on, in powers of 2
        }

        [Flags]
        public enum ParticleFlags2
        {
            DaggerSlash = 1,
            EmeraldCutter = 2,
            Slash = 4,
            DevilsPact = 8,
            // So on, in powers of 2
        }

        public static void FadingGlowBehavior(ref ParticleInfo info)
        {
            info.Position += info.Velocity;
            info.Velocity *= info.Data[1];
            info.Rotation = info.Velocity != SystemVector2.Zero ? info.Velocity.ToRotation() : info.Rotation;

            float opacity = info.Time / (info.Duration / 2f);
            if (info.Time > info.Duration / 2f)
                opacity = MathHelper.Clamp((info.Data[1] + .05f) * (info.Duration - info.Time), 0f, 1f);

            Color endColor = info.InitialColor * 0.8f;
            info.Color = Color.Lerp(info.InitialColor, endColor, info.Duration / (float)info.Time) * opacity;

            info.Time--;
        }

        public static void BasicBehavior(ref ParticleInfo info)
        {
            int entityType = (int)info.Data[2];
            int entityID = (int)info.Data[3];

            if (entityType > 0)
                FollowEntity(ref info, entityType, entityID);

            info.Data[4] += info.Velocity.X;
            info.Data[5] += info.Velocity.Y;

            info.Position += info.Velocity;
            info.Velocity *= info.Data[1];

            float mult = info.Time / (float)info.Duration;

            info.Color = info.InitialColor * mult;
            info.Scale = info.InitialScale * mult;

            info.Rotation = info.Velocity != SystemVector2.Zero ? info.Velocity.ToRotation() : info.Rotation;

            info.Time--;
        }

        public static void CustomBehavior(ref ParticleInfo info)
        {
            info.Velocity *= info.Data[2];
            info.Position += info.Velocity;

            info.Color = info.InitialColor * info.Data[3];
            info.Scale = info.InitialScale * info.Data[4];

            info.Rotation = info.Data[5];

            info.Time--;
        }

        public static void QuadBehavior(ref ParticleInfo info)
        {
            info.Velocity *= info.Data[2];
            info.Position += info.Velocity;

            uint packed = BitConverter.SingleToUInt32Bits(info.Data[1]);
            Color endColor = new(
              r: (byte)(packed & 0xFF),
              g: (byte)((packed >> 8) & 0xFF),
              b: (byte)((packed >> 16) & 0xFF),
              alpha: (byte)((packed >> 24) & 0xFF)
            );
            float mult = info.Time / (float)info.Duration;
            info.Color = Color.Lerp(info.InitialColor, endColor, mult) * mult;

            info.Scale *= info.Data[3];

            info.Time--;
        }

        public static void EmberBehavior(ref ParticleInfo info)
        {
            bool affectedByWind = info.Data[4] == 0;
            if (info.Data[1] <= 0)
            {
                // o = offset
                // m = multiplier
                float o = MathF.Sin((Main.GlobalTimeWrappedHourly / 120f) * MathF.Tau) * 32768f;
                float m = info.Data[3];

                float x = RedeParticleManager.Perlin.GetNoise(info.Position.X + o, info.Position.Y + o) * m;
                float y = RedeParticleManager.Perlin.GetNoise(info.Position.Y + o, info.Position.X + o) * m;

                float xWind = affectedByWind ? (Main.windSpeedCurrent * (Main.windPhysicsStrength * 2f)) : 0;
                info.Velocity += new SystemVector2(x + xWind, y);
                info.Velocity = SystemVector2.Clamp(info.Velocity, new SystemVector2(-6), new SystemVector2(6));
                info.Velocity *= 0.99f;
                info.Position += info.Velocity;
            }

            float half = info.Duration / 2f;
            float mult = info.Time > half ? (half - (info.Time - half)) / half : info.Time / half;

            ColorTransitionBehaviour(ref info, 2);

            info.Scale = info.InitialScale * mult;
            info.Time--;
            info.Data[1]--;
        }
        #region Old Ember Behaviour
        /*public static void OldEmberBehavior(ref ParticleInfo info)
        {
            var speedX = info.Data[3];
            var multi = info.Data[4];

            float opacity = info.Time / (info.Duration / 2f);
            float colorMult = info.Time / (float)info.Duration;

            uint packed = BitConverter.SingleToUInt32Bits(info.Data[5]);
            Color otherColor = new(
              r: (byte)(packed & 0xFF),
              g: (byte)((packed >> 8) & 0xFF),
              b: (byte)((packed >> 16) & 0xFF),
              alpha: (byte)((packed >> 24) & 0xFF)
            );

            info.Color = Color.Lerp(info.InitialColor.WithAlpha(0), otherColor.WithAlpha(0), colorMult) * opacity;

            if (info.Data[1] <= 0)
            {
                float sineX = (float)Math.Sin(Main.GlobalTimeWrappedHourly * speedX);

                // Makes the particle change directions or speeds.
                // Timer is used for keeping track of the current cycle
                if (info.Data[2] == 0)
                {
                    info.Data[2] = Main.rand.Next(50, 100);
                    info.Data[3] = Main.rand.NextFloat(4f, 9f);
                    info.Data[4] = Main.rand.NextFloat(10f, 31f) / 200f;
                }

                // Adds the wind velocity to the particle.
                // It adds less the faster it is already going.
                info.Velocity += new System.Numerics.Vector2(Main.windSpeedCurrent * (Main.windPhysicsStrength * 3f) * MathHelper.Lerp(1f, 0.1f, Math.Abs(info.Velocity.X) / 6f), 0f);
                // Add the sine component to the velocity.
                // This is scaled by the mult, which changes every cycle.
                info.Velocity += new System.Numerics.Vector2(sineX * multi, -Main.rand.NextFloat(1f, 2f) / 100f);

                // Clamp the velocity so the particle doesnt go too fast.
                Utils.Clamp(info.Velocity.X, -6f, 6f);
                Utils.Clamp(info.Velocity.Y, -6f, 6f);
                // Decrement the timer
                info.Data[2]--;
            }
            info.Data[1]--;

            info.Position += info.Velocity;

            info.Time--;
        }*/
        #endregion
        public static void EmberBurstBehavior(ref ParticleInfo info)
        {
            float opacity = 1;
            if (info.Time <= (info.Duration / 2f))
                opacity = info.Time / (info.Duration / 2f);

            ColorTransitionBehaviour(ref info);
            info.Color *= opacity;

            info.Velocity *= info.Data[2];
            info.Position += info.Velocity;

            info.Time--;
        }

        public static void ColorTransitionBehaviour(ref ParticleInfo info, int dataID = 1)
        {
            uint packed = BitConverter.SingleToUInt32Bits(info.Data[dataID]);
            Color otherColor = new(
              r: (byte)(packed & 0xFF),
              g: (byte)((packed >> 8) & 0xFF),
              b: (byte)((packed >> 16) & 0xFF),
              alpha: (byte)((packed >> 24) & 0xFF)
            );

            info.Color = Color.Lerp(info.InitialColor.WithAlpha(0), otherColor.WithAlpha(0), 1f - (info.Time / (float)info.Duration));
        }

        public static void ChargeBehavior(ref ParticleInfo info)
        {
            int extension = (int)info.Data[1];
            int entityType = (int)info.Data[2];
            int entityID = (int)info.Data[3];

            if (entityType > 0)
                FollowEntity(ref info, entityType, entityID, true);

            float progress = Utils.GetLerpValue(info.Duration, 0, info.Time, true);
            float modifiedProgress = MathF.Pow(progress, 1.5f);
            float ScaleX = info.InitialScale.X + extension * progress;
            float ScaleY = info.InitialScale.X - info.InitialScale.X * progress;
            info.Scale = new SystemVector2(ScaleX, ScaleY) * 0.02f * 128f;
            info.Color = info.InitialColor;

            float progressOld = Utils.GetLerpValue(info.Duration, 0, MathF.Min(info.Duration, info.Time + 1), true);
            float modifiedProgressOld = MathF.Pow(progressOld, 1.5f);
            SystemVector2 oldPositionVector = SystemVector2.Lerp(SystemVector2.Zero, info.Velocity, modifiedProgressOld);
            SystemVector2 positionVector = SystemVector2.Lerp(SystemVector2.Zero, info.Velocity, modifiedProgress);
            SystemVector2 vel = positionVector - oldPositionVector;

            info.Data[4] += vel.X;
            info.Data[5] += vel.Y;
            info.Position += vel;

            info.Time--;
        }

        public static void SpiritBehavior(ref ParticleInfo info)
        {
            var speedX = info.Data[3];
            var opacityScale = info.Data[6];

            float opacity = info.Time / (info.Duration / 2f);
            if (info.Time > info.Duration / 2f)
                opacity = MathHelper.Clamp(.05f * (info.Duration - info.Time), 0f, 1f);

            ColorTransitionBehaviour(ref info, 5);
            info.Color *= opacity * opacityScale;

            if (info.Data[1] <= 0)
            {
                float sineX = (float)Math.Sin(Main.GlobalTimeWrappedHourly * speedX);

                // Makes the particle change directions or speeds.
                // Timer is used for keeping track of the current cycle
                if (info.Data[2] == 0)
                {
                    info.Data[2] = Main.rand.Next(50, 100);
                    info.Data[3] = Main.rand.NextFloat(4f, 9f);
                    info.Data[4] = Main.rand.NextFloat(10f, 31f) / 200f;
                }

                info.Velocity += new SystemVector2(sineX * info.Data[4], -Main.rand.NextFloat(1f, 2f) / 100f);

                // Clamp the velocity so the particle doesnt go too fast.
                Utils.Clamp(info.Velocity.X, -6f, 6f);
                Utils.Clamp(info.Velocity.Y, -6f, 6f);
                // Decrement the timer
                info.Data[2]--;
            }
            info.Data[1]--;

            info.Position += info.Velocity;

            info.Time--;
        }

        public static void RainbowBehavior(ref ParticleInfo info)
        {
            float OpacityScale = info.Data[1];
            float RandomRotation = info.Data[2];
            float ExtraRotation = info.Data[3];

            if (RandomRotation != -1)
                info.Rotation = RandomRotation.InRadians().AngleLerp((RandomRotation + 90f).InRadians(), (120f - info.Time) / 120f) + ExtraRotation;

            info.Velocity *= 0.98f;

            float Opacity = info.Time <= 20 ? 1f - 1f / 20f * (20 - info.Time) : 1f;
            float amount = MathHelper.Lerp(0f, 1f, Main.GlobalTimeWrappedHourly * 64f % 360 / 360);
            Color hsl = Main.hslToRgb(amount, 1f, 0.75f);
            if (info.InitialColor != Color.White)
                hsl = info.InitialColor;
            Color color2 = Color.Multiply(new(hsl.R, hsl.G, hsl.B, 0), Opacity);

            info.Color = color2 * Opacity * OpacityScale;

            info.Position += info.Velocity;
            info.Time--;
        }

        public static void SimpleStarBehavior(ref ParticleInfo info)
        {
            float Deceleration = info.Data[1];
            float RandomRotation = info.Data[2];
            float ExtraRotation = info.Data[3];

            info.Rotation = RandomRotation.InRadians().AngleLerp((RandomRotation + 90f).InRadians(), (120f - info.Time) / 120f) + ExtraRotation;
            info.Velocity *= Deceleration;

            float Opacity = info.Time <= 20 ? 1f - 1f / 20f * (20 - info.Time) : 1f;
            Color c = Color.Multiply(info.InitialColor, Opacity);
            info.Color = c * Opacity;

            info.Position += info.Velocity;
            info.Time--;
        }

        public static void FeatherBehavior(ref ParticleInfo info)
        {
            float mult = info.Time / (float)info.Duration;

            info.Velocity *= info.Data[1];
            info.Velocity = info.Velocity.RotatedBy(info.Data[2] * mult);

            info.Position += info.Velocity;

            info.Scale.Y = info.InitialScale.Y * mult;

            info.Rotation = info.Velocity.ToRotation();

            info.Time--;
        }
        public static void OSDustBehavior(ref ParticleInfo info)
        {
            float mult = info.Time / (float)info.Duration;

            info.Velocity *= info.Data[1];
            info.Velocity = info.Velocity.RotatedBy(info.Data[2] * mult);

            info.Position += info.Velocity;

            info.Color = info.InitialColor * mult;
            info.Scale = info.InitialScale * (2 - mult);

            info.Rotation = info.Velocity.ToRotation();

            info.Time--;
        }


        public static void DaggerSlashBehavior(ref ParticleInfo info)
        {
            int DustType = (int)info.Data[1];

            Vector2 dustPosition = new(info.Position.X, info.Position.Y);
            for (float num4 = 0f; num4 < 3f; num4 += 2f)
            {
                Vector2 vel = (MathHelper.PiOver4 + MathHelper.PiOver4 * num4).ToRotationVector2() * 8f * new Vector2(info.Scale.X / 142, info.Scale.Y / 42);
                Dust dust = Dust.NewDustPerfect(dustPosition, DustType, vel.RotatedBy(Main.rand.NextFloatDirection() * (MathHelper.Pi * 2f) * 0.025f) * Main.rand.NextFloat(), newColor: info.InitialColor);
                dust.noGravity = true;
                dust = Dust.NewDustPerfect(dustPosition, DustType, -vel.RotatedBy(Main.rand.NextFloatDirection() * (MathHelper.Pi * 2f) * 0.025f) * Main.rand.NextFloat(), newColor: info.InitialColor);
                dust.noGravity = true;
            }

            float Opacity = info.Time * (6 - info.Time) / 5;

            info.Color = info.InitialColor * Opacity;
            info.Position += info.Velocity;

            if (Opacity < 0)
                info.Time = 0;

            info.Time--;
        }

        public static void EmeraldCutterBehavior(ref ParticleInfo info)
        {
            int DustType = (int)info.Data[1];

            if (DustType != -1)
            {
                Vector2 dustPosition = new(info.Position.X, info.Position.Y);
                for (float num4 = 0f; num4 < 3f; num4++)
                {
                    Vector2 vector2 = (MathHelper.PiOver4 + MathHelper.PiOver4 * num4).ToRotationVector2() * 4f;
                    Dust dust = Dust.NewDustPerfect(dustPosition, DustType, vector2.RotatedBy(Main.rand.NextFloatDirection() * (MathHelper.Pi * 2f) * 0.025f) * Main.rand.NextFloat(), newColor: info.InitialColor);
                    dust.noGravity = true;
                    Dust dust2 = Dust.NewDustPerfect(dustPosition, DustType, -vector2.RotatedBy(Main.rand.NextFloatDirection() * (MathHelper.Pi * 2f) * 0.025f) * Main.rand.NextFloat(), newColor: info.InitialColor);
                    dust2.noGravity = true;
                }
            }

            float Opacity = info.Time * (6 - info.Time) / 5;

            Color color = Color.Multiply(info.InitialColor, Opacity);
            info.Color = color * Opacity;
            info.Position += info.Velocity;

            if (Opacity < 0)
                info.Time = 0;

            info.Time--;
        }

        public static void SlashBehavior(ref ParticleInfo info)
        {
            int entityType = (int)info.Data[2];
            int entityID = (int)info.Data[3];

            Entity entity = null;
            if (entityType == 1) { entity = Main.player[entityID]; }
            if (entityType == 2) { entity = Main.projectile[entityID]; }
            if (entityType == 3) { entity = Main.npc[entityID]; }

            SystemVector2 leftEnd = info.Position + info.Velocity;
            SystemVector2 rightEnd = info.Position - info.Velocity;

            float progress = 1 - info.Time / (float)info.Duration;

            if (info.Time == 2)
            {
                float scaleMulti = info.InitialScale.Y;
                if (info.InitialColor.A == 0)
                {
                    RedeParticleManager.CreateAdditiveGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.075f, info.InitialColor.WithAlpha(1), info.Time + 20, entity: entity);
                    RedeParticleManager.CreateAdditiveGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.075f, info.InitialColor.WithAlpha(1), info.Time + 20, entity: entity);
                    RedeParticleManager.CreateAdditiveGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.075f, info.InitialColor.WithAlpha(1), info.Time + 20, entity: entity);
                    RedeParticleManager.CreateAdditiveGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.075f, info.InitialColor.WithAlpha(1), info.Time + 20, entity: entity);
                    RedeParticleManager.CreateAdditiveGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.075f, info.InitialColor.WithAlpha(1), info.Time + 20, entity: entity);
                }
                else
                {
                    RedeParticleManager.CreateWhiteGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.025f, info.InitialColor, info.Time + 20, entity: entity);
                    RedeParticleManager.CreateWhiteGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.025f, info.InitialColor, info.Time + 20, entity: entity);
                    RedeParticleManager.CreateWhiteGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.025f, info.InitialColor, info.Time + 20, entity: entity);
                    RedeParticleManager.CreateWhiteGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.025f, info.InitialColor, info.Time + 20, entity: entity);
                    RedeParticleManager.CreateWhiteGlowParticle(SystemVector2.Lerp(leftEnd, rightEnd, Main.rand.NextFloat(0.2f, 0.8f)), info.Velocity * Main.rand.NextFloatDirection() * 0.025f, new Vector2(2, 0.25f) * scaleMulti * 0.025f, info.InitialColor, info.Time + 20, entity: entity);
                }
            }
            float fadeOut = MathF.Min(1, 1 - 1 * progress);
            float scaleX = 0.4f - 0.2f * MathF.Abs(info.Data[1]);
            SystemVector2 scale = new SystemVector2(scaleX * fadeOut, 0.5f) * 1.3f * (info.InitialScale * new SystemVector2(72));

            info.Color = info.InitialColor;
            info.Scale = scale;

            float moveSpeed = info.Data[1] / info.Duration;
            info.Position += info.Velocity * moveSpeed;

            if (entityType > 0)
                FollowEntity(ref info, entityType, entityID);

            info.Data[4] += info.Velocity.X * moveSpeed;
            info.Data[5] += info.Velocity.Y * moveSpeed;

            info.Time--;
        }

        public static void DevilsPactBehavior(ref ParticleInfo info)
        {
            int DustType = (int)info.Data[1];

            if (DustType != -1 && info.Time > 2)
            {
                Vector2 dustPosition = new(info.Position.X, info.Position.Y);
                for (float i = -1f; i < 2f; i++)
                {
                    Vector2 dir = (info.Rotation + MathF.PI / 2f).ToRotationVector2() * info.Scale.Length() * 0.05f;
                    Dust dust = Dust.NewDustPerfect(dustPosition, DustType, dir.RotatedBy(Main.rand.NextFloatDirection() * (MathHelper.Pi * 2f) * 0.025f) * Main.rand.NextFloat(), newColor: Color.White);
                    dust.noGravity = true;
                    dust = Dust.NewDustPerfect(dustPosition, DustType, -dir.RotatedBy(Main.rand.NextFloatDirection() * (MathHelper.Pi * 2f) * 0.025f) * Main.rand.NextFloat(), newColor: Color.White);
                    dust.noGravity = true;
                }
            }

            float Opacity = 1f - 1f / 10f * (10 - info.Time);

            Color color = Color.Multiply(info.InitialColor, Opacity);
            info.Color = color * Opacity;

            if (Opacity < 0)
                info.Time = 0;

            info.Time--;
        }
        public static void FollowEntity(ref ParticleInfo info, int entityType, int entityID, bool instantKill = false)
        {
            if (entityType == 0 || (entityType == 1 && !Main.player[entityID].active) || (entityType == 2 && !Main.projectile[entityID].active) || (entityType == 3 && !Main.npc[entityID].active))
            {
                if (instantKill)
                    info.Time = 0;
                return;
            }
            Entity entity = null;
            if (entityType == 1) { entity = Main.player[entityID]; }
            if (entityType == 2) { entity = Main.projectile[entityID]; }
            if (entityType == 3) { entity = Main.npc[entityID]; }

            Vector2 vel = (entity.position - entity.oldPosition);
            Vector2 positionVector = new Vector2(info.Data[4], info.Data[5]);

            if (entity.whoAmI >= 0 && entity.active)
                info.Position = (entity.Center + positionVector + vel).ToNumerics();
        }
    }
}