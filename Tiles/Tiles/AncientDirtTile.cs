using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class AncientDirtTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlendAll[Type] = true;
            Main.tileBrick[Type] = true;
            Main.tileMerge[Type][TileType<GathicGladestoneTile>()] = true;
            Main.tileMerge[Type][TileType<GathicGladestoneBrickTile>()] = true;
            Main.tileMerge[Type][TileType<AncientHallBrickTile>()] = true;
            Main.tileMerge[Type][TileType<GathicStoneTile>()] = true;
            Main.tileMerge[Type][TileType<GathicStoneBrickTile>()] = true;
            Main.tileMerge[Type][TileID.Mud] = true;
            Main.tileMerge[TileID.Mud][Type] = true;
            Main.tileMerge[Type][TileID.Mudstone] = true;
            Main.tileMerge[TileID.Mudstone][Type] = true;
            TileID.Sets.CanBeDugByShovel[Type] = true;
            Main.tileBlockLight[Type] = true;
            AddMapEntry(new Color(115, 88, 69));
        }
        public override bool HasWalkDust()
        {
            return Main.rand.NextBool(3);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}