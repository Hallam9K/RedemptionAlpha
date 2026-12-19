using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class BigCasinoTable2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BigCasinoTable2Tile>());
            Item.width = 68;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 500;
        }
    }
}