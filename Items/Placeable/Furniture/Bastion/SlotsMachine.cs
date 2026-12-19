using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class SlotsMachine : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SlotsMachineTile>());
            Item.width = 42;
            Item.height = 60;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 7500;
        }
    }
}