using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class GoldPlatedChip : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 10000;
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
} 