using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class EvergoldCogTrap : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<WallCogTile>(), 0);
            Item.width = 36;
            Item.height = 36;
            Item.tileBoost += 8;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(5)
                .AddIngredient<AncientAlloy>(2)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
}