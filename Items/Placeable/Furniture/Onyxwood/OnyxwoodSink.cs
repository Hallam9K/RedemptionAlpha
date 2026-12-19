using Redemption.Rarities;
using Redemption.Tiles.Furniture.Onyxwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Onyxwood
{
    public class OnyxwoodSink : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OnyxwoodSinkTile>());
            Item.width = 34;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 60;
            Item.rare = RarityType<SoullessRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Onyxwood>(6)
                .AddRecipeGroup(RecipeGroupID.IronBar, 2)
                .AddIngredient(ItemID.WaterBucket)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}