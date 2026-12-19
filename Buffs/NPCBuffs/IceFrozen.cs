using Redemption.BaseExtension;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.NPCBuffs
{
    public class IceFrozen : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Frozen;

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Frozen");
            // Description.SetDefault("brrr");
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().iceFrozen = true;
            if (npc.buffTime[buffIndex] <= 1)
            {
                SoundEngine.PlaySound(SoundID.Item27, npc.position);
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(npc.position, npc.width, npc.height, DustID.Ice);
            }
        }
    }
}