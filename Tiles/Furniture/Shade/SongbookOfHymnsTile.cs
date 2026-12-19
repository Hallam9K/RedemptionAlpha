using Redemption.Items.Weapons.PostML.Ritualist;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class SongbookOfHymnsTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.addTile(Type);
            RegisterItemDrop(ItemType<SongbookOfHymns>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(122, 115, 112), name);
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .6f;
            g = .3f;
            b = 0f;
        }
        public override bool RightClick(int i, int j)
        {
            Main.LocalPlayer.PickTile(i, j, 100);
            return true;
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<SongbookOfHymns>();
        }
    }
    public class SongbookOfHymnsPlaceable : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Shade/SongbookOfHymnsTile";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<SongbookOfHymnsTile>();
        }
    }
}