using Redemption.Rarities;
using Redemption.Tiles.Furniture.Misc;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Misc
{
    public class KSStatue : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<KSStatueTile>(), 0);
            Item.width = 30;
            Item.height = 44;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<LegendaryRarity>();
            Item.value = Item.sellPrice(5, 0, 0, 0);
        }
    }
}