using Redemption.Rarities;
using Redemption.Tiles.Furniture.Silverwood;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Silverwood
{
    public class SilverwoodPlatform : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 200;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SilverwoodPlatformTile>());
            Item.width = 24;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient<Tiles.Silverwood>()
                .Register();
        }
    }
}