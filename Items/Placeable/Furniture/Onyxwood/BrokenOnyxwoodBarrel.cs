using Redemption.Items.Placeable.Containers;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Onyxwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Onyxwood
{
    public class BrokenOnyxwoodBarrel : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BrokenOnyxwoodBarrelTile>());
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<SoullessRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Onyxwood>(9)
                .AddTile(TileID.Sawmill)
                .Register();
            CreateRecipe()
                .AddIngredient<OnyxwoodBarrel>()
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}