using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientSlateBeam : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientSlateBeamTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class AncientSlateBeamSafe : AncientSlateBeam
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/AncientSlateBeam";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<AncientSlateBeamTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ItemType<AncientSlateBrickSafe>())
                .AddTile(TileID.HeavyWorkBench)
                .Register();
            CreateRecipe()
                .AddIngredient<AncientSlateBeamWallSafe>(4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
