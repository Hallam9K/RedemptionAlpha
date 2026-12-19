using Redemption.BaseExtension;
using Redemption.Globals;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class PrisonKeyring : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 54;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = 1;
        }
        public override bool OnPickup(Player player)
        {
            if (SoullessArea.soullessBools[0] || player.whoAmI != Main.myPlayer || Main.netMode == NetmodeID.MultiplayerClient)
                return true;

            SoullessArea.soullessBools[0] = true;

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
            return true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;

            string text1 = "[i:Redemption/PrisonGateKey] x" + player.RedemptionSubworld().prisonKeyCount + " " + Lang.GetItemNameValue(ItemType<PrisonGateKey>());
            string text2 = "[i:Redemption/PrisonGateKey2] x" + player.RedemptionSubworld().prisonKeyCount2 + " " + Lang.GetItemNameValue(ItemType<PrisonGateKey2>());
            TooltipLine line = new(Mod, "KeyringLine", text1) { OverrideColor = new Color(210, 215, 255) };
            TooltipLine line2 = new(Mod, "KeyringLine2", text2) { OverrideColor = new Color(210, 215, 255) };
            tooltips.Insert(1, line);
            tooltips.Insert(2, line2);
        }
    }
}