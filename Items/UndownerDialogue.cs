using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class UndownerDialogue : ModItem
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
            if (Main.myPlayer != player.whoAmI)
                return false;

            for (int i = 0; i < player.RedemptionDialogue().talkComplete.Length; i++)
                player.RedemptionDialogue().talkComplete[i] = false;
            for (int i = 0; i < player.RedemptionSubworld().dylithDialogue.Length; i++)
                player.RedemptionSubworld().dylithDialogue[i] = false;

            return true;
        }
    }
}
