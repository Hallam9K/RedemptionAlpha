namespace Redemption.Prefixes
{
    public class BloodthirstyPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f + 0.18f;
            critBonus -= 6;
            useTimeMult *= 1f + .06f;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.01f;
        }
    }
}