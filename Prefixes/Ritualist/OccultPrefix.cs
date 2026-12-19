namespace Redemption.Prefixes
{
    public class OccultPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f + .08f;
            useTimeMult *= 1f - .08f;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.004f;
        }
    }
}