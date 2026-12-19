using Redemption.Tiles.Furniture.SlayerShip;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.SlayerShip
{
    public class SolarPanel : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Solar Panels");
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SolarPanelTile>(), 0);
            Item.width = 32;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Tiles.SlayerShipPanel2>(), 12)
                .AddIngredient(ItemID.Glass, 8)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}