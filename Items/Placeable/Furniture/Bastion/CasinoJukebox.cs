using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class CasinoJukebox : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CasinoJukeboxTile>());
            Item.width = 68;
            Item.height = 74;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 9000;
        }
    }
}