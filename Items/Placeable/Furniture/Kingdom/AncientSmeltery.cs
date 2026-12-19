using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class AncientSmeltery : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientSmelteryTileSafe>(), 0);
            Item.width = 54;
            Item.height = 68;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AncientSlateBrickSafe>(30)
                .AddIngredient<AncientAlloy>(8)
                .AddIngredient(ItemID.Torch, 12)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
}