using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.CrossMod;
using Redemption.Globals.UI;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Redemption.UI
{
    public class StardashButton : AutoUIState
    {
        private readonly UIImage ButtonTexture = new(Request<Texture2D>("Redemption/Textures/Abilities/Stardash", AssetRequestMode.ImmediateLoad));
        private readonly Asset<Texture2D> Button_MouseOverTexture = Request<Texture2D>("Redemption/Textures/Abilities/Stardash_Hover", AssetRequestMode.ImmediateLoad);

        public UIImage Icon;
        public UIHoverTextImageButton IconHighlight;

        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;

            Icon = ButtonTexture;
            Icon.Left.Set(570, 0f);
            Icon.Top.Set(150, 0f);
            Append(Icon);

            IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "Double-tap any direction to perform a stardash");
            IconHighlight.Left.Set(-2, 0f);
            IconHighlight.Top.Set(-2, 0f);
            IconHighlight.SetVisibility(1f, 0f);
            IconHighlight.OnLeftClick += IconHighlight_OnClick;
            Icon.Append(IconHighlight);
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpiritWalkerKey.DisplayName") + "]";
            foreach (string key in Redemption.RedeDashAbility.GetAssignedKeys())
                keybind = key;
            IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.Stardash.ColoredName") + Language.GetTextValue("Mods.Redemption.UI.Stardash.Description", keybind);
        }
        public override void Update(GameTime gameTime)
        {
            if (!Main.playerInventory || !Main.LocalPlayer.RedemptionAbility().Stardash)
            {
                UISystem.SetInactive<StardashButton>(); //Close the UI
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

            if (Main.LocalPlayer.RedemptionAbility().StardashOff)
                Icon.Color = Color.Gray * .7f;
            else
                Icon.Color = Color.White;
        }
        private void IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!Main.LocalPlayer.RedemptionAbility().Stardash || !Main.playerInventory)
                return;

            SoundEngine.PlaySound(SoundID.MenuTick);
            Main.LocalPlayer.RedemptionAbility().StardashOff = !Main.LocalPlayer.RedemptionAbility().StardashOff;
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}