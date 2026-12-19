using Redemption.Items.Placeable.Plants;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class GoldenTeapot : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<GoldenTeapotTile>(), 0);
            Item.width = 42;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SilverwoodShrub>(2)
                .AddIngredient(ItemID.TeaKettle)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}