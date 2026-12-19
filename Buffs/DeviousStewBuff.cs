using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class DeviousStewBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.lavaRose = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Fire] += .12f;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Shadow] += .08f;
        }
    }
}