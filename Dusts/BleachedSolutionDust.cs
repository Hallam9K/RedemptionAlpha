using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Dusts
{
    public class BleachedSolutionDust : ModDust
    {
        public override void SetStaticDefaults()
        {
            UpdateType = DustID.PureSpray;
        }
    }
}