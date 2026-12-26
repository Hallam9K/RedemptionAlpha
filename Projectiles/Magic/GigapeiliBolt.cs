using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Textures;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class GigapeiliBolt : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Energy Bolt");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjThunder[Type] = true;
            ElementID.ProjFire[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 1;
            Projectile.penetrate = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        private float spread;
        private Vector2 hostPos;
        private NPC targetted;
        public override void AI()
        {
            spread = .04f;
            if (Projectile.ai[0] is 1)
            {
                if (Projectile.localAI[0] == 0)
                {
                    Projectile host = Main.projectile[(int)Projectile.ai[1]];
                    hostPos = host.Center;

                    Projectile.timeLeft = 240;
                    Projectile.tileCollide = false;
                    spread = .02f;
                }
                Vector2 targetPos = hostPos + Projectile.velocity.SafeNormalize(default).RotatedBy(Main.rand.NextFloat(0.4f, 0.8f)) * 60;
                if (Projectile.Distance(targetPos) > 30)
                    Projectile.Move(targetPos, 12, 20);

                if (Projectile.localAI[0]++ > 120)
                {
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 2000, Projectile.Center, true))
                    {
                        targetted = target;
                        Projectile.ai[0] = 2;
                    }
                    Projectile host = Main.projectile[(int)Projectile.ai[1]];
                    if (!host.active || host.ai[0] == 1)
                        Projectile.velocity = Vector2.UnitX.RotateRandom(6.28f) * 10;
                }
            }
            else
            {
                if (Projectile.ai[0] == 2)
                {
                    if (RedeHelper.ClosestNPC(ref targetted, 2000, Projectile.Center, true))
                        Projectile.Move(targetted.Center, 12, 20);
                }
                Projectile.velocity = Projectile.velocity.RotatedBy(Main.rand.NextFloat(-spread, spread));
                flareScale += Main.rand.NextFloat(-.02f, .02f);
                flareScale = MathHelper.Clamp(flareScale, .2f, .3f);
                flareOpacity += Main.rand.NextFloat(-.2f, .2f);
                flareOpacity = MathHelper.Clamp(flareOpacity, 0.6f, 1.1f);
            }
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center + Projectile.velocity);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity * 2, baseColor, endColor, edgeColor, thickness);
            }
            if (fakeTimer > 0 || Projectile.timeLeft <= 2)
                FakeKill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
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
            for (int i = 0; i < 3; i++)
            {
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, .5f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0;
                Color dustColor = new(255, 176, 70) { A = 0 };
                Main.dust[dust].color = dustColor;
            }
        }
        public int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, .5f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 0;
                    Color dustColor = new(255, 176, 70) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer >= NUMPOINTS / 2)
                Projectile.Kill();
        }
        private readonly int NUMPOINTS = 40;
        private readonly float thickness = 3f;
        public Color baseColor = new Color(255, 236, 100, 100);
        public Color endColor = new Color(255, 29, 29, 0);
        public Color edgeColor = new Color(106, 16, 16, 0);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        public override bool PreDraw(ref Color lightColor)
        {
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
        public float flareScale;
        public float flareOpacity;
        public override void PostDraw(Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D flare = Request<Texture2D>("Redemption/Textures/RedEyeFlare").Value;
            Rectangle rect = new(0, 0, flare.Width, flare.Height);
            Vector2 origin = new(flare.Width / 2, flare.Height / 2);
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White) * flareOpacity, Projectile.rotation, origin, 1f * flareScale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White) * flareOpacity * 0.4f, Projectile.rotation, origin, 1.4f * flareScale, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}