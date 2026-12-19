using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class TwistedSilverwoodFenceTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            WallID.Sets.AllowsPlantsToGrow[Type] = true;
            WallID.Sets.AllowsWind[Type] = true;
            Main.wallHouse[Type] = true;
            DustType = DustID.Pearlwood;
            AddMapEntry(new Color(142, 129, 106));
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}