using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class RedHotSpice : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToQuestFish();
            Item.width = 26;
            Item.height = 26;
        }
    }
}