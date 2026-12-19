using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class BuzzsawSmallStationary : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BuzzsawSmallStationaryTile>(), 0);
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 0, 30, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(4)
                .AddIngredient<AncientAlloy>(2)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
    public class BuzzsawBigStationary : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BuzzsawBigStationaryTile>(), 0);
            Item.width = 68;
            Item.height = 68;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 0, 60, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(8)
                .AddIngredient<AncientAlloy>(4)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
}