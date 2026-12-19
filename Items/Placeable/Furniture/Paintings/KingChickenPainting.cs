using Redemption.Tiles.Furniture.Paintings;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Paintings
{
    public class KingChickenPainting : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("The Legendary Being");
            // Tooltip.SetDefault("'H. Ska'");
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<KingChickenPaintingTile>(), 0);
            Item.width = 26;
            Item.height = 26;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
            Item.value = Item.buyPrice(0, 0, 25, 0);
        }
    }
}