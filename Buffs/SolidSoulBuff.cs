using Redemption.Globals.Players;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class SolidSoulBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            RitualistPlayer ritPlayer = player.GetModPlayer<RitualistPlayer>();
            ritPlayer.solidSoul = true;
            if (ritPlayer.solidSoulCD > 0)
                player.statDefense += 12;
        }
    }
}