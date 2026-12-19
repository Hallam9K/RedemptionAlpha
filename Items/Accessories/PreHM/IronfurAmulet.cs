using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    [AutoloadEquip(EquipType.Neck)]
    public class IronfurAmulet : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.IceS);
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 48;
            Item.value = Item.sellPrice(0, 1);
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            modPlayer.ironfurAmulet = true;
            modPlayer.ElementalResistance[ElementID.Ice] += 0.12f;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!Main.LocalPlayer.RedemptionPlayerBuff().ironfurAmulet)
                return;
            int defenseCount = Main.LocalPlayer.RedemptionPlayerBuff().ironfurAmuletBonus;
            TooltipLine tooltip1Line = new(Mod, "Tooltip2", Language.GetTextValue("Mods.Redemption.Items.IronfurAmulet.SpecialTooltip", defenseCount));
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
                tooltips.Insert(tooltipLocation, tooltip1Line);

            Main.LocalPlayer.RedemptionPlayerBuff().ironfurAmuletBonus = 0;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Leather, 2)
                .AddIngredient<PureIronAlloy>(5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
