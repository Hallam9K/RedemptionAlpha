using Redemption.Items.Placeable.Tiles;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public abstract class OnyxwoodRootsTileBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Natural/OnyxwoodRootsTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 120 };
            TileObjectData.newTile.CoordinateWidth = 216;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(99, 101, 105));
            DustType = DustID.Shadewood;
            MinPick = 10;
            MineResist = 18f;
        }
        public override void AnimateIndividualTile(int type, int i, int j, ref int frameXOffset, ref int frameYOffset)
        {
            frameYOffset = i % 6 * 18;
        }
    }
    public class OnyxwoodRootsTileFake : OnyxwoodRootsTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementLarge.AddVariations(ItemType<Onyxwood>(), Type, 0);
            RegisterItemDrop(ItemType<Onyxwood>());
        }
    }
    public class OnyxwoodRootsTile : OnyxwoodRootsTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            int itemType = ItemType<Onyxwood>();
            int itemStack = Main.rand.Next(8, 13);

            if (itemType > 0)
                yield return new Item(itemType, itemStack);
        }
    }
}