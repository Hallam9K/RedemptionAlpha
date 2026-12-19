using Redemption.CrossMod;
using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Tiles.Ores
{
    public class AncientSlateGemTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 975;
            Main.tileBrick[Type] = true;
            Main.tileOreFinderPriority[Type] = 1000;
            TileID.Sets.Ore[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 350;
            MineResist = 11f;
            HitSound = SoundID.Tink;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(232, 177, 18), name);
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
}