using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Lore
{
    public class GarethsJournal : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 38;
            Item.maxStack = 1;
            Item.rare = RarityType<KingdomRarity>();
        }
    }
}