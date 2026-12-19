using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Dusts
{
    public class YellowBloodDust : ModDust
    {
        public override void SetStaticDefaults()
        {
            UpdateType = DustID.GreenBlood;
        }
    }
}