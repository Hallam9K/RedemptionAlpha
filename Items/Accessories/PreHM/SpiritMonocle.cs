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
    [AutoloadEquip(EquipType.Face)]
    public class SpiritMonocle : ModItem
    {
        public override void SetStaticDefaults()
        {
            //Tooltip.SetDefault("The increase is based on 3x your current Spirit Level");
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 28;
            Item.value = Item.sellPrice(0, 0, 20, 40);
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RedeRecipe.SilverRecipeGroup, 4)
                .AddIngredient(ItemID.Lens, 6)
                .AddIngredient(ItemID.Chain, 1)
                .AddIngredient<LostSoul>(6)
                .AddTile(TileID.Anvils)
                .Register();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<RitualistPlayer>().spiritMonocle = true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int critBonus = (Main.LocalPlayer.GetModPlayer<RitualistPlayer>().SpiritLevel + 1) * 2;
            TooltipLine tooltip1Line = new(Mod, "Tooltip1", Language.GetTextValue("Mods.Redemption.Items.SpiritMonocle.SpecialTooltip", critBonus));
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
                tooltips.Insert(tooltipLocation, tooltip1Line);
        }
    }
}