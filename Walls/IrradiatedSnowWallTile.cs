using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class IrradiatedSnowWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            WallID.Sets.Conversion.Snow[Type] = true;
            DustType = DustID.Ash;
            AddMapEntry(new Color(100, 109, 100));
        }
        public override void Convert(int i, int j, int conversionType)
        {
            if (conversionType == GetInstance<WastelandSolutionConversion>().Type)
                return;
            WorldGen.ConvertWall(i, j, WallID.SnowWallUnsafe);
        }
    }
    public class IrradiatedSnowWallTileSafe : ModWall
    {
        public override string Texture => "Redemption/Walls/IrradiatedSnowWallTile";
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            WallID.Sets.Conversion.Snow[Type] = true;
            DustType = DustID.Ash;
            AddMapEntry(new Color(100, 109, 100));
        }
        public override void Convert(int i, int j, int conversionType)
        {
            if (conversionType == GetInstance<WastelandSolutionConversion>().Type)
                return;
            WorldGen.ConvertWall(i, j, WallID.SnowWallEcho);
        }
    }
}