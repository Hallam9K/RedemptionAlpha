using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class AquaWallScribblesTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileFrameImportant[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 144 };
            TileObjectData.newTile.CoordinateWidth = 224;
            TileObjectData.newTile.DrawYOffset = -48;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.AnchorTop = AnchorData.Empty;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            MinPick = 5000;
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
    }
    public class AquaWallScribbles : PlaceholderTile
    {
        public override string Texture => "Redemption/Placeholder";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<AquaWallScribblesTile>();
        }
    }
}
