using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class AncientSlatePillarWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(60, 50, 60));
        }
        public override bool CanExplode(int i, int j) => false;
        public override void KillWall(int i, int j, ref bool fail) => fail = true;
    }
    public class AncientSlatePillarWallTileSafe : ModWall
    {
        public override string Texture => "Redemption/Walls/AncientSlatePillarWallTile";
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(60, 50, 60));
        }
        public override bool CanExplode(int i, int j) => false;
    }
}