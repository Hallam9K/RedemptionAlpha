using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class WaterOrb : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjWater[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FakeKill();
        }

        private readonly int NUMPOINTS = 50;
        public Color baseColor = new(95, 220, 214);
        public Color endColor = new(34, 78, 146);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 6f;

        float rot = 0.02f;
        public override void AI()
        {
            if (fakeTimer == 0)
            {
                Projectile.ai[1] += rot;
                if (Projectile.ai[1] > (Projectile.localAI[0] == 0 ? 0.10666f : 0.16f))
                {
                    Projectile.localAI[0] = 1;
                    rot = -0.02f;
                }
                else if (Projectile.ai[1] < -0.16f)
                {
                    rot = 0.02f;
                }
                Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0] == 0 ? Projectile.ai[1] : -Projectile.ai[1]);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
            }
            else
                Projectile.velocity = Vector2.Zero;

            if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                Projectile.timeLeft -= 8;
                if (Projectile.timeLeft <= 2)
                    FakeKill();
            }
            if (fakeTimer > 0)
                FakeKill();
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.5f, MaxInstances = 5 }, Projectile.position);
                for (int i = 0; i < 20; i++)
                {
                    int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GemSapphire, 0, 0, Scale: 2);
                    Main.dust[dust].velocity *= 2f;
                    Main.dust[dust].noGravity = true;
                }
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center - Projectile.velocity * 0.5f, Vector2.Zero, Vector2.One * 0.8f, baseColor, 40);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center - Projectile.velocity * 0.5f, Vector2.Zero, Vector2.One * 0.8f, baseColor, 40);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center - Projectile.velocity * 0.5f, Vector2.Zero, Vector2.One * 0.8f, baseColor, 40);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center - Projectile.velocity * 0.5f, Vector2.Zero, Vector2.One * 0.8f, baseColor, 40);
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
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, baseColor, thickness);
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

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (fakeTimer == 0)
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), Projectile.rotation + MathHelper.PiOver2, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 0);
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;
            SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.5f, MaxInstances = 5 }, Projectile.position);
            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GemSapphire, 0, 0, Scale: 2);
                Main.dust[dust].velocity *= 2f;
                Main.dust[dust].noGravity = true;
            }
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center - Projectile.velocity * 0.5f, Vector2.Zero, Vector2.One * 0.8f, baseColor, 40);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center - Projectile.velocity * 0.5f, Vector2.Zero, Vector2.One * 0.8f, baseColor, 40);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center - Projectile.velocity * 0.5f, Vector2.Zero, Vector2.One * 0.8f, baseColor, 40);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center - Projectile.velocity * 0.5f, Vector2.Zero, Vector2.One * 0.8f, baseColor, 40);
        }
    }
    public class WaterOrbS : WaterOrb
    {
        public override string Texture => "Redemption/Projectiles/Magic/WaterOrb";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Water Orb");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjWater[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
        }

        public override bool PreAI()
        {
            if (Projectile.velocity.Length() < 8)
                Projectile.velocity *= 1.1f;

            if (Projectile.localAI[1] == 0)
            {
                AdjustMagnitude(ref Projectile.velocity);
            }
            Projectile.localAI[1]++;
            Vector2 move = Vector2.Zero;
            float distance = 600;
            bool targetted = false;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.CanBeChasedBy() || !Collision.CanHit(Projectile.Center, 0, 0, target.Center, 0, 0) || target.Redemption().invisible)
                    continue;

                Vector2 newMove = target.Center - Projectile.Center;
                float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                if (distanceTo < distance)
                {
                    move = newMove;
                    distance = distanceTo;
                    targetted = true;
                }
            }
            if (targetted)
            {
                AdjustMagnitude(ref move);
                Projectile.velocity = (10 * Projectile.velocity + move) / 11f;
                AdjustMagnitude(ref Projectile.velocity);
            }
            return true;
        }

        private static void AdjustMagnitude(ref Vector2 vector)
        {
            float magnitude = (float)Math.Sqrt(vector.X * vector.X + vector.Y * vector.Y);
            if (magnitude > 8f)
            {
                vector *= 8f / magnitude;
            }
        }
    }

}