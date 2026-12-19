using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class ShinkiteBuff2 : ModBuff
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Delightfully Indulged");
            // Description.SetDefault("Massive improvements to all stats");
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed *= 2;
            player.GetDamage<MeleeDamageClass>() *= 1.4f;
            player.GetAttackSpeed(DamageClass.Melee) *= 1.4f;
        }
    }
}
