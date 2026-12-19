using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.SlayerShip;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.SlayerShip
{
    public class CyberDoor : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CyberDoorClosed>());
            Item.width = 16;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 150;
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Tiles.SlayerShipPanel2>(), 6)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}