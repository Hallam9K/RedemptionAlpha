using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class KeepAncientSlabTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            Main.tileLargeFrames[Type] = 1;
            DustType = DustType<SlateDust>();
            MinPick = 5000;
            MineResist = 18f;
            HitSound = CustomSounds.BrickHit;
            AddMapEntry(new Color(72, 70, 71));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class KeepAncientSlabTileSafe : KeepAncientSlabTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/KeepAncientSlabTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            MinPick = 350;
        }
    }
}