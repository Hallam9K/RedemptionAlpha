using Terraria.ModLoader;

namespace Redemption.Textures.Hairs
{
    public class RagnosHair : ModHair
    {
        public override string AltTexture => Texture;
        public override Gender RandomizedCharacterCreationGender => Gender.Unspecified;
        public override bool AvailableDuringCharacterCreation => true;
    }
}