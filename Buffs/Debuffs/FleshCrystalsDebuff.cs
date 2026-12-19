using Redemption.BaseExtension;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class FleshCrystalsDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.RedemptionPlayerBuff().fleshCrystals = true;
            player.statDefense -= 11;
            player.moveSpeed *= 0.70f;
            player.AddBuff(BuffType<HemorrhageDebuff>(), 1800);
            player.AddBuff(BuffType<NecrosisDebuff>(), 3600);
            Lighting.AddLight(player.Center, Color.LimeGreen.ToVector3() * 0.7f);
        }
    }
}