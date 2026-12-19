using Redemption.Rarities;
using Redemption.Walls;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientAlloyBrickWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 400;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall((ushort)WallType<AncientAlloyBrickWallTile>());
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<AncientAlloyBrick>()
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}