using Redemption.Tiles.Furniture.ElderWood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.ElderWood
{
    public class ElderWoodLamp : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ElderWoodLampTile>());
            Item.width = 12;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 100;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Torch)
                .AddIngredient(ItemType<Tiles.ElderWood>(), 3)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
