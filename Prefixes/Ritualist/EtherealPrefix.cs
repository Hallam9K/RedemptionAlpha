using Redemption.BaseExtension;
using Terraria;

namespace Redemption.Prefixes
{
    public class EtherealPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f + 0.1f;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.045f;
        }
        public override void Apply(Item item)
        {
            item.Redemption().SpiritScalePrefix *= 1.1f;
        }
    }
}