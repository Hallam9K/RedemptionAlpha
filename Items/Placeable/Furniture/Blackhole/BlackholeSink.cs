using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Blackhole;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Blackhole
{
    public class BlackholeSink : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeSinkTile>(), 0);
            Item.width = 30;
            Item.height = 30;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 60;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeBrick>(), 6)
                .AddIngredient(ItemID.WaterBucket)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}