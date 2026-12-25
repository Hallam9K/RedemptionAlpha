using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption
{
    public class SCAqRenderingSystem : ModSystem
    {
        public RenderTarget2D[] aqueductRenders = new RenderTarget2D[3];
        public static List<Action> aqueductReflectionCache = [];
        public override void Load()
        {
            Main.OnResolutionChanged += (Vector2 obj) => CreateRenders();
            On_TileDrawing.PostDrawTiles += DrawAqueductReflection;
            aqueductReflectionCache ??= [];
            CreateRenders();
        }
        public override void Unload()
        {
            Main.OnResolutionChanged -= (Vector2 obj) => CreateRenders();
            On_TileDrawing.PostDrawTiles -= DrawAqueductReflection;
            aqueductReflectionCache.Clear();
            aqueductReflectionCache = [];
        }

        Asset<Texture2D> tex1;
        Asset<Texture2D> tex2;
        Asset<Texture2D> tex3;
        Asset<Texture2D> circle;
        public List<Rectangle> aqueductReflectionRects = [SoullessArea.aquaZone, SoullessArea.aquaWaterReflectZone1];

        void DrawAqueductReflection(On_TileDrawing.orig_PostDrawTiles orig, TileDrawing self, bool solidLayer, bool forRenderTargets, bool intoRenderTargets)
        {
            orig(self, solidLayer, forRenderTargets, intoRenderTargets);

            if (!Lighting.NotRetro || !SubworldSystem.IsActive<SoullessSub>() || !SoullessArea.InAquaductArea(Main.LocalPlayer))
                return;
            SpriteBatch sb = Main.spriteBatch;
            GraphicsDevice gd = Main.graphics.GraphicsDevice;

            gd.SetRenderTarget(aqueductRenders[0]);
            gd.Clear(Color.Transparent);
            sb.Begin();
            sb.Draw(Main.screenTarget, Vector2.Zero, Color.White);
            sb.End();

            gd.SetRenderTarget(aqueductRenders[1]);
            gd.Clear(Color.Transparent);
            sb.Begin(SpriteSortMode.Immediate, BlendState.Additive); // Doesn't work with Deferred sorting

            tex1 ??= Request<Texture2D>("Redemption/Textures/Noise/waterNoise");
            tex2 ??= Request<Texture2D>("Redemption/Textures/Noise/waterNoiseAlt");
            tex3 ??= Request<Texture2D>("Redemption/Textures/Noise/waterNoiseAlt2");

            gd.Textures[1] = tex1.Value;
            gd.Textures[2] = tex2.Value;
            gd.Textures[3] = tex3.Value;

            Redemption.waterReflectionEffect.Value.CurrentTechnique.Passes[0].Apply();
            Redemption.waterReflectionEffect.Value.Parameters["time"]?.SetValue(Main.GlobalTimeWrappedHourly * 0.0005f);
            Redemption.waterReflectionEffect.Value.Parameters["totalAlpha"]?.SetValue(2);

            // How much the noise warps the entire thing, 0.005 is the best value I could find for the aqueducts specifically
            Redemption.waterReflectionEffect.Value.Parameters["offset"]?.SetValue(0.005f);

            Redemption.waterReflectionEffect.Value.Parameters["mainScale"]?.SetValue(10.75f);
            Redemption.waterReflectionEffect.Value.Parameters["secondaryScale"]?.SetValue(7.25f);
            Redemption.waterReflectionEffect.Value.Parameters["tertiaryScale"]?.SetValue(9.75f);

            // These variables are fraudelent, just keep them like this
            Redemption.waterReflectionEffect.Value.Parameters["mainDirection"]?.SetValue(new Vector2(MathF.Sin(Main.GlobalTimeWrappedHourly * -0.0255f) * 0.4f, -2.5f));
            Redemption.waterReflectionEffect.Value.Parameters["secondaryDirection"]?.SetValue(new Vector2(MathF.Sin(Main.GlobalTimeWrappedHourly * 0.025f) * 0.4f, -2.45f));
            Redemption.waterReflectionEffect.Value.Parameters["tertiaryDirection"]?.SetValue(new Vector2(0, -2));

            circle ??= Request<Texture2D>("Redemption/Textures/explosion_1");

            foreach (Rectangle rect in aqueductReflectionRects)
            {
                aqueductReflectionCache.Add(() =>
                sb.Draw(circle.Value, new Rectangle(rect.X - (int)Main.screenPosition.X, rect.Y - (int)Main.screenPosition.Y, rect.Width, rect.Height), Color.White));
            }

            foreach (Action action in aqueductReflectionCache)
            {
                action?.Invoke();
            }
            aqueductReflectionCache.Clear();
            sb.End();

            gd.SetRenderTarget(aqueductRenders[2]);
            gd.Clear(Color.Transparent);
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
            sb.Draw(Main.instance.tileTarget, Main.sceneTilePos - Main.screenPosition, Color.White);
            sb.Draw(Main.instance.tile2Target, Main.sceneTile2Pos - Main.screenPosition, Color.White);
            sb.Draw(Main.instance.wallTarget, Main.sceneWallPos - Main.screenPosition, Color.White);
            sb.End();

            gd.SetRenderTarget(Main.screenTarget);
            gd.Clear(Color.Transparent);
            sb.Begin();
            sb.Draw(aqueductRenders[0], Vector2.Zero, Color.White);
            sb.End();

            Color col = new Color(59, 61, 87);
            Main.tileBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            Redemption.invisibleMask.Value.CurrentTechnique.Passes[0].Apply();
            Redemption.invisibleMask.Value.Parameters["inverse"]?.SetValue(true);
            Redemption.invisibleMask.Value.Parameters["colOverride"]?.SetValue(col.ToVector4() * 10);
            gd.Textures[1] = aqueductRenders[2]; // Uses the combination of all tile targets as the mask
            Main.tileBatch.Draw(aqueductRenders[1], Vector2.Zero, Color.White);
            Main.tileBatch.End();
        }
        void CreateRenders()
        {
            if (Main.netMode != NetmodeID.Server)
                Main.QueueMainThreadAction(() =>
                {
                    for (int i = 0; i < aqueductRenders.Length; i++)
                    {
                        if (aqueductRenders[i] != null && !aqueductRenders[i].IsDisposed)
                            aqueductRenders[i].Dispose();
                        aqueductRenders[i] = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
                    }
                });
        }
    }
}