using Redemption.BaseExtension;
using Terraria;

namespace Redemption.Prefixes
{
    public class SpellbindingPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            useTimeMult *= 1.12f;
            critBonus += 12;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.015f;
        }
        public override void Apply(Item item)
        {
            item.Redemption().SpiritScalePrefix *= 1.14f;
        }
    }
}