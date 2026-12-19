using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class RubyWaltz : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.DefaultToQuestFish();
            Item.width = 40;
            Item.height = 40;
        }
    }
}