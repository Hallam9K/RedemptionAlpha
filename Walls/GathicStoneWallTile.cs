using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class GathicStoneWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(49, 43, 39));
        }
    }
    public class GathicStoneWallTileSafe : ModWall
    {
        public override string Texture => "Redemption/Walls/GathicStoneWallTile";
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(49, 43, 39));
        }
    }
}