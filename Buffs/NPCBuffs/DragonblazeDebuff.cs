using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.NPCBuffs
{
    public class DragonblazeDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Dragonblaze");
            // Description.SetDefault("grrr");
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffSets.IsFireDebuff[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().dragonblaze = true;
        }
    }
}