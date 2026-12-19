using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class GraceBlessingBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }
    }
}