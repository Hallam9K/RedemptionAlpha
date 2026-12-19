using Redemption.Globals.Players;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.UI.InfoDisplayUI
{
    public class LifeRegenInfoDisplay : InfoDisplay
    {
        public static LocalizedText LifeRegenText { get; private set; }

        public override void SetStaticDefaults()
        {
            LifeRegenText = this.GetLocalization("LifeRegenText");
        }

        public override string HoverTexture => Texture + "_Hover";

        public override bool Active()
        {
            return Main.LocalPlayer.GetModPlayer<RedeInfoPlayer>().showLifeRegen;
        }

        public override string DisplayValue(ref Color displayColor, ref Color displayShadowColor)
        {
            return LifeRegenText.Format(Main.LocalPlayer.lifeRegen / 2);
        }
    }
}