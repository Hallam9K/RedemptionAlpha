using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PreHM;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.HM
{
    public class ShadowflameMantle : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ShadowS, ElementID.FireS);
        public override void SetStaticDefaults()
        {
            ElementID.ItemFire[Type] = true;
            ElementID.ItemShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 46;
            Item.value = Item.sellPrice(0, 2, 35);
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Shadow] += 0.12f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Fire] += 0.12f;
            player.GetModPlayer<RitualistPlayer>().eerieSash = true;
            player.GetModPlayer<RitualistPlayer>().shadowflameTalisman = true;

            if (hideVisual)
                return;

            player.GetModPlayer<ShadowflameTalisman_Player>().shadowflameTalisman = true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int Amt = 9 - Main.LocalPlayer.GetModPlayer<RitualistPlayer>().SpiritLevel;
            string end = RedeHelper.NumberSuffix(Amt);

            TooltipLine tooltip1Line = new(Mod, "Tooltip1", Language.GetTextValue("Mods.Redemption.Items.EerieSash.SpecialTooltip", Amt + end));
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
                tooltips.Insert(tooltipLocation, tooltip1Line);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EerieSash>()
                .AddIngredient<ShadowflameTalisman>()
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}