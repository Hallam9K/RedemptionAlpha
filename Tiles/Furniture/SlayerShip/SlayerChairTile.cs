using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items.Tools.PostML;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.SlayerShip
{
    public class SlayerChairTile : ModTile
    {
        private Asset<Texture2D> androidTexture;
        public override void Load()
        {
            androidTexture = Request<Texture2D>(Texture + "_BrokenAndroid");
        }
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.Origin = new Point16(1, 4);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            DustType = DustID.Electric;
            MinPick = 5000;
            MineResist = 10f;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(107, 111, 127), name);
        }
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => RedeBossDowned.downedOmega3 || RedeBossDowned.GoldenGateway || RedeBossDowned.downedNebuleus;
        public override bool CanExplode(int i, int j) => false;

        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (!(Main.tile[i, j].TileFrameX is 54 or 126 && Main.tile[i, j].TileFrameY is 72 or 162 or 252 or 342) || RedeBossDowned.downedSlayer)
                return;

            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 rodPos = new Vector2((i * 16 - 80) - (int)Main.screenPosition.X, (j * 16 - 68) - (int)Main.screenPosition.Y) + zero;
            Color rodColor = Lighting.GetColor(new Vector2((i - 1) * 16, (j - 2) * 16).ToTileCoordinates(), Color.White);
            Rectangle rect = androidTexture.Frame(1, 4, 0, Main.tile[i, j].TileFrameY / 90);
            spriteBatch.Draw(androidTexture.Value, rodPos, rect, rodColor, 0, Vector2.Zero, 1f, 0, 1f);

            return;
        }
    }
}