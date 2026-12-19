using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.CrossMod;
using Redemption.Globals.UI;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Redemption.UI
{
    public class SpiritWalkerButton : AutoUIState
    {
        public readonly UIImage Empty = new(Request<Texture2D>(Redemption.EMPTY_TEXTURE));
        private readonly Asset<Texture2D> ButtonTexture = Request<Texture2D>("Redemption/Textures/Abilities/Spiritwalker", AssetRequestMode.ImmediateLoad);
        private readonly Asset<Texture2D> Button_MouseOverTexture = Request<Texture2D>("Redemption/Textures/Abilities/Spiritwalker_Hover", AssetRequestMode.ImmediateLoad);
        private readonly Asset<Texture2D> ButtonTexture2 = Request<Texture2D>("Redemption/Textures/Abilities/Truesight", AssetRequestMode.ImmediateLoad);
        private readonly Asset<Texture2D> Button_MouseOverTexture2 = Request<Texture2D>("Redemption/Textures/Abilities/Truesight_Hover", AssetRequestMode.ImmediateLoad);

        private bool state;
        public UIImage Icon;
        public UIHoverTextImageButton Icon2;
        public UIHoverTextImageButton IconHighlight;

        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;

            Icon = Empty;
            Icon.Left.Set(570, 0f);
            Icon.Top.Set(105, 0f);
            Icon.Width.Set(40, 0f);
            Icon.Height.Set(40, 0f);
            Append(Icon);

            Icon2 = new UIHoverTextImageButton(ButtonTexture, "");
            Icon2.Left.Set(0f, 0f);
            Icon2.Top.Set(0f, 0f);
            Icon2.SetVisibility(1f, 1f);
            Icon.Append(Icon2);

            IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "Hold [Spirit Walker Ability Key] for 1 second to peek into the Spirit Realm");
            IconHighlight.Left.Set(-2, 0f);
            IconHighlight.Top.Set(-2, 0f);
            IconHighlight.SetVisibility(1f, 0f);
            Icon.Append(IconHighlight);
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpiritWalkerKey.DisplayName") + "]";
            foreach (string key in Redemption.RedeSpiritwalkerAbility.GetAssignedKeys())
                keybind = key;

            if (Main.LocalPlayer.RedemptionAbility().Truesight)
            {
                IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.Truesight.ColoredName") + Language.GetTextValue("Mods.Redemption.UI.Truesight.Description") + "\n\n";
                IconHighlight.Text += Language.GetTextValue("Mods.Redemption.UI.SpiritWalker.ColoredName") + Language.GetTextValue("Mods.Redemption.UI.SpiritWalker.Keybind", keybind) + Language.GetTextValue("Mods.Redemption.UI.SpiritWalker.Description");
            }
            else
            {
                IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.SpiritWalker.ColoredName") + Language.GetTextValue("Mods.Redemption.UI.SpiritWalker.Keybind", keybind) + Language.GetTextValue("Mods.Redemption.UI.SpiritWalker.Description");
            }
        }

        public override void OnActivate()
        {
            if (Redemption.Instance.IsModLoading)
                return;

            if (Main.LocalPlayer.RedemptionAbility().Truesight)
            {
                Icon2.SetImage(ButtonTexture2);
                IconHighlight.SetImage(Button_MouseOverTexture2);
            }
            else if (!Main.LocalPlayer.RedemptionAbility().Truesight)
            {
                Icon2.SetImage(ButtonTexture);
                IconHighlight.SetImage(Button_MouseOverTexture);
            }
        }
        public override void Update(GameTime gameTime)
        {
            if (!Main.playerInventory || !Main.LocalPlayer.RedemptionAbility().Spiritwalker)
            {
                UISystem.SetInactive<SpiritWalkerButton>(); //Close the UI
                return;
            }

            int leftPosition = 570;
            if (SpiritHelper.HasBackpack(Main.LocalPlayer))
            {
                leftPosition += 40;
                if (Icon.Left.Pixels != leftPosition)
                {
                    Icon.Left.Pixels = leftPosition;
                    Icon.Recalculate();
                }
            }
            else
            {
                if (Icon.Left.Pixels != leftPosition)
                {
                    Icon.Left.Pixels = leftPosition;
                    Icon.Recalculate();
                }
            }
            if (Main.LocalPlayer.RedemptionAbility().Truesight && !state)
            {
                state = true;
                Icon2.SetImage(ButtonTexture2);
                IconHighlight.SetImage(Button_MouseOverTexture2);
            }
            else if (!Main.LocalPlayer.RedemptionAbility().Truesight && state)
            {
                state = false;
                Icon2.SetImage(ButtonTexture);
                IconHighlight.SetImage(Button_MouseOverTexture);
            }
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}
