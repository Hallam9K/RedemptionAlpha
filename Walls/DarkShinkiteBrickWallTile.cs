using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class DarkShinkiteBrickWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            AddMapEntry(new Color(43, 26, 31));
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Texture2D texture = Request<Texture2D>(Texture).Value;
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new(Main.offScreenRange);
            Rectangle frame = new((i % 16) * 16, (j % 16) * 16, 16, 16); 
            Main.spriteBatch.Draw(texture, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, frame, Lighting.GetColor(i, j), 0f, Vector2.Zero, 1f, 0, 0f);
            return false;
        }
    }
    public class DarkShinkiteBrickWall : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/DarkShinkiteBrickWall";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = WallType<DarkShinkiteBrickWallTile>();
        }
    }
}