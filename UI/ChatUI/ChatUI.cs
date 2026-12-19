using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.UI;
using Redemption.Helpers;
using ReLogic.Content;
using ReLogic.Graphics;
using System.Collections.Generic;
using System.Globalization;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI.Chat;
using static Redemption.DrawHelper;

namespace Redemption.UI.ChatUI
{
    public class ChatUI : AutoUIState
    {
        public static ChatUI Instance => UISystem.GetState<ChatUI>();

        public static void Display()
        {
            UISystem.SetActive<ChatUI>();
        }

        public static List<IDialogue> Dialogue;

        public Asset<Texture2D> EmptyBoxTex;
        private readonly UIImage NextButtonTexture = new(Request<Texture2D>("Redemption/Textures/MoRDialogueArrow", AssetRequestMode.ImmediateLoad));
        private readonly Asset<Texture2D> Button_MouseOverTexture = Request<Texture2D>("Redemption/Textures/MoRDialogueArrow_Highlight", AssetRequestMode.ImmediateLoad);
        public UIHoverTextImageButton NextButtonHighlight;
        public UIImage NextButton;

        public static bool Hovered = false;

        public override void OnInitialize()
        {
            Dialogue = new();

            EmptyBoxTex = Request<Texture2D>(Redemption.EMPTY_TEXTURE);

            /*NextButton = NextButtonTexture;
            NextButton.Left.Set(0, 0f);
            NextButton.Top.Set(0, 0f);
            Append(NextButton);

            NextButtonHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, Language.GetTextValue("Mods.Redemption.UI.Continue"));
            NextButtonHighlight.Left.Set(-8, 0f);
            NextButtonHighlight.Top.Set(-8, 0f);
            NextButtonHighlight.SetVisibility(1f, 0f);
            NextButtonHighlight.OnLeftClick += NextButton_OnClick;
            NextButton.Append(NextButtonHighlight);*/
        }

        /*private void NextButton_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            for (int i = 0; i < Dialogue.Count; i++)
            {
                Dialogue dialogue = Dialogue[i].Get();
                if (dialogue.displayingText.Length == 0)
                    return;

                dialogue.clicked = true;
            }
        }*/

        public override void Update(GameTime gameTime)
        {
            if (!UISystem.IsActive<ChatUI>() || Dialogue.Count == 0)
                return;

            base.Update(gameTime);

            //NextButtonHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.Continue");

            for (int i = 0; i < Dialogue.Count; i++)
            {
                IDialogue dialogue = Dialogue[i];
                dialogue.Update(gameTime);
            }
        }

        private SpriteBatchState state;
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (Dialogue.Count == 0)
                return;

            state = spriteBatch.SaveState();

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            for (int i = 0; i < Dialogue.Count; i++)
            {
                Dialogue dialogue = Dialogue[i].Get();
                if (dialogue.displayingText.Length == 0)
                    return;

                string[] drawnText = FormatText(dialogue.displayingText, dialogue.font, out int width, out int height);
                Vector2 pos = (dialogue.chain == null ? Vector2.Zero : dialogue.chain.modifier) + dialogue.modifier + (dialogue.entity != null ? dialogue.entity.Center - Main.screenPosition - new Vector2((width + 68f) / 2f, -dialogue.entity.height) : dialogue.chain.anchor != null ? dialogue.chain.anchor.VisualPosition : new Vector2(Main.screenWidth / 2f - width / 2f, Main.screenHeight * 0.8f - height / 2f));


                float alpha = 1f;
                if (dialogue.boxFade)
                {
                    float quotient = !dialogue.textFinished ? 0f : MathHelper.Lerp(1f, 0f, dialogue.fadeTime / dialogue.fadeTimeMax);
                    alpha = MathHelper.Lerp(1f, 0f, quotient);
                }

                pos = pos.Round();
                DrawPanel(spriteBatch, dialogue.bubble, pos, Color.Multiply(Color.White, alpha), width, height);

                if (dialogue.preFadeTime >= 0 && dialogue.bubble != EmptyBoxTex.Value)
                {
                    int timerProgress = (int)((width + 68) * (dialogue.preFadeTime / dialogue.preFadeTimeMax));

                    Rectangle barPos = new((int)pos.X, (int)pos.Y, timerProgress, 2);

                    float opacity = .5f;
                    spriteBatch.Draw(TextureAssets.BlackTile.Value, barPos, null, Color.White * opacity, 0f, Vector2.Zero, SpriteEffects.None, 0f);
                }

                /*NextButton.Left.Pixels = 466 + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 10);
                NextButton.Top.Pixels = 30;
                NextButton.Recalculate();*/

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

                Vector2 textPos = pos + new Vector2(17f, 17f);
                for (int k = 0; k < drawnText.Length; k++)
                {
                    string text = drawnText[k];
                    if (text == null)
                        continue;

                    DrawStringEightWay(spriteBatch, text, textPos, Color.Multiply(dialogue.textColor, alpha), Color.Multiply(dialogue.shadowColor, alpha));

                    textPos.Y += dialogue.font.MeasureString(text).Y - 6;
                }
            }
            //spriteBatch.End();
            //spriteBatch.Begin(state.SpriteSortMode, state.BlendState, state.SamplerState, state.DepthStencilState, state.RasterizerState, state.Effect, Main.GameViewMatrix.TransformationMatrix);

