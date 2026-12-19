using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.UI.Elements;

namespace Redemption.UI
{
    public class UIHoverTextImageButton : UIImageButton
    {
        public string Text;

        public UIHoverTextImageButton(Asset<Texture2D> texture, string text) : base(texture)
        {
            Text = text;
        }

        public override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);

            if (IsMouseHovering)
            {
                Main.LocalPlayer.mouseInterface = true;
                Main.hoverItemName = Text;
            }
        }
    }
    public class UIHoverPassiveItemButton : UIImageButton
    {
        public string Text;
        public Item Item;
        public bool Effect;

        public UIHoverPassiveItemButton(Asset<Texture2D> texture, string text, Item item, bool effect) : base(texture)
        {
            Text = text;
            Item = item;
            Effect = effect;
        }

        public override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);

            if (IsMouseHovering)
            {
                Main.LocalPlayer.mouseInterface = true;
                Main.hoverItemName = Text;
            }
        }
    }
}