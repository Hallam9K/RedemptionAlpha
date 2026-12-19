using Redemption.Rarities;
using Redemption.Tiles.Furniture.Onyxwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Onyxwood
{
    public class OnyxwoodToilet : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OnyxwoodToiletTile>());
            Item.width = 16;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1000;
            Item.rare = RarityType<SoullessRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Onyxwood>(7)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}