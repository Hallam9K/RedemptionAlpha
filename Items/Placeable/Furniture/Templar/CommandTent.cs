using Redemption.Tiles.Furniture.Templar;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Templar
{
    public class CommandTent : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<CommandTentTile>());
            Item.width = 36;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 10000;
        }
    }
}