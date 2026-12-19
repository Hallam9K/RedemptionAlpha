using Redemption.Items.Placeable.Furniture.Onyxwood;
using Redemption.Rarities;
using Redemption.Tiles.Containers;
using Redemption.Tiles.Furniture.Onyxwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Containers
{
    public class OnyxwoodBarrel : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OnyxwoodBarrelTile>(), 0);
            Item.width = 24;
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
                .AddIngredient<BrokenOnyxwoodBarrel>()
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}