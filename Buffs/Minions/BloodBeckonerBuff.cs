using Redemption.Projectiles.Minions.BloodBeckoner;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Minions
{
    public class BloodBeckonerBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ProjectileType<BloodBeckonerMinion>()] > 0)
                player.buffTime[buffIndex] = 18000;
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}