using Redemption.CrossMod;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class LaceratedDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Lacerated");
            // Description.SetDefault("A deep cut");
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.pvpBuff[Type] = true;
            BuffID.Sets.GrantImmunityWith[Type].Add(BuffID.Bleeding);
            BuffID.Sets.GrantImmunityWith[Type].Add(BuffID.BloodButcherer);

            ThoriumHelper.AddPlayerDoTBuffID(Type);
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<BuffPlayer>().lacerated = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<BuffNPC>().lacerated = true;
        }
    }
}