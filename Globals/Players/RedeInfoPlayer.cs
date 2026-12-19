using Terraria;
using Terraria.ModLoader;

namespace Redemption.Globals.Players
{
    public class RedeInfoPlayer : ModPlayer
    {
        public bool showLifeRegen;
        public override void ResetInfoAccessories()
        {
            showLifeRegen = false;
        }
        public override void RefreshInfoAccessoriesFromTeamPlayers(Player otherPlayer)
        {
            if (otherPlayer.GetModPlayer<RedeInfoPlayer>().showLifeRegen)
            {
                showLifeRegen = true;
            }
        }
    }
}