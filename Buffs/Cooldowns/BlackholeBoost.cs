using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.Cooldowns
{
    public class BlackholeBoost : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = false;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<RitualistPlayer>().blackholeEffect = false;

            int num = player.GetModPlayer<RitualistPlayer>().blackholeCount;
            player.GetDamage(GetInstance<RitualistClass>()) *= 1 + (.04f * num);
            player.statLifeMax2 += num * 20;

            if (player.buffTime[buffIndex] <= 2)
            {
                player.GetModPlayer<RitualistPlayer>().blackholeCount = 0;
            }
        }
    }
}
