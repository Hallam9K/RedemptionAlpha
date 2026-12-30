using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Melee
{
    public class Godslayer_Fire : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 180;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }
        public override bool? CanCutTiles() => false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 300);
            FakeKill();
        }
        private readonly int NUMPOINTS = 10;
        public Color baseColor = new(180, 99, 249);
        public Color edgeColor = new(182, 27, 248);
        public Color endColor = new(123, 89, 234);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 6f;

        NPC target;
        public override void AI()
        {
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }
            int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame);
            Main.dust[d].noGravity = true;
            d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.ShadowbeamStaff);
            Main.dust[d].noGravity = true;
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.ai[0]++ == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + Projectile.velocity - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 3f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 0;
                    Color dustColor = new(180, 99, 249) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
            }
            if (Projectile.timeLeft > 170)
                Projectile.velocity *= 0.98f;
            else
            {
                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                    Projectile.Move(target.Center, Projectile.timeLeft > 50 ? 30 : 50, 20);

                Projectile.friendly = true;
            }
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 3f;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
            if (fakeTimer >= 10)
                Projectile.Kill();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (Main.netMode != NetmodeID.Server)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, edgeColor, thickness, 1, true);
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

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);

            return true;
        }
    }
}
