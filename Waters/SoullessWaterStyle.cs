using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Gores.Misc;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Waters
{
    public class SoullessWaterStyle : ModWaterStyle
    {
        public override int ChooseWaterfallStyle() => Find<ModWaterfallStyle>("Redemption/SoullessWaterfallStyle").Slot;
        public override int GetSplashDust() => Find<ModDust>("Redemption/SoullessWaterSplash").Type;
        public override int GetDropletGore() => GoreType<SoullessDroplet>();
        public override void LightColorMultiplier(ref float r, ref float g, ref float b)
        {
            if (Main.LocalPlayer.RedemptionPlayerBuff().anglerPot)
            {
                r = 1f;
                g = 1f;
                b = 1f;
            }
            else
            {
                if (SoullessArea.InAquaductArea(Main.LocalPlayer))
                {
                    r = .95f;
                    g = .95f;
                    b = .95f;
                }
                else
                {
                    r = 0f;
                    g = 0f;
                    b = 0f;
                }
            }
        }
        public override Color BiomeHairColor()
        {
            return Color.Black;
        }
    }
}