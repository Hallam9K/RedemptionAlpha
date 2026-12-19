using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class EvergoldCogLever : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityWiring[Type] = 10;
            Item.ResearchUnlockCount = 5;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldCogLeverTile>(), 0);
            Item.width = 26;
            Item.height = 44;
            Item.mech = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<EvergoldCogBig>())
                .AddIngredient(ItemID.Lever)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}