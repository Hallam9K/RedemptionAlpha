using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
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
    public class SpectralUrn_Proj : ModProjectile
    {
        private ref float Level => ref Projectile.ai[0];

        public Vector2 origCenter;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();

            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.scale = 1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 1;

            InitializeTrail();
        }
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                Projectile.timeLeft = 300;
                thickness = 80;
                if (Level == -1)
                {
                    origCenter = Projectile.Center;
                    Projectile.width = 20;
                    Projectile.height = 20;
                    Projectile.Center = origCenter;

                    Projectile.tileCollide = false;
                    Projectile.friendly = false;
                    Projectile.timeLeft = Main.rand.Next(10, 30);
                    thickness = 60;
                }
            }
            TrailSetUp();

            if (Level == -1)
            {
                Projectile.velocity *= 0.95f;
            }
            else
            {
                if (fakeTimer == 0 && Projectile.timeLeft % 2 == 0 && Projectile.timeLeft < 294 && Projectile.timeLeft > 2)
                {
                    Projectile.tileCollide = true;
                    Vector2 spawnPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox) - Projectile.velocity * 4;
                    RedeParticleManager.CreateSpeedParticle(spawnPos, Projectile.velocity * 2, 0.75f, Color.White.WithAlpha(0) * 0.8f, 0.95f);
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<Spooked>(), 240);
            FakeKill();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.position += Projectile.velocity;
            FakeKill();
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;

            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<SpectralUrn_Explosion>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Level);
        }
        #region draw trail
        private int fakeTimer;
        private List<Vector2> cache = new();
        private DanTrail trail;
        private float thickness;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<SpectralUrn_Explosion>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Level);
            }
            if (fakeTimer >= 30)
            {
                Projectile.Kill();
            }
            Projectile.velocity *= 0f;
            Projectile.alpha = 255;
            Projectile.timeLeft = 2;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
        }
        public void TrailSetUp()
        {
            ManageCache();

            if (cache.Count > 3)
                ManageTrail();
        }
        public void ManageCache()
        {
            cache.Add(Projectile.Center + Projectile.velocity);
            while (cache.Count > 16)
                cache.RemoveAt(0);
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(12),
            factor =>
            {
                float widthFunc = 1; //EaseFunction.EaseQuinticOut.Ease(1 - factor);
                return widthFunc * thickness;
            },
            factor =>
            {
                Color color1 = Color.Cyan;
                Color color2 = Color.Cyan;
                Color color3 = Color.LightBlue;

                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);
                lerpColor = Color.Lerp(Color.Transparent, lerpColor, EaseFunction.EaseQuadIn.Ease(lp));
                float opacity = 1;
                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity * 2);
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
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["uTime"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(1);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class SpectralUrn_Explosion : ModProjectile
    {
        private ref float Level => ref Projectile.ai[0];

        public float GlowTimer;

        public float glowScale = 2.5f;

        public Vector2 origCenter;

        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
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
            Projectile.timeLeft = 30;
        }
        public override void AI()
        {
            if(GlowTimer== 0)
            {
                SoundEngine.PlaySound(SoundID.Zombie53, Projectile.position);
                if (Level == -1)
                {
                    origCenter = Projectile.Center;
                    Projectile.width = 150;
                    Projectile.height = 150;
                    Projectile.Center = origCenter;
                    glowScale = 1.25f;
                }
                else
                {
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;

                    if (Level >= 3)
                    {
                        origCenter = Projectile.Center;
                        Projectile.width = 300;
                        Projectile.height = 300;
                        Projectile.Center = origCenter;
                        glowScale = 3.75f;
                    }

                    int num = 3;
                    if (Level >= 2)
                        num = 5;
                    if (Level >= 4)
                        num = 7;

                    float rand = Main.rand.NextFloatDirection();
                    for (int i = 0; i < num; i++)
                    {
                        float offset = Main.rand.NextFloat(-0.4f, 0.4f);
                        Vector2 direction = RedeHelper.PolarVector(10, rand + offset + MathHelper.TwoPi * i / num);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction, ProjectileType<SpectralUrn_Proj>(), Projectile.damage / 2, Projectile.knockBack, Main.myPlayer, -1);
                    }
                }
            }
            Lighting.AddLight(Projectile.Center, 0.1f, 0.1f, 0.2f);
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
            Color edge = Color.Cyan * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.LightBlue * (4f / (GlowTimer + 1)) * opacity;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, glowScale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * glowScale * 0.25f;
            for (int i = 0; i < 3; i++)
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge, 0, origin, shockwaveScale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}