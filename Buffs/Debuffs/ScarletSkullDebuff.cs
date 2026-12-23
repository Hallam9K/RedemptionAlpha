using Redemption.BaseExtension;
using Redemption.CrossMod;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class ScarletSkullDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            Main.debuff[Type] = true;

            ThoriumHelper.AddPlayerStatusBuffID(Type);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.bleed = true;
            if (player.lifeRegen > 0)
                player.lifeRegen = 0;

            if (player.lifeRegenCount > 0)
                player.lifeRegenCount = 0;

            player.lifeRegenTime = 0;
            player.RedemptionPlayerBuff().scarletSkullHaunted = true;
        }
    }
}