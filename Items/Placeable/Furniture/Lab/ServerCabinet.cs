using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Lab
{
    public class ServerCabinet : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ServerCabinetTile>(), 0);
            Item.width = 24;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 7000;
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<LabPlating>(), 12)
                .AddIngredient(ItemType<CarbonMyofibre>(), 8)
                .AddIngredient(ItemType<AIChip>(), 1)
                .AddIngredient(ItemType<Capacitor>(), 2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}