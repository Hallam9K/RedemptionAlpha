using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.NPCBuffs
{
    public class ElectrifiedDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Electrified;

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Electrified");
            Main.debuff[Type] = true;
            BuffID.Sets.GrantImmunityWith[Type].Add(BuffID.Electrified);
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().electrified = true;
        }
    }
}
