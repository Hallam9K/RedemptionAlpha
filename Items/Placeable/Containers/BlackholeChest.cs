using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Containers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Containers
{
    public class BlackholeChest : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeChestTile>(), 0);
            Item.width = 32;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 500;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BlackholeBrick>(8)
                .AddRecipeGroup(RecipeGroupID.IronBar, 2)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}