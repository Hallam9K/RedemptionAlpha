using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientSlatePillar : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientSlatePillarTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class AncientSlatePillarSafe : AncientSlatePillar
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/AncientSlatePillar";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<AncientSlatePillarTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AncientSlateBrickSafe>()
                .AddTile(TileID.WorkBenches)
                .Register();
            CreateRecipe()
                .AddIngredient<AncientSlatePillarWallSafe>(4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
