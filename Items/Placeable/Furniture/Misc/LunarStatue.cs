using Redemption.Items.Materials.HM;
using Redemption.Tiles.Furniture.Misc;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Misc
{
    public class LunarStatue_Blackhole : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<LunarStatueTile_Blackhole>(), 0);
            Item.width = 42;
            Item.height = 38;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 6);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BlackholeFragment>(6)
                .AddIngredient(ItemID.LunarBar, 4)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class LunarStatue_Nebula : LunarStatue_Blackhole
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<LunarStatueTile_Nebula>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FragmentNebula, 6)
                .AddIngredient(ItemID.LunarBar, 4)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class LunarStatue_Solar : LunarStatue_Blackhole
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<LunarStatueTile_Solar>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FragmentSolar, 6)
                .AddIngredient(ItemID.LunarBar, 4)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class LunarStatue_Stardust : LunarStatue_Blackhole
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<LunarStatueTile_Stardust>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FragmentStardust, 6)
                .AddIngredient(ItemID.LunarBar, 4)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class LunarStatue_Vortex : LunarStatue_Blackhole
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<LunarStatueTile_Vortex>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FragmentVortex, 6)
                .AddIngredient(ItemID.LunarBar, 4)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}