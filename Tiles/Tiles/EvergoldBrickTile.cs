using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class EvergoldBrickTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMerge[Type][TileType<AncientDirtTile>()] = true;
            Main.tileMerge[Type][TileType<AncientAlloyBrickTile>()] = true;
            Main.tileMerge[Type][TileType<GildedSlateBrickTile>()] = true;
            Main.tileMerge[Type][TileType<SmoothEvergoldTile>()] = true;
            Main.tileMerge[TileType<AncientDirtTile>()][Type] = true;
            Main.tileMerge[TileType<AncientAlloyBrickTile>()][Type] = true;
            Main.tileMerge[TileType<GildedSlateBrickTile>()][Type] = true;
            Main.tileMerge[TileType<SmoothEvergoldTile>()][Type] = true;
            DustType = DustID.GoldCoin;
            MinPick = 5000;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(230, 230, 50));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;

        public override bool HasWalkDust()
        {
            return Main.rand.NextBool(10);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
    }
    public class EvergoldBrickTileSafe : EvergoldBrickTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/EvergoldBrickTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            MinPick = 100;
            MineResist = 18f;
        }
    }
}