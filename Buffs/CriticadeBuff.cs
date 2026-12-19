using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class CriticadeBuff : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.buffTime[buffIndex] <= 2)
            {
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-7f);
            }
        }
        public override bool RightClick(int buffIndex)
        {
            return false;
        }
    }
}
