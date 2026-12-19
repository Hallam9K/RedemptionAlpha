using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeDresser : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeDresserTile>(), 0);
            Item.width = 36;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 60;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeBrick>(), 16)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}