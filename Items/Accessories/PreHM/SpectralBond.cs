using Redemption.Globals.Players;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class SpectralBond : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 46;
            Item.value = Item.sellPrice(0, 0, 40, 20);
            Item.rare = ItemRarityID.Green;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Shackle)
                .AddIngredient<SpiritMonocle>()
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += player.GetModPlayer<RitualistPlayer>().SpiritLevel + 1;
            player.GetModPlayer<RitualistPlayer>().spiritMonocle = true;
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