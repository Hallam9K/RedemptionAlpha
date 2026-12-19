using Humanizer;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Shade;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class ShadesteelLever2Tile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.Lever, 0));
            TileObjectData.addTile(Type);
            DustType = DustType<ShadesteelDust>();
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(110, 111, 135), name);
            RegisterItemDrop(ItemType<ShadesteelLever2>());
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<ShadesteelLever2>();
            player.cursorItemIconText = string.Empty;

            int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 2;
            if (SubworldSystem.IsActive<SoullessSub>() && Main.tile[left, top].TileFrameX < 108 && Main.tile[left, top].TileFrameX != 36)
            {
                int[] specialX = new int[] { 842 + SoullessArea.Offset.X, 794 + SoullessArea.Offset.X, 788 + SoullessArea.Offset.X, 760 + SoullessArea.Offset.X, 848 + SoullessArea.Offset.X, 806 + SoullessArea.Offset.X };
                int[] specialY = new int[] { 1619 + SoullessArea.Offset.Y, 1649 + SoullessArea.Offset.Y, 1664 + SoullessArea.Offset.Y, 1653 + SoullessArea.Offset.Y, 1639 + SoullessArea.Offset.X, 1580 + SoullessArea.Offset.Y };

                if (left == 797 + SoullessArea.Offset.X && top == 1560 + SoullessArea.Offset.Y)
                {
                    player.cursorItemIconID = -1;
                    player.cursorItemIconText = Language.GetTextValue("Mods.Redemption.Tiles.ShadesteelLever2Tile.HoverText1");
                }
                else if (specialX.Contains(left) && specialY.Contains(top))
                {
                    player.cursorItemIconID = -1;
                    player.cursorItemIconText = Language.GetTextValue("Mods.Redemption.Tiles.ShadesteelLever2Tile.HoverText2");
                }
            }
        }

        public override bool CanExplode(int i, int j) => false;
        public override bool RightClick(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Mech, new Vector2(i * 16, j * 16));
            int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 2;

            if (SubworldSystem.IsActive<SoullessSub>() && Main.tile[left, top].TileFrameX < 108 && Main.tile[left, top].TileFrameX != 36)
            {
                int[] specialX = new int[] { 842 + SoullessArea.Offset.X, 794 + SoullessArea.Offset.X, 788 + SoullessArea.Offset.X, 760 + SoullessArea.Offset.X, 848 + SoullessArea.Offset.X };
                int[] specialY = new int[] { 1619 + SoullessArea.Offset.Y, 1649 + SoullessArea.Offset.Y, 1664 + SoullessArea.Offset.Y, 1653 + SoullessArea.Offset.Y, 1639 + SoullessArea.Offset.X };

                if (left == 806 + SoullessArea.Offset.X && top == 1580 + SoullessArea.Offset.Y)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise3") { Pitch = -.4f }, new Vector2(i * 16, j * 16));
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 30;
                    Main.LocalPlayer.RedemptionScreen().Rumble(180, 2);
                }
                else if (specialX.Contains(left) && specialY.Contains(top))
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise3") { Pitch = -.2f, PitchVariance = .1f }, new Vector2(i * 16, j * 16));
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
                    Main.LocalPlayer.RedemptionScreen().Rumble(120, 1);
                }
            }

            Wiring.TripWire(left, top, 2, 2);
            for (int x = left; x < left + 2; x++)
            {
                for (int y = top; y < top + 2; y++)
                {
                    if (Main.tile[x, y].TileFrameX == 36 || Main.tile[x, y].TileFrameX == 54 || Main.tile[x, y].TileFrameX >= 108)
                        Main.tile[x, y].TileFrameX -= 36;
                    else
                        Main.tile[x, y].TileFrameX += 36;
                }
            }
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendTileSquare(-1, left, top, 2, 2);

            return true;
        }
    }
}