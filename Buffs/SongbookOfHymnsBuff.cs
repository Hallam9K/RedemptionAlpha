using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class SongbookOfHymnsBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetAttackSpeed(DamageClass.Generic) += 0.2f;
        }
    }
}