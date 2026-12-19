using Redemption.Globals;
using Redemption.Tiles.Furniture.Shade;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Shade
{
    public class ShadeTempleWindow : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadeTempleWindowTile>(), 0);
            Item.width = 34;
            Item.height = 56;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Shadestone>(14)
                .AddRecipeGroup(RedeRecipe.StainedGlassRecipeGroup, 32)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
    public class ShadeTempleWindow2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadeTempleWindow2Tile>(), 0);
            Item.width = 48;
            Item.height = 76;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Shadestone>(36)
                .AddRecipeGroup(RedeRecipe.StainedGlassRecipeGroup, 80)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }

    }
}