using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class AthameBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(GetInstance<RitualistClass>()) += .4f;
            if (player.buffTime[buffIndex] <= 2)
            {
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-7f);
            }
        }
    }
}
