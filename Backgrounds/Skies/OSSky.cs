using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Hooks;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.NPCs.Bosses.OmegaSlayer.HK;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace Redemption.Backgrounds.Skies;

public class OSSky : CustomSky, Terraria.ModLoader.ILoadable
{
    private static Asset<Texture2D>[] sliceBGFar = new Asset<Texture2D>[3];
    private static Asset<Texture2D> sliceBGMid;
    private static Asset<Texture2D> sliceBGClose;

    void Terraria.ModLoader.ILoadable.Load(Mod mod)
    {
        for (var i = 0; i < 3; i++)
            sliceBGFar[i] = Request<Texture2D>("Redemption/Backgrounds/SliceBGFar" + i);
        sliceBGMid = Request<Texture2D>("Redemption/Backgrounds/SliceBGMid");
        sliceBGClose = Request<Texture2D>("Redemption/Backgrounds/SliceBGClose");
    }

    void Terraria.ModLoader.ILoadable.Unload()
    {
    }

    public float Intensity;
    public bool Active;
    public int SliceTime;
    public Vector2 InitialShipPosition;

    public override bool IsActive() => Active || Intensity > 0;

    public override void Activate(Vector2 position, params object[] args)
    {
        Active = true;
        if (Intensity <= 0f)
            Intensity += 0.01f;
        InitialShipPosition = new Vector2(Main.screenPosition.X + Main.screenWidth * 0.25f, 1000);
    }

    public override void Deactivate(params object[] args)
    {
        Active = false;
        IsDramatic = false;
        HasSliced = false;
        SliceProgress = 0;
        SliceTime = 0;
    }

    public override void Reset()
    {
        Active = false;
        Intensity = 0;
        DramaticTransition = 0;
        SliceProgress = 0;
        SliceTime = 0;
        IsDramatic = false;
        HasSliced = false;
    }

    public override float GetCloudAlpha() => 1f - Intensity;

    public override Color OnTileColor(Color inColor)
    {
        Color silhouette = new(12, 12, 12);
        var main = Color.Lerp(inColor, new Color(255, 100, 100) * 0.2f, Intensity);

        if (!IsDramatic)
            return main;

        return Color.Lerp(main, silhouette, DramaticTransition);
    } 

    public override void Update(GameTime gameTime)
    {
        var osIndex = GetOSIndex();
        if (NPC.AnyNPCs(NPCType<OS_HolyKnight>()) && osIndex >= 0 && Main.npc[osIndex].ai[0] == (int)OS.ActionState.Defeat && Main.npc[osIndex].ai[2] >= 2 && Main.npc[osIndex].ai[1] >= 10)
            IsDramatic = true;
        else
        {
            IsDramatic = false;
            HasSliced = false;
        }

        Intensity = Active ? MathF.Min(1f, Intensity + 0.05f) : MathF.Max(0f, Intensity - 0.05f);

        DramaticTransition = Active && IsDramatic ? MathF.Min(1f, DramaticTransition + 0.05f) : MathF.Max(0f, DramaticTransition - 0.05f);

        /*if (Main.mouseLeft)
        {
            SliceProgress = 0;
            SliceTime = 0;
        }*/

        if (HasSliced)
        {
            SliceTime++;

            VisualTimeSlow.SetFactor(0.05f + EaseFunction.EaseCircularIn.Ease(MathHelper.Clamp((SliceTime - 100) / 200f, 0, 1)));

            if (SliceTime > 200)
                SliceProgress = MathF.Min(1f, SliceProgress + MathHelper.Lerp(0.025f, 0.00025f, SliceProgress) / 1.75f);
            if (SliceTime > 200 && SliceTime < 260)
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += MathF.Sin(SliceProgress * MathF.PI) * .5f + (1f - SliceProgress);

            if (SliceTime == 235)
                SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Custom/MountainSlice").WithVolumeScale(1.5f));
        }
        else
        {
            SliceTime = 0;
            SliceProgress = 0;
        }
    }

