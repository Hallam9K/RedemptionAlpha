using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.NPCBuffs
{
    public class SoakedDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().soaked = true;
            npc.AddBuff(BuffID.Wet, 2);
            if (npc.HasBuff(BuffID.OnFire))
            {
                int index = npc.FindBuffIndex(BuffID.OnFire);
                npc.DelBuff(index);
            }
        }
    } 
}