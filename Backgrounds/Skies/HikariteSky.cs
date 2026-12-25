using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace Redemption.Backgrounds.Skies;
public class HikariteSky : CustomSky
{
    private bool isActive;
    private float intensity;
    public override float GetCloudAlpha() => MathHelper.Lerp(1, 0.2f, intensity);
    public override void Update(GameTime gameTime)
    {
        if (isActive && intensity < 1f)
            intensity += 0.01f;
        else if (!isActive && intensity > 0)
            intensity -= 0.01f;
    }
    private static Asset<Texture2D> noiseTexture => ModContent.Request<Texture2D>("Redemption/Textures/Noise/smearNoise");
    public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
    {
        Main.graphics.GraphicsDevice.Textures[1] = noiseTexture.Value;
        DrawHelper.SpriteBatchState state = Main.spriteBatch.SaveState();
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.PointClamp, DepthStencilState.Default, Main.Rasterizer, Redemption.hikariteSkyEffect.Value, Main.GameViewMatrix.EffectMatrix);
        Redemption.hikariteSkyEffect.Value.Parameters["intensity"]?.SetValue(intensity * 0.6f);
        Redemption.hikariteSkyEffect.Value.Parameters["alpha"]?.SetValue(intensity);

        if (maxDepth >= 3.40282347E+38f && minDepth < 3.40282347E+38f)
        {
            Redemption.hikariteSkyEffect.Value.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.005f);
            Rectangle rect2 = new Rectangle(0, 0, (int)(Main.screenWidth * Main.ForcedMinimumZoom), (int)(Main.screenHeight * Main.ForcedMinimumZoom));
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect2, Color.White);

            Redemption.hikariteSkyEffect.Value.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.003f);
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect2, Color.White);
        }

        Main.spriteBatch.End();
        Main.spriteBatch.Begin(state);
    }
    public override void Activate(Vector2 position, params object[] args) => isActive = true;

    public override void Deactivate(params object[] args) => isActive = false;

    public override void Reset() => isActive = false;

    public override bool IsActive() => isActive || intensity > 0;
}
