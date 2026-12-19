using Terraria.ModLoader;

namespace Redemption.Prefixes
{
    public class UncannyPrefix : ModPrefix
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f - 0.05f;
            knockbackMult *= 1f - 0.05f;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f - 0.014f;
        }
    }
}