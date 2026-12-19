using Redemption.BaseExtension;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class WellFed4 : ModBuff
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Delightfully Indulged");
            // Description.SetDefault("Massive improvements to all stats");
            Main.buffNoTimeDisplay[Type] = false;
            BuffID.Sets.IsWellFed[Type] = true;
            BuffID.Sets.IsFedState[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.RedemptionPlayerBuff().wellFed4 = true;
            player.wellFed = true;
            player.moveSpeed *= 1.5f;
            player.statDefense += 6;
            player.pickSpeed *= 0.7f;
            player.GetAttackSpeed(DamageClass.Melee) *= 1.2f;
            player.GetKnockback(DamageClass.Summon).Base += 1.5f;
            player.GetDamage<GenericDamageClass>() += 0.15f;
            player.GetCritChance<GenericDamageClass>() += 6f;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.lifeRegen += 100;
            npc.RedemptionNPCBuff().wellFed4 = true;
        }
    }
}
