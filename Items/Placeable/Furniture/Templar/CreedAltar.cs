using Redemption.Globals;
using Redemption.Tiles.Furniture.Templar;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Templar
{
    public class CreedAltar : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CreedAltarTile>());
            Item.width = 42;
            Item.height = 40;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1500;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GrayBrick, 8)
                .AddRecipeGroup(RedeRecipe.GoldRecipeGroup, 2)
                .AddIngredient(ItemID.Book)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}