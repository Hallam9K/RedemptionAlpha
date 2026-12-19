using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Materials.HM;
using ReLogic.Graphics;
using System;
using System.Diagnostics;
using Terraria;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Redemption.Globals
{
    public class FadeEffect : ModSystem // Code from Macrocosm
    {
        public static bool IsFading => isFading;

        public static double CurrentFade => fadeAlpha / 255f;

        private static double fadeAlpha;
        private static double fadeSpeed;
        private static bool isFading;
        private static bool isFadingIn;
        private static bool interfaceSelfDraw;
        private static bool keepActiveUntilReset;
        private static Color? fadeColor = Color.Black;
        private static string textForVV;
        private static string fadeText;
        private static Color? fadeTextColor = Color.White;
        private static float fadeTextIntensity = 1;

        public static void ChangeText(string newText) => fadeText = newText;

        public static void Draw()
        {
            if (Main.hasFocus || Main.netMode == NetmodeID.MultiplayerClient)
                UpdateFadeEffect();

            DrawBlack((float)(1f - fadeAlpha / 255f));
        }

        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            if (interfaceSelfDraw && (Main.hasFocus || Main.netMode == NetmodeID.MultiplayerClient))
            {
                if (isFading)
                {
                    Draw();
                    if (!string.IsNullOrEmpty(textForVV))
                        DrawVVText(textForVV);
                    if (!string.IsNullOrEmpty(fadeText))
                        DrawFadeText(fadeText, fadeTextColor, fadeTextIntensity);

                }
                else
                {
                    inTimer = 0;
                    if (!keepActiveUntilReset)
                    {
                        interfaceSelfDraw = false;
                        isFading = false;
                        textForVV = string.Empty;
                        fadeText = string.Empty;
                    }
                }
            }
            else
                inTimer = 0;

            stopwatch = Stopwatch.StartNew();
        }

        public static void DrawBlack(float opacity)
        {
            Main.spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth + 1, Main.screenHeight + 1), (Color)(fadeColor * opacity));
        }
        public static void DrawVVText(string text)
        {
            DynamicSpriteFont font = FontAssets.DeathText.Value;
            int textLength = (int)font.MeasureString(text).X;
            int textHeight = (int)font.MeasureString(text).Y;
            Vector2 center = new(Main.screenWidth / 2, Main.screenHeight / 2);

            Vector2 textpos;
            for (int i = 0; i < 10; i++)
            {
                textpos = new Vector2(center.X - (textLength / 2f), center.Y - (textHeight / 2f)) + new Vector2(Main.rand.NextFloat(0, 30)).RotatedByRandom(MathHelper.TwoPi);
                ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, font, text, textpos, Color.GhostWhite * .1f, 0, Vector2.Zero, Vector2.One);
            }
            textpos = new Vector2(center.X - (textLength / 2f), center.Y - (textHeight / 2f)) + new Vector2(Main.rand.NextFloat(0, 2)).RotatedByRandom(MathHelper.TwoPi);
            ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, font, text, textpos, Color.GhostWhite * .4f, 0, Vector2.Zero, Vector2.One);
        }
        public static void DrawFadeText(string text, Color? color, float intensity)
        {
            DynamicSpriteFont font = FontAssets.DeathText.Value;
            int textLength = (int)font.MeasureString(text).X;
            int textHeight = (int)font.MeasureString(text).Y;
            Vector2 center = new(Main.screenWidth / 2, Main.screenHeight / 2);

            Vector2 textpos;
            for (int i = 0; i < 10; i++)
            {
                textpos = new Vector2(center.X - (textLength / 2f), center.Y - (textHeight / 2f)) + new Vector2(Main.rand.NextFloat(0, 30 * intensity)).RotatedByRandom(MathHelper.TwoPi);
                ChatManager.DrawColorCodedString(Main.spriteBatch, font, text, textpos, (Color)color * .1f * (1f - (float)fadeAlpha / 255f), 0, Vector2.Zero, Vector2.One);
            }
            textpos = new Vector2(center.X - (textLength / 2f), center.Y - (textHeight / 2f)) + new Vector2(Main.rand.NextFloat(0, 2 * intensity)).RotatedByRandom(MathHelper.TwoPi);
            ChatManager.DrawColorCodedString(Main.spriteBatch, font, text, textpos, (Color)color * .8f * (1f - (float)fadeAlpha / 255f), 0, Vector2.Zero, Vector2.One);
        }

        public static void ResetFade()
        {
            stopwatch = Stopwatch.StartNew();
            fadeAlpha = 0;
            isFading = false;
            isFadingIn = false;
            interfaceSelfDraw = false;
            keepActiveUntilReset = false;
            fadeColor = Color.Black;
            fadeTextColor = Color.White;
            textForVV = string.Empty;
            fadeText = string.Empty;
            fadeTextIntensity = 1;
        }

        public static void StartFadeIn(double speed = 0.098, bool selfDraw = false, bool keepActive = false, Color? color = null)
        {
            textForVV = string.Empty;
            fadeText = string.Empty;
            interfaceSelfDraw = selfDraw;
            keepActiveUntilReset = keepActive;
            fadeAlpha = 0;
            fadeSpeed = speed;
            isFadingIn = true;
            isFading = true;
            fadeColor = color ?? Color.Black;
            fadeTextColor = color ?? Color.White;
            fadeTextIntensity = 1;
        }

        public static void StartFadeOut(double speed = 0.098, bool selfDraw = false, bool keepActive = false, Color? color = null)
        {
            textForVV = string.Empty;
            fadeText = string.Empty;
            interfaceSelfDraw = selfDraw;
            keepActiveUntilReset = keepActive;
            fadeAlpha = 255;
            fadeSpeed = speed;
            isFadingIn = false;
            isFading = true;
            fadeColor = color ?? Color.Black;
            fadeTextColor = color ?? Color.White;
            fadeTextIntensity = 1;
        }

        public static void StartFadeInVV(string vvText, double speed = 0.098, bool selfDraw = false, bool keepActive = false)
        {
            StartFadeIn(speed, selfDraw, keepActive);
            textForVV = vvText;
        }

        public static void StartFadeInText(string text, Color textColor, double speed = 0.098, bool selfDraw = false, bool keepActive = false, Color? color = null, float intensity = 1)
        {
            StartFadeIn(speed, selfDraw, keepActive, color);
            fadeText = text;
            fadeTextColor = textColor;
            fadeTextIntensity = intensity;
        }

        public static void StartFadeOutText(string text, Color textColor, double speed = 0.098, bool selfDraw = false, bool keepActive = false, Color? color = null, float intensity = 1)
        {
            StartFadeOut(speed, selfDraw, keepActive, color);
            fadeText = text;
            fadeTextColor = textColor;
            fadeTextIntensity = intensity;
        }

        static Stopwatch stopwatch = new();
        static int inTimer;
        private static void UpdateFadeEffect()
        {
            if (!isFading)
                return;

            double passedTime = stopwatch.Elapsed.TotalSeconds;

            if (isFadingIn)
            {
                fadeAlpha += fadeSpeed * 255 * (passedTime * 60);
                if (fadeAlpha >= 255)
                {
                    fadeAlpha = 255;

                    if (!keepActiveUntilReset)
                        isFading = false;
                }
            }
            else
            {
                fadeAlpha -= fadeSpeed * 255 * (passedTime * 60);
                if (fadeAlpha <= 0)
                {
                    fadeAlpha = 0;

                    if (inTimer++ > 120 * (passedTime * 60) && !keepActiveUntilReset)
                        isFading = false;
                }
            }
        }
    }
}