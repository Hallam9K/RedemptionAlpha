using Redemption.Items.Usable;
using Redemption.Tiles.Furniture.Paintings;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Paintings
{
    public class UglyCatPainting : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<UglyCatPainting2>();
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<UglyCatPaintingTile>(), 0);
            Item.width = 28;
            Item.height = 26;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
            Item.value = Item.buyPrice(0, 0, 26, 0);
        }
    }
}