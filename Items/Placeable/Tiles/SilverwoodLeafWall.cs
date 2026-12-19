using Redemption.Rarities;
using Redemption.Walls;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class SilverwoodLeafWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Living Silverwood Leaf Wall");
            Item.ResearchUnlockCount = 400;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(WallType<SilverwoodLeafWallTile>());
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<Silverwood>()
                .AddTile(TileID.LivingLoom)
                .Register();
        }
    }
}