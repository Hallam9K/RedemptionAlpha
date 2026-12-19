using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class OmegaPistolTossBuff : ModBuff
    {
        public override bool ReApply(Player player, int time, int buffIndex)
        {
            player.buffType[buffIndex] = BuffType<OmegaPistolTossBuff2>();
            player.buffTime[buffIndex] = 600;
            return true;
        }
    }
    public class OmegaPistolTossBuff2 : ModBuff
    {
        public override bool ReApply(Player player, int time, int buffIndex)
        {
            player.buffType[buffIndex] = BuffType<OmegaPistolTossBuff3>();
            player.buffTime[buffIndex] = 600;
            return true;
        }
    }
    public class OmegaPistolTossBuff3 : ModBuff
    {
    }
}