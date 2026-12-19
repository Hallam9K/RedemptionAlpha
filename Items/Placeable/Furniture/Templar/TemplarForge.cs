using Redemption.Tiles.Furniture.Templar;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Templar
{
    public class TemplarForge : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<TemplarForgeTile>());
            Item.width = 36;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 300;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GrayBrick, 10)
                .AddRecipeGroup(RecipeGroupID.Wood, 4)
                .AddIngredient(ItemID.Torch, 3)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}