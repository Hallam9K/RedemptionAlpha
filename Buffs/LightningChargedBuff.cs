using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class LightningChargedBuff : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetAttackSpeed(DamageClass.Ranged) += 0.3f;
            player.moveSpeed *= 1.1f;
        }
    }
}