using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Shade;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Shade
{
    public class ShadeCampfire : ModItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Life regen is increased when near a campfire");
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadeCampfireTile>(), 0);
            Item.width = 32;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 0, 0);
            Item.rare = RarityType<SoullessRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Shadestone>(10)
                .AddIngredient<ShadeTorch>(5)
                .Register();
        }
    }
}