using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class TemplarBattlePlans : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToQuestFish();
            Item.width = 50;
            Item.height = 48;
        }
    }
}