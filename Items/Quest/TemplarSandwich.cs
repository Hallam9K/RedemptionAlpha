using Redemption.BaseExtension;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class TemplarSandwich : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToQuestFish();
            Item.uniqueStack = false;
            Item.maxStack = Item.CommonMaxStack;
            Item.width = 32;
            Item.height = 26;
        }
        public override void UpdateInventory(Player player)
        {
            if (player.RedemptionQuest().mealPrepVar == 0)
            {
                int sandwich = player.FindItem(Type);
                if (sandwich >= 0)
                {
                    player.inventory[sandwich].stack = 0;
                    if (player.inventory[sandwich].stack <= 0)
                        player.inventory[sandwich] = new Item();
                }
            }
        }
    }
}