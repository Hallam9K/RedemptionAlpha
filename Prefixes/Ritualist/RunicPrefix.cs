namespace Redemption.Prefixes
{
    public class RunicPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            critBonus += 5;
            useTimeMult *= 1f - 0.15f;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.012f;
        }
    }
}
