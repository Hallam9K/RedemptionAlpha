using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class ShinkiteBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Delightfully Indulged");
            // Description.SetDefault("Massive improvements to all stats");
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            float num = player.ownedProjectileCounts[ProjectileType<ShinkiteImp>()];
            player.moveSpeed *= 1 + num / 15;
            player.statDefense += (int)(num * 4);
            player.GetDamage<MeleeDamageClass>() += num * 0.03f;
            player.GetAttackSpeed(DamageClass.Melee) *= 1 + (num / 30);
        }
    }
}
