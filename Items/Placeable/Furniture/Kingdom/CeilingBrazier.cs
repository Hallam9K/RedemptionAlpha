using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class CeilingBrazier : ModItem
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Ceiling Brazier");
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CeilingBrazierTile>(), 0);
            Item.width = 24;
            Item.height = 40;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AncientAlloy>(4)
                .AddIngredient(ItemID.Torch, 4)
                .AddIngredient<AncientChain>(2)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}
