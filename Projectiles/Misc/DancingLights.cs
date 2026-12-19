using Microsoft.Xna.Framework.Graphics;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Misc
{
    public class DancingLights : ModProjectile, ITrailProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Dancing Light");
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 254;
            Projectile.timeLeft = 240;
            Projectile.noEnchantments = true;
        }
        public void DoTrailCreation(TrailManager tManager)
        {
            tManager.CreateTrail(Projectile, new GradientTrail(new Color(250, 246, 230, 0), new Color(239, 210, 103, 0)), new RoundCap(), new DefaultTrailPosition(), 30f, 50f, new ImageShader(CommonTextures.Trail_4.Value, 0.01f, 1f, 1f));
        }
        public override void AI()
        {
            Projectile.velocity = Projectile.velocity.RotatedByRandom(0.01f);
            Projectile.velocity.X += Main.rand.NextFloat(-0.1f, 0.1f);
            Projectile.velocity.Y += Main.rand.NextFloat(-0.1f, 0.1f);
            if (Projectile.velocity.Length() < 0.8f)
                Projectile.velocity *= 1.1f;
            else if (Projectile.velocity.Length() > 2)
                Projectile.velocity *= 0.9f;
            if (Projectile.localAI[0] == 0)
                Projectile.alpha -= 8;
            else
                Projectile.localAI[0]++;
            if (Projectile.timeLeft < 80)
                Projectile.alpha += 6;
            if (Projectile.alpha < 100)
                Projectile.localAI[0] = 1;
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 1f / 255f, (255 - Projectile.alpha) * 0.5f / 255f, (255 - Projectile.alpha) * 0.2f / 255f);
            if (Projectile.alpha >= 255 && Projectile.localAI[0] != 0)
                Projectile.Kill();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Asset<Texture2D> glow = CommonTextures.HolyGlow;

            Vector2 position = Projectile.Center - Main.screenPosition;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture.Value, position, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(glow.Value, position, null, Projectile.GetAlpha(lightColor) * 0.7f, Projectile.rotation, glow.Size() / 2, Projectile.scale * 0.5f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}