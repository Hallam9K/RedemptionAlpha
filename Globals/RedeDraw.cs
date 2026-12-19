using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.Globals
{
    public static class RedeDraw
    {
        public static void DrawGodrays(SpriteBatch spriteBatch, Vector2 position, Color rayColor, float baseLength, float width, int numRays) // Code from Spirit Mod
        {
            for (int i = 0; i < numRays; i++)
            {
                Texture2D ray = Request<Texture2D>("Redemption/Textures/Ray").Value;
                float rotation = i * (MathHelper.TwoPi / numRays) + (Main.GlobalTimeWrappedHourly * (((i % 3) + 1f) / 3));
                rotation -= MathHelper.PiOver2;

                float length = baseLength * (float)(Math.Sin((Main.GlobalTimeWrappedHourly + i) * 2) / 5 + 1);
                Vector2 rayscale = new(width / ray.Width, length / ray.Height);
                spriteBatch.Draw(ray, position, null, rayColor, rotation,
                    new Vector2(ray.Width / 2, 0), rayscale, 0, 0);
            }
        }
        public static void DrawBossrays(SpriteBatch spriteBatch, Vector2 position, Color rayColor, float baseLength, float width, int numRays)
        {
            for (int i = 0; i < numRays; i++)
            {
                Texture2D ray = Request<Texture2D>("Redemption/Textures/Ray2").Value;
                float rotation = i * (MathHelper.TwoPi / numRays) + (Main.GlobalTimeWrappedHourly * (((i % 5) + 1f) / 5));
                rotation -= MathHelper.Pi;

                float length = baseLength * (float)(Math.Sin((Main.GlobalTimeWrappedHourly + i) * 5) / 5 + 1);
                float width2 = width * (float)(Math.Sin((Main.GlobalTimeWrappedHourly + i) * 2) / 5 + 1);
                Vector2 rayscale = new(width2 / ray.Width, length / ray.Height);
                spriteBatch.Draw(ray, position, null, rayColor * Main.rand.NextFloat(.8f, 1f), rotation,
                    new Vector2(ray.Width / 2, 0), rayscale, 0, 0);
            }
        }
        public static void DrawTreasureBagEffect(SpriteBatch spriteBatch, Texture2D tex, ref float drawTimer, Vector2 position, Rectangle? rect, Color color, float rot, Vector2 origin, float scale, SpriteEffects effects = 0, float opacity = 1)
        {
            float time = Main.GlobalTimeWrappedHourly;
            float timer = drawTimer / 240f + time * 0.04f;
            time %= 4f;
            time /= 2f;
            if (time >= 1f)
                time = 2f - time;
            time = time * 0.5f + 0.5f;
            for (float i = 0f; i < 1f; i += 0.25f)
            {
                float radians = (i + timer) * MathHelper.TwoPi;
                spriteBatch.Draw(tex, position + new Vector2(0f, 8f).RotatedBy(radians) * time, rect, new Color(color.R, color.G, color.B, 50) * opacity, rot, origin, scale, effects, 0);
            }
            for (float i = 0f; i < 1f; i += 0.34f)
            {
                float radians = (i + timer) * MathHelper.TwoPi;
                spriteBatch.Draw(tex, position + new Vector2(0f, 4f).RotatedBy(radians) * time, rect, new Color(color.R, color.G, color.B, 77) * opacity, rot, origin, scale, effects, 0);
            }
        }
        public static void DrawTreasureBagEffect(SpriteBatch spriteBatch, Texture2D tex, ref float drawTimer, Vector2 position, Rectangle? rect, Color color, float rot, Vector2 origin, Vector2 scale, SpriteEffects effects = 0, float opacity = 1)
        {
            float time = Main.GlobalTimeWrappedHourly;
            float timer = drawTimer / 240f + time * 0.04f;
            time %= 4f;
            time /= 2f;
            if (time >= 1f)
                time = 2f - time;
            time = time * 0.5f + 0.5f;
            for (float i = 0f; i < 1f; i += 0.25f)
            {
                float radians = (i + timer) * MathHelper.TwoPi;
                spriteBatch.Draw(tex, position + new Vector2(0f, 8f).RotatedBy(radians) * time, rect, new Color(color.R, color.G, color.B, 50) * opacity, rot, origin, scale, effects, 0);
            }
            for (float i = 0f; i < 1f; i += 0.34f)
            {
                float radians = (i + timer) * MathHelper.TwoPi;
                spriteBatch.Draw(tex, position + new Vector2(0f, 4f).RotatedBy(radians) * time, rect, new Color(color.R, color.G, color.B, 77) * opacity, rot, origin, scale, effects, 0);
            }
        }
        public static void SpawnRing(Vector2 center, Color color, float flatScale = 0.13f, float multiScale = 0.9f, float glowScale = 1)
        {
            for (int k = 1; k < 101; k++)
            {
                Vector2 v;
                float angle = MathF.Tau / 100f * k;
                v.X = MathF.Cos(angle) * 50 * flatScale;
                v.Y = MathF.Sin(angle) * 50 * flatScale;
                RedeParticleManager.CreateAdditiveGlowParticle(center + v, v, new Vector2(0.25f, 1) * glowScale, color, 20, multiScale);
            }
        }
        public static void SpawnWarningSign(Vector2 center, Color color, Vector2 offset, float slashScale = 1, float ringScale = 1)
        {
            Vector2 vel = Vector2.UnitX.RotateRandom(6.28f) * slashScale;
            RedeParticleManager.CreateSlashParticle(center + offset, vel * 70, slashScale, color, 10);
            RedeParticleManager.CreateSlashParticle(center + offset, vel.RotatedBy(MathF.PI / 2f) * 70, slashScale, color, 10);
            SpawnRing(center + offset, color, glowScale: ringScale);
        }
        public static void SpawnCirclePulse(Vector2 center, Color color, float scale = 1, Entity target = null)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int p = Projectile.NewProjectile(null, center, Vector2.Zero, ProjectileType<CirclePulse_Visual>(), 0, 0,
                    Main.myPlayer, scale);
                (Main.projectile[p].ModProjectile as CirclePulse_Visual).Color = color;
                (Main.projectile[p].ModProjectile as CirclePulse_Visual).EntityTarget = target;

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncProjectile, number: p);
            }
        }
        public static void SpawnExplosion(Vector2 center, Color color, int dustID = DustID.Torch, float shakeAmount = 7, int dustAmount = 30, float dustScale = 2, float scale = 4f, bool noDust = false, string tex = "", float rot = 0)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int p = Projectile.NewProjectile(null, center, Vector2.Zero, ProjectileType<Explosion_Visual>(), 0, 0,
                    Main.myPlayer, shakeAmount, dustAmount, dustID);
                Main.projectile[p].rotation = rot;
                if (Main.projectile[p].ModProjectile is Explosion_Visual explode)
                {
                    explode.Color = color;
                    explode.DustScale = dustScale;
                    explode.Scale = scale;
                    explode.NoDust = noDust;
                    explode.TexturePath = tex;
                }

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncProjectile, number: p);
            }
        }
        public static void SpawnFancyExplosion(Vector2 center, Color color, byte dustColor = 1, float scale = 1f, int dustAmount = 100, float dustScale = 5, float dustSpeed = 50, float dustLifeMulti = 1, float rot = 0)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int p = Projectile.NewProjectile(null, center, Vector2.Zero, ProjectileType<FancyExplosion_Visual>(), 0, 0, Main.myPlayer, dustAmount, dustScale, dustSpeed);
                Main.projectile[p].rotation = rot;
                Main.projectile[p].scale = scale;
                if (Main.projectile[p].ModProjectile is FancyExplosion_Visual explode)
                {
                    explode.Color = color;
                    explode.DustColorID = dustColor;
                    explode.DustLifeMulti = dustLifeMulti;
                }

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncProjectile, number: p);
            }
        }

        /// <summary>
        /// (0) Normal (1) Small (2) Tiny (3) Strong
        /// </summary>
        /// <param name="center"></param>
        /// <param name="splatType"></param>
        /// <param name="scale"></param>
        /// <param name="fullBright"></param>
        /// <param name="noSound"></param>
        public static void SpawnXenoSplat(Vector2 center, int splatType, float scale = 1, bool fullBright = false, bool noSound = false)
        {
            int type;
            switch (splatType)
            {
                default:
                    type = ProjectileType<XenoSplat>();
                    break;
                case 1:
                    type = ProjectileType<XenoSplat_Small>();
                    break;
                case 2:
                    type = ProjectileType<XenoSplat_Tiny>();
                    break;
                case 3:
                    type = ProjectileType<XenoSplat_Strong>();
                    break;
            }
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int p = Projectile.NewProjectile(null, center, Vector2.Zero, type, 0, 0, Main.myPlayer, 0, fullBright ? 1 : 0, noSound ? 1 : 0);
                Main.projectile[p].scale = scale;
            }
        }
        public static void DrawEyeFlare(SpriteBatch spriteBatch, ref float opacity, Vector2 position, Color color, float rot, float scale = 1f, SpriteEffects effects = 0, Texture2D tex = null, Vector2 origin = default)
        {
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            tex ??= Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Rectangle rect = new(0, 0, tex.Width, tex.Height);
            if (origin == default)
                origin = new(tex.Width / 2, tex.Height / 2);
            Color colour = Color.Lerp(Color.White, color, 1f / opacity * 10f) * (1f / opacity * 10f);
            if (opacity < 60)
            {
                spriteBatch.Draw(tex, position, new Rectangle?(rect), colour, rot, origin, scale, effects, 0);
                spriteBatch.Draw(tex, position, new Rectangle?(rect), colour * 0.4f, rot, origin, scale, effects, 0);
            }
            spriteBatch.End();
            spriteBatch.BeginDefault();
        }
    }
}