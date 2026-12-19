using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeBed : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeBedTile>(), 0);
            Item.width = 38;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 2000;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeBrick>(), 15)
                .AddIngredient(ItemID.Silk, 5)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}