using Terraria.ModLoader;

namespace Redemption.Prefixes
{
    public class ReverentPrefix : ModPrefix
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f + 0.2f;
            knockbackMult *= 1f + 0.05f;
            useTimeMult *= 1f - 0.2f;
            critBonus -= 100;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 0.25f;
        }
    }
}
