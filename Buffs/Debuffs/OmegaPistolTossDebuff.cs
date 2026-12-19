using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class OmegaPistolTossDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
        }
    }
}