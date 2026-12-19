using Redemption.Dusts.Tiles;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class AncientSlateTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 350;
            MineResist = 18f;
            HitSound = CustomSounds.StoneHit;
            AddMapEntry(new Color(58, 57, 59));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void RandomUpdate(int i, int j)
        {
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            Tile tileBelow = Framing.GetTileSafely(i, j + 1);
            Tile tileLeft = Framing.GetTileSafely(i - 1, j);
            Tile tileRight = Framing.GetTileSafely(i + 1, j);
            if (!tileBelow.HasTile && Main.rand.NextBool(600) && tileBelow.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(6);
                WorldGen.PlaceObject(i, j + 1, TileType<HangingBrittlecapTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j + 1, TileType<HangingBrittlecapTile>(), rand, 0, -1, -1);
            }
            if (!tileLeft.HasTile && Main.rand.NextBool(400) && tileLeft.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(12);
                WorldGen.PlaceObject(i - 1, j, TileType<ShelfBrittlecapTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i - 1, j, TileType<ShelfBrittlecapTile>(), rand, 0, -1, -1);
            }
            if (!tileRight.HasTile && Main.rand.NextBool(400) && tileRight.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(12);
                WorldGen.PlaceObject(i + 1, j, TileType<ShelfBrittlecapTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i + 1, j, TileType<ShelfBrittlecapTile>(), rand, 0, -1, 1);
            }
            if (!tileAbove.HasTile && Main.rand.NextBool(800) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(5);
                WorldGen.PlaceObject(i, j - 1, TileType<PaleBrittlecapTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<PaleBrittlecapTile>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.rand.NextBool(1200) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(3);
                WorldGen.PlaceObject(i, j - 1, TileType<PaleBrittlecapTile2>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<PaleBrittlecapTile2>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.rand.NextBool(6000) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(5);
                WorldGen.PlaceObject(i, j - 1, TileType<ToxicAngelTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<ToxicAngelTile>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.rand.NextBool(10000) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(3);
                WorldGen.PlaceObject(i, j - 1, TileType<ToxicAngelBigTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<ToxicAngelBigTile>(), rand, 0, -1, -1);
            }
        }
    }
}