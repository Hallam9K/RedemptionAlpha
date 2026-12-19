using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items;
using Redemption.Textures;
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

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class StoneTabletTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateWidth = 18;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            MinPick = 10;
            MineResist = 7f;
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Stone Tablet");
            AddMapEntry(new Color(120, 180, 190), name);
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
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
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            Main.spriteBatch.Draw(CommonTextures.TileGlow1.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
        public override bool RightClick(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            if (!Main.dedServ)
            {
                Tile tile = Main.tile[i, j];
                switch (tile.TileFrameX / 18)
                {
                    case 0:
                        UI.StoneTabletUI.DisplayStoneTabletText(Language.GetTextValue("Mods.Redemption.UI.StoneTablet.1"));
                        break;
                    case 1:
                        UI.StoneTabletUI.DisplayStoneTabletText(Language.GetTextValue("Mods.Redemption.UI.StoneTablet.2"));
                        break;
                    case 2:
                        UI.StoneTabletUI.DisplayStoneTabletText(Language.GetTextValue("Mods.Redemption.UI.StoneTablet.3"));
                        break;
                    case 3:
                        UI.StoneTabletUI.DisplayStoneTabletText(Language.GetTextValue("Mods.Redemption.UI.StoneTablet.4"));
                        break;
                }
            }
            return true;
        }
    }
    public class StoneTablet : PlaceholderTile
    {
        public override string Texture => "Redemption/Items/Lore/StoneTabletMines";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<StoneTabletTile>();
            Item.placeStyle = 0;
        }
    }
}