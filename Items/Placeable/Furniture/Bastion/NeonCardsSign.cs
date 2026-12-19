using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class NeonCardsSign : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<NeonCardsSignTile>());
            Item.width = 50;
            Item.height = 48;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1200;
        }
    }
}