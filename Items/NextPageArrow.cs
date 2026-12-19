using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class NextPageArrow : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatShouldNotBeInInventory[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.rare = ItemRarityID.White;
        }
    }
}
