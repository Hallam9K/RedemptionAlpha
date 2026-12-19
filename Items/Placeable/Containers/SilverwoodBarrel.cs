using Redemption.Items.Placeable.Furniture.Silverwood;
using Redemption.Rarities;
using Redemption.Tiles.Containers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Containers
{
    public class SilverwoodBarrel : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SilverwoodBarrelTile>(), 0);
            Item.width = 24;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Silverwood>(9)
                .AddTile(TileID.Sawmill)
                .Register();
            CreateRecipe()
                .AddIngredient<BrokenSilverwoodBarrel>()
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}
