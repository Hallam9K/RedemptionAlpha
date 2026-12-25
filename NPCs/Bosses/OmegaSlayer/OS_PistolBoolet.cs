using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Projectiles;
using Redemption.Textures;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_PistolBoolet : ModRedeProjectile
	{
		public override void SetStaticDefaults()
		{
            Main.projFrames[Type] = 4;
            ElementID.ProjThunder[Type] = true;
        }

        public override void SetDefaults()
		{
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
            Projectile.alpha = 255;
            Projectile.Redemption().friendlyHostile = true;
		}
        private readonly int NUMPOINTS = 16;
        public Color baseColor = new(255, 146, 135);
        public Color endColor = new(223, 62, 55);
        public Color edgeColor = new(223, 62, 55);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 2f;

        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                {
                    Projectile.frame = 0;
                }
            }
            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.2f);
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            if (Projectile.alpha > 0)
                Projectile.alpha -= 50;

            if (fakeTimer > 0)
                FakeKill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FakeKill();
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer == 0)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
                for (int i = 0; i < 8; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + (Projectile.velocity / 2) - Vector2.One, 2, 2, DustType<GlowDust>());
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= .2f;
                    Color dustColor = new(255, 146, 135) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer++ >= 60)
                Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, edgeColor, thickness);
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

        public override void PostDraw(Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D flare = CommonTextures.WhiteFlare.Value;
            Vector2 origin = flare.Size() / 2;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Color colour = new(255, 146, 135);

            Main.EntitySpriteDraw(flare, position, null, Projectile.GetAlpha(Color.White), 0, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare, position, null, Projectile.GetAlpha(colour) * 0.4f, 0, origin, Projectile.scale + .4f, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White with { A = 0 } * Projectile.Opacity;
        }
    }
    public class OS_PistolBoolet_F : OS_PistolBoolet
    {
        public override string Texture => "Redemption/NPCs/Bosses/OmegaSlayer/OS_PistolBoolet";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = false;
        }
    }
}