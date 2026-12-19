using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Furniture.Blackhole;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class BlackholeBrick : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeBrickTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void AddRecipes()
        {
            CreateRecipe(10)
                .AddIngredient(ItemID.StoneBlock, 10)
                .AddIngredient<BlackholeFragment>()
                .AddTile(TileID.LunarCraftingStation)
                .Register();
            CreateRecipe()
                .AddIngredient<BlackholePlatform>(2)
                .Register();
            CreateRecipe()
                .AddIngredient<BlackholeBrickWall>(4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}