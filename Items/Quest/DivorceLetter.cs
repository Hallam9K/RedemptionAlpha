using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class DivorceLetter : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToQuestFish();
            Item.width = 34;
            Item.height = 30;
        }
    }
}