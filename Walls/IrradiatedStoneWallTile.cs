using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class IrradiatedStoneWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            WallID.Sets.Conversion.Stone[Type] = true;
            DustType = DustID.Ash;
            AddMapEntry(new Color(47, 47, 47));
        }
    }
}