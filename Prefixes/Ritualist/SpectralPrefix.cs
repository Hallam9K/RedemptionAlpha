using Redemption.BaseExtension;
using Terraria;

namespace Redemption.Prefixes
{
    public class SpectralPrefix : ModPrefixRit
    {
        public override void ModifyValue(ref float valueMult)
        {
            valueMult *= 1f + 0.017f;
        }
        public override void Apply(Item item)
        {
            item.Redemption().SpiritScalePrefix *= 1.09f;
        }
    }
}