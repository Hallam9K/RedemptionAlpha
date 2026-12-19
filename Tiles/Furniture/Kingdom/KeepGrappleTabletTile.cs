using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    [LegacyName("KeepGrappleTablet")]
    public class KeepGrappleTabletTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(58, 57, 59));
            MinPick = 5000;
            MineResist = 10f;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class KeepGrappleTablet : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/KeepGrappleTabletTile";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<KeepGrappleTabletTile>();
        }
    }
}