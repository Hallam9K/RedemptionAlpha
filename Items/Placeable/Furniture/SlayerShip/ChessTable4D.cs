using Redemption.Items.Materials.HM;
using Redemption.Tiles.Furniture.SlayerShip;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.SlayerShip
{
    public class ChessTable4D : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("4D Chess Table");
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ChessTable4DTile>(), 0);
            Item.width = 44;
            Item.height = 26;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 5500;
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Tiles.SlayerShipPanel2>(), 16)
                .AddIngredient<Capacitor>()
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}