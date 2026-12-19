using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class BigCasinoTable2Tile : BigCasinoTable1Tile
    {
        private Asset<Texture2D> ChairTexture;
        public override void Load()
        {
            if (!Main.dedServ)
                ChairTexture = Request<Texture2D>(Texture + "_Chair");
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            AddMapEntry(new Color(26, 66, 26), Language.GetText("MapObject.Table"));
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (Main.tile[i, j].TileFrameX != 0 || Main.tile[i, j].TileFrameY != 0)
                return true;

            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            Vector2 chairPos = new((i * 16) - 12, (j * 16) + 14);
            Color chairColor = Lighting.GetColor(chairPos.ToTileCoordinates(), Color.White);
            spriteBatch.Draw(ChairTexture.Value, chairPos - Main.screenPosition + zero, null, chairColor, 0, Vector2.Zero, 1f, 0, 1f);

            chairPos.X = (i * 16) + 60;
            chairColor = Lighting.GetColor(chairPos.ToTileCoordinates(), Color.White);
            spriteBatch.Draw(ChairTexture.Value, chairPos - Main.screenPosition + zero, null, chairColor, 0, Vector2.Zero, 1f, 0, 1f);
            return true;
        }
    }
}