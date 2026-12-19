using Redemption.Items.Placeable.Containers;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Silverwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Silverwood
{
    public class BrokenSilverwoodBarrel : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BrokenSilverwoodBarrelTile>());
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Silverwood>(9)
                .AddTile(TileID.Sawmill)
                .Register();
            CreateRecipe()
                .AddIngredient<SilverwoodBarrel>()
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}