using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Materials.PostML;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public abstract class ForgeAutomatonTileBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/ForgeAutomatonTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 192 };
            TileObjectData.newTile.CoordinateWidth = 160;
            TileObjectData.newTile.DrawYOffset = -174;
            TileObjectData.newTile.DrawXOffset = 8;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.LavaPlacement = LiquidPlacement.Allowed;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(81, 71, 79), name);
            DustType = DustID.Lead;
            MinPick = 350;
            MineResist = 40f;
            HitSound = SoundID.Tink;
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
            Main.spriteBatch.Draw(Request<Texture2D>(Texture + "_Glow").Value, new Vector2((i * 16) - (int)Main.screenPosition.X - 72, (j * 16) - (int)Main.screenPosition.Y - 174) + zero, null, RedeColor.COLOR_WHITEFADE3 * .5f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }
    public class ForgeAutomatonTileFake : ForgeAutomatonTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementLarge.AddVariations(ItemType<AncientAlloy>(), Type, 0);
            RegisterItemDrop(ItemType<AncientAlloy>());
        }
    }
    public class ForgeAutomatonTile : ForgeAutomatonTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<AncientAlloy>(), Main.rand.Next(60, 80));
            }
        }
    }
    public class ForgeAutomaton : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/ForgeAutomaton";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<ForgeAutomatonTile>();
        }
    }
}