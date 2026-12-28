using Redemption.Buffs.Cooldowns;
using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class BlackholeBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.immune = true;
            player.immuneTime = 60;
            player.controlUseItem = false;
            player.controlUseTile = false;
            player.GetModPlayer<RitualistPlayer>().blackholeEffect = true;
            if (player.buffTime[buffIndex] <= 2)
                player.AddBuff(BuffType<BlackholeBoost>(), 120 * 60);
        }
    }
}
