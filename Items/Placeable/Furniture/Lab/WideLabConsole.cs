using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Lab
{
    public class WideLabConsole : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<WideLabConsoleTile>(), 0);
            Item.width = 48;
            Item.height = 30;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<LabPlating>(), 14)
                .AddIngredient(ItemType<CarbonMyofibre>(), 8)
                .AddIngredient(ItemType<Capacitor>(), 1)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}