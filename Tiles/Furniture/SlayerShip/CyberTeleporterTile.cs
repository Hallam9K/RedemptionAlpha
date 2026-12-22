using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Dusts.Tiles;
using Redemption.Items;
using Redemption.Items.Placeable.Furniture.SlayerShip;
using Redemption.Items.Quest.KingSlayer;
using Redemption.Items.Usable;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.UI;

namespace Redemption.Tiles.Furniture.SlayerShip
{
    public class CyberTeleporterTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.StyleHorizontal = false;
            TileObjectData.addTile(Type);
            MinPick = 300;
            MineResist = 8f;
            RegisterItemDrop(ItemType<CyberTeleporter>());

            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Cyber Teleporter");
            AddMapEntry(new Color(0, 160, 170), name);
            DustType = DustType<LabPlatingDust>();
        }

        static bool Repaired(int i, int j) => Framing.GetTileSafely(i, j).TileFrameY >= 36;

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => Repaired(i, j) || Main.LocalPlayer.HasItem(ItemType<TeleporterDrive>());
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            if (Repaired(i, j))
            {
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = ItemType<HintIcon>();
            }
            else
            {
                if (player.HasItem(ItemType<TeleporterDrive>()))
                {
                    player.cursorItemIconEnabled = true;
                    player.cursorItemIconID = ItemType<TeleporterDrive>();
                }
                else
                {
                    player.cursorItemIconEnabled = false;
                    player.cursorItemIconID = ItemID.None;
                }
            }
        }
        public override bool RightClick(int i, int j)
        {
            if (Repaired(i, j))
            {
                if (!Main.dedServ)
                    IngameFancyUI.OpenUIState(RedeSystem.Instance.CyberTeleporterUIElement);

                return true;
            }
            if (Main.LocalPlayer.ConsumeItem(ItemType<TeleporterDrive>()))
            {
                SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.5f));

                int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
                int top = j - Main.tile[i, j].TileFrameY / 18 % 2;

                for (int x = left; x < left + 3; x++)
                {
                    for (int y = top; y < top + 2; y++)
                    {
                        if (Main.tile[x, y].TileFrameY < 36)
                            Main.tile[x, y].TileFrameY += 36;
                    }
                }
                return true;
            }
            return false;

        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            if (Repaired(i, j))
            {
                r = 0.6f;
                g = 0.6f;
                b = 1f;
            }
            else
                r = g = b = 0;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            if (Repaired(i, j))
            {
                Texture2D beam = Request<Texture2D>("Redemption/Textures/WhiteLightBeam").Value;
                Rectangle rect = new(0, 0, beam.Width, beam.Height);
                if (tile.TileFrameX == 0 && tile.TileFrameY == 0)
                {
                    spriteBatch.End();
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
                    Main.spriteBatch.Draw(beam, new Vector2(((i + 4f) * 16 - 6) - (int)Main.screenPosition.X, ((j + 3) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(0, 239, 170) * .7f, new Color(191, 252, 219), new Color(0, 239, 170) * .7f), MathHelper.Pi, Vector2.Zero, .3f, SpriteEffects.None, 1f);
                    spriteBatch.End();
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
                }
            }

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(Request<Texture2D>(Texture + "_Glow").Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Repaired(i, j) ? RedeColor.COLOR_GLOWPULSE : Color.Black, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }
}