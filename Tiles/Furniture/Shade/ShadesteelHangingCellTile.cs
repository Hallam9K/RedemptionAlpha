using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Items.Placeable.Furniture.Shade;
using Redemption.NPCs.Soulless;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class ShadesteelHangingCellTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.MultiTileSway[Type] = true;
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16 };
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 3;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleLineSkip = 3;
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Hanging Cell");
            AddMapEntry(new Color(83, 87, 123), name);
            DustType = DustType<ShadesteelDust>();
            RegisterItemDrop(ItemType<ShadesteelHangingCell>());
            MinPick = 310;
            MineResist = 11f;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (TileObjectData.IsTopLeft(tile))
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.MultiTileVine);

            return false;
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class ShadesteelHangingCell2Tile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16 };
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.addTile(Type);
            RegisterItemDrop(ItemType<ShadesteelHangingCell>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Hanging Cell");
            AddMapEntry(new Color(83, 87, 123), name);
            DustType = DustType<ShadesteelDust>();
            AnimationFrameHeight = 72;
            MinPick = 310;
            MineResist = 11f;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (frame == 0)
            {
                if (frameCounter++ > Main.rand.Next(120, 300))
                {
                    if (!Main.rand.NextBool(3))
                    {
                        frame = 1;
                    }
                    frameCounter = 0;
                }
            }
            else if (frame >= 1 && frame <= 5)
            {
                if (++frameCounter >= 12)
                {
                    frameCounter = 0;
                    frame++;
                }
            }
            else if (frame == 6)
            {
                if (frameCounter++ > Main.rand.Next(100, 200))
                {
                    if (!Main.rand.NextBool(3))
                    {
                        frame = 7;
                    }
                    frameCounter = 0;
                }
            }
            else if (frame >= 7)
            {
                if (++frameCounter >= 12)
                {
                    frameCounter = 0;
                    frame++;
                    if (frame >= 8)
                    {
                        frame = 0;
                    }
                }
            }
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            int index = NPC.NewNPC(new EntitySource_TileBreak(i, j), (int)((i + 1.5f) * 16), (int)((j + 3.5f) * 16), NPCType<Echo>());
            if (index < Main.maxNPCs && Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SyncNPC, number: index);
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class ShadesteelHangingCell2 : PlaceholderTile
    {
        public override string Texture => "Redemption/Items/Placeable/Furniture/Shade/ShadesteelHangingCell";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<ShadesteelHangingCell2Tile>();
        }
    }
}
