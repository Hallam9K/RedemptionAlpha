using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Silverwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Silverwood
{
    public class SilverwoodCrateEvergold : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Silverwood Crate");
            // Tooltip.SetDefault("Filled with evergold");
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SilverwoodCratesTile>(), 1);
            Item.width = 28;
            Item.height = 30;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Silverwood>(11)
                .AddIngredient<AncientAlloy>()
                .AddIngredient<EvergoldOre>(3)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}
