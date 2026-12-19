using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeLantern : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeLanternTile>());
            Item.width = 16;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 30;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeBrick>(), 6)
                .AddIngredient(ItemID.Torch)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}