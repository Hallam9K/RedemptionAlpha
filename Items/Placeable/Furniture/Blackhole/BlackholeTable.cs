using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeTable : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeTableTile>());
            Item.width = 30;
            Item.height = 22;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 500;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeBrick>(), 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}