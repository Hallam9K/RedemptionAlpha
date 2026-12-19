using Redemption.Dusts.Tiles;
using Redemption.Tiles.Furniture.Lab;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class OvergrownLabPlatingTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            Main.tileMerge[Type][TileType<LabPlatingTileUnsafe>()] = true;
            Main.tileMerge[TileType<LabPlatingTileUnsafe>()][Type] = true;
            Main.tileMerge[Type][TileType<LabPlatingTile>()] = true;
            Main.tileMerge[TileType<LabPlatingTile>()][Type] = true;
            Main.tileMerge[Type][TileType<LabPlatingTileUnsafe2>()] = true;
            Main.tileMerge[TileType<LabPlatingTileUnsafe2>()][Type] = true;
            Main.tileMerge[Type][TileType<OvergrownLabPlatingTile2>()] = true;
            Main.tileMerge[TileType<OvergrownLabPlatingTile2>()][Type] = true;
            DustType = DustType<LabPlatingDust>();
            MinPick = 5000;
            MineResist = 3f;
            HitSound = CustomSounds.MetalHit;
            AddMapEntry(new Color(202, 210, 210));
        }
        public override bool Slope(int i, int j) => false;
        public override bool HasWalkDust()
        {
            return Main.rand.NextBool(3);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            if (!tileAbove.HasTile && WorldGen.genRand.NextBool(15))
            {
                WorldGen.PlaceTile(i, j - 1, TileType<LabShrub>(), mute: true);
                if (tileAbove.HasTile)
                {
                    tileAbove.CopyPaintAndCoating(tile);
                    tileAbove.TileFrameX = (short)(WorldGen.genRand.Next(7) * 18);
                }

                if (Main.netMode == NetmodeID.Server && tileAbove.HasTile)
                {
                    NetMessage.SendTileSquare(-1, i, j - 1);
                }
            }
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(600))
            {
                WorldGen.PlaceObject(i, j - 1, TileType<BabyHiveTile>(), true);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<BabyHiveTile>(), 0, 0, -1, -1);
            }
            if (Main.rand.NextBool(200))
                WorldGen.SpreadGrass(i + Main.rand.Next(-1, 1), j + Main.rand.Next(-1, 1), TileType<LabPlatingTileUnsafe>(), Type, false, Framing.GetTileSafely(i, j).BlockColorAndCoating());
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class OvergrownLabPlatingTile2 : OvergrownLabPlatingTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/OvergrownLabPlatingTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.DisableSmartCursor[Type] = false;
            Main.tileMerge[Type][TileType<OvergrownLabPlatingTile>()] = true;
            Main.tileMerge[TileType<OvergrownLabPlatingTile>()][Type] = true;
            MinPick = 200;
            MineResist = 5f;
        }
        public override void RandomUpdate(int i, int j)
        {
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            if (!tileAbove.HasTile && Main.rand.NextBool(15) && tileAbove.LiquidAmount == 0)
            {
                WorldGen.PlaceObject(i, j - 1, TileType<LabShrub>(), true, Main.rand.Next(7));
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<LabShrub>(), Main.rand.Next(7), 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(600))
            {
                WorldGen.PlaceObject(i, j - 1, TileType<BabyHiveTile>(), true);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<BabyHiveTile>(), 0, 0, -1, -1);
            }
            if (Main.rand.NextBool(200))
                WorldGen.SpreadGrass(i + Main.rand.Next(-1, 1), j + Main.rand.Next(-1, 1), TileType<LabPlatingTileUnsafe2>(), Type, false, Framing.GetTileSafely(i, j).BlockColorAndCoating());
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
}
