using Redemption.NPCs.Bosses.Warden;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class SoulSplitDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Soul Split");
            //Description.SetDefault("\"Your soul has fragmented!\"");
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            int CageCount = NPC.CountNPCS(NPCType<CagedSoul>());
            bool NoSoul = player.ownedProjectileCounts[ProjectileType<PlayerSoul_Proj>()] <= 0;
            if (CageCount > 0)
                player.statLifeMax2 = (int)(player.statLifeMax2 * (1f - CageCount / 10f));
            if (CageCount == 0 && NoSoul)
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
            else
                player.buffTime[buffIndex] = 18000;
        }
    }
}