    private int GetOSIndex()
    {
        var osIndex = -1;
        foreach (var npc in Main.ActiveNPCs)
            if (npc.type == NPCType<OS>())
            {
                osIndex = npc.whoAmI;
                break;
            }

        return osIndex;
    }

    private void UpdateShip()
    {
    }

    public float DramaticTransition, SliceProgress;
    public bool IsDramatic, HasSliced;

    private void DrawBgSlice()
    {
        const float glow_slash_time = 40f;
        var startPosition = new Vector2(-20, 386);
        var endPosition = new Vector2(Main.screenWidth + 20, 442);
        var rotation = (endPosition - startPosition).ToRotation();
        
        var opacity = MathHelper.Clamp(DramaticTransition * 2, 0, 1);
        Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.White * opacity);

        opacity = MathHelper.Clamp((DramaticTransition - 0.5f) * 2f, 0, 1);

        // Forest biome foremost bgScale
        var bgScale = 2.5f;
        
        int[] widthScaled =
        [
            (int)(sliceBGFar[0].Width() * bgScale),
            (int)(sliceBGMid.Width() * bgScale),
            (int)(sliceBGClose.Width() * bgScale)
        ];

        int[] bgStartX =
        [
            (int)(0.0 - Math.IEEERemainder((double)Main.screenPosition.X * 0.15f, widthScaled[0]) - (double)(widthScaled[0] / 2f)),
            (int)(0.0 - Math.IEEERemainder((double)Main.screenPosition.X * 0.25f, widthScaled[1]) - (double)(widthScaled[1] / 2f)),
            (int)(0.0 - Math.IEEERemainder((double)Main.screenPosition.X * 0.4f, widthScaled[2]) - (double)(widthScaled[2] / 2f))
        ];

        var _shake = Shake();
        var y = -300f;
        if (HasSliced)
        {
            y -= MathHelper.Lerp(0, 40, EaseFunction.EaseCircularIn.Ease(SliceProgress));
            var x = MathHelper.Lerp(0, -100, EaseFunction.EaseCircularIn.Ease(SliceProgress));

            for (var i = 0; i < Main.instance.bgLoops; i++)
                Main.spriteBatch.Draw(sliceBGFar[2].Value, new Vector2(widthScaled[0] * i + x, y) + _shake, null, Color.White * opacity, 0f, default, bgScale, SpriteEffects.None, 0f);
        }

        if (HasSliced)
        {
            var verticesBloom = new List<VertexPositionColorTexture>();
            var offset = 500;
            var sliceOpacity = 0.7f;
            for (var i = 0f; i < 1.1f; i += 0.1f)
            {
                var position = Vector2.Lerp(startPosition - new Vector2(0, 14), endPosition - new Vector2(0, 5), i) + new Vector2(0, 218);
                var color = Color.Lerp(Color.Gold, Color.White, MathF.Pow(sliceOpacity, 2)) * sliceOpacity * MathHelper.SmoothStep(i, 1f, sliceOpacity);
                color.A = 0;

                verticesBloom.Add(new VertexPositionColorTexture(new Vector3(position + new Vector2(offset, 0).RotatedBy(rotation + MathHelper.PiOver2), 0), color, new Vector2(i, 1)));
                verticesBloom.Add(new VertexPositionColorTexture(new Vector3(position + new Vector2(offset, 0).RotatedBy(rotation - MathHelper.PiOver2), 0), color, new Vector2(i, 0)));
            }

            var texture = Request<Texture2D>("Redemption/Textures/Trails/GlowTopTrail").Value;
            DrawStreak(verticesBloom.ToArray(), texture);
        }

