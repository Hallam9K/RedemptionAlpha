using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeChair : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeChairTile>(), 0);
            Item.width = 16;
            Item.height = 30;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 150;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeBrick>(), 4)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
