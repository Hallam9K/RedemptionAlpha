using Redemption.BaseExtension;
using Redemption.Globals.Players;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class TranscendentBinds : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 36;
            Item.value = Item.sellPrice(0, 3, 40, 20);
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CelestialMagnet)
                .AddIngredient<SpectralBond>()
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += player.GetModPlayer<RitualistPlayer>().SpiritLevel + 1;
            player.GetModPlayer<RitualistPlayer>().spiritMonocle = true;
            player.GetModPlayer<RitualistPlayer>().transcendentBinds = true;
            player.RedemptionPlayerBuff().statSpiritScale += .05f;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int defenseBonus = Main.LocalPlayer.GetModPlayer<RitualistPlayer>().SpiritLevel + 1;
            int critBonus = (Main.LocalPlayer.GetModPlayer<RitualistPlayer>().SpiritLevel + 1) * 2;
            TooltipLine tooltip1Line = new(Mod, "Tooltip1", Language.GetTextValue("Mods.Redemption.Items.SpectralBond.SpecialTooltip", defenseBonus, critBonus));
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
                tooltips.Insert(tooltipLocation, tooltip1Line);
        }
    }
}