        y = -300f;
        _shake = Shake();
        for (var i = 0; i < Main.instance.bgLoops; i++)
            if (HasSliced)
            {
                Main.spriteBatch.Draw(sliceBGFar[1].Value, new Vector2(widthScaled[0] * i, y) + _shake, null, Color.White * opacity, 0f, default, bgScale, SpriteEffects.None, 0f);
            }
            else
            {
                Main.spriteBatch.Draw(sliceBGFar[0].Value, new Vector2(widthScaled[0] * i, y), null, Color.White * opacity, 0f, default, bgScale, SpriteEffects.None, 0f);
            }

        y = -500;
        for (var i = 0; i < Main.instance.bgLoops; i++)
            Main.spriteBatch.Draw(sliceBGMid.Value, new Vector2(bgStartX[1] + widthScaled[1] * i, y), null, Color.White * opacity, 0f, default, bgScale, SpriteEffects.None, 0f);

        y = -700;
        for (var i = 0; i < Main.instance.bgLoops; i++)
            Main.spriteBatch.Draw(sliceBGClose.Value, new Vector2(bgStartX[2] + widthScaled[2] * i, y), null, Color.White * opacity, 0f, default, bgScale, SpriteEffects.None, 0f);


        if (HasSliced && SliceTime < glow_slash_time)
        {
            var verticesSlice = new List<VertexPositionColorTexture>();
            var offset = 360;
            opacity = 1f - MathF.Pow(SliceTime / glow_slash_time, 2);
            for (var i = 0f; i < 1.1f; i += 0.1f)
            {
                var position = Vector2.Lerp(startPosition, endPosition, i);
                var texCoord = i - Main.GlobalTimeWrappedHourly * 8f;
                var color = Color.Lerp(Color.Gold, Color.White, MathF.Pow(opacity, 2)) * opacity * MathHelper.SmoothStep(i, 1f, opacity);
                color.A = 0;

                verticesSlice.Add(new VertexPositionColorTexture(new Vector3(position + new Vector2(offset, 0).RotatedBy(rotation + MathHelper.PiOver2), 0), color, new Vector2(texCoord, 0)));
                verticesSlice.Add(new VertexPositionColorTexture(new Vector3(position + new Vector2(offset, 0).RotatedBy(rotation - MathHelper.PiOver2), 0), color, new Vector2(texCoord, 1)));
            }

            var texture = Request<Texture2D>("Redemption/Textures/Trails/Trail_4").Value;
            DrawStreak(verticesSlice.ToArray(), texture);
        }

        return;

