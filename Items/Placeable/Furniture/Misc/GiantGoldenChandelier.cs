using Redemption.Tiles.Furniture.Misc;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Misc
{
    public class GiantGoldenChandelier : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<GiantGoldenChandelierTile>());
            Item.width = 54;
            Item.height = 54;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 8, 0, 0);
        }
    }
}