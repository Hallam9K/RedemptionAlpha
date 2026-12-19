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
    public class WinterhornAmulet : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.IceS, ElementID.NatureS);
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 38;
            Item.value = Item.sellPrice(0, 2);
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            modPlayer.bewitchedFoxglove = true;
            modPlayer.ironfurAmulet = true;
            modPlayer.ElementalResistance[ElementID.Ice] += 0.08f;
            modPlayer.ElementalResistance[ElementID.Nature] += 0.08f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BewitchedFoxglove>()
                .AddIngredient<IronfurAmulet>()
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int fairyCount = Main.LocalPlayer.RedemptionPlayerBuff().bewitchedFoxgloveCount;
            TooltipLine tooltip1Line = new(Mod, "Tooltip3", Language.GetTextValue("Mods.Redemption.Items.BewitchedFoxglove.SpecialTooltip", fairyCount));
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip4"));
            if (tooltipLocation != -1)
                tooltips.Insert(tooltipLocation + 1, tooltip1Line);

            if (!Main.LocalPlayer.RedemptionPlayerBuff().ironfurAmulet)
                return;
            int defenseCount = Main.LocalPlayer.RedemptionPlayerBuff().ironfurAmuletBonus;
            TooltipLine tooltip2Line = new(Mod, "TooltipSpecial2", Language.GetTextValue("Mods.Redemption.Items.IronfurAmulet.SpecialTooltip", defenseCount));
            int tooltipLocation2 = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation2 != -1)
                tooltips.Insert(tooltipLocation2, tooltip2Line);

            Main.LocalPlayer.RedemptionPlayerBuff().ironfurAmuletBonus = 0;
        }
    }
}
