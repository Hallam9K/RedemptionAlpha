using Redemption.Tiles.Furniture.SlayerShip;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.SlayerShip
{
    public class SlayerChair : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SlayerChairTile>(), 0);
            Item.width = 26;
            Item.height = 38;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Cyan;
        }
    }
}