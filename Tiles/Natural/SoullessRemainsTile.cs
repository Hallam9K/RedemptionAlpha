using Humanizer;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Items;
using Redemption.Items.Usable;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public class SoullessRemainsTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileLighted[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 0);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustType<VoidFlame>();
            MinPick = 200;
            MineResist = 6f;
            HitSound = SoundID.NPCHit48;
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Soulless Remains");
            AddMapEntry(new Color(210, 200, 191), name);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .1f;
            g = .1f;
            b = .1f;
        }
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 1;
            return Main.tile[left, top].TileFrameX != 0;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => Main.tile[i, j].TileFrameX < 54;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 1;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                player.noThrow = 2;
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = ItemType<HintIcon>();
            }
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 1;
            if (Main.tile[left, top].TileFrameX != 0)
                return true;

            Texture2D flare = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Rectangle rect = new(0, 0, flare.Width, flare.Height);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = flare.Size() / 2;
            if (Main.tile[i, j].TileFrameX == 0)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

                spriteBatch.Draw(flare, new Vector2(((i + 1.3f) * 16) - (int)Main.screenPosition.X, ((j + 0.5f) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), RedeColor.COLOR_GLOWPULSE, Main.GlobalTimeWrappedHourly, origin, 1.3f, SpriteEffects.None, 1f);
                spriteBatch.Draw(flare, new Vector2(((i + 1.3f) * 16) - (int)Main.screenPosition.X, ((j + 0.5f) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), RedeColor.COLOR_GLOWPULSE, -Main.GlobalTimeWrappedHourly, origin, 1.3f, SpriteEffects.None, 1f);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            }
            return true;
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 1;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                if (!player.HasItemInAnyInventory(ItemType<PrisonKeyring>()))
                    player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<PrisonKeyring>());
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<PrisonGateKey>());

                AdvancedPopupRequest oilText = new();
                oilText.Text = "+1 " + Lang.GetItemName(ItemType<PrisonGateKey>());
                oilText.DurationInFrames = 60;
                oilText.Color = Colors.RarityBlue;
                oilText.Velocity = new Vector2(0, -3);
                PopupText.NewText(oilText, player.Top);
            }

            for (int x = left; x < left + 3; x++)
            {
                for (int y = top; y < top + 1; y++)
                {
                    if (Main.tile[x, y].TileFrameX < 54)
                        Main.tile[x, y].TileFrameX += 54;
                }
            }
            if (Main.tile[left, top].TileFrameX == 0)
                return true;
            return false;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            if (frameX < 54)
            {
                Player player = Main.LocalPlayer;
                if (!player.HasItemInAnyInventory(ItemType<PrisonKeyring>()))
                    player.QuickSpawnItem(new EntitySource_TileBreak(i, j), ItemType<PrisonKeyring>());
                player.QuickSpawnItem(new EntitySource_TileBreak(i, j), ItemType<PrisonGateKey>());

                AdvancedPopupRequest oilText = new();
                oilText.Text = "+1 " + Lang.GetItemName(ItemType<PrisonGateKey>());
                oilText.DurationInFrames = 60;
                oilText.Color = Colors.RarityBlue;
                oilText.Velocity = new Vector2(0, -3);
                PopupText.NewText(oilText, player.Top);
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class SoullessRemainsTile2 : SoullessRemainsTile
    {
        public override string Texture => "Redemption/Tiles/Natural/SoullessRemainsTile";
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 1;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                if (!player.HasItemInAnyInventory(ItemType<PrisonKeyring>()))
                    player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<PrisonKeyring>());
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<PrisonGateKey2>());

                AdvancedPopupRequest oilText = new();
                oilText.Text = "+1 " + Lang.GetItemName(ItemType<PrisonGateKey2>());
                oilText.DurationInFrames = 60;
                oilText.Color = Colors.RarityBlue;
                oilText.Velocity = new Vector2(0, -3);
                PopupText.NewText(oilText, player.Top);
            }

            for (int x = left; x < left + 3; x++)
            {
                for (int y = top; y < top + 1; y++)
                {
                    if (Main.tile[x, y].TileFrameX < 54)
                        Main.tile[x, y].TileFrameX += 54;
                }
            }
            if (Main.tile[left, top].TileFrameX == 0)
                return true;
            return false;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 1;
            if (Main.tile[left, top].TileFrameX < 54)
            {
                Player player = Main.LocalPlayer;
                if (!player.HasItemInAnyInventory(ItemType<PrisonKeyring>()))
                    player.QuickSpawnItem(new EntitySource_TileBreak(i, j), ItemType<PrisonKeyring>());
                player.QuickSpawnItem(new EntitySource_TileBreak(i, j), ItemType<PrisonGateKey2>());

                AdvancedPopupRequest oilText = new();
                oilText.Text = "+1 " + Lang.GetItemName(ItemType<PrisonGateKey2>());
                oilText.DurationInFrames = 60;
                oilText.Color = Colors.RarityBlue;
                oilText.Velocity = new Vector2(0, -3);
                PopupText.NewText(oilText, player.Top);
            }
        }
    }
    public class SoullessRemains : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/SoullessRemains";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<SoullessRemainsTile>();
        }
    }
    public class SoullessRemains2 : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/SoullessRemains";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<SoullessRemainsTile2>();
        }
    }
}