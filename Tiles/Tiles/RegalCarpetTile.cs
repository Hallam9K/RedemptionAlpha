using Terraria;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class RegalCarpetTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            AddMapEntry(new Color(62, 66, 68));
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
    }
    public class RegalCarpetGreenTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            AddMapEntry(new Color(33, 141, 112));
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
    }
    public class RegalCarpetBlueTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            AddMapEntry(new Color(20, 68, 145));
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
    }
}