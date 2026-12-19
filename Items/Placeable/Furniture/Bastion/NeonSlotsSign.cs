using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class NeonSlotsSign : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<NeonSlotsSignTile>());
            Item.width = 54;
            Item.height = 48;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1200;
        }
    }
}