using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class ObliterationDrive : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 32;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = CustomSounds.OODashReady;
            Item.value = Item.sellPrice(0, 8, 0, 0);

            Item.expert = true;
            Item.noMelee = true;
            Item.mountType = MountType<ObliterationDrive_Mount>();
        }
        public override bool CanRightClick()
        {
            return true;
        }
        public override void RightClick(Player player)
        {
            player.GetModPlayer<ObliterationDrive_Player>().VisibleHitbox = !player.GetModPlayer<ObliterationDrive_Player>().VisibleHitbox;
        }
        public override bool ConsumeItem(Player player)
        {
            return false;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            string visible = Main.LocalPlayer.GetModPlayer<ObliterationDrive_Player>().VisibleHitbox ? "Enabled" : "Disabled";
            TooltipLine tooltip1Line = new(Mod, "Tooltip9", Language.GetTextValue("Mods.Redemption.Items.ObliterationDrive.SpecialTooltip", "Hitbox " + visible));
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip8"));
            if (tooltipLocation != -1)
                tooltips.Insert(tooltipLocation + 1, tooltip1Line);
        }
    }
}
