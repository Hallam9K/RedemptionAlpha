using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class ShadowMaw : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Shadow Maw");
            Main.projFrames[Projectile.type] = 18;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 64;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 900;
            Projectile.scale = 2;
            Projectile.Redemption().ParryBlacklist = true;
        }
        public override void AI()
        {
            Player player = Main.player[(int)Projectile.ai[0]];
            if (Projectile.timeLeft < 60)
                Projectile.alpha += 10;

            if (player.dead || !player.active)
            {
                if (Projectile.timeLeft > 60)
                    Projectile.timeLeft = 60;
                return;
            }
            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.LookAtEntity(player);
                    if (++Projectile.frameCounter >= 5)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame >= 11)
                            Projectile.frame = 5;
                    }
                    if (Projectile.DistanceSQ(player.Center) < 40 * 40)
                    {
                        Projectile.frame = 11;
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (++Projectile.frameCounter >= 5)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame >= 18)
                        {
                            if (Projectile.timeLeft > 60)
                                Projectile.timeLeft = 60;
                            Projectile.frame = 0;
                        }
                    }
                    if (Projectile.frame >= 15)
                        Projectile.hostile = true;
                    else
                        Projectile.hostile = false;
                    break;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int height = texture.Height / 18;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Color.White with { A = 100 } * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}