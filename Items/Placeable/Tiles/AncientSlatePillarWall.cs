using Redemption.Rarities;
using Redemption.Walls;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientSlatePillarWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 400;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall((ushort)WallType<AncientSlatePillarWallTile>());
            Item.width = 28;
            Item.height = 22;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class AncientSlatePillarWallSafe : AncientSlatePillarWall
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/AncientSlatePillarWall";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 400;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableWall(WallType<AncientSlatePillarWallTileSafe>());
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<AncientSlatePillarSafe>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}