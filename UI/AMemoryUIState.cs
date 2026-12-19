using Microsoft.Xna.Framework.Graphics;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace Redemption.UI
{
    public class AMemoryUIState : UIState
    {
        public UIImage BgSprite = new(Request<Texture2D>("Redemption/UI/AMemory"));

        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = VAlign = .5f;

            BgSprite.Width.Set(426, 0f);
            BgSprite.Height.Set(438, 0f);
            BgSprite.Left.Set(0, 0f);
            BgSprite.Top.Set(0f, 0f);
            BgSprite.HAlign = BgSprite.VAlign = .5f;

            UIImageButton closeButton = new(Request<Texture2D>("Redemption/UI/ButtonClosePlaceholder"));

            closeButton.Width.Set(22, 0f);
            closeButton.Height.Set(22, 0f);
            closeButton.Left.Set(426 - 30, 0f);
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
            if (!Main.LocalPlayer.releaseInventory || !Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<LabPhotoTile>(), TileReachCheckSettings.Simple))
                IngameFancyUI.Close();
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (BgSprite.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;

            base.Draw(spriteBatch);
        }
    }
}
