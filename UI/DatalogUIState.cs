using Microsoft.Xna.Framework.Graphics;
using Redemption.Tiles.Furniture.SlayerShip;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Redemption.UI
{
    public class DatalogUIState : UIState
    {
        private string Text;
        public static void DisplayDatalogText(string text)
        {
            RedeSystem.Instance.DatalogUIElement.Text = text;
            IngameFancyUI.OpenUIState(RedeSystem.Instance.DatalogUIElement);
        }
        public UIImage BgSprite = new(Request<Texture2D>("Redemption/UI/DatalogUI"));
        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = VAlign = .5f;

            BgSprite.Width.Set(1030, 0f);
            BgSprite.Height.Set(260, 0f);
            BgSprite.Left.Set(0, 0f);
            BgSprite.Top.Set(0, 0f);
            BgSprite.HAlign = BgSprite.VAlign = .5f;

            UIImageButton closeButton = new(Request<Texture2D>("Redemption/UI/ButtonClosePlaceholder"));

            closeButton.Width.Set(22, 0f);
            closeButton.Height.Set(22, 0f);
            closeButton.Left.Set(1030 - 30, 0f);
            closeButton.Top.Set(8, 0f);

            closeButton.OnLeftClick += CloseMenu;
            BgSprite.Append(closeButton);

            Append(BgSprite);
        }
        private void CloseMenu(UIMouseEvent evt, UIElement listeningElement)
        {
            IngameFancyUI.Close();
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (!Main.LocalPlayer.releaseInventory || (!Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<KSBattlestationTile>(), TileReachCheckSettings.Simple) && !Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<WallDatalogTile>(), TileReachCheckSettings.Simple)))
                IngameFancyUI.Close();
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
            Vector2 CenterPosition;
            CenterPosition = new Vector2(bounds.X, bounds.Y);
            int centerX = (int)CenterPosition.X;
            int centerY = (int)CenterPosition.Y;
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(Text).X;
            int textHeight = (int)FontAssets.MouseText.Value.MeasureString(Text).Y;
            Vector2 textpos = new(centerX + 20, centerY + 20);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, Text, textpos, Color.LightCyan, 0, Vector2.Zero, Vector2.One);
        }
    }
}