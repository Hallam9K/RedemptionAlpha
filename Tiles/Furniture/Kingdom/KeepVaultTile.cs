using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items;
using Redemption.Items.Tools.PostML;
using Redemption.NPCs.Kingdom.Alrok;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class KeepVaultTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 14;
            TileObjectData.newTile.Height = 14;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(6, 13);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(141, 134, 135), name);
            MinPick = 5000;
            MineResist = 30f;
            HitSound = SoundID.Tink;
            DustType = DustType<SlateDust>();
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (RedeBossDowned.downedFool && RedeWorld.GetAlignment() >= 0)
            {
                int left = i - Main.tile[i, j].TileFrameX / 16 % 14;
                int top = j - Main.tile[i, j].TileFrameY / 16 % 14;
                WorldGen.KillTile(i, j, noItem: true);
                WorldGen.PlaceObject(left + 6, top + 13, TileType<KeepVaultOpenedTile>(), true);
                NetMessage.SendObjectPlacement(-1, left + 6, top + 13, TileType<KeepVaultOpenedTile>(), 0, 0, -1, -1);
                NetMessage.SendTileSquare(-1, left, top + 1, 2);
            }
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CanExplode(int i, int j) => false;
    }
    public class KeepVaultOpenedTile : ModTile
    {
        private Asset<Texture2D> doorTexture;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 14;
            TileObjectData.newTile.Height = 14;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(6, 13);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(141, 134, 135), name);
            MinPick = 5000;
            MineResist = 30f;
            HitSound = SoundID.Tink;
            DustType = DustType<SlateDust>();
            if (!Main.dedServ)
                doorTexture = Request<Texture2D>(Texture + "_Door");
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        private readonly Point[] points = { new(159 + SoullessArea.Offset.X, 513 + SoullessArea.Offset.Y), new(159 + SoullessArea.Offset.X, 460 + SoullessArea.Offset.Y) };
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 14;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 14;

            Player player = Main.LocalPlayer;
            Point pos = new(left + 6, top + 13);
            int index = -1;
            for (int p = 0; p < points.Length; p++)
            {
                if (pos == points[p])
                {
                    index = p;
                    break;
                }
            }
            if (index == -1)
                return false;
            Vector2 playerPos = player.position;
            switch (index)
            {
                case 0:
                    playerPos = new Vector2(159 + SoullessArea.Offset.X, 458.5f + SoullessArea.Offset.Y) * 16;
                    break;
                case 1:
                    playerPos = new Vector2(159 + SoullessArea.Offset.X, 511.5f + SoullessArea.Offset.Y) * 16;
                    break;
            }
            if (Main.netMode != NetmodeID.MultiplayerClient)
                player.GetModPlayer<PlayerTransition>().ActivatePosTransition(playerPos);
            return true;
        }

        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (Main.tile[i, j].TileFrameX != 208 || Main.tile[i, j].TileFrameY != 0)
                return;

            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            Vector2 drawPos = new Vector2((i - 17f) * 16, (j + 9f) * 16 + 2) - Main.screenPosition + zero;
            Vector2 origin = doorTexture.Size() / 2;
            int horizontalSlices = (int)MathF.Ceiling(doorTexture.Value.Width / 16f);
            int verticalSlices = (int)MathF.Ceiling(doorTexture.Value.Height / 16f);
            for (int x = 0; x < horizontalSlices; x++)
            {
                for (int y = 0; y < verticalSlices; y++)
                {
                    Rectangle slicedFrame = new(x * 16, y * 16, 16, 16);
                    if ((x + 1) * 16 > doorTexture.Value.Width)
                        slicedFrame.Width = doorTexture.Value.Width % 16;
                    if ((y + 1) * 16 > doorTexture.Value.Height)
                        slicedFrame.Height = doorTexture.Value.Height % 16;

                    Vector2 sliceOffset = slicedFrame.Location.ToVector2();
                    Point sliceTileCoords = (drawPos + Main.screenPosition - zero + sliceOffset - origin).ToTileCoordinates();
                    Color sliceColor = Lighting.GetColor(sliceTileCoords);

                    spriteBatch.Draw(doorTexture.Value, drawPos, slicedFrame, sliceColor, 0f, origin - sliceOffset, 1f, 0, 0f);
                }
            }
            return;
        }

        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CanExplode(int i, int j) => false;
    }
    public class KeepVault : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/KeepVault";
        public override void SetSafeStaticDefaults()
        {
            //DisplayName.SetDefault("Keep Vault Door");
            //Tooltip.SetDefault("[c/ff0000:Unbreakable (1000% Pickaxe Power)]");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<KeepVaultTile>();
        }
    }
}