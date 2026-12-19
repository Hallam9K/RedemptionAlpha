using Terraria;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class ShadestoneWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            AddMapEntry(new Color(10, 12, 17));
        }
        public override bool CanExplode(int i, int j) => false;
    }
}