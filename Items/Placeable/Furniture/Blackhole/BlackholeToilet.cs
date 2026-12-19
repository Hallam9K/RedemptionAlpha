using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeToilet : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeToiletTile>());
            Item.width = 16;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1000;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BlackholeBrick>(6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}