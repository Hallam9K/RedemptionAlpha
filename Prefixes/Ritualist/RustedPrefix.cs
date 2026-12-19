using Redemption.BaseExtension;
using Terraria;

namespace Redemption.Prefixes
{
    public class RustedPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f - 0.12f;
            critBonus -= 4;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f - 0.06f;
        }
        public override void Apply(Item item)
        {
            item.Redemption().SpiritScalePrefix *= 0.88f;
        }
    }
}