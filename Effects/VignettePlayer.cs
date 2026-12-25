using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace Redemption.Effects
{
    [Autoload(Side = ModSide.Client)]
    class VignettePlayer : ModPlayer
    {
        private bool _lastTickVignetteActive;
        private bool _vignetteActive;
        private Vector2 _targetPosition;
        private float _opacity;
        private float _radius;
        private float _fadeDistance;
        private Color _color;

        public void SetVignette(float radius, float colorFadeDistance, float opacity) => SetVignette(radius, colorFadeDistance, opacity, Color.Black, Main.screenPosition);

        public void SetVignette(float radius, float colorFadeDistance, float opacity, Color color, Vector2 targetPosition)
        {
            _radius = radius;
            _targetPosition = targetPosition;
            _fadeDistance = colorFadeDistance;
            _color = color;
            _opacity = opacity;
            _vignetteActive = true;
        }

        public override void PostUpdateMiscEffects()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            
            Redemption.vignetteShader.UseColor(_color);
            Redemption.vignetteShader.UseIntensity(_opacity);
            Redemption.vignetteEffect.Value.Parameters["Radius"]?.SetValue(_radius);
            Redemption.vignetteEffect.Value.Parameters["FadeDistance"]?.SetValue(_fadeDistance);
            
            Player.ManageSpecialBiomeVisuals("MoR:Vignette", _vignetteActive || _lastTickVignetteActive, _targetPosition);

            _lastTickVignetteActive = _vignetteActive;
            _vignetteActive = false;
        }
    }
}
