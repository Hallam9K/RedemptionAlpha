using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_EmeraldAsteroid : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 500;
            Projectile.frame = Main.rand.Next(3);
            Projectile.scale = 1.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = true;

            InitializeTrail();
        }

        float appearScale = .1f;
        private readonly int NUMPOINTS = 20;
        public Color baseColor = new(40, 192, 116);
        public Color endColor = new(61, 255, 110);
        public Color edgeColor = new(201, 237, 138);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 20f;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail(Projectile.Center + Projectile.velocity);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault();

            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Color.White, Projectile.rotation, origin, Projectile.scale * appearScale, 0);
            return false;
        }
        public override void AI()
        {
            if (Projectile.alpha > 0)
                Projectile.alpha -= 2;
            if (appearScale < 1f)
                appearScale += .05f;

            if (Projectile.localAI[0]++ >= 5)
                Projectile.tileCollide = true;

            Projectile.rotation += Projectile.velocity.Length() / 50 * Projectile.spriteDirection;
            Projectile.velocity.X *= .96f;
        }
        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 6 * mult * appearScale;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 0.1f * factor.X;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 3 * mult * appearScale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress);
            });
        }

        void ManageTrail(Vector2 pos)
        {
            trail.SetPositions(cache.ToArray(), pos);
            trail2.SetPositions(cache2.ToArray(), pos);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 20; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald,
                Projectile.velocity.X * .4f, -Math.Abs(Projectile.velocity.Y), Scale: 1f);
                Main.dust[dustIndex].noGravity = false;
            }
            for (int i = 0; i < 5; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>());
                Main.dust[dustIndex].noGravity = false;
            }
            for (int i = 0; i < 5; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(),
                    Projectile.velocity.X * .4f, -Projectile.velocity.Y);
                Main.dust[d].fadeIn = 300;
            }
            for (int i = 0; i < 7; i++)
            {
                RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(15, 15), .5f, Color.LightGreen);
            }
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.Center);
        }
    }
}