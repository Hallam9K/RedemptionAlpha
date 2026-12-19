using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class CasinoChair : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CasinoChairTile>(), 0);
            Item.width = 16;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 150;
        }
    }
}