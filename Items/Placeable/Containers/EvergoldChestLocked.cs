using Redemption.Tiles.Containers;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Containers
{
    public class EvergoldChestLocked : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldChestTile>(), 1);
            Item.width = 32;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 500;
        }
    }
}