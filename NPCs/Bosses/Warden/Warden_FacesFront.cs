using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using ReLogic.Content;
using Steamworks;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class Warden_FacesFront : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 24;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.Center = new Vector2(player.Center.X, player.Center.Y - 180);
            Projectile.timeLeft = 10;
            Projectile.frame = (int)Projectile.ai[0];
            Projectile.scale += 0.01f;
            switch (Projectile.localAI[0])
            {
                case 0:
                    Projectile.alpha -= 10;
                    if (Projectile.alpha <= 0)
                        Projectile.localAI[0] = 1;
                    break;
                case 1:
                    if (Projectile.localAI[1]++ >= 60)
                    {
                        Projectile.alpha++;
                        if (Projectile.alpha >= 255)
                            Projectile.Kill();
                    }
                    break;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, Main.projFrames[Projectile.type], 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;

            float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
            float modifiedScale = Projectile.scale * (1 + fluctuate);

            Color godrayColor = Color.Lerp(new Color(255, 255, 255), Color.White * Projectile.Opacity, 0.5f);
            godrayColor.A = 0;
            RedeDraw.DrawGodrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, godrayColor, 60 * modifiedScale * Projectile.Opacity, 30 * modifiedScale * Projectile.Opacity, 16);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White.WithAlpha(0)), Projectile.rotation, drawOrigin, Projectile.scale + .2f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}