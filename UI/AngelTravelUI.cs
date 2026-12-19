using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.Tiles.Furniture.Shade;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Redemption.UI
{
    public class AngelTravelUI : AutoUIState
    {
        private readonly UIImage MainTexture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Dest1Texture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest1", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Dest2Texture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest2_Off", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Dest3Texture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest3_Off", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Dest4Texture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest4_Off", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Dest5Texture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest5_Off", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Dest6Texture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest6_Off", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Dest7Texture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest7_Off", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Dest8Texture = new(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest8_Off", AssetRequestMode.ImmediateLoad));
        private readonly Asset<Texture2D> Button_MouseOverTexture = Request<Texture2D>("Redemption/UI/AngelTravelUI_Hover", AssetRequestMode.ImmediateLoad);

        public UIImage Icon;
        public UIImage Dest1Icon;
        public UIImage Dest2Icon;
        public UIImage Dest3Icon;
        public UIImage Dest4Icon;
        public UIImage Dest5Icon;
        public UIImage Dest6Icon;
        public UIImage Dest7Icon;
        public UIImage Dest8Icon;
        public UIHoverTextImageButton Dest1IconHighlight;
        public UIHoverTextImageButton Dest2IconHighlight;
        public UIHoverTextImageButton Dest3IconHighlight;
        public UIHoverTextImageButton Dest4IconHighlight;
        public UIHoverTextImageButton Dest5IconHighlight;
        public UIHoverTextImageButton Dest6IconHighlight;
        public UIHoverTextImageButton Dest7IconHighlight;
        public UIHoverTextImageButton Dest8IconHighlight;
        public UIHoverTextImageButton NoIconHighlight;
        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = VAlign = .5f;

            Icon = MainTexture;
            Icon.Left.Set(0, 0f);
            Icon.Top.Set(0, 0f);
            Icon.HAlign = Icon.VAlign = .5f;

            Dest1Icon = Dest1Texture;
            Dest1Icon.Left.Set(30, 0f);
            Dest1Icon.Top.Set(84, 0f);
            Icon.Append(Dest1Icon);

            Dest1IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.SC"));
            Dest1IconHighlight.Left.Set(28, 0f);
            Dest1IconHighlight.Top.Set(82, 0f);
            Dest1IconHighlight.SetVisibility(1f, 0f);
            Dest1IconHighlight.OnLeftClick += Dest1IconHighlight_OnClick;
            Icon.Append(Dest1IconHighlight);

            Dest2Icon = Dest2Texture;
            Dest2Icon.Left.Set(152, 0f);
            Dest2Icon.Top.Set(84, 0f);
            Icon.Append(Dest2Icon);

            Dest2IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "");
            Dest2IconHighlight.Left.Set(150, 0f);
            Dest2IconHighlight.Top.Set(82, 0f);
            Dest2IconHighlight.SetVisibility(1f, 0f);
            Dest2IconHighlight.OnLeftClick += Dest2IconHighlight_OnClick;
            Icon.Append(Dest2IconHighlight);

            Dest3Icon = Dest3Texture;
            Dest3Icon.Left.Set(30, 0f);
            Dest3Icon.Top.Set(216, 0f);
            Icon.Append(Dest3Icon);

            Dest3IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "");
            Dest3IconHighlight.Left.Set(28, 0f);
            Dest3IconHighlight.Top.Set(214, 0f);
            Dest3IconHighlight.SetVisibility(1f, 0f);
            Dest3IconHighlight.OnLeftClick += Dest3IconHighlight_OnClick;
            Icon.Append(Dest3IconHighlight);

            Dest4Icon = Dest4Texture;
            Dest4Icon.Left.Set(152, 0f);
            Dest4Icon.Top.Set(216, 0f);
            Icon.Append(Dest4Icon);

            Dest4IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "");
            Dest4IconHighlight.Left.Set(150, 0f);
            Dest4IconHighlight.Top.Set(214, 0f);
            Dest4IconHighlight.SetVisibility(1f, 0f);
            Dest4IconHighlight.OnLeftClick += Dest4IconHighlight_OnClick;
            Icon.Append(Dest4IconHighlight);

            Dest5Icon = Dest5Texture;
            Dest5Icon.Left.Set(30, 0f);
            Dest5Icon.Top.Set(348, 0f);
            Icon.Append(Dest5Icon);

            Dest5IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "");
            Dest5IconHighlight.Left.Set(28, 0f);
            Dest5IconHighlight.Top.Set(346, 0f);
            Dest5IconHighlight.SetVisibility(1f, 0f);
            Dest5IconHighlight.OnLeftClick += Dest5IconHighlight_OnClick;
            Icon.Append(Dest5IconHighlight);

            Dest6Icon = Dest6Texture;
            Dest6Icon.Left.Set(152, 0f);
            Dest6Icon.Top.Set(348, 0f);
            Icon.Append(Dest6Icon);

            Dest6IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "");
            Dest6IconHighlight.Left.Set(150, 0f);
            Dest6IconHighlight.Top.Set(346, 0f);
            Dest6IconHighlight.SetVisibility(1f, 0f);
            Dest6IconHighlight.OnLeftClick += Dest6IconHighlight_OnClick;
            Icon.Append(Dest6IconHighlight);

            Dest7Icon = Dest7Texture;
            Dest7Icon.Left.Set(30, 0f);
            Dest7Icon.Top.Set(480, 0f);
            Icon.Append(Dest7Icon);

            Dest7IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "");
            Dest7IconHighlight.Left.Set(28, 0f);
            Dest7IconHighlight.Top.Set(478, 0f);
            Dest7IconHighlight.SetVisibility(1f, 0f);
            Dest7IconHighlight.OnLeftClick += Dest7IconHighlight_OnClick;
            Icon.Append(Dest7IconHighlight);

            Dest8Icon = Dest8Texture;
            Dest8Icon.Left.Set(152, 0f);
            Dest8Icon.Top.Set(480, 0f);
            Icon.Append(Dest8Icon);

            Dest8IconHighlight = new UIHoverTextImageButton(Button_MouseOverTexture, "");
            Dest8IconHighlight.Left.Set(150, 0f);
            Dest8IconHighlight.Top.Set(478, 0f);
            Dest8IconHighlight.SetVisibility(1f, 0f);
            Dest8IconHighlight.OnLeftClick += Dest8IconHighlight_OnClick;
            Icon.Append(Dest8IconHighlight);

            Append(Icon);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (!Main.LocalPlayer.releaseInventory || (!Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<AngelStatue_RK>(), TileReachCheckSettings.Simple) && !Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<AngelStatue_SC>(), TileReachCheckSettings.Simple)))
                UISystem.SetInactive<AngelTravelUI>();

            if (Dest1IconHighlight.IsMouseHovering)
                Dest1Texture.Color = Color.Gray;
            else
                Dest1Texture.Color = Color.White;
            Dest1IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.SC");
            if (SoullessArea.angelUnlock[0])
            {
                Dest2Texture.SetImage(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest2", AssetRequestMode.ImmediateLoad));
                Dest2IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.RK");
                if (Dest2IconHighlight.IsMouseHovering)
                    Dest2Texture.Color = Color.Gray;
                else
                    Dest2Texture.Color = Color.White;
            }
            if (SoullessArea.angelUnlock[1])
            {
                Dest3Texture.SetImage(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest3", AssetRequestMode.ImmediateLoad));
                Dest3IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.SF");
                if (Dest3IconHighlight.IsMouseHovering)
                    Dest3Texture.Color = Color.Gray;
                else
                    Dest3Texture.Color = Color.White;
            }
            if (SoullessArea.angelUnlock[2])
            {
                Dest4Texture.SetImage(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest4", AssetRequestMode.ImmediateLoad));
                Dest4IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.TS");
                if (Dest4IconHighlight.IsMouseHovering)
                    Dest4Texture.Color = Color.Gray;
                else
                    Dest4Texture.Color = Color.White;
            }
            if (SoullessArea.angelUnlock[3])
            {
                Dest5Texture.SetImage(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest5", AssetRequestMode.ImmediateLoad));
                Dest5IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.Aqueducts");
                if (Dest5IconHighlight.IsMouseHovering)
                    Dest5Texture.Color = Color.Gray;
                else
                    Dest5Texture.Color = Color.White;
            }
            if (SoullessArea.angelUnlock[4])
            {
                Dest6Texture.SetImage(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest6", AssetRequestMode.ImmediateLoad));
                Dest6IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.RM");
                if (Dest6IconHighlight.IsMouseHovering)
                    Dest6Texture.Color = Color.Gray;
                else
                    Dest6Texture.Color = Color.White;
            }
            if (SoullessArea.angelUnlock[5])
            {
                Dest7Texture.SetImage(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest7", AssetRequestMode.ImmediateLoad));
                Dest7IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.Temple");
                if (Dest7IconHighlight.IsMouseHovering)
                    Dest7Texture.Color = Color.Gray;
                else
                    Dest7Texture.Color = Color.White;
            }
            if (SoullessArea.angelUnlock[6])
            {
                Dest8Texture.SetImage(Request<Texture2D>("Redemption/UI/AngelTravelUI_Dest8", AssetRequestMode.ImmediateLoad));
                Dest8IconHighlight.Text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.KC");
                if (Dest8IconHighlight.IsMouseHovering)
                    Dest8Texture.Color = Color.Gray;
                else
                    Dest8Texture.Color = Color.White;
            }
        }
        private void Dest1IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(CustomSounds.WorldTree with { Pitch = .3f });
            DustHelper.DrawCircle(Main.LocalPlayer.Center, DustID.AncientLight, 2, 2, 2, 1, 3, nogravity: true);
            Point pos = new(735 + SoullessArea.Offset.X, 1054 + SoullessArea.Offset.Y);
            Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);
            Main.spawnTileX = pos.X;
            Main.spawnTileY = pos.Y;
            UISystem.SetInactive<AngelTravelUI>();
        }
        private void Dest3IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!SoullessArea.angelUnlock[1])
                return;
            SoundEngine.PlaySound(CustomSounds.WorldTree with { Pitch = .3f });
            DustHelper.DrawCircle(Main.LocalPlayer.Center, DustID.AncientLight, 2, 2, 2, 1, 3, nogravity: true);
            Point pos = new(825 + SoullessArea.Offset.X, 801 + SoullessArea.Offset.Y);
            Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);
            Main.spawnTileX = pos.X;
            Main.spawnTileY = pos.Y;
            UISystem.SetInactive<AngelTravelUI>();
        }
        private void Dest5IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!SoullessArea.angelUnlock[3])
                return;
            SoundEngine.PlaySound(CustomSounds.WorldTree with { Pitch = .3f });
            DustHelper.DrawCircle(Main.LocalPlayer.Center, DustID.AncientLight, 2, 2, 2, 1, 3, nogravity: true);
            Point pos = new(235 + SoullessArea.Offset.X, 1528 + SoullessArea.Offset.Y);
            Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);
            Main.spawnTileX = pos.X;
            Main.spawnTileY = pos.Y;
            UISystem.SetInactive<AngelTravelUI>();
        }
        private void Dest2IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!SoullessArea.angelUnlock[0])
                return;
            SoundEngine.PlaySound(CustomSounds.WorldTree with { Pitch = .3f });
            DustHelper.DrawCircle(Main.LocalPlayer.Center, DustID.AncientLight, 2, 2, 2, 1, 3, nogravity: true);
            Point pos = new(769 + SoullessArea.Offset.X, 492 + SoullessArea.Offset.Y);
            Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);
            Main.spawnTileX = pos.X;
            Main.spawnTileY = pos.Y;
            UISystem.SetInactive<AngelTravelUI>();
        }
        private void Dest4IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!SoullessArea.angelUnlock[2])
                return;
            SoundEngine.PlaySound(CustomSounds.WorldTree with { Pitch = .3f });
            DustHelper.DrawCircle(Main.LocalPlayer.Center, DustID.AncientLight, 2, 2, 2, 1, 3, nogravity: true);
            Point pos = new(1023 + SoullessArea.Offset.X, 292 + SoullessArea.Offset.Y);
            Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);
            Main.spawnTileX = pos.X;
            Main.spawnTileY = pos.Y;
            UISystem.SetInactive<AngelTravelUI>();
        }
        private void Dest6IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!SoullessArea.angelUnlock[4])
                return;
            SoundEngine.PlaySound(CustomSounds.WorldTree with { Pitch = .3f });
            DustHelper.DrawCircle(Main.LocalPlayer.Center, DustID.AncientLight, 2, 2, 2, 1, 3, nogravity: true);
            Point pos = new(1627 + SoullessArea.Offset.X, 781 + SoullessArea.Offset.Y);
            Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);
            Main.spawnTileX = pos.X;
            Main.spawnTileY = pos.Y;
            UISystem.SetInactive<AngelTravelUI>();
        }
        private void Dest7IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!SoullessArea.angelUnlock[5])
                return;
            SoundEngine.PlaySound(CustomSounds.WorldTree with { Pitch = .3f });
            DustHelper.DrawCircle(Main.LocalPlayer.Center, DustID.AncientLight, 2, 2, 2, 1, 3, nogravity: true);
            Point pos = new(1544 + SoullessArea.Offset.X, 1425 + SoullessArea.Offset.Y);
            Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);
            Main.spawnTileX = pos.X;
            Main.spawnTileY = pos.Y;
            UISystem.SetInactive<AngelTravelUI>();
        }
        private void Dest8IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!SoullessArea.angelUnlock[6])
                return;
            SoundEngine.PlaySound(CustomSounds.WorldTree with { Pitch = .3f });
            DustHelper.DrawCircle(Main.LocalPlayer.Center, DustID.AncientLight, 2, 2, 2, 1, 3, nogravity: true);
            Point pos = new(336 + SoullessArea.Offset.X, 278 + SoullessArea.Offset.Y);
            Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);
            Main.spawnTileX = pos.X;
            Main.spawnTileY = pos.Y;
            UISystem.SetInactive<AngelTravelUI>();
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (MainTexture.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;

            base.Draw(spriteBatch);

            Rectangle bounds = Icon.GetDimensions().ToRectangle();
            Vector2 CenterPosition;
            string text = Language.GetTextValue("Mods.Redemption.UI.AngelTravelUI.Choose");
            CenterPosition = new Vector2(bounds.X + (bounds.Width / 2), bounds.Y + 52f);
            int centerX = (int)CenterPosition.X;
            int centerY = (int)CenterPosition.Y;
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(text).X;
            int textHeight = (int)FontAssets.MouseText.Value.MeasureString(text).Y;
            Vector2 textpos = new(centerX - (textLength / 2) + 24, centerY - (textHeight / 2) - 8);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos, Color.White, 0, new Vector2(textLength, textHeight) / 2, Vector2.One / 2);
        }
    }
}