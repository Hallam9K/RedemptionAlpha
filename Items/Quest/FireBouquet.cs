using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class FireBouquet : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToQuestFish();
            Item.width = 40;
            Item.height = 46;
        }
    }
}