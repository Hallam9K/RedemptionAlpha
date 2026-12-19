using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class AncientLushDirtTile : ModTile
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
        public override void RandomUpdate(int i, int j)
        {
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(800) && Main.tile[i, j - 1].LiquidAmount == 0)
            {
                int rand = Main.rand.Next(5);
                WorldGen.PlaceObject(i, j - 1, TileType<PaleBrittlecapTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<PaleBrittlecapTile>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(800) && Main.tile[i, j - 1].LiquidAmount == 0)
            {
                int rand = Main.rand.Next(2);
                WorldGen.PlaceObject(i, j - 1, TileType<PaleBrittlecapTile2>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<PaleBrittlecapTile2>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(6000) && Main.tile[i, j - 1].LiquidAmount == 0)
            {
                int rand = Main.rand.Next(5);
                WorldGen.PlaceObject(i, j - 1, TileType<ToxicAngelTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<ToxicAngelTile>(), rand, 0, -1, -1);
            }
        }
    }
}