            spriteBatch.End();
            spriteBatch.Begin(state);

            //if (!Main.playerInventory)
            //    base.Draw(spriteBatch);
        }

        public static void DrawPanel(SpriteBatch spriteBatch, Texture2D texture, Vector2 position, Color color, int width, int height)
        {
            // Top Left
            Vector2 topLeftPos = position;
            Rectangle topLeftRect = new(0, 0, 34, 34);
            spriteBatch.Draw(texture, topLeftPos, topLeftRect, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

            // Top Middle
            Rectangle topMiddlePos = new((int)topLeftPos.X + topLeftRect.Width, (int)topLeftPos.Y, width, 34);
            Rectangle topMiddleRect = new(34, 0, 2, 34);
            spriteBatch.Draw(texture, topMiddlePos, topMiddleRect, color, 0f, Vector2.Zero, SpriteEffects.None, 0f);

            // Top Right
            Vector2 topRightPos = topMiddlePos.TopRight();
            Rectangle topRightRect = new(36, 0, 34, 34);
            spriteBatch.Draw(texture, topRightPos, topRightRect, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);


            // Middle Left
            Rectangle middleLeftDest = new((int)topLeftPos.X, (int)topLeftPos.Y + topLeftRect.Height, 34, height - 34);
            Rectangle middleLeftRect = new(0, 34, 34, 2);
            spriteBatch.Draw(texture, middleLeftDest, middleLeftRect, color, 0f, Vector2.Zero, SpriteEffects.None, 0f);

            // Middle Middle
            Rectangle middleMiddleDest = new((int)topLeftPos.X + topLeftRect.Width, (int)topLeftPos.Y + topLeftRect.Height, width, height - 34);
            Rectangle middleMiddleRect = new(34, 34, 2, 2);
            spriteBatch.Draw(texture, middleMiddleDest, middleMiddleRect, color, 0f, Vector2.Zero, SpriteEffects.None, 0f);

            // Middle Right
            Rectangle middleRightDest = new((int)topRightPos.X, (int)topRightPos.Y + topRightRect.Height, 34, height - 34);
            Rectangle middleRightRect = new(36, 34, 34, 2);
            spriteBatch.Draw(texture, middleRightDest, middleRightRect, color, 0f, Vector2.Zero, SpriteEffects.None, 0f);


            // Bottom Left
            Vector2 bottomLeftPos = middleLeftDest.BottomLeft();
            Rectangle bottomLeftRect = new(0, 36, 34, 34);
            spriteBatch.Draw(texture, bottomLeftPos, bottomLeftRect, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

            // Bottom Middle
            Rectangle bottomMiddlePos = new((int)bottomLeftPos.X + bottomLeftRect.Width, (int)bottomLeftPos.Y, width, 34);
            Rectangle bottomMiddleRect = new(34, 36, 2, 34);
            spriteBatch.Draw(texture, bottomMiddlePos, bottomMiddleRect, color, 0f, Vector2.Zero, SpriteEffects.None, 0f);

            // Bottom Right
            Vector2 bottomRightPos = middleRightDest.BottomLeft();
            Rectangle bottomRightRect = new(36, 36, 34, 34);
            spriteBatch.Draw(texture, bottomRightPos, bottomRightRect, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }

        public static string[] FormatText(string text, DynamicSpriteFont font, out int width, out int height)
        {
            // Measure the width of the text so that we can stretch the bubble
            width = (int)font.MeasureString(text).X;
            if (width > 300)
                width = 300;

            height = 0;

            string[] displayingText = Utils.WordwrapString(text, font, width, 10, out int lines);

            int largestWidth = 0;
            for (int i = 0; i < displayingText.Length; i++)
            {
                if (displayingText?[i] == null)
                    continue;
                Vector2 stringSize = font.MeasureString(displayingText[i]);
                if (stringSize.X > largestWidth)
                    largestWidth = (int)stringSize.X;
                height += (int)stringSize.Y - 6;
            }

            width = largestWidth - 34;
            if (height < 22)
                height = 22;

            return displayingText;
        }

        public static void InterpretSymbols(Dialogue dialogue)
        {
            if (dialogue.displayingText.Length == 0)
                return;

            char trigger = dialogue.displayingText[^1];

            if (trigger == '[')
            {
                int index = dialogue.text.IndexOf(']', dialogue.displayingText.Length);
                int length = dialogue.displayingText.Length - 1;
                string text = dialogue.text[length..(index + 1)];
                string numbers = text[1..^1];

                if (numbers[0] == '@')
                {
                    dialogue.TriggerSymbol(numbers[1..]);
                    dialogue.chain.TriggerSymbol(numbers[1..]);
                    dialogue.text = dialogue.text.Remove(dialogue.displayingText.Length - 1, index + 2 - dialogue.displayingText.Length);
                    dialogue.displayingText = dialogue.displayingText[0..^1];
                    return;
                }
                bool parsed = float.TryParse(numbers, NumberStyles.Any, CultureInfo.InvariantCulture, out float result);
                if (!parsed) return;

                dialogue.pauseTime = result;
                dialogue.text = dialogue.text.Remove(dialogue.displayingText.Length - 1, index + 2 - dialogue.displayingText.Length);
                dialogue.displayingText = dialogue.displayingText[0..^1];
                return;
            }

            if (trigger == '^')
            {
                int index = dialogue.text.IndexOf('^', dialogue.displayingText.Length);
                int length = dialogue.displayingText.Length - 1;
                string text = dialogue.text[length..(index + 1)];
                string numbers = text[1..^1];
                bool parsed = float.TryParse(numbers, NumberStyles.Any, CultureInfo.InvariantCulture, out float result);
                if (!parsed) return;

                dialogue.charTime = result;
                dialogue.text = dialogue.text.Remove(dialogue.displayingText.Length - 1, index + 2 - dialogue.displayingText.Length);
                dialogue.displayingText = dialogue.displayingText[0..^1];
                return;
            }
        }

        public static void DrawStringEightWay(SpriteBatch spriteBatch, string text, Vector2 position, Color textColor, Color shadowColor)
        {
            ChatManager.DrawColorCodedStringShadow(spriteBatch, FontAssets.MouseText.Value, text, position, shadowColor * .5f, 0, Vector2.Zero, Vector2.One);
            ChatManager.DrawColorCodedString(spriteBatch, FontAssets.MouseText.Value, text, position, textColor, 0, Vector2.Zero, Vector2.One);
        }

        public static void Add(IDialogue dialogue)
        {
            Dialogue.Add(dialogue);
        }

        public static void Remove(IDialogue dialogue)
        {
            Dialogue.Remove(dialogue);
        }

        public static void Clear()
        {
            Dialogue.Clear();
            UISystem.SetInactive<ChatUI>();
        }
    }
}
