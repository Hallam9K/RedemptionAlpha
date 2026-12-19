using Redemption.Items.Armor.Vanity;
using Redemption.Items.Quest;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Melee;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class CogworkRemainsTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.HasOutlines[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 20 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = -2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustID.Web;
            MinPick = 500;
            MineResist = 8f;
            AddMapEntry(new Color(138, 123, 116));
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            if (Main.tile[i, j].TileFrameX < 54)
                player.cursorItemIconID = ItemType<ClockworkSword>();
            else
                player.cursorItemIconID = -1;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            return Main.tile[i, j].TileFrameX < 54;
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<ClockworkSword>());
                for (int x = left; x < left + 3; x++)
                {
                    for (int y = top; y < top + 3; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 54)
                            Main.tile[x, y].TileFrameX += 54;
                    }
                }
                return true;
            }
            return false;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            if (frameX < 54)
            {
                Player player = Main.LocalPlayer;
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<ClockworkSword>());
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class CogworkRemains : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/CogworkRemains";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<CogworkRemainsTile>();
        }
    }
}