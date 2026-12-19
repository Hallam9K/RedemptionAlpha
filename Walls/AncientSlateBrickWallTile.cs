using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class AncientSlateBrickWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(40, 30, 40));
        }
        public override bool CanExplode(int i, int j) => false;
        public override void KillWall(int i, int j, ref bool fail) => fail = true;
    }
    public class AncientSlateBrickWallTileSafe : ModWall
    {
        public override string Texture => "Redemption/Walls/AncientSlateBrickWallTile";
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(40, 30, 40));
        }
        public override bool CanExplode(int i, int j) => false;
    }
}