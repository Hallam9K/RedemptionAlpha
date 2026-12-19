using Microsoft.Xna.Framework.Graphics;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Redemption.UI
{
    public class StoneTabletUI : UIState
    {
        private string Text;
        private bool NoTile;
        public static void DisplayStoneTabletText(string text, bool noTile = false)
        {
            RedeSystem.Instance.StoneTabletUIElement.Text = text;
            RedeSystem.Instance.StoneTabletUIElement.NoTile = noTile;
            IngameFancyUI.OpenUIState(RedeSystem.Instance.StoneTabletUIElement);
        }
        public UIImage BgSprite = new(Request<Texture2D>("Redemption/UI/StoneTabletUI"));
        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = VAlign = .5f;

            BgSprite.Width.Set(400, 0f);
            BgSprite.Height.Set(600, 0f);
            BgSprite.Left.Set(0, 0f);
            BgSprite.Top.Set(0, 0f);
            BgSprite.HAlign = BgSprite.VAlign = .5f;

            UIImageButton closeButton = new(Request<Texture2D>("Redemption/UI/ButtonClosePlaceholder"));

            closeButton.Width.Set(22, 0f);
            closeButton.Height.Set(22, 0f);
            closeButton.Left.Set(400 - 30, 0f);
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

            if (!Main.LocalPlayer.releaseInventory || (!NoTile && !Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<StoneTabletTile>(), TileReachCheckSettings.Simple)))
                IngameFancyUI.Close();
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (BgSprite.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;

            base.Draw(spriteBatch);

            Rectangle bounds = BgSprite.GetDimensions().ToRectangle();
            Vector2 CenterPosition = new(bounds.X, bounds.Y);
            int centerX = (int)CenterPosition.X;
            int centerY = (int)CenterPosition.Y;
            Vector2 textpos = new(centerX + 14, centerY + 20);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, Text, textpos, Color.White, 0, Vector2.Zero, Vector2.One, 380);
        }
    }
}