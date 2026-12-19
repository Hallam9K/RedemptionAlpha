using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.NPCBuffs
{
    public class CrownedBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.buffTime[buffIndex] = 10;

            npc.RedemptionNPCBuff().crowned = true;
            npc.Redemption().moveSpeed *= 1.4f;
            npc.defense = (int)(npc.defDefense * 1.2f);
            npc.damage = (int)(npc.defDamage * 1.1f);
        }
    }
}