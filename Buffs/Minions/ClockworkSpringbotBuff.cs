using Redemption.Projectiles.Minions;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Minions
{
    public class ClockworkSpringbotBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ProjectileType<ClockworkSpringbot_Proj>()] <= 0)
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}