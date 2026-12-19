using Redemption.BaseExtension;
using Terraria;

namespace Redemption.Prefixes
{
    public class CovertPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f + 0.04f;
            useTimeMult *= 1f + 0.04f;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.01f;
        }
        public override void Apply(Item item)
        {
            item.Redemption().SpiritScalePrefix *= 1.08f;
        }
    }
}