using Microsoft.Xna.Framework.Graphics;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class SoulScepter_Charge_Mournful : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Soul Charge");
            Main.projFrames[Projectile.type] = 4;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 200;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            InitializeTrail();
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 6;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity *= 0f;
            Projectile.damage = 0;
            return false;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }

            if (Projectile.velocity == Vector2.Zero)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
            else
            {

                float velChange = .08f;
                Projectile.velocity = Projectile.velocity.RotatedBy(Main.rand.NextFloat(-velChange, velChange));
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                Projectile.Opacity = Utils.GetLerpValue(200, 180, Projectile.timeLeft, true) * Utils.GetLerpValue(0, 20, Projectile.timeLeft, true);
            }
            Lighting.AddLight(Projectile.Center, Projectile.Opacity, Projectile.Opacity, Projectile.Opacity);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail();
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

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

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Color c = baseColor * Projectile.Opacity;
            Main.spriteBatch.Draw(texture, position, rect, c, 0, origin, 1, 0, 0);
            Main.spriteBatch.Draw(texture, position, rect, c, 0, origin, 1, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }

        private readonly int NUMPOINTS = 40;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;

        public Color baseColor = Color.GhostWhite;
        public Color endColor = Color.GhostWhite;
        public Color edgeColor = Color.GhostWhite;

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }
                return 80 * mult * Projectile.Opacity;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 0.1f * factor.X * Projectile.Opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }
                return 40 * mult * Projectile.Opacity;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity;
            });
        }

        private void ManageTrail()
        {
            Vector2 nextPos = Projectile.Center + Projectile.velocity;
            trail.SetPositions(cache.ToArray(), nextPos);
            trail2.SetPositions(cache2.ToArray(), nextPos);
        }
    }
}