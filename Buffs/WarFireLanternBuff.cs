using Redemption.DamageClasses;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class WarFireLanternBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(GetInstance<RitualistClass>()) *= 1.1f;
        }
    }
}