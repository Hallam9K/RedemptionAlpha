using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.ID;

namespace Redemption.Gores.Misc
{
    public class RuinedKingdomDroplet : ModGore
    {
        public override void SetStaticDefaults()
        {
            ChildSafety.SafeGore[Type] = true;
            GoreID.Sets.LiquidDroplet[Type] = true;

            UpdateType = GoreID.WaterDrip;
        }
    }
}