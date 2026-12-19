using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Items.Usable;
using Redemption.Textures;
using ReLogic.Content;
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
    public class SpectralOilTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide | AnchorType.Table, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(203, 255, 255));
            DustType = DustID.DungeonSpirit;
            HitSound = SoundID.Shatter;
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (!player.HasItemInAnyInventory(ItemType<SpectralOil>()))
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<SpectralOil>());

            Main.LocalPlayer.PickTile(i, j, 100);
            return true;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail)
                return;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                SoullessArea.spectralOilCount++;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }

            float nearestPlayerDist = 4815162342f;
            int nearestPlayer = -1;

            foreach (Player player in Main.ActivePlayers)
            {
                if (!(player.Distance(new Vector2(i, j) * 16) < nearestPlayerDist))
                    continue;

                nearestPlayer = player.whoAmI;
            }

            if (nearestPlayer >= 0)
            {
                Player player = Main.player[nearestPlayer];
                SoundEngine.PlaySound(SoundID.Shimmer1, player.position);

                AdvancedPopupRequest oilText = new();
                oilText.Text = "+1 " + Language.GetTextValue("Mods.Redemption.Items.SpectralOil.OilName");
                oilText.DurationInFrames = 60;
                oilText.Color = Color.Cyan;
                oilText.Velocity = new Vector2(0, -3);
                PopupText.NewText(oilText, player.Top);
            }
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<SpectralOil>();
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.3f;
            g = 0.5f;
            b = 0.5f;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Asset<Texture2D> flare = CommonTextures.WhiteFlare;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = flare.Size() / 2;
            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                spriteBatch.Draw(flare.Value, new Vector2(((i + .5f) * 16) - (int)Main.screenPosition.X, ((j + .5f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.Cyan.WithAlpha(0), Main.GlobalTimeWrappedHourly, origin, .5f, 0, 1f);
                spriteBatch.Draw(flare.Value, new Vector2(((i + .5f) * 16) - (int)Main.screenPosition.X, ((j + .5f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.LightBlue.WithAlpha(0), -Main.GlobalTimeWrappedHourly, origin, .6f, 0, 1f);
            }
            return true;
        }
    }
}