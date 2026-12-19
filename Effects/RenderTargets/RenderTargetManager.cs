using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Effects.RenderTargets
{
    public class RenderTargetManager : ModSystem
    {
        public static RenderTargetManager Instance;
        public static Vector2 lastViewSize;
        public BasicLayer BasicLayer;
        public override void OnModLoad()
        {
            Instance = this;
            BasicLayer = new BasicLayer();
            On_Main.DrawNPCs += (orig, self, behindTiles) =>
            {
                DrawLayers(Main.spriteBatch);
                orig(self, behindTiles);
            };
            Main.OnResolutionChanged += CheckScreenSize;
            Main.OnPreDraw += (gameTime) => { PreDrawLayers(Main.spriteBatch, Main.graphics.GraphicsDevice); };
        }
        public override void Unload()
        {
            Instance = null;
            BasicLayer = null;
            On_Main.DrawNPCs -= (orig, self, behindTiles) =>
            {
                DrawLayers(Main.spriteBatch);
                orig(self, behindTiles);
            };
            Main.OnResolutionChanged -= CheckScreenSize;
            Main.OnPreDraw -= (gameTime) => { PreDrawLayers(Main.spriteBatch, Main.graphics.GraphicsDevice); };
        }
        public void CheckScreenSize(Vector2 obj)
        {
            if (!Main.dedServ && lastViewSize != Main.ViewSize)
                UpdateRenderTargets();
        }
        public void UpdateRenderTargets()
        {
            if (!Main.dedServ)
            {
                Main.QueueMainThreadAction(() =>
                {
                    BasicLayer.Target = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
                    BasicLayer.EffectTarget = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
                });
            }
        }
        public void PreDrawLayers(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
        {
            RenderTargetBinding[] previousTargets = graphicsDevice.GetRenderTargets();

            if (BasicLayer?.Sprites.Count > 0)
                BasicLayer.PreDrawLayer(spriteBatch, graphicsDevice);
            graphicsDevice.SetRenderTargets(previousTargets);
        }
        private void DrawLayers(SpriteBatch spriteBatch)
        {
            spriteBatch.End();
            if (BasicLayer?.Sprites.Count > 0)
                BasicLayer.DrawLayer(spriteBatch);
            spriteBatch.BeginDefault();
        }
    }
}
