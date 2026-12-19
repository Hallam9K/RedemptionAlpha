using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class CasinoBar : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CasinoBarTile>());
            Item.width = 68;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 7500;
        }
    }
}