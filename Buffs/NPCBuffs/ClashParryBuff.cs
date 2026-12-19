using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.NPCBuffs
{
    public class ClashParryBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.ParryDamageBuff;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().clashedBuff = true;
        }
    }
}