using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class MantleBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            float playerHealth = (float)player.statLife / player.statLifeMax2;
            player.RedemptionPlayerBuff().knockbackResist *= MathHelper.Lerp(.2f, .8f, playerHealth);
            player.endurance += MathHelper.Lerp(.15f, .05f, playerHealth);
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Earth] += .05f;
        }
    }
}