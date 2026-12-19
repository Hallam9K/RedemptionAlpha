using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class HintIcon : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatShouldNotBeInInventory[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 1;
        }
    }
}
