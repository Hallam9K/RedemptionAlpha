using Terraria.ModLoader;

namespace Redemption.Prefixes
{
    public class SacrilegiousPrefix : ModPrefix
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f + 0.1f;
            knockbackMult *= 1f + 0.15f;
            useTimeMult *= 1f - 0.05f;
            critBonus += 10;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.21f;
        }
    }
}