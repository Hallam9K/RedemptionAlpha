using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class BigCasinoTable1 : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BigCasinoTable1Tile>());
            Item.width = 64;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 500;
        }
    }
}