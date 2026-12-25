using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Effects;

namespace Redemption.Effects.RenderTargets
{
    public class TimeDistortionTarget : HookGroup
    {
        public static RenderTarget2D dustMask;

        public static bool canUseTarget = false;
        public static bool targetDustExist = false;
        public override void Load()
        {
            if (Main.dedServ)
                return;

            On_Main.DoDraw += On_Main_DoDraw;
            On_FilterManager.CanCapture += On_FilterManager_CanCapture;

            Main.OnResolutionChanged += (Vector2 obj) => CreateRenders();
            On_Main.CheckMonoliths += DrawTargets;
            On_Main.DrawInfernoRings += On_Main_DrawInfernoRings;
            CreateRenders();
        }

        public override void Unload()
        {
            if (Main.dedServ)
                return;

            On_Main.DoDraw -= On_Main_DoDraw;
            On_FilterManager.CanCapture -= On_FilterManager_CanCapture;

            Main.OnResolutionChanged -= (Vector2 obj) => CreateRenders();
            On_Main.CheckMonoliths -= DrawTargets;
            On_Main.DrawInfernoRings -= On_Main_DrawInfernoRings;
        }
        private void CreateRenders()
        {
            if (Main.dedServ)
                return;

            Main.QueueMainThreadAction(() =>
            {
                if (dustMask != null && !dustMask.IsDisposed)
                    dustMask.Dispose();
                dustMask = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
            });
        }
        Asset<Texture2D> tex;
        private void DrawTargets(On_Main.orig_CheckMonoliths orig)
        {
            orig();

            canUseTarget = false;
            
            if (Main.dedServ)
                return;

            if (dustMask == null || dustMask.IsDisposed)
                return;

            SpriteBatch sb = Main.spriteBatch;
            GraphicsDevice gd = Main.graphics.GraphicsDevice;
            RenderTargetBinding[] oldtargets = gd.GetRenderTargets();
            targetDustExist = false;

            gd.SetRenderTarget(dustMask);
            gd.Clear(Color.Transparent);
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.ZoomMatrix);
           
            tex ??= Request<Texture2D>("Redemption/Textures/TransitionTex");
            foreach (Dust dust in Main.dust)
            {
                if (dust.active && dust.type == DustType<TimeDistortionDust>())
                {
                    int alpha = 255 - dust.alpha;
                    targetDustExist = true;
                    sb.Draw(tex.Value, dust.position - Main.screenPosition, null, Color.White with { A = (byte)alpha }, dust.rotation, tex.Size() / 2, dust.scale, SpriteEffects.None, 0);
                }
            }
            sb.End();

            canUseTarget = true;
            gd.SetRenderTargets(oldtargets);
        }
        private bool On_FilterManager_CanCapture(On_FilterManager.orig_CanCapture orig, FilterManager self)
        {
            if (Main.WaveQuality == 0)
                return true;

            return orig(self);
        }
        private void On_Main_DoDraw(On_Main.orig_DoDraw orig, Main self, GameTime gameTime)
        {
            if (Main.WaveQuality == 0 && Filters.Scene._activeFilterCount == 0)
                Filters.Scene._activeFilterCount = 1;

            orig(self, gameTime);
        }
        private void On_Main_DrawInfernoRings(On_Main.orig_DrawInfernoRings orig, Main self)
        {
            orig(self);

            if (!canUseTarget || !targetDustExist)
                return;

            if (dustMask == null || dustMask.IsDisposed || Main.screenTarget == null || Main.screenTarget.IsDisposed)
                return;

            RenderTargetBinding[] oldtargets = Main.graphics.GraphicsDevice.GetRenderTargets();
            SpriteBatch sb = Main.spriteBatch;
            GraphicsDevice gd = Main.graphics.GraphicsDevice;

            sb.End();
            gd.SetRenderTarget(Main.screenTargetSwap);
            gd.Clear(Color.Transparent);
            sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Matrix.Identity);
            sb.Draw(Main.screenTarget, Vector2.Zero, Color.White);

            sb.End();
            gd.SetRenderTargets(oldtargets);
            gd.Textures[1] = Request<Texture2D>("Redemption/Textures/Noise/seamlessNoise").Value;

            Effect effect = Request<Effect>("Redemption/Effects/ChronoFreeze", AssetRequestMode.ImmediateLoad).Value;
            if (effect != null)
            {
                effect.Parameters["Mask"]?.SetValue(dustMask);
                effect.Parameters["Time"]?.SetValue(Main.GameUpdateCount);
                effect.Parameters["Strength"]?.SetValue(0.1f);
                effect.Parameters["MaskStrength"]?.SetValue(1);
                effect.Parameters["OffsetR"]?.SetValue(new Vector2(0.1f, 0.2f) * 10);
                effect.Parameters["OffsetG"]?.SetValue(new Vector2(0.005f, 0f) * 10);
                effect.Parameters["OffsetB"]?.SetValue(new Vector2(-0.1f, -0.2f) * 10);
                gd.Textures[1] = Request<Texture2D>("Redemption/Textures/Noise/seamlessNoise").Value;

                sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, default, RasterizerState.CullNone, effect, Matrix.Identity);
                effect.CurrentTechnique.Passes[0].Apply();
                sb.Draw(Main.screenTargetSwap, Vector2.Zero, Color.White);
                sb.End();
            }
            sb.Begin();
        }
    }
}