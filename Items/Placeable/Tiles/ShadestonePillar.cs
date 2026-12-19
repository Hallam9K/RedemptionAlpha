using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class ShadestonePillar : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadestonePillarTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<SoullessRarity>();
        }
    }
    public class ShadestonePillarSafe : ShadestonePillar
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/ShadestonePillar";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<ShadestonePillarTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ShadestoneBrickSafe>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
