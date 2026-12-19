using Redemption.BaseExtension;
using Terraria;

namespace Redemption.Prefixes
{
    public class BlasphemousPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f + .16f;
            useTimeMult *= 1f - .18f;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.017f;
        }
        public override void Apply(Item item)
        {
            item.Redemption().SpiritScalePrefix *= 0.8f;
        }
    }
}