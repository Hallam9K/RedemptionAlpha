using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Items.Placeable.Furniture.Bastion;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class BastionPylonBrokenTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 3);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            MinPick = 330;
            MineResist = 5f;

            LocalizedText pylonName = CreateMapEntryName();
            AddMapEntry(Color.OrangeRed, pylonName);
            RegisterItemDrop(ItemType<BastionPylon>());
        }
        public override bool CreateDust(int i, int j, ref int type) => false;

        private static bool HasRepairMaterials() => Main.LocalPlayer.CountItem(ItemID.HellstoneBar) >= 30;

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j)
        {
            Main.LocalPlayer.cursorItemIconEnabled = true;
            Main.LocalPlayer.cursorItemIconID = -1;
            Main.LocalPlayer.cursorItemIconText = Language.GetTextValue("Mods.Redemption.Tiles.HellstoneBallistaTile.Repair");
        }

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 4;
            if (Main.tile[left, top].TileFrameX == 0 && HasRepairMaterials())
            {
                for (int h = 0; h < 30; h++)
                    player.ConsumeItem(ItemID.HellstoneBar);

                SoundEngine.PlaySound(SoundID.Grab);
                SoundEngine.PlaySound(SoundID.Item37);
                for (int x = left; x < left + 3; x++)
                {
                    for (int y = top; y < top + 4; y++)
                    {
                        int d = Dust.NewDust(new Vector2(x * 16, y * 16), 16, 16, DustID.Torch, 0f, -1, 0, default, 2f);
                        Main.dust[d].velocity.Y -= 2f;
                        Main.dust[d].noGravity = true;

                        Main.tile[x, y].ClearTile();
                    }
                }
                WorldGen.PlaceObject(left + 1, top + 3, TileType<BastionPylonTile>());
                BastionPylonTileEntity moddedPylon = GetInstance<BastionPylonTileEntity>();
                moddedPylon.Hook_AfterPlacement(left + 1, top + 3, TileType<BastionPylonTile>(), 0, 0, 0);
                return true;
            }
            return false;
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Asset<Texture2D> glow = CommonTextures.WhiteGlow;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = glow.Size() / 2;
            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                spriteBatch.Draw(glow.Value, new Vector2(((i + 1.5f) * 16) - (int)Main.screenPosition.X, ((j + 3f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.DarkRed.WithAlpha(0) * .3f, 0, origin, .5f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) / 20f, 0, 1f);
                spriteBatch.Draw(glow.Value, new Vector2(((i + 1.5f) * 16) - (int)Main.screenPosition.X, ((j + 3f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.OrangeRed.WithAlpha(0) * .3f, 0, origin, .4f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f) / 18f, 0, 1f);
            }
            return true;
        }
    }
}