using Redemption.Rarities;
using Redemption.Walls;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class KeepAncientSlabWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 200;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall((ushort)WallType<KeepAncientSlabWallTile>());
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class KeepAncientSlabWallSafe : KeepAncientSlabWall
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/KeepAncientSlabWall";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 200;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableWall(WallType<KeepAncientSlabWallTileSafe>());
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<KeepAncientSlabSafe>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}