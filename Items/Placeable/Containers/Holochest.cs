using Redemption.Items.Materials.HM;
using Redemption.Tiles.Containers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Containers
{
    public class Holochest : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<HolochestTile>(), 0);
            Item.width = 28;
            Item.height = 30;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 500;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Cyberscrap>(), 8)
                .AddIngredient(ItemType<Plating>())
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}