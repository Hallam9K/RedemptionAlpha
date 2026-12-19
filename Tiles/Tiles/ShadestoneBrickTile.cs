using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class ShadestoneBrickTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            DustType = DustType<ShadestoneDust>();
            MinPick = 5000;
            MineResist = 18f;
            HitSound = CustomSounds.BrickHit;
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Shadestone Brick");
            AddMapEntry(new Color(59, 61, 87));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class ShadestoneBrickTileSafe : ShadestoneBrickTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/ShadestoneBrickTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.DisableSmartCursor[Type] = false;
            MinPick = 350;
        }
    }
}