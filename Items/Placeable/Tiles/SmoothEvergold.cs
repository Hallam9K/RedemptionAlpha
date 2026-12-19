using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class SmoothEvergold : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SmoothEvergoldTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class SmoothEvergoldSafe : SmoothEvergold
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/SmoothEvergold";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<SmoothEvergoldTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe(15)
                .AddIngredient<EvergoldBar>()
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}