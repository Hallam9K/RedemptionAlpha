using Redemption.Globals.Players;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class AscensionBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<RitualistPlayer>().SpiritLevelMinCap += 1;
        }
    }
}