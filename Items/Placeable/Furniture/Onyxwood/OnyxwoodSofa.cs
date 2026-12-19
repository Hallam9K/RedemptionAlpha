using Redemption.Rarities;
using Redemption.Tiles.Furniture.Onyxwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Onyxwood
{
    public class OnyxwoodSofa : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OnyxwoodSofaTile>());
            Item.width = 40;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 60;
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