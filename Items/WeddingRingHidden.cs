using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class WeddingRingHidden : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatShouldNotBeInInventory[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 1;
        }
    }
}
