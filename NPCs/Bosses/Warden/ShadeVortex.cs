using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class ShadeVortex : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 192;
            Projectile.height = 192;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.alpha = 255;
        }
        public float daggerRot;
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 5)
                    Projectile.frame = 0;
            }
            Projectile.localAI[0]++;
            Projectile.rotation += 0.2f;
            if (Projectile.localAI[0] < 60)
            {
                daggerRot = MathHelper.ToRadians(-45);
                if (Projectile.alpha > 0)
                    Projectile.alpha -= 5;
                Projectile.velocity.Y = -1f;
            }
            else
                Projectile.velocity *= 0.98f;
            if (Projectile.timeLeft < 60)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Texture2D dagger = Request<Texture2D>("Redemption/Items/Weapons/PostML/Ritualist/DaggerOfOathkeeper").Value;
            int height = texture.Height / 5;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), -Projectile.rotation, origin, Projectile.scale, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Vector2 position2 = Projectile.Center - Main.screenPosition;
            Rectangle rect2 = new(0, 0, dagger.Width, dagger.Height);
            Vector2 origin2 = new(dagger.Width / 2, dagger.Height / 2);

            Main.EntitySpriteDraw(dagger, position2, new Rectangle?(rect2), Projectile.GetAlpha(lightColor), daggerRot, origin2, Projectile.scale, 0, 0);
            return false;
        }
    }
}