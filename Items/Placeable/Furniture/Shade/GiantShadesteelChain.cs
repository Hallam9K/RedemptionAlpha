using Redemption.Tiles.Furniture.Shade;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Shade
{
    public class GiantShadesteelChain : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<GiantShadesteelChainTile>(), 0);
            Item.width = 28;
            Item.height = 64;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 10, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Tiles.Shadestone>(), 3)
                .AddRecipeGroup(RecipeGroupID.IronBar, 3)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}