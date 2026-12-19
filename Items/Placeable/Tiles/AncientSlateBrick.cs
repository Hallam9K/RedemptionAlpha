using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientSlateBrick : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 50;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientSlateBrickTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class AncientSlateBrickSafe : AncientSlateBrick
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/AncientSlateBrick";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 50;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<AncientSlateBrickTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AncientSlate>(2)
                .AddTile(TileID.Furnaces)
                .Register();
            CreateRecipe()
                .AddIngredient<AncientSlateBrickWallSafe>(4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
