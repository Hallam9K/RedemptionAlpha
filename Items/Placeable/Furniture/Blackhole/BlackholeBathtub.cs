using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeBathtub : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeBathtubTile>(), 0);
            Item.width = 38;
            Item.height = 22;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 60;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeBrick>(), 14)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}