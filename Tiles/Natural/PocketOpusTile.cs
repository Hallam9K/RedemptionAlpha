using Redemption.Items.Weapons.PreHM.Magic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public class PocketOpusTile : ModTile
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
            RegisterItemDrop(ItemType<PocketOpus>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(44, 100, 167), name);
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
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
            player.cursorItemIconID = ItemType<PocketOpus>();
        }
    }
    public class PocketOpusPlaceable : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Natural/PocketOpusTile";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<PocketOpusTile>();
        }
    }
}