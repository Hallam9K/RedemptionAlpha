using Terraria.ModLoader;

namespace Redemption.Backgrounds
{
    public class RuinedKingdomUgBgStyle : ModUndergroundBackgroundStyle
    {
        public override void FillTextureArray(int[] textureSlots)
        {
            textureSlots[0] = BackgroundTextureLoader.GetBackgroundSlot("Redemption/Backgrounds/RuinedKingdomUG0");
            textureSlots[1] = BackgroundTextureLoader.GetBackgroundSlot("Redemption/Backgrounds/RuinedKingdomUG1");
            textureSlots[2] = BackgroundTextureLoader.GetBackgroundSlot("Redemption/Backgrounds/RuinedKingdomUG2");
            textureSlots[3] = BackgroundTextureLoader.GetBackgroundSlot("Redemption/Backgrounds/RuinedKingdomUG3");
        }
    }
}