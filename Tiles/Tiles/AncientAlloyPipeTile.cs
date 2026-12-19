using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    [LegacyName("AlloyPipeTile")]
    public class AncientAlloyPipeTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            TileID.Sets.DrawsWalls[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 350;
            MineResist = 11f;
            HitSound = CustomSounds.MetalHit;
            AddMapEntry(new Color(105, 97, 102));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
}