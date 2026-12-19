using Redemption.Dusts.Tiles;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class LabPlatingTileUnsafe : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.GemsparkFramingTypes[Type] = Type;
            Main.tileMerge[Type][TileType<OvergrownLabPlatingTile>()] = true;
            Main.tileMerge[TileType<OvergrownLabPlatingTile>()][Type] = true;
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
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Framing.SelfFrame8Way(i, j, Main.tile[i, j], resetFrame);
            return false;
        }
        public override void RandomUpdate(int i, int j)
        {
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(600))
            {
                WorldGen.PlaceObject(i, j - 1, TileType<BabyHiveTile>(), true);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<BabyHiveTile>(), 0, 0, -1, -1);
            }
        }
        public override bool Slope(int i, int j) => false;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class LabPlatingTileUnsafe2 : LabPlatingTileUnsafe
    {
        public override string Texture => "Redemption/Tiles/Tiles/LabPlatingTileUnsafe";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.DisableSmartCursor[Type] = false;
            Main.tileMerge[Type][TileType<LabPlatingTileUnsafe>()] = true;
            Main.tileMerge[TileType<LabPlatingTileUnsafe>()][Type] = true;
            MinPick = 200;
            MineResist = 5f;
        }
    }
}
