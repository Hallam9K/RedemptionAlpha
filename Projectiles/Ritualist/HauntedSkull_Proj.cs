using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class HauntedSkull_Breath : ModProjectile
    {
        public float progress;

        public float maxTime;
        public override string Texture => "Redemption/Textures/ExplosiveFlame";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = true;
            Projectile.penetrate = 4;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.timeLeft = 18;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 4;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.scale = MathF.Sqrt(Projectile.ai[0]);
            maxTime = Projectile.timeLeft;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 16;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override void AI()
        {
            progress = Projectile.timeLeft / maxTime;

            Lighting.AddLight(Projectile.Center, 0.6f, 0.1f, 0.1f);

            Vector2 pos = Projectile.Center;
            if(Projectile.timeLeft > 2 && Projectile.timeLeft < 18 && Projectile.damage != 0)
            {
                Vector2 vel = Projectile.velocity.SafeNormalize(default).RotatedByRandom(0.15f) * Main.rand.NextFloat(6, 12);
                ParticleSystem.NewParticle(pos, vel * 2, new FlameParticle(20, 0.1f, 0.8f, 0.25f, afterimage: 2), Color.Red, Projectile.scale * 0.1f);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 600);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
    public class HauntedSkull_Explosion : ModProjectile
    {
        private float GlowTimer;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 20;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Lighting.AddLight(Projectile.Center, 1, 146 / 255, 245 / 255);
            SoundEngine.PlaySound(SoundID.Item100 with { Volume = 1 }, Projectile.position);

            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
        }
        public override void AI()
        {
            GlowTimer += 2;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 600);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float glowScale = 3;
            float opacity = Projectile.timeLeft / 30f;
            Color edge = Color.Red * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.LightSalmon * (4f / (GlowTimer + 1)) * opacity;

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
    public class HauntedSkull_Fireball : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.penetrate = 6;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 240;
            Projectile.alpha = 255;

            InitializeTrail();
        }
        public override void OnSpawn(IEntitySource source)
        {
            cacheLength = 6;
        }
        public override void AI()
        {
            Projectile.velocity *= 1.05f;
            Projectile.alpha -= 14;

            TrailSetUp();

            Dust d = Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), DustType<NoitaBombDust>(), Projectile.velocity.RotateRandom(0.1f) * 2, Scale: 2f);
            d.noGravity = true;

            if (Projectile.timeLeft % 3 == 0 && Projectile.timeLeft < 238)
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Projectile.velocity, 3f, Color.Salmon.WithAlpha(0), 0.99f, 30, 0, 10);

            Lighting.AddLight(Projectile.Center, 1, 0, 0);

            if (Projectile.penetrate is 1)
                FakeKill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] is 6)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<HauntedSkull_Explosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);

            target.AddBuff(BuffType<DemonFlameDebuff>(), 600);

            for (int i = 0; i < 3; i++)
                RedeParticleManager.CreateSpeedParticle(Projectile.Center, Projectile.velocity.RotateRandom(0.2f), 1f, Color.Salmon.WithAlpha(0), 0.95f, 20, 8, 50);

            for (int i = 0; i < 10; i++)
            {
                int dustIndex = Dust.NewDust(target.position, target.width, target.height, DustType<NoitaBombDust>(), Scale: 2f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 5f;
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float glowScale = 1;
            Color edge = Projectile.GetAlpha(Color.Red);
            Color core = Projectile.GetAlpha(Color.LightSalmon);
            Vector2 position = Projectile.Center - Main.screenPosition;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
            }
            return false;
        }
        public void DrawParticles()
        {
        }
        private List<Vector2> cache = new();
        private DanTrail trail;
        private DanTrail trail2;
        private int fakeTimer;
        private int cacheLength;
        private void FakeKill()
        {
            Projectile.alpha = 255;
            Projectile.timeLeft = 2;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;

            if (fakeTimer++ >= 30)
                Projectile.Kill();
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
            cacheLength = (int)(cacheLength * 1.02f);
            cache.Add(Projectile.Center + Projectile.velocity);
            while (cache.Count > cacheLength)
            {
                cache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float x = factor;
                float t = MathF.Pow(x, 1f);
                float width = BaseUtility.MultiLerp(t, 0.35f, 1, 0.9f);
                float thickness = width * 40f;
                return thickness;
            },
            factor =>
            {
                Color color1 = Color.Salmon;
                Color color2 = Color.LightSalmon;
                Color color3 = Color.White;
                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);

                float fadeOut = 1 - fakeTimer / 5f;
                float opacity = BaseUtility.MultiLerp(factor.X, 0, 1, 1, 1, 1) * fadeOut;
                return lerpColor * opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float x = factor;
                float t = MathF.Pow(x, 1f);
                float width = BaseUtility.MultiLerp(t, 0.35f, 1, 0.9f);
                float thickness = width * 30f;
                return thickness;
            },
            factor =>
            {
                Color color1 = Color.Salmon;
                Color color2 = Color.LightSalmon;
                Color color3 = Color.White;
                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);

                float fadeOut = 1 - fakeTimer / 5f;
                float opacity = BaseUtility.MultiLerp(factor.X, 0, 1, 1, 1, 1) * fadeOut;
                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
            trail2.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/Spiral").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //c Trail_3 Trail_2 StreakLightning
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_3").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.075f);
            effect.Parameters["repeats"]?.SetValue(1);
            effect.Parameters["intensity"]?.SetValue(3);
            trail2?.Render(effect);

            tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value;
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class HauntedSkull_Laser : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        public override string Texture => "Redemption/NPCs/Bosses/Erhan/ScorchingRay";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;

            InitializeTrail();
        }
        public override void AI()
        {
            TrailSetUp();

            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
            ProjHelper.HoldOutProj_SlowTurn(Projectile, Player, playerCenter, 0.2f);
            Projectile.Center = playerCenter + Projectile.velocity * 60;
            Projectile.timeLeft = 2;

            if (!Player.channel || Player.noItems || Player.CCed || Player.dead || !Player.active || fadeOutTimer > 0 || Player.GetModPlayer<RitualistPlayer>().SpiritLevel < 6)
                FadeOut();
            else
            {
                Projectile.alpha -= 20;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);

                if (Projectile.alpha <= 0)
                    Projectile.friendly = true;

                thickness = 20;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 600);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float glowScale = 1f;
            Color edge = Projectile.GetAlpha(Color.Red);
            Color core = Projectile.GetAlpha(Color.LightSalmon);
            Vector2 position = Projectile.Center - Main.screenPosition;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
            }
            return false;
        }
        public int fadeOutTimer;
        private void FadeOut()
        {
            Projectile.friendly = false;
            Projectile.alpha += 15;

            if (Projectile.alpha >= 255)
                Projectile.Kill();
            fadeOutTimer++;
        }
        #region draw trail
        private DanTrail trail;
        private List<Vector2> cache = new();
        private int NumPoints = 100;
        private float thickness = 15;
        private float length = 1500;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
            Vector2 anchorPoint = playerCenter + Projectile.velocity * 60;
            cache = new List<Vector2>();

            for (int i = 0; i < NumPoints; i++)
            {
                cache.Add(anchorPoint);
            }
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv;
                Vector2 result = Projectile.velocity.SafeNormalize(default) * length * modifiedProgress;

                cache.Add(anchorPoint + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float widthFunc = Projectile.Opacity;
                return widthFunc * thickness;
            },
            factor =>
            {
                Color c = Color.Salmon;
                float opacity = Projectile.Opacity * EaseFunction.EaseQuinticOut.Ease(1 - factor.X);

                return c * opacity;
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

            Effect effect = Request<Effect>("Redemption/Effects/Laser").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);

            //Trail_4 EnergyVertical FlameVertical Trail_2 Trails
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value;
            Texture2D tex1 = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            Color c = Color.White;
            c *= Projectile.Opacity;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTexture1"]?.SetValue(tex1);
            effect.Parameters["uColor"]?.SetValue(c.ToVector4());
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.015f);
            effect.Parameters["strength"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(-2);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }

        #endregion
        #region Collisions
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = Projectile.velocity.SafeNormalize(default);
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + unit * length, thickness, ref point))
                return true;
            else
                return false;
        }
        #endregion
    }
}
