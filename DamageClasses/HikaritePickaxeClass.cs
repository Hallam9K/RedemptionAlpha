using Terraria;
using Terraria.ModLoader;

namespace Redemption.DamageClasses
{
    // So the templars can damage the Hikarite Gem with their pickaxes
    public class HikaritePickaxeClass : DamageClass
    {
        public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
        {
            if (damageClass == Generic)
                return StatInheritanceData.Full;
            if (damageClass == Melee)
                return StatInheritanceData.Full;

            return StatInheritanceData.None;
        }
        public override bool GetEffectInheritance(DamageClass damageClass)
        {
            if (damageClass == Melee)
                return true;

            return false;
        }
        public override void SetDefaultStats(Player player) { }
        public override bool UseStandardCritCalcs => true;
    }
}