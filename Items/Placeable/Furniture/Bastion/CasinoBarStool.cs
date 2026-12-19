using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class CasinoBarStool : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CasinoBarStoolTile>(), 0);
            Item.width = 14;
            Item.height = 26;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 150;
        }
    }
}