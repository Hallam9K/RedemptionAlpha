using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class KeepAncientSlabWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            Main.wallLargeFrames[Type] = 1;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(40, 30, 40));
        }
        public override bool CanExplode(int i, int j) => false;
        public override void KillWall(int i, int j, ref bool fail) => fail = true;
    }
    public class KeepAncientSlabWallTileSafe : ModWall
    {
        public override string Texture => "Redemption/Walls/KeepAncientSlabWallTile";
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            Main.wallLargeFrames[Type] = 1;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(40, 30, 40));
        }
        public override bool CanExplode(int i, int j) => false;
    }
}