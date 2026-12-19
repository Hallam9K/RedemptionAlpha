using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class GathicStoneBrickWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(49, 43, 39));
        }
    }
    public class GathicStoneBrickWallTileSafe : ModWall
    {
        public override string Texture => "Redemption/Walls/GathicStoneBrickWallTile";
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(49, 43, 39));
        }
    }
}