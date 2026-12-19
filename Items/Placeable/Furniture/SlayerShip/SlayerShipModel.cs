using Redemption.Tiles.Furniture.SlayerShip;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.SlayerShip
{
    public class SlayerShipModel : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SlayerShipModelTile>(), 0);
            Item.width = 32;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.SlayerShipPanel2>(6)
                .AddIngredient(ItemID.Glass)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}