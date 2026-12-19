using Redemption.Rarities;
using Redemption.Walls;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class AncientSlateBrickWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
            Item.ResearchUnlockCount = 200;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall((ushort)WallType<AncientSlateBrickWallTile>());
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
    public class AncientSlateBrickWallSafe : AncientSlateBrickWall
    {
        public override string Texture => "Redemption/Items/Placeable/Tiles/AncientSlateBrickWall";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 200;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DefaultToPlaceableWall(WallType<AncientSlateBrickWallTileSafe>());
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<AncientSlateBrickSafe>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}