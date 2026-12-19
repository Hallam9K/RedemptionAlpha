using Redemption.Rarities;
using Redemption.Tiles.Furniture.Onyxwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Onyxwood
{
    public class OnyxwoodClock : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OnyxwoodClockTile>());
            Item.width = 18;
            Item.height = 26;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 500;
            Item.rare = RarityType<SoullessRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.IronBar, 3)
                .AddIngredient(ItemID.Glass, 6)
                .AddIngredient<Tiles.Onyxwood>(10)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}