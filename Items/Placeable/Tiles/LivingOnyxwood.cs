using Redemption.Items.Placeable.Furniture.Onyxwood;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class LivingOnyxwood : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.Wood;
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<LivingOnyxwoodTile>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<SoullessRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Onyxwood>()
                .AddTile(TileID.LivingLoom)
                .Register();
            CreateRecipe()
                .AddIngredient<OnyxwoodPlatform>(2)
                .Register();
            CreateRecipe()
                .AddIngredient<OnyxwoodWall>(4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
