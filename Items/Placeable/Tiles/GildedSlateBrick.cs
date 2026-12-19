using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class GildedSlateBrick : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 50;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<GildedSlateBrickTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class GildedSlateBrickSafe : GildedSlateBrick
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/GildedSlateBrick";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 50;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<GildedSlateBrickTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe(10)
                .AddIngredient<AncientSlateBrickSafe>(10)
                .AddIngredient<EvergoldOre>()
                .AddTile(TileID.HeavyWorkBench)
                .Register();
            CreateRecipe()
                .AddIngredient<GildedSlateBrickWall>(4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}