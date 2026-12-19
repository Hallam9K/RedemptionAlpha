using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Tiles.Furniture.SlayerShip;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Redemption.UI.CyberPasscode
{
    public class KSPasscodeUI : UIState
    {
        const int WIDTH = 524;
        const int HEIGHT = 220;
        public UIImage BgSprite = new(Request<Texture2D>("Redemption/UI/CyberPasscode/KSPasscodeUI", AssetRequestMode.ImmediateLoad));

        private readonly UIImageButton UpButton1 = new(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_UpArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton DownButton1 = new(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_DownArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton UpButton2 = new(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_UpArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton DownButton2 = new(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_DownArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton UpButton3 = new(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_UpArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton DownButton3 = new(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_DownArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton UpButton4 = new(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_UpArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton DownButton4 = new(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_DownArrow", AssetRequestMode.ImmediateLoad));


        public byte Num1 = 0;
        public byte Num2 = 0;
        public byte Num3 = 0;
        public byte Num4 = 0;

        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = VAlign = .5f;

            BgSprite.Width.Set(WIDTH, 0f);
            BgSprite.Height.Set(HEIGHT, 0f);
            BgSprite.Left.Set(0, 0f);
            BgSprite.Top.Set(0, 0f);
            BgSprite.HAlign = BgSprite.VAlign = .5f;

            UpButton1.Left.Set(46, 0f);
            UpButton1.Top.Set(-4, 0f);
            UpButton1.Width.Set(60, 0f);
            UpButton1.Height.Set(40, 0f);
            UpButton1.SetVisibility(1, .8f);
            UpButton1.SetHoverImage(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_UpArrow_Hover", AssetRequestMode.ImmediateLoad));
            UpButton1.OnLeftClick += UpButton1Clicked;
            BgSprite.Append(UpButton1);

            DownButton1.Left.Set(46, 0f);
            DownButton1.Top.Set(184, 0f);
            DownButton1.Width.Set(60, 0f);
            DownButton1.Height.Set(40, 0f);
            DownButton1.SetVisibility(1, .8f);
            DownButton1.SetHoverImage(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_DownArrow_Hover", AssetRequestMode.ImmediateLoad));
            DownButton1.OnLeftClick += DownButton1Clicked;
            BgSprite.Append(DownButton1);

            UpButton2.Left.Set(46 + 124, 0f);
            UpButton2.Top.Set(-4, 0f);
            UpButton2.Width.Set(60, 0f);
            UpButton2.Height.Set(40, 0f);
            UpButton2.SetVisibility(1, .8f);
            UpButton2.SetHoverImage(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_UpArrow_Hover", AssetRequestMode.ImmediateLoad));
            UpButton2.OnLeftClick += UpButton2Clicked;
            BgSprite.Append(UpButton2);

            DownButton2.Left.Set(46 + 124, 0f);
            DownButton2.Top.Set(184, 0f);
            DownButton2.Width.Set(60, 0f);
            DownButton2.Height.Set(40, 0f);
            DownButton2.SetVisibility(1, .8f);
            DownButton2.SetHoverImage(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_DownArrow_Hover", AssetRequestMode.ImmediateLoad));
            DownButton2.OnLeftClick += DownButton2Clicked;
            BgSprite.Append(DownButton2);

            UpButton3.Left.Set(46 + (124 * 2), 0f);
            UpButton3.Top.Set(-4, 0f);
            UpButton3.Width.Set(60, 0f);
            UpButton3.Height.Set(40, 0f);
            UpButton3.SetVisibility(1, .8f);
            UpButton3.SetHoverImage(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_UpArrow_Hover", AssetRequestMode.ImmediateLoad));
            UpButton3.OnLeftClick += UpButton3Clicked;
            BgSprite.Append(UpButton3);

            DownButton3.Left.Set(46 + (124 * 2), 0f);
            DownButton3.Top.Set(184, 0f);
            DownButton3.Width.Set(60, 0f);
            DownButton3.Height.Set(40, 0f);
            DownButton3.SetVisibility(1, .8f);
            DownButton3.SetHoverImage(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_DownArrow_Hover", AssetRequestMode.ImmediateLoad));
            DownButton3.OnLeftClick += DownButton3Clicked;
            BgSprite.Append(DownButton3);

            UpButton4.Left.Set(46 + (124 * 3), 0f);
            UpButton4.Top.Set(-4, 0f);
            UpButton4.Width.Set(60, 0f);
            UpButton4.Height.Set(40, 0f);
            UpButton4.SetVisibility(1, .8f);
            UpButton4.SetHoverImage(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_UpArrow_Hover", AssetRequestMode.ImmediateLoad));
            UpButton4.OnLeftClick += UpButton4Clicked;
            BgSprite.Append(UpButton4);

            DownButton4.Left.Set(46 + (124 * 3), 0f);
            DownButton4.Top.Set(184, 0f);
            DownButton4.Width.Set(60, 0f);
            DownButton4.Height.Set(40, 0f);
            DownButton4.SetVisibility(1, .8f);
            DownButton4.SetHoverImage(Request<Texture2D>("Redemption/UI/CyberPasscode/CyberPasscodeUI_DownArrow_Hover", AssetRequestMode.ImmediateLoad));
            DownButton4.OnLeftClick += DownButton4Clicked;
            BgSprite.Append(DownButton4);

            UIImageButton closeButton = new(Request<Texture2D>("Redemption/UI/ButtonClosePlaceholder"));

            closeButton.Width.Set(22, 0f);
            closeButton.Height.Set(22, 0f);
            closeButton.Left.Set(WIDTH - 30, 0f);
            closeButton.Top.Set(8, 0f);

            closeButton.OnLeftClick += CloseMenu;
            BgSprite.Append(closeButton);

            Append(BgSprite);
        }
        private void CloseMenu(UIMouseEvent evt, UIElement listeningElement)
        {
            IngameFancyUI.Close();
        }
        private void UpButton1Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(.3f));
            Num1++;
            if (Num1 > 9)
                Num1 = 0;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void DownButton1Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(.3f));
            if (Num1 > 0)
                Num1--;
            else
                Num1 = 9;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void UpButton2Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(.3f));
            Num2++;
            if (Num2 > 9)
                Num2 = 0;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void DownButton2Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(.3f));
            if (Num2 > 0)
                Num2--;
            else
                Num2 = 9;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void UpButton3Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(.3f));
            Num3++;
            if (Num3 > 9)
                Num3 = 0;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void DownButton3Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(.3f));
            if (Num3 > 0)
                Num3--;
            else
                Num3 = 9;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void UpButton4Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(.3f));
            Num4++;
            if (Num4 > 9)
                Num4 = 0;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void DownButton4Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(.3f));
            if (Num4 > 0)
                Num4--;
            else
                Num4 = 9;
            Main.isMouseLeftConsumedByUI = true;
        }
        public override void Update(GameTime gameTime)
        {
            if (!Main.LocalPlayer.releaseInventory || (!Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<VesselChamberTile>(), TileReachCheckSettings.Simple)))
                IngameFancyUI.Close();

            base.Update(gameTime);

            if (Num1 == 8 && Num2 == 0 && Num3 == 2 && Num4 == 2)
            {
                SoundEngine.PlaySound(SoundID.ResearchComplete);
                SoundEngine.PlaySound(CustomSounds.CyberAura);
                Main.LocalPlayer.RedemptionQuest().cyberPasscodeUnlocked = true;
                IngameFancyUI.Close();
            }
        }
        public override void MouseOver(UIMouseEvent evt)
        {
            Main.isMouseLeftConsumedByUI = true;
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (BgSprite.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;

            base.Draw(spriteBatch);

            Rectangle bounds = BgSprite.GetDimensions().ToRectangle();

            string text = Num1.ToString();
            float textLength = (int)FontAssets.DeathText.Value.MeasureString(text).X;
            float textHeight = (int)FontAssets.DeathText.Value.MeasureString(text).Y;
            Vector2 textpos = new(bounds.X + 76, bounds.Y + (bounds.Height / 2) + 12);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos, Color.White, 0, new Vector2(textLength / 2, textHeight / 2), Vector2.One * 2);

            text = Num2.ToString();
            textLength = (int)FontAssets.DeathText.Value.MeasureString(text).X;
            textHeight = (int)FontAssets.DeathText.Value.MeasureString(text).Y;
            textpos = new(bounds.X + 76 + 124, bounds.Y + (bounds.Height / 2) + 12);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos, Color.White, 0, new Vector2(textLength / 2, textHeight / 2), Vector2.One * 2);

            text = Num3.ToString();
            textLength = (int)FontAssets.DeathText.Value.MeasureString(text).X;
            textHeight = (int)FontAssets.DeathText.Value.MeasureString(text).Y;
            textpos = new(bounds.X + 76 + (124 * 2), bounds.Y + (bounds.Height / 2) + 12);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos, Color.White, 0, new Vector2(textLength / 2, textHeight / 2), Vector2.One * 2);

            text = Num4.ToString();
            textLength = (int)FontAssets.DeathText.Value.MeasureString(text).X;
            textHeight = (int)FontAssets.DeathText.Value.MeasureString(text).Y;
            textpos = new(bounds.X + 76 + (124 * 3), bounds.Y + (bounds.Height / 2) + 12);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos, Color.White, 0, new Vector2(textLength / 2, textHeight / 2), Vector2.One * 2);
        }
    }
}