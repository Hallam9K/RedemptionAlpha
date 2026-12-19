using Redemption.Tiles.Furniture.Templar;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Templar
{
    public class BrokenBlueTent : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BrokenBlueTentTile>());
            Item.width = 56;
            Item.height = 14;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1000;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Silk, 10)
                .AddRecipeGroup(RecipeGroupID.Wood, 2)
                .AddCondition(Condition.InGraveyard)
                .AddTile(TileID.Loom)
                .Register();
        }
    }
}