using Redemption.Rarities;
using Redemption.Walls;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientSlateBeamWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 400;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall((ushort)WallType<AncientSlateBeamWallTile>());
            Item.width = 26;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class AncientSlateBeamWallSafe : AncientSlateBeamWall
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/AncientSlateBeamWall";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 400;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableWall(WallType<AncientSlateBeamWallTileSafe>());
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<AncientSlateBeamSafe>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}