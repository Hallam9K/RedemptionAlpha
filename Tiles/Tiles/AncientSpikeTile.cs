using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class AncientSpikeTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            TileID.Sets.DrawsWalls[Type] = true;
            TileID.Sets.TouchDamageBleeding[Type] = true;
            TileID.Sets.TouchDamageImmediate[Type] = 160;
            TileID.Sets.IsSkippedForNPCSpawningGroundTypeCheck[Type] = true;
            DustType = DustID.Lead;
            MinPick = 5000;
            MineResist = 7f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(141, 134, 135));
        }
        public override bool IsTileDangerous(int i, int j, Player player) => true;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class AncientSpikeTileSafe : AncientSpikeTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/AncientSpikeTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            MinPick = 350;
        }
    }
}