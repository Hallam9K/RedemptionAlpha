using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class BuzzsawBig_Proj : BuzzsawSmall_Proj // Thanks to Dan Yami for the code
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 80;
            Projectile.height = 80;
            SecondFrame = 54;
            Big = true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!TileDrawing.IsVisible(GetParent))
                return false;

            Texture2D sawText = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(sawText, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, new Vector2(sawText.Width / 2, sawText.Height / 2), 1f, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
            return false;
        }
    }
}