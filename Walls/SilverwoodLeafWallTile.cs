using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class SilverwoodLeafWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            WallID.Sets.AllowsPlantsToGrow[Type] = true;
            Main.wallHouse[Type] = false;
            AddMapEntry(new Color(98, 67, 9));
            HitSound = SoundID.Grass;
        }
    }
}