using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class AncientAlloyFenceTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            WallID.Sets.AllowsPlantsToGrow[Type] = true;
            WallID.Sets.AllowsWind[Type] = true;
            Main.wallHouse[Type] = true;
            DustType = DustID.Lead;
            HitSound = CustomSounds.MetalHit;
            AddMapEntry(new Color(70, 66, 68));
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}