using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class PrisonBars : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<PrisonBarsTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<SoullessRarity>();
        }
    }
    public class PrisonBarsSafe : PrisonBars
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/PrisonBars";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 200;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<PrisonBarsTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient<Shadestone>()
                .AddTile(TileID.AdamantiteForge)
                .Register();
        }
    }
}
