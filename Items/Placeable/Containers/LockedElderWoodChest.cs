using Redemption.Tiles.Containers;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Containers
{
    public class LockedElderWoodChest : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ElderWoodChestTile>(), 1);
            Item.width = 32;
            Item.height = 26;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 500;
        }
    }
}