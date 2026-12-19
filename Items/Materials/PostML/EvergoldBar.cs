using Redemption.Rarities;
using Redemption.Tiles.Bars;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class EvergoldBar : ModItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("'Eternal gold'");
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldTile>(), 0);
            Item.width = 32;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 1, 60, 0);
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldOre>(6)
                .AddTile<AncientSmelteryTile>()
                .Register();
        }
    }
}
