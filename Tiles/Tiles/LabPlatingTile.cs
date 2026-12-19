using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class LabPlatingTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.GemsparkFramingTypes[Type] = Type;
            Main.tileMerge[Type][TileType<LabPlatingTileUnsafe>()] = true;
            Main.tileMerge[TileType<LabPlatingTileUnsafe>()][Type] = true;
            Main.tileMerge[Type][TileType<OvergrownLabPlatingTile>()] = true;
            Main.tileMerge[TileType<OvergrownLabPlatingTile>()][Type] = true;
            Main.tileMerge[Type][TileType<LabPlatingTileUnsafe2>()] = true;
            Main.tileMerge[TileType<LabPlatingTileUnsafe2>()][Type] = true;
            Main.tileMerge[Type][TileType<OvergrownLabPlatingTile2>()] = true;
            Main.tileMerge[TileType<OvergrownLabPlatingTile2>()][Type] = true;
            DustType = DustType<LabPlatingDust>();
            MinPick = 200;
            MineResist = 5f;
            HitSound = CustomSounds.MetalHit;
            AddMapEntry(new Color(202, 210, 210));
        }
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Framing.SelfFrame8Way(i, j, Main.tile[i, j], resetFrame);
            return false;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
}