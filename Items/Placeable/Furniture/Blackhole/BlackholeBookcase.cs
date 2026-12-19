using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeBookcase : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeBookcaseTile>(), 0);
            Item.width = 28;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 60;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeBrick>(), 20)
                .AddIngredient(ItemID.Book, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}