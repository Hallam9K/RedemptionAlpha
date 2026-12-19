using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class EmptyBauble : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 0;
            Item.rare = ItemRarityID.Gray;
        }
    }
}