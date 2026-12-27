using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class SanguineShell_BloodOrb : ModProjectile
    {
        public ref float SpiritLevel => ref Projectile.ai[2];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.scale = 0.5f;
            Projectile.alpha = 255;

            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
        }
        public override void AI()
        {
            if(Projectile.timeLeft < 40)
                Projectile.friendly = true;

            if(Main.rand.NextBool(8))
                RedeParticleManager.CreateWhiteGlowParticle(Projectile.Center, Vector2.UnitY * 4, Vector2.One * 0.05f, new Color(120, 0, 0), 60, 1.02f);
          
            Projectile.scale = MathF.Min(Projectile.scale + 0.05f, 1);
            Projectile.alpha -= 10;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item171 with { Volume = 1, Pitch = 1f }, Projectile.position);

            int num = SpiritLevel < 3 ? 3 : 5;
            float rand = Main.rand.NextFloatDirection();
            for (int i = 0; i < num; i++)
            {
                Vector2 direction = RedeHelper.PolarVector(1, rand + MathHelper.TwoPi * i / num);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction * 5, ProjectileType<SanguineShell_Homing>(), Projectile.damage / 2, Projectile.knockBack, Main.myPlayer, 0, 0, SpiritLevel);
                RedeParticleManager.CreateSpeedParticle(Projectile.Center, RedeHelper.Spread(5), 2f, Color.DarkRed, 0, 12, 0, 10);
                RedeParticleManager.CreateSpeedParticle(Projectile.Center, RedeHelper.Spread(5), 2f, Color.DarkRed, 0, 12, 0, 10);
            }
            MakeDust();
            RedeParticleManager.CreatePulseParticle(Projectile.Center, Vector2.Zero, Projectile.velocity.ToRotation(), new Vector2(1, 1) * 0.2f, Color.DarkRed, 5, 1, 10);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawStar();
            return false;
        }
        public void MakeDust()
        {
            int dust = Dust.NewDust(Projectile.Center, 4, 4, DustID.Blood, 0, 0, 0, default, 1);
            Main.dust[dust].noGravity = true;
            Main.dust[dust].velocity *= 2f;
        }
        public void DrawStar()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            //Spotlight SpinnyNoise SoftGlow TransitionTex /Noise/swirlnoiseharsh Trails/Trail_4
            Texture2D bloom = Request<Texture2D>("Redemption/Textures/TransitionTex").Value;
            Texture2D circle = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            Vector2 origin = bloom.Size() / 2;
            Color color = new(139, 0, 0);

            Main.spriteBatch.Draw(bloom, Projectile.Center - Main.screenPosition, null, color, 0, origin, Projectile.scale * 0.075f, 0, 0f);
      
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            Effect effect = Request<Effect>("Redemption/Effects/Sphere").Value;
            effect.Parameters["uTime"]?.SetValue(Main.GlobalTimeWrappedHourly * 20);
            effect.CurrentTechnique.Passes[0].Apply();
            color = new(100, 0, 0);

            Main.spriteBatch.Draw(circle, Projectile.Center - Main.screenPosition, null, color, 0, circle.Size() / 2, 1 * Projectile.scale * 0.0075f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class SanguineShell_Homing : ModProjectile
    {
        public int fakeTimer;
        public DanTrail trail;
        public List<Vector2> cache = new();
        public ref float SpiritLevel => ref Projectile.ai[2];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            InitializeTrail();
        }
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                if (SpiritLevel >= 3)
                    Projectile.velocity *= 3;
            }
            MakeDust();

            if(SpiritLevel >= 3)
            {
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                    Projectile.Move(target.Center, 15, 30);
            }
            else
            {
                Projectile.velocity.Y += 0.5f;
            }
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
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
        public void MakeDust()
        {
            for (int j = 0; j < 1; j++)
            {
                Vector2 dir = Projectile.velocity.SafeNormalize(default);

                RedeParticleManager.CreateQuadParticle(Projectile.Center, dir.RotateRandom(.5f) * 0, Vector2.One * 0.2f, Color.DarkRed.WithAlpha(0), Color.DarkRed.WithAlpha(0), 12);
                RedeParticleManager.CreateWhiteGlowParticle(Projectile.Center, dir.RotateRandom(0.5f) * 4, Vector2.One * 0.05f, Color.DarkRed, 12);

                int dust = Dust.NewDust(Projectile.position, 4, 4, DustID.Blood, 0, 0, 0, default, 2f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= .5f;
            }
        }

        #region draw trail
        public void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 20; i++)
                {
                    MakeDust();
                }
            }
            if (fakeTimer >= 30)
                Projectile.Kill();

            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
        }
        public void TrailSetUp()
        {
            if (fakeTimer > 0)
                FakeKill();
            else
                ManageCache();

            if (cache.Count > 3)
                ManageTrail();
        }
        public void ManageCache()
        {
            int cacheLength = 6;
            cache.Add(Projectile.Center + Projectile.velocity);
            while (cache.Count > cacheLength)
            {
                cache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float x = factor;
                float thickness = x * 10f;
                return thickness;
            },
            factor =>
            {
                Color color1 = Color.DarkRed * 0.5f;
                Color color2 = Color.DarkRed;

                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2);
                lerpColor = Color.Lerp(lerpColor, Color.Transparent, 1 - lp + fakeTimer / 15f);

                float opacity = BaseUtility.MultiLerp(factor.X, 1, 1, 1, 1, 1, 0);
                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //Trail_6
            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(CommonTextures.Trail_4.Value);
            effect.Parameters["uTime"]?.SetValue(Main.GlobalTimeWrappedHourly * 1f);
            effect.Parameters["repeats"]?.SetValue(2);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
