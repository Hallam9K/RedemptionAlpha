using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class Shadowflame_WickerMan_Proj : ModProjectile
    {
        public ref float Level => ref Projectile.ai[0];

        private bool reachThePoint;

        private bool missed;

        private float Timer;

        private int fakeTimer;

        private Vector2 pos;

        private bool spawned;

        private float speed;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ItemArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.penetrate = 2;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 300;

            InitializeTrail();
        }
        public override void OnSpawn(IEntitySource source)
        {
            speed = 20;
            if (Level >= 3)
                speed = 30;
        }
        public override void AI()
        {
            if (!spawned)
            {
                Player player = Main.player[Projectile.owner];

                if (Main.myPlayer == Projectile.owner)
                    pos = Main.MouseWorld;

                if (Level < 1)
                {
                    if (!Collision.CanHitLine(pos - Vector2.One, 2, 2, player.Center - Vector2.One, 2, 2))
                        Projectile.tileCollide = true;
                }

                spawned = true;
                Projectile.netUpdate = true;
            }

            if (!reachThePoint)
            {
                if (Timer++ > 5 && Projectile.Center.DistanceSQ(pos) <= 40 * 40)
                {
                    reachThePoint = true;
                    Timer = 0;
                }
                Projectile.Move(pos, speed, 5);
            }
            else
            {
                Projectile.velocity *= 0.91f;
                if (Timer++ == 30)
                {
                    missed = true;
                    FakeKill();
                }
            }
            if (fakeTimer > 0)
                FakeKill();
            else
                MakeDust();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;

            for (int i = 0; i < 6; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                Main.dust[dust].noGravity = true;
                Color dustColor = baseColor with { A = 0 };
                Main.dust[dust].color = dustColor;
                int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                Main.dust[dust2].noGravity = true;
                Color dustColor2 = baseColor with { A = 0 };
                Main.dust[dust2].color = dustColor2;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<Shadowflame_WickerMan_Explosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            target.AddBuff(BuffID.ShadowFlame, 60);

            for (int i = 0; i < 12; i++)
            {
                int dust2 = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, Scale: 2);
                Main.dust[dust2].velocity *= 8f;
                Main.dust[dust2].noGravity = true;
            }

            FakeKill();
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

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = glow.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Color c = baseColor * Projectile.Opacity;
            Main.spriteBatch.Draw(glow, position, null, c, 0, origin, 0.5f, 0, 0);
            Main.spriteBatch.Draw(glow, position, null, c, 0, origin, 0.5f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        private void MakeDust()
        {
            int dust = Dust.NewDust(Projectile.position + Projectile.velocity, 32, 32, DustType<GlowDust>(), 0, 0, 0, default, 0.1f);
            Main.dust[dust].noGravity = true;
            Main.dust[dust].velocity *= 0.4f;
            Color dustColor = baseColor with { A = 0 };
            Main.dust[dust].color = dustColor;
            int dust2 = Dust.NewDust(Projectile.position + Projectile.velocity, 32, 32, DustType<GlowDust>(), 0, 0, 0, default, 0.1f);
            Main.dust[dust2].noGravity = true;
            Main.dust[dust2].velocity *= 0.4f;
            Color dustColor2 = baseColor with { A = 0 };
            Main.dust[dust2].color = dustColor2;
        }
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                if (missed)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileType<Shadowflame_WickerMan_StaticFlame>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Level);
                }
                for (int i = 0; i < 6; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                    Main.dust[dust].noGravity = true;
                    Color dustColor = baseColor with { A = 0 };
                    Main.dust[dust].color = dustColor;
                    int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                    Main.dust[dust2].noGravity = true;
                    Color dustColor2 = baseColor with { A = 0 };
                    Main.dust[dust2].color = dustColor2;
                }
            }
            if (fakeTimer >= 10)
                Projectile.Kill();

            Projectile.timeLeft = 2;
            Projectile.alpha = 255;
            Projectile.velocity *= 0.1f;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
        }

        private readonly int NUMPOINTS = 10;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;

        public Color baseColor = new(253, 100, 231);
        public Color endColor = new(253, 3, 120);
        public Color edgeColor = new(253, 3, 231);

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

                return 36 * mult;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 0.1f * factor.X;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }
                return 18 * mult;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress);
            });
        }

        private void ManageTrail()
        {
            Vector2 nextPos = Projectile.Center + Projectile.velocity * 2;
            trail.SetPositions(cache.ToArray(), nextPos);
            trail2.SetPositions(cache2.ToArray(), nextPos);
        }
    }
    public class Shadowflame_WickerMan_Explosion : ModProjectile
    {
        public float GlowTimer;

        public float glowScale = 1f;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ItemArcane[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 30;
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = .6f, Pitch = 0.1f }, Projectile.position);
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.2f, 0.1f, 0.2f);
            GlowTimer += 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 30f;
            Color edge = Color.Violet * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (GlowTimer + 1)) * opacity;
            Vector2 position = Projectile.Center - Main.screenPosition;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * glowScale * 0.15f;
            Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge with { A = 0 }, 0, origin, shockwaveScale, 0, 0);
            return false;
        }
    }
    public class Shadowflame_WickerMan_StaticFlame : ModProjectile
    {
        private ref float Level => ref Projectile.ai[0];

        private NPC target;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ItemArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.scale = 0.5f;

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = Level < 1;

            Projectile.penetrate = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
            Projectile.timeLeft = 1800;
            Projectile.alpha = 255;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 30);
        }
        public override void AI()
        {
            if(Level >= 2)
            {
                float maxDistance = 200;
                float homingSpeed = 4;
                if (Level >= 4)
                {
                    maxDistance = 400;
                    homingSpeed = 8;
                }
                if (RedeHelper.ClosestNPC(ref target, maxDistance, Projectile.Center))
                    Projectile.Move(target.Center, homingSpeed, 30);
                else
                    Projectile.velocity *= 0.9f;
            }

            if (Projectile.timeLeft % 2 == 0)
            {
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 0.4f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= .5f;
                Main.dust[dust].velocity.Y -= 2f;
                Main.dust[dust].color = new(253, 80, 221) { A = 0 };

                int dust2 = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 0.4f);
                Main.dust[dust2].noGravity = true;
                Main.dust[dust2].velocity *= .5f;
                Main.dust[dust2].velocity.Y -= 2f;
                Main.dust[dust2].color = new(253, 180, 221) { A = 0 };
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                Vector2 pos = Projectile.Center;
                ParticleSystem.NewParticle(pos, Vector2.One.RotateRandom(6.28f) * 0.5f, new FlameParticle(40, 0.75f, 0.9f), Color.DarkViolet, 0.075f);

                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity *= 3;

                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 0.4f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= .5f;
                Main.dust[dust].velocity.Y -= 2f;
                Main.dust[dust].color = new(253, 80, 221) { A = 0 };

                int dust2 = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 0.4f);
                Main.dust[dust2].noGravity = true;
                Main.dust[dust2].velocity *= .5f;
                Main.dust[dust2].velocity.Y -= 2f;
                Main.dust[dust2].color = new(253, 180, 221) { A = 0 };
            }
        }
    }
}