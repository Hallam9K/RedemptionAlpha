using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class CogRailBig_Proj : CogRailSmall_Proj
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/EvergoldCogGiant";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 92;
            Projectile.height = 92;
            SecondFrame = 54;
            Big = true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!TileDrawing.IsVisible(Parent))
                return false;

            Texture2D sawText = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(sawText, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, new Vector2(sawText.Width / 2, sawText.Height / 2), 1f, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
            return false;
        }
    }
}