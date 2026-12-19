using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Containers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Containers
{
    public class LabChest : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("High Security Laboratory Crate");
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<LabChestTileLocked>(), 0);
            Item.width = 30;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 5000;
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<LabPlating>(), 8)
                .AddIngredient(ItemType<Plating>())
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}