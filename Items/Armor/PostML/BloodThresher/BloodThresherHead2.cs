using Redemption.DamageClasses;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.BloodThresher
{
    [AutoloadEquip(EquipType.Head)]
    public class BloodThresherHead2 : BloodThresherHead
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 26;
            Item.height = 24;
            Item.defense = 24;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .15f;
            player.GetCritChance<RitualistClass>() += 15;
        }
    }
}
