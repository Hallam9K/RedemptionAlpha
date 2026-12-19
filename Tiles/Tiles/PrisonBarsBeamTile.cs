using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class PrisonBarsBeamTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileLighted[Type] = false;
            Main.tileBlockLight[Type] = false;
            TileID.Sets.IsBeam[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            Main.tileMerge[Type][TileType<ShadestoneTile>()] = true;
            Main.tileMerge[Type][TileType<ShadestoneBrickTile>()] = true;
            Main.tileMerge[Type][TileType<ShadestoneMossyTile>()] = true;
            Main.tileMerge[Type][TileType<ShadestoneBrickMossyTile>()] = true;
            DustType = DustType<ShadestoneDust>();
            MinPick = 5000;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(83, 87, 123));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
}