using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class EvergoldKey : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 34;
            Item.rare = RarityType<KingdomRarity>();
            Item.maxStack = Item.CommonMaxStack;
        }
    }
}