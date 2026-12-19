using Redemption.Tiles.Furniture.Shade;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Shade
{
    public class ShadesteelLever : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadesteelLeverTile>(), 0);
            Item.width = 32;
            Item.height = 32;
            Item.mech = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
        }
    }
    public class ShadesteelLever2 : ModItem
    {
        public override string Texture => "Redemption/Items/Placeable/Furniture/Shade/ShadesteelLever";
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityWiring[Type] = 10;
            Item.ResearchUnlockCount = 5;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadesteelLever2Tile>(), 0);
            Item.width = 32;
            Item.height = 32;
            Item.mech = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Tiles.Shadestone>(), 4)
                .AddIngredient(ItemID.Lever)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}