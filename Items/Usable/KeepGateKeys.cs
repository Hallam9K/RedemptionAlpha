using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class KeepGateKeys : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
}