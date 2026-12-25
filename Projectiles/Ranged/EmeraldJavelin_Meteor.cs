using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ranged
{
    public class EmeraldJavelin_Meteor : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Fool/FoolBoss_EmeraldAsteroid";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            Main.projFrames[Type] = 3;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 500;
            Projectile.frame = Main.rand.Next(3);
            Projectile.scale = 1.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            InitializeTrail();
        }
        public override void AI()
        {
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }

            if (Projectile.alpha > 0)
                Projectile.alpha -= 2;
            if (appearScale < 1f)
                appearScale += .05f;

            Projectile.rotation += Projectile.velocity.Length() / 50 * Projectile.spriteDirection;

            NPC target = null;
            if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center))
                Projectile.Move(target.Center, 24);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            FakeKill();
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FakeKill();
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.Center);

            for (int i = 0; i < 20; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald,
                Projectile.velocity.X * .1f, -Math.Abs(Projectile.velocity.Y) * 0.25f, Scale: 1f);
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
                    Projectile.velocity.X * .1f, -Projectile.velocity.Y * 0.25f);
                Main.dust[d].fadeIn = 300;
            }
            Color c = new Color(150, 255, 150);
            Vector2 vel = Projectile.velocity;
            Vector2 pos = Projectile.Center + vel;
            float rot = vel.RotatedBy(1.57f).ToRotation();
            RedeParticleManager.CreatePulseParticle(pos, vel * 0, rot, new Vector2(3, 1) * 0.3f, c, 5, 0.75f, 12);
            RedeParticleManager.CreateImpactParticle(pos, vel * 0.01f, 0.5f, c);
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer == 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.Center);

                for (int i = 0; i < 20; i++)
                {
                    int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald,
                    Projectile.velocity.X * .1f, -Math.Abs(Projectile.velocity.Y) * 0.25f, Scale: 1f);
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
                        Projectile.velocity.X * .1f, -Projectile.velocity.Y * 0.25f);
                    Main.dust[d].fadeIn = 300;
                }
                Color c = new Color(150, 255, 150);
                Vector2 vel = Projectile.velocity;
                Vector2 pos = Projectile.Center + vel;
                float rot = vel.RotatedBy(1.57f).ToRotation();
                RedeParticleManager.CreatePulseParticle(pos, vel * 0, rot, new Vector2(3, 1) * 0.3f, c, 5, 0.75f, 12);
                RedeParticleManager.CreateImpactParticle(pos, vel * 0.01f, 0.5f, c);
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.velocity *= 0.7f;
            Projectile.timeLeft = 2;

            if (fakeTimer++ >= 60)
                Projectile.Kill();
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
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale * appearScale, 0);
            return false;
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

                return edgeColor * 0.1f * factor.X * Utils.GetLerpValue(20, 0, fakeTimer, true);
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
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Utils.GetLerpValue(20, 0, fakeTimer, true);
            });
        }
        void ManageTrail(Vector2 pos)
        {
            trail.SetPositions(cache.ToArray(), pos);
            trail2.SetPositions(cache2.ToArray(), pos);
        }
    }
}