using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class ShadestoneSlab : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadestoneSlabTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<SoullessRarity>();
        }
    }
    public class ShadestoneSlabSafe : ShadestoneSlab
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/ShadestoneSlab";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<ShadestoneSlabTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ItemType<ShadestoneBrickSafe>())
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}
