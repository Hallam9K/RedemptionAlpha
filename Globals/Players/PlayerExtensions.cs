using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Globals.Players;

public static class PlayerExtensions
{
    extension(Player player)
    {
        public void SyncControls()
        {
            if (Main.myPlayer == player.whoAmI)
                NetMessage.SendData(MessageID.PlayerControls, number: player.whoAmI);
        }

        public int TotalUseTime => CombinedHooks.TotalUseTime(player.HeldItem.useTime, player, player.HeldItem);
    }
}