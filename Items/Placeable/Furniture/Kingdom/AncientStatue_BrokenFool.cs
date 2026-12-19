using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class AncientStatue_BrokenFool : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientStatueTile_BrokenFool>(), 0);
            Item.width = 42;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AncientSlate>(12)
                .AddIngredient<EvergoldBar>(2)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}
