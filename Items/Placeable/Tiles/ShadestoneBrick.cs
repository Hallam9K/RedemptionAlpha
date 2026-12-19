using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class ShadestoneBrick : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 50;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadestoneBrickTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<SoullessRarity>();
        }
    }
    public class ShadestoneBrickSafe : ShadestoneBrick
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/ShadestoneBrick";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 50;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableTile(TileType<ShadestoneBrickTileSafe>(), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Shadestone>(2)
                .AddTile(TileID.Furnaces)
                .Register();
            CreateRecipe()
                .AddIngredient<ShadestoneBrickWall>(4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
