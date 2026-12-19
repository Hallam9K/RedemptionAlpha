using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class GildedSlateBrickTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 5000;
            MineResist = 18f;
            HitSound = CustomSounds.BrickHit;
            AddMapEntry(new Color(201, 96, 28));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class GildedSlateBrickTileSafe : GildedSlateBrickTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/GildedSlateBrickTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            MinPick = 350;
        }
    }
}