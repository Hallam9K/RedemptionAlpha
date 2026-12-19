using Terraria;
using Terraria.ModLoader;

namespace Redemption.DamageClasses
{
    public class RitualistClass : DamageClass
    {
        public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
        {
            if (damageClass == Generic)
                return StatInheritanceData.Full;

            return StatInheritanceData.None;
        }

        public override bool GetEffectInheritance(DamageClass damageClass) => false;

        public override void SetDefaultStats(Player player)
        {
        }
        public override bool UseStandardCritCalcs => true;
    }
    public class RitualistDaggerClass : RitualistClass
    {
        public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
        {
            if (damageClass == Generic || damageClass == GetInstance<RitualistClass>())
                return StatInheritanceData.Full;

            if (damageClass == Melee)
                return new StatInheritanceData(
                damageInheritance: 0f,
                critChanceInheritance: 0f,
                attackSpeedInheritance: .4f,
                armorPenInheritance: 0f,
                knockbackInheritance: 0f
            );

            return StatInheritanceData.None;
        }

        public override bool GetEffectInheritance(DamageClass damageClass)
        {
            if (damageClass == Melee || damageClass == GetInstance<RitualistClass>())
                return true;

            return false;
        }
    }
}