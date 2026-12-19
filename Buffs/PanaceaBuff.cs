using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class PanaceaBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Panacea");
            // Description.SetDefault("You feel great");
            Main.buffNoTimeDisplay[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.RedemptionRad().radiationLevel = 0;
            player.ClearBuff(BuffType<HeadacheDebuff>());
            player.ClearBuff(BuffType<NauseaDebuff>());
            player.ClearBuff(BuffType<FatigueDebuff>());
            player.ClearBuff(BuffType<FeverDebuff>());
            player.ClearBuff(BuffType<HairLossDebuff>());
            player.ClearBuff(BuffType<SkinBurnDebuff>());
            player.ClearBuff(BuffType<RadiationDebuff>());
        }
    }
}