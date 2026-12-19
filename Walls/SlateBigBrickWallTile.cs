using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class SlateBigBrickWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(22, 17, 14));
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Texture2D texture = Request<Texture2D>(Texture).Value;
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new(Main.offScreenRange);
            int width = 16;
            int height = width;
            Rectangle frame = new((int)(i * 16 - Main.screenPosition.X / 10) % (width * 16), (int)(j * 16 - Main.screenPosition.Y / 10) % (height * 16), 16, 16); Main.spriteBatch.Draw(texture, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, frame, Lighting.GetColor(i, j), 0f, Vector2.Zero, 1f, 0, 0f);
            return false;
        }
    }
    public class SlateBigBrickWall : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/SlateBigBrickWall";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = WallType<SlateBigBrickWallTile>();
        }
    }
}