using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Textures;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class EmeraldOpus_Proj1 : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 40;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.scale = Main.rand.NextFloat(.8f, 1f);

            InitializeTrail();
        }

        private readonly int NUMPOINTS = 10;
        public Color baseColor = Color.LightSeaGreen;
        public Color endColor = Color.LightSeaGreen;
        public Color edgeColor = Color.LightSeaGreen;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 7f;
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail();
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(CommonTextures.Trail_4.Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault();

            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 v = Projectile.Center + RedeHelper.PolarVector(-20, Projectile.velocity.ToRotation());

            if (fakeTimer <= 0)
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, new Rectangle?(rect), Projectile.GetAlpha(Color.LightSeaGreen), Projectile.rotation, origin, Projectile.scale * 0.9f, spriteEffects);
            return true;
        }

        public ref float Timer => ref Projectile.ai[1];
        NPC target;

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, .1f, 1f, .1f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Projectile.ai[0] == 1 || Projectile.penetrate <= 0 || fakeTimer > 0)
            {
                FakeKill();
            }
            if (Projectile.ai[0] == 0)
            {
                Projectile.timeLeft = 2;

                if (Timer++ >= Main.rand.Next(50, 60))
                    Projectile.velocity *= 0.8f;

                if (Projectile.velocity.Length() <= 1)
                {
                    FakeKill();
                }
            }
            if (Projectile.ai[0] == 2)
            {
                Projectile.timeLeft = 2;

                if (Timer++ >= Main.rand.Next(20, 24))
                {
                    if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                    {
                        Projectile.timeLeft = 2;
                        Projectile.Move(target.Center, 40, 20);
                    }
                    else
                        Projectile.velocity *= 0.8f;
                }
                if (Projectile.velocity.Length() <= 0.1f)
                {
                    FakeKill();
                }
            }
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

                return thickness * 3 * mult * Projectile.Opacity;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 0.1f * factor.X * Projectile.Opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 2 * mult * Projectile.Opacity;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
            trail2.SetPositions(cache2.ToArray(), Projectile.Center + Projectile.velocity);
        }

        public int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
                for (int i = 0; i < 3; i++)
                {
                    Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(3, 6), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                    float scale = Main.rand.NextFloat(0.15f, 0.3f);
                    float opacity = Main.rand.NextFloat(0.7f, 8f);
                    float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                    int maxTime = Main.rand.Next(20, 30);
                    RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, direction.RotateRandom(0.1f), scale, Color.LightSeaGreen.WithAlpha(0), opacity, slowdown, maxTime);
                }
                for (int i = 0; i < 12; i++)
                {
                    Vector2 vel = Projectile.velocity.RotateRandom(.25f) * 0.5f;
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, vel.X, vel.Y, Scale: 1);
                    Main.dust[d].noGravity = true;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer >= 60)
                Projectile.Kill();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            FakeKill();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;

            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            for (int i = 0; i < 3; i++)
            {
                Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(3, 6), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                float scale = Main.rand.NextFloat(0.15f, 0.3f);
                float opacity = Main.rand.NextFloat(0.7f, 8f);
                float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                int maxTime = Main.rand.Next(20, 30);
                RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, direction.RotateRandom(0.1f), scale, Color.LightSeaGreen.WithAlpha(0), opacity, slowdown, maxTime);
            }
            for (int i = 0; i < 12; i++)
            {
                Vector2 vel = Projectile.velocity.RotateRandom(.25f) * 0.5f;
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, vel.X, vel.Y, Scale: 1);
                Main.dust[d].noGravity = true;
            }
        }
    }
}