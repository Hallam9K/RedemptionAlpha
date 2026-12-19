using Redemption.Items.Placeable.Furniture.PetrifiedWood;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class PetrifiedWood : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.Wood;
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<PetrifiedWoodTile>(), 0);
            Item.width = 24;
            Item.height = 22;
            Item.maxStack = Item.CommonMaxStack;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<PetrifiedWoodPlatform>(), 2)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<PetrifiedWoodWall>(), 4)
                .AddTile(TileID.WorkBenches)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<PetrifiedWoodFence>(), 4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
