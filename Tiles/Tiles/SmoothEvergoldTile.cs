using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class SmoothEvergoldTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            TileID.Sets.GemsparkFramingTypes[Type] = Type;
            DustType = DustID.GoldCoin;
            MinPick = 5000;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(230, 230, 50));
        }
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Framing.SelfFrame8Way(i, j, Main.tile[i, j], resetFrame);
            return false;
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
    public class SmoothEvergoldTileSafe : SmoothEvergoldTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/SmoothEvergoldTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            MinPick = 100;
            MineResist = 18f;
        }
    }
}