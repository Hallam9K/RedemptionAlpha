using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientSpike : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientSpikeTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class AncientSpikeSafe : AncientSpike
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/AncientSpike";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<AncientSpikeTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe(33)
                .AddIngredient(ItemID.Spike, 33)
                .AddIngredient<AncientAlloy>()
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}
