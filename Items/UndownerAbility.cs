using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class UndownerAbility : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.rare = ItemRarityID.Green;
            Item.useAnimation = 45;
            Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return false;

            player.RedemptionAbility().Spiritwalker = false;
            player.RedemptionAbility().Stardash = false;
            player.RedemptionAbility().StardashOff = false;
            player.RedemptionAbility().Truesight = false;

            NetMessage.SendData(MessageID.SyncPlayer);

            return true;
        }
    }
}
