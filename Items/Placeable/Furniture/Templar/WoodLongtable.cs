using Redemption.Tiles.Furniture.Templar;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Templar
{
    public class WoodLongtable_End : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<WoodLongtableTile_End>());
            Item.width = 18;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 2)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
    public class WoodLongtable_Mid : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<WoodLongtableTile_Mid>());
            Item.width = 32;
            Item.height = 22;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 2)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
    public class WoodLongtable_Mid2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<WoodLongtableTile_Mid2>());
            Item.width = 32;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 2)
                .AddIngredient(ItemID.WoodenChair)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}