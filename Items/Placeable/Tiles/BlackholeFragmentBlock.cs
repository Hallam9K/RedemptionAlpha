using Redemption.Items.Materials.HM;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class BlackholeFragmentBlock : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BlackholeFragmentBlockTile>(), 0);
            Item.width = 26;
            Item.height = 22;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void AddRecipes()
        {
            CreateRecipe(5)
                .AddIngredient<BlackholeFragment>()
                .AddIngredient(ItemID.StoneBlock, 5)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
