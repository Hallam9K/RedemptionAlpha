namespace Redemption.Prefixes
{
    public class StainedPrefix : ModPrefixRit
    {
        public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
        {
            damageMult *= 1f - 0.12f;
            useTimeMult *= 1f + 0.14f;
        }
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f - 0.02f;
        }
    }
}