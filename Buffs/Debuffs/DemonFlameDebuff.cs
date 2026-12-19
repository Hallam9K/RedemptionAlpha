using Redemption.BaseExtension;
using Redemption.CrossMod;
using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class DemonFlameDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.pvpBuff[Type] = true;

            BuffSets.IsFireDebuff[Type] = true;
            ThoriumHelper.AddPlayerDoTBuffID(Type);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.RedemptionPlayerBuff().demonFlame = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().demonFlame = true;
        }
    }
}