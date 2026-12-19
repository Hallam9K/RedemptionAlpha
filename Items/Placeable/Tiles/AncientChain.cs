using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientChain : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientChainTile>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe(10)
                .AddIngredient<AncientAlloy>()
                .AddTile(TileID.Sawmill)
                .Register();
            CreateRecipe()
                .AddIngredient<AncientChainSolid>()
                .Register();
        }
    }
    public class AncientChainSolid : ModItem
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/AncientChain";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Ancient Chain (Solid)");
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientChainSolidTile>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AncientChain>()
                .Register();
        }
    }
}
