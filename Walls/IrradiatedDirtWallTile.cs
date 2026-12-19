using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class IrradiatedDirtWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            WallID.Sets.Conversion.Dirt[Type] = true;
            DustType = DustID.Ash;
            AddMapEntry(new Color(69, 58, 52));
        }
        public override void Convert(int i, int j, int conversionType)
        {
            if (conversionType == GetInstance<WastelandSolutionConversion>().Type)
                return;
            WorldGen.ConvertWall(i, j, WallID.DirtUnsafe);
        }
    }
    public class IrradiatedDirtWallTileSafe : ModWall
    {
        public override string Texture => "Redemption/Walls/IrradiatedDirtWallTile";
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            WallID.Sets.Conversion.Dirt[Type] = true;
            DustType = DustID.Ash;
            AddMapEntry(new Color(69, 58, 52));
        }
        public override void Convert(int i, int j, int conversionType)
        {
            if (conversionType == GetInstance<WastelandSolutionConversion>().Type)
                return;
            WorldGen.ConvertWall(i, j, WallID.Dirt);
        }
    }
}