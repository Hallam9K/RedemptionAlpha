using Microsoft.CodeAnalysis.CSharp.Syntax;
using Redemption.Globals;
using Redemption.Globals.Players;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class EerieSash : ModItem
    {
        public override void SetStaticDefaults()
        {
            //Tooltip.SetDefault("The number of uses decreases based on your current Spirit Level");
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 32;
            Item.value = Item.sellPrice(0, 0, 35, 0);
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Silk, 10)
                .AddIngredient(ItemID.VilePowder, 30)
                .AddTile(TileID.Loom)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.Silk, 10)
                .AddIngredient(ItemID.ViciousPowder, 30)
                .AddTile(TileID.Loom)
                .Register();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<RitualistPlayer>().eerieSash = true;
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
    }
}