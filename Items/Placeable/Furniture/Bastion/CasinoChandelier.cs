using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class CasinoChandelier : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CasinoChandelierTile>());
            Item.width = 44;
            Item.height = 54;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 20000;
        }
    }
}