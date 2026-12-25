using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Textures;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class CantripStaff_Life_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjNature[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        private float scale = 1;
        private bool spawned;
        public override void AI()
        {
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }
            if (!spawned)
            {
                spawned = true;
                if (Projectile.ai[0] == 2)
                {
                    scale = 1.5f;
                    NUMPOINTS = 20;
                    thickness = 2.1f;
                }
                if (Projectile.ai[1] == 1)
                {
                    Projectile.friendly = false;
                    scale = 0.5f;
                    NUMPOINTS = 10;
                    thickness = 0.7f;
                }
            }
            if (Projectile.ai[1] == 1)
            {
                if (Projectile.localAI[0]++ > 10)
                {
                    Projectile.friendly = true;
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 400, Projectile.Center))
                        Projectile.Move(target.Center, 10, 20);
                }
            }
            else
            {
                if (Projectile.velocity.Length() < 16)
                    Projectile.velocity *= 1.1f;
            }
            if (Projectile.alpha < 255)
            {
                baseColor = Color.Lerp(Color.White, new(50, 255, 50), Main.rand.NextFloat());
                endColor = Color.Lerp(baseColor, Color.LightGreen, 0.5f);

                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustType<GlowDust>());
                dust.velocity = Vector2.UnitX.RotateRandom(6.28f) * Main.rand.NextFloat();
                dust.scale = 0.2f * scale;
                dust.noGravity = true;
                dust.color = baseColor with { A = 0 };
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 0.5f * scale, baseColor, 8);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 2)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity.RotateRandom(6.28f) / 2, Projectile.type, Projectile.damage / 2, Projectile.knockBack, Projectile.owner, 0, 1);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity.RotatedBy(6.28f) / 2, Projectile.type, Projectile.damage / 2, Projectile.knockBack, Projectile.owner, 0, 1);
            }
            FakeKill();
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

            for (int i = 0; i < 6; i++)
            {
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f * scale);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].color = baseColor with { A = 0 };
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 0.5f * scale, baseColor, 8);
            }
        }
        public int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 6; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f * scale);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].color = baseColor with { A = 0 };
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 0.5f * scale, baseColor, 8);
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

        private int NUMPOINTS = 20;
        public Color baseColor = Color.White;
        public Color endColor = Color.White;
        public Color edgeColor = Color.White;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private float thickness = 1.4f;

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center, baseColor, endColor, edgeColor, thickness);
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
            return true;
        }
    }
}