using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class CasinoCoupon : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 42;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1;
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}