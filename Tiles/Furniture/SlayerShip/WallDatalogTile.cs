using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Lore;
using Redemption.UI;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.SlayerShip
{
    public class WallDatalogTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            DustType = DustID.Electric;
            MinPick = 200;
            MineResist = 7f;
            AddMapEntry(new Color(0, 242, 170));
            RegisterItemDrop(ItemType<WallDatalog>(), 0);
            RegisterItemDrop(ItemType<WallDatalog2>(), 1);
            RegisterItemDrop(ItemType<WallDatalog3>(), 2);
            RegisterItemDrop(ItemType<WallDatalog4>(), 3);
            RegisterItemDrop(ItemType<WallDatalog5>(), 4);
            RegisterItemDrop(ItemType<WallDatalog6>(), 5);
            RegisterItemDrop(ItemType<WallDatalog7>(), 6);
            RegisterItemDrop(ItemType<WallDatalog8>(), 7);
            RegisterItemDrop(ItemType<WallDatalog9>(), 8);
            RegisterItemDrop(ItemType<WallDatalog10>(), 9);
            RegisterItemDrop(ItemType<WallDatalog11>(), 10);
            RegisterItemDrop(ItemType<WallDatalog12>(), 11);
            RegisterItemDrop(ItemType<WallDatalog13>(), 12);
            RegisterItemDrop(ItemType<WallDatalog14>(), 13);
            RegisterItemDrop(ItemType<WallDatalog15>(), 14);
            RegisterItemDrop(ItemType<WallDatalog16>(), 15);
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<WallDatalog>();
        }
        public override bool RightClick(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.MenuOpen);
            if (!Main.dedServ)
            {
                Tile tile = Main.tile[i, j];
                switch (tile.TileFrameX / 36)
                {
                    case 0:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog1"));
                        break;
                    case 1:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog2"));
                        break;
                    case 2:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog3"));
                        break;
                    case 3:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog4"));
                        break;
                    case 4:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog5"));
                        break;
                    case 5:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog6"));
                        break;
                    case 6:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog7"));
                        break;
                    case 7:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog8"));
                        break;
                    case 8:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog9"));
                        break;
                    case 9:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog10"));
                        break;
                    case 10:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog11"));
                        break;
                    case 11:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog12"));
                        break;
                    case 12:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog13"));
                        break;
                    case 13:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog14"));
                        break;
                    case 14:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog15"));
                        break;
                    case 15:
                        DatalogUIState.DisplayDatalogText(Language.GetTextValue("Mods.Redemption.UI.KS3WallDatalog.Datalog16"));
                        break;
                }
            }
            return true;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.5f;
            g = 0.5f;
            b = 0.8f;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(Request<Texture2D>(Texture + "_Glow").Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), RedeColor.COLOR_GLOWPULSE, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }
}
