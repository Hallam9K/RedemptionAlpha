using Redemption.CrossMod;
using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Tiles.Ores
{
    public class AncientSlateAmethystTile : ModTile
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
            TileID.Sets.Ore[Type] = true;
            DustType = DustType<SlateDust>();
            RegisterItemDrop(ItemID.Amethyst);
            MinPick = 350;
            MineResist = 11f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(100, 67, 109), Language.GetText("ItemName.Amethyst"));

            ThoriumHelper.AddGemStoneTileID(Type);
        }
        public override bool CanDrop(int i, int j) => Main.rand.NextBool(2);
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
}