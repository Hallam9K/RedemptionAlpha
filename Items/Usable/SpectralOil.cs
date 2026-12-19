using Redemption.Globals;
using Redemption.Rarities;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class SpectralOil : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 42;
            Item.rare = RarityType<SoullessRarity>();
            Item.maxStack = 1;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;

            string text1 = Language.GetTextValue("Mods.Redemption.Items.SpectralOil.OilCount", SoullessArea.spectralOilCount);
            TooltipLine line = new(Mod, "SpectralOilLine", text1) { OverrideColor = new Color(210, 215, 255) };
            tooltips.Insert(1, line);
        }
    }
}