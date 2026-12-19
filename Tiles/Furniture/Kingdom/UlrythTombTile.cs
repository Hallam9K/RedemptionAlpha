using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items.Quest;
using Redemption.Items.Tools.PostML;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class UlrythTombTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            MinPick = 5000;
        }
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CreateDust(int i, int j, ref int type) => false;

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => Main.tile[i, j].TileFrameX < 72 && Main.LocalPlayer.HasItem(ItemType<RubyWaltz>());
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            if (Main.tile[left, top].TileFrameX == 0 && player.HasItem(ItemType<RubyWaltz>()))
            {
                player.noThrow = 2;
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = ItemType<RubyWaltz>();
            }
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (!(Main.tile[i, j].TileFrameX is 54 or 126) || Main.tile[i, j].TileFrameY != 36)
                return;

            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            Asset<Texture2D> spear = TextureAssets.Item[ItemType<UlrythsSpearhead>()];
            Asset<Texture2D> sword = TextureAssets.Item[ItemType<RubyWaltz>()];
            Vector2 origin = spear.Size() / 2;
            Vector2 origin2 = sword.Size() / 2;

            Vector2 spearPos = new Vector2((i * 16) - 16 - (int)Main.screenPosition.X, (j * 16) - 6 - (int)Main.screenPosition.Y) + zero;
            Vector2 swordPos = new Vector2((i * 16) - 16 - (int)Main.screenPosition.X, (j * 16) - 12 - (int)Main.screenPosition.Y) + zero;

            Color color = Lighting.GetColor(new Vector2((i * 16) - 32, (j * 16) + 28).ToTileCoordinates(), Color.White);

            spriteBatch.Draw(spear.Value, spearPos, null, color, MathHelper.PiOver4, origin, 1f, 0, 1f);
            if (Main.tile[i, j].TileFrameX is 126)
                spriteBatch.Draw(sword.Value, swordPos, null, color, -MathHelper.PiOver2 - MathHelper.PiOver4, origin2, 1f, 0, 1f);
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            if (Main.tile[left, top].TileFrameX == 0 && player.ConsumeItem(ItemType<RubyWaltz>()))
            {
                SoundEngine.PlaySound(SoundID.Grab);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    KingdomArea.murotanQuest = true;
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendData(MessageID.WorldData);
                }
                for (int x = left; x < left + 4; x++)
                {
                    for (int y = top; y < top + 3; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 72)
                            Main.tile[x, y].TileFrameX += 72;
                    }
                }
                return true;
            }
            return false;
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (Main.LocalPlayer.HeldItem.type == ItemType<NanoAxe2>())
                return true;
            return false;
        }
    }
    public class UlrythTomb : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/UlrythTomb";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<UlrythTombTile>();
        }
    }
}