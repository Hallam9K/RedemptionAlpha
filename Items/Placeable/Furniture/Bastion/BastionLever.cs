using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class BastionLever : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityWiring[Type] = 10;
            Item.ResearchUnlockCount = 5;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BastionLeverTile>(), 0);
            Item.width = 42;
            Item.height = 26;
            Item.mech = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Tiles.ShinkiteBrick>(), 12)
                .AddIngredient(ItemID.Lever)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}