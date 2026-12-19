using Redemption.BaseExtension;
using Redemption.CrossMod;
using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class SpiritVenom : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = true;

            BuffSets.IsPoisonDebuff[Type] = true;
            ThoriumHelper.AddPlayerDoTBuffID(Type);
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.RedemptionPlayerBuff().spiritVenom = true;
        }
    }
}