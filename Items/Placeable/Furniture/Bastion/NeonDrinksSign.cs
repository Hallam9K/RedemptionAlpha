using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class NeonDrinksSign : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<NeonDrinksSignTile>());
            Item.width = 36;
            Item.height = 58;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1200;
        }
    }
}