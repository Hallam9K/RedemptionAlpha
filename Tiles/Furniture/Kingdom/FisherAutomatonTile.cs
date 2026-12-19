using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Tools.PostML;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class FisherAutomatonTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.HasOutlines[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustID.Lead;
            MinPick = 5000;
            MineResist = 30f;
            HitSound = SoundID.Tink;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(105, 97, 102), name);
        }
        public override void MouseOver(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            if (Main.tile[left, top].TileFrameX != 0)
                return;
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<EvergoldenFishingRod>();
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            return Main.tile[left, top].TileFrameX == 0;
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                SoundEngine.PlaySound(SoundID.Tink, new Vector2(i, j) * 16);
                if (!Main.dedServ)
                {
                    Gore head = Gore.NewGorePerfect(new EntitySource_TileInteraction(player, i, j), new Vector2(left * 16 + 10, top * 16), Vector2.Zero, Find<ModGore>("Redemption/FisherAutomatonGore").Type);
                    head.velocity *= .1f;
                }

                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<EvergoldenFishingRod>());
                for (int x = left; x < left + 2; x++)
                {
                    for (int y = top; y < top + 3; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 36)
                            Main.tile[x, y].TileFrameX += 36;
                    }
                }
                return true;
            }
            return false;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            if (frameX < 36)
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 2 * 16, 3 * 16, ItemType<EvergoldenFishingRod>());
        }
        public override bool CanExplode(int i, int j) => false;

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (Main.tile[i, j].TileFrameX != 0 || Main.tile[i, j].TileFrameY != 0)
                return true;

            Asset<Texture2D> rodTex = TextureAssets.Item[ItemType<EvergoldenFishingRod>()];
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 rodOrigin = rodTex.Size() / 2;
            Vector2 rodPos = new Vector2((i * 16) + 40 - (int)Main.screenPosition.X, (j * 16) + 14 - (int)Main.screenPosition.Y) + zero;
            Color rodColor = Lighting.GetColor(new Vector2((i * 16) + 40, (j * 16) + 14).ToTileCoordinates(), Color.White);

            spriteBatch.Draw(rodTex.Value, rodPos, null, rodColor, 0, rodOrigin, 1f, 0, 1f);

            return true;
        }
    }
    public class FisherAutomaton : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/FisherAutomaton";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<FisherAutomatonTile>();
        }
    }
}