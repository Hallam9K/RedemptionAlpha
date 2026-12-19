using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class EvergoldBrick : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldBrickTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class EvergoldBrickSafe : EvergoldBrick
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/EvergoldBrick";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<EvergoldBrickTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe(5)
                .AddIngredient(ItemID.StoneBlock, 5)
                .AddIngredient<EvergoldOre>()
                .AddTile(TileID.Furnaces)
                .Register();
            CreateRecipe()
                .AddIngredient<EvergoldBrickWall>(4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}