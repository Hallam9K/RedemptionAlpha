using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class ShinkiteBrickOrnate : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Ornate Shinkite Brick");
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShinkiteBrickOrnateTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe(15)
                .AddRecipeGroup(RedeRecipe.GoldRecipeGroup)
                .AddIngredient(ItemID.StoneBlock, 15)
                .AddIngredient<UnrefinedShinkite>(3)
                .AddTile(TileID.Furnaces)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<ShinkiteBrickOrnateWall>(), 4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