        static void DrawStreak(VertexPositionColorTexture[] vertexData, Texture2D texture)
        {
            var state = Main.spriteBatch.SaveState();
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.Default, RasterizerState.CullNone, null, state.Matrix);
            if (vertexData.Length >= 3)
            {
                Main.graphics.GraphicsDevice.Textures[0] = texture;
                Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, vertexData, 0, vertexData.Length - 2);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(state);
        }

        Vector2 Shake()
        {
            if (SliceTime is > 160 and < 220)
                return Main.rand.NextVector2Circular(.5f, 1.5f);

            return Vector2.Zero;
        }
    }
    public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
    {
        var ship = Request<Texture2D>("Redemption/Backgrounds/SoS").Value;
        var ship_glow = Request<Texture2D>("Redemption/Backgrounds/SoS_GlowDark").Value;
        var sky = Request<Texture2D>("Redemption/Backgrounds/Skies/SkyTex4").Value;
        var trail = Request<Texture2D>("Redemption/Textures/Trails/Trail_4").Value;

        //if (osIndex < 0 || osIndex > Main.maxNPCs)
        //return;

        //var os = Main.npc[osIndex];
        //if (os.type != NPCType<OS>() || !os.active)
        //return;
        var state = spriteBatch.SaveState();
        if (maxDepth >= 3.40282347E+38f && minDepth < 3.40282347E+38f)
        {
            spriteBatch.End();
            spriteBatch.Begin(state.SpriteSortMode, BlendState.Additive, Redemption.nebSkyEffect.Value, state);

            var starMap = Request<Texture2D>("Redemption/Textures/Noise/starNoise2");
            var noise = Request<Texture2D>("Redemption/Textures/Noise/smearNoise");
            var starMask = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh");
            var maskano = Request<Texture2D>("Redemption/Textures/Noise/swirlnoise");
            var alpha = Intensity * 1.75f;
            Redemption.nebSkyEffect.Value.Parameters["skyColor1"]?.SetValue(Color.White.ToVector4() * alpha);
            Redemption.nebSkyEffect.Value.Parameters["skyColor2"]?.SetValue(Color.Cyan.ToVector4() * alpha);
            Redemption.nebSkyEffect.Value.Parameters["bgColor1"]?.SetValue(Vector4.Zero);
            Redemption.nebSkyEffect.Value.Parameters["bgColor2"]?.SetValue(Color.CornflowerBlue.ToVector4() * alpha);
            Redemption.nebSkyEffect.Value.Parameters["gamma"]?.SetValue(1.25f);
            Redemption.nebSkyEffect.Value.Parameters["gradientScale"]?.SetValue(2.5f);
            Redemption.nebSkyEffect.Value.Parameters["gradientMax"]?.SetValue(1.5f);
            Redemption.nebSkyEffect.Value.Parameters["gradientMin"]?.SetValue(0f);
            Redemption.nebSkyEffect.Value.Parameters["uTime"]?.SetValue((float)Main.timeForVisualEffects * 0.005f);
            Redemption.nebSkyEffect.Value.Parameters["_stars"]?.SetValue(starMap.Value);
            Redemption.nebSkyEffect.Value.Parameters["_displace"]?.SetValue(noise.Value);
            Redemption.nebSkyEffect.Value.Parameters["_mask"]?.SetValue(starMask.Value);
            Redemption.nebSkyEffect.Value.Parameters["_maskano"]?.SetValue(maskano.Value);

            var size = Main.screenHeight > Main.screenWidth ? Main.screenHeight : Main.screenWidth;
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, size, size), Color.White with { A = 0 });

            spriteBatch.End();
            spriteBatch.Begin(state);
        }
        spriteBatch.End();
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, state.DepthStencilState, state.RasterizerState, null, state.Matrix);

        if (maxDepth >= 3.40282347E+38f && minDepth < 3.40282347E+38f)
        {
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Black * Intensity * 0.5f);

            var shipY = MathHelper.Lerp(InitialShipPosition.Y - Main.screenPosition.Y, Main.screenHeight * 0.25f, 0.96f);
            var shipX = MathHelper.Lerp(InitialShipPosition.X - Main.screenPosition.X, Main.screenWidth * 0.25f, 0.98f);
            var shipPosition = new Vector2(shipX, shipY);

            spriteBatch.Draw(ship, shipPosition, null, Color.Lerp(Color.White, Color.Black, 0.95f) * Intensity, 0.4f, ship.Size() / 2f, 1f, SpriteEffects.None, 0);

            spriteBatch.Draw(sky, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Maroon with { A = 0 } * Intensity * 0.25f);

            spriteBatch.Draw(ship, shipPosition, null, Color.Lerp(Color.White, Color.Black, 0.95f) * Intensity * 0.1f, 0.4f, ship.Size() / 2f, 1f, SpriteEffects.None, 0);

            spriteBatch.Draw(ship_glow, shipPosition, null, Color.White * 0.5f * Intensity, 0.4f, ship.Size() / 2f, 1f, SpriteEffects.None, 0);
        }
        else
        {
            spriteBatch.Draw(sky, new Rectangle(0, 200, Main.screenWidth, Main.screenHeight), Color.Maroon with { A = 0 } * Intensity * 0.15f);
        }

        if (IsDramatic)
            DrawBgSlice();

        spriteBatch.End();
        spriteBatch.Begin(state);
    }
}