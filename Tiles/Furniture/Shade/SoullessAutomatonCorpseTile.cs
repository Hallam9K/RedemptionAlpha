using Redemption.Items.Accessories.PostML;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class SoullessAutomatonCorpseTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.HasOutlines[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 3);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustID.Lead;
            MinPick = 5000;
            MineResist = 30f;
            HitSound = SoundID.Tink;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(73, 77, 112), name);
        }
        public override void MouseOver(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 4;
            if (Main.tile[left, top].TileFrameX != 0)
                return;
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<ShadowGlare>();
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 4;
            return Main.tile[left, top].TileFrameX == 0;
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 4;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                SoundEngine.PlaySound(SoundID.Tink, new Vector2(i, j) * 16);
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<ShadowGlare>());
                for (int x = left; x < left + 4; x++)
                {
                    for (int y = top; y < top + 4; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 72)
                            Main.tile[x, y].TileFrameX += 72;
                    }
                }
                return true;
            }
            return false;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            if (frameX < 72)
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 4 * 16, 4 * 16, ItemType<ShadowGlare>());
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class SoullessAutomatonCorpse : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/SoullessAutomatonCorpse";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<SoullessAutomatonCorpseTile>();
        }
    }
}