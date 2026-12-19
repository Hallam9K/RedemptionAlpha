using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeLamp : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeLampTile>());
            Item.width = 12;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 100;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Torch)
                .AddIngredient(ItemType<BlackholeBrick>(), 3)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}