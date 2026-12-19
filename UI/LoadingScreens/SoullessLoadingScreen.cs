using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Localization;
using Terraria.WorldBuilding;
using static Redemption.DrawHelper;

namespace Redemption.UI.LoadingScreens
{
    public class SoullessLoadingScreen : LoadingScreen
    {
        private readonly Texture2D Background;
        private readonly Texture2D PortalTex;

        public SoullessLoadingScreen()
        {
            Background = Request<Texture2D>("Redemption/UI/LoadingScreens/Backgrounds/SoullessSubworldTex", AssetRequestMode.ImmediateLoad).Value;
            PortalTex = Request<Texture2D>("Redemption/Textures/SpiritPortalTex", AssetRequestMode.ImmediateLoad).Value;
            ProgressBar = new(
               Request<Texture2D>("Redemption/UI/LoadingScreens/WorldGen/SoullessProgressBar", AssetRequestMode.ImmediateLoad).Value,
               Request<Texture2D>("Redemption/UI/LoadingScreens/WorldGen/SoullessProgressBar_Lower", AssetRequestMode.ImmediateLoad).Value,
               new Color(210, 200, 191), new Color(250, 250, 250), new Color(111, 115, 124), new Color(210, 200, 191)
           );
        }

        private static LocalizedText TitleChoice()
        {
            if (SoullessArea.angelUnlock[0])
                return Language.GetText("Mods.Redemption.Subworlds.SoullessSub.LoadingName2");
            return Language.GetText("Mods.Redemption.Subworlds.SoullessSub.LoadingName");
        }
        public override LocalizedColorScaleText Title => new(TitleChoice(), Color.DarkGray, 1.2f, largeText: true);

        public override void Setup()
        {
            ResetAnimation();
            maskSegments = new MaskPart[6];
            for (int i = 0; i < maskSegments.Length; i++)
                maskSegments[i].SineOffset = Main.rand.Next(1000) / 100f;
        }
        public static double AnimationTimer2 = 0;
        public override void UpdateAnimation()
        {
            sineAcc += 0.025f;
            sineTotal += 0.025f;

            AnimationTimer2 += 0.025;
            if (AnimationTimer <= 5)
                AnimationTimer += 0.025;
        }
        Vector2 maskCenterBase;
        float sineAcc = 0f;
        float sineTotal = 0f;
        private struct MaskPart
        {
            public float SineOffset;
        }
        private MaskPart[] maskSegments;
        private SpriteBatchState state;
        public override void PreDraw(SpriteBatch spriteBatch)
        {
            state = spriteBatch.SaveState();

            spriteBatch.End();

            spriteBatch.Begin(BlendState.Additive, state);
            spriteBatch.Draw(PortalTex, new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), null, Color.White * (float)(AnimationTimer / 5) * 0.4f, (float)AnimationTimer2 / 2, new Vector2(PortalTex.Width / 2, PortalTex.Height / 2), 20, 0, 0);
            spriteBatch.Draw(PortalTex, new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), null, Color.White * (float)(AnimationTimer / 5) * 0.3f, (float)AnimationTimer2 * 0.75f, new Vector2(PortalTex.Width / 2, PortalTex.Height / 2), 16, 0, 0);
            spriteBatch.Draw(PortalTex, new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), null, Color.White * (float)(AnimationTimer / 5) * 0.2f, (float)AnimationTimer2, new Vector2(PortalTex.Width / 2, PortalTex.Height / 2), 12, 0, 0);
            spriteBatch.End();
            spriteBatch.Begin(BlendState.NonPremultiplied, state);
            spriteBatch.Draw
            (
                Background, new Rectangle((int)(((Main.screenWidth / 2) - (Background.Width / 2))), (int)((Main.screenHeight - Background.Height) + 50 - (int)(AnimationTimer * 10)), (int)(Background.Width), (int)(Background.Height)), null, Color.White * (float)(AnimationTimer / 5) * 0.8f
            );

            if (WorldGenerator.CurrentGenerationProgress != null)
            {
                maskCenterBase = new Vector2(Main.screenWidth / 2, Main.screenHeight / 2 + 90);
                for (int i = 0; i < maskSegments.Length; i++)
                {
                    Texture2D texture = Request<Texture2D>("Redemption/UI/LoadingScreens/Backgrounds/Mask_" + i).Value;
                    Vector2 origin = new(texture.Width / 2, texture.Height / 2);
                    spriteBatch.Draw(texture, maskCenterBase + new Vector2(-107 + (i * 40), ((float)Math.Sin(sineAcc + maskSegments[i].SineOffset) * 5f) + ((float)Math.Sin(sineTotal) * 2f)), new Rectangle(0, 0, texture.Width, texture.Height), Color.White * (float)(AnimationTimer / 5), 0f, origin, 1f, 0, 0f);
                }
            }

            spriteBatch.End();
            spriteBatch.Begin(state);
        }
    }
}
