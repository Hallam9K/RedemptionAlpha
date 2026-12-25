using Redemption.BaseExtension;
using Redemption.Buffs.Cooldowns;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class TitaniumScalpelBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.RedemptionPlayerBuff().titaniumScalpelBuff = true;
            if (player.buffTime[buffIndex] <= 2)
            {
                player.AddBuff(BuffType<TitaniumScalpelCooldown>(), 180 * 60);
            }
        }
    }
}