using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ParticleLibrary.UI.Elements.Base;
using Redemption.Globals;
using Redemption.Globals.UI;
using Redemption.Tiles.Furniture.Misc;
using Redemption.UI.CookingMinigame;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Redemption.UI
{
    public class NukeDetonationUI : AutoUIState
    {
        private readonly UIImage BgSprite = new(Request<Texture2D>("Redemption/UI/NukeDetonationUI_BG"));
        private readonly UIImage ButtonSprite = new(Request<Texture2D>("Redemption/UI/NukeDetonationUI_Button1"));
        private readonly UIImageButton SwitchSprite1 = new(Request<Texture2D>("Redemption/UI/NukeDetonationUI_SwitchDown"));
        private readonly UIImageButton SwitchSprite2 = new(Request<Texture2D>("Redemption/UI/NukeDetonationUI_SwitchDown"));
        public readonly UIImageButton Button = new(Request<Texture2D>(Redemption.EMPTY_TEXTURE));

        public int ButtonState = 0;
        public bool Switch1State;
        public bool Switch2State;
        public int Timer = 0;

        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = VAlign = 0.5f;

            BgSprite.Width.Set(608, 0f);
            BgSprite.Height.Set(332, 0f);
            BgSprite.Top.Set(0, 0f);
            BgSprite.Left.Set(0, 0f);
            BgSprite.HAlign = BgSprite.VAlign = .5f;

            SwitchSprite1.Left.Set(216, 0f);
            SwitchSprite1.Top.Set(108, 0f);
            SwitchSprite1.Width.Set(52, 0f);
            SwitchSprite1.Height.Set(84, 0f);
            SwitchSprite1.OnLeftClick += Switch1Clicked;
            BgSprite.Append(SwitchSprite1);

            SwitchSprite2.Left.Set(216, 0f);
            SwitchSprite2.Top.Set(192, 0f);
            SwitchSprite2.Width.Set(52, 0f);
            SwitchSprite2.Height.Set(84, 0f);
            SwitchSprite2.OnLeftClick += Switch2Clicked;
            BgSprite.Append(SwitchSprite2);

            ButtonSprite.Left.Set(8, 0f);
            ButtonSprite.Top.Set(-112, 0f);
            ButtonSprite.Width.Set(204, 0f);
            ButtonSprite.Height.Set(396, 0f);
            Button.Left.Set(26, 0f);
            Button.Top.Set(104, 0f);
            Button.Width.Set(164, 0f);
            Button.Height.Set(164, 0f);
            Button.OnLeftClick += NukeButtonClicked;
            BgSprite.Append(ButtonSprite);
            BgSprite.Append(Button);

            UIImageButton closeButton = new(Request<Texture2D>("Redemption/UI/ButtonClosePlaceholder"));

            closeButton.Width.Set(22, 0f);
            closeButton.Height.Set(22, 0f);
            closeButton.Left.Set(608 - 30, 0f);
            closeButton.Top.Set(8, 0f);

            closeButton.OnLeftClick += CloseMenu;
            BgSprite.Append(closeButton);

            Append(BgSprite);
        }
        private void Switch1Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (Switch1State)
                return;

            SoundEngine.PlaySound(CustomSounds.Switch1.WithPitchOffset(0.3f));
            SwitchSprite1.SetImage(Request<Texture2D>("Redemption/UI/NukeDetonationUI_SwitchUp"));
            Switch1State = true;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void Switch2Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (Switch2State)
                return;

            SoundEngine.PlaySound(CustomSounds.Switch1.WithPitchOffset(0.4f));
            SwitchSprite2.SetImage(Request<Texture2D>("Redemption/UI/NukeDetonationUI_SwitchUp"));
            Switch2State = true;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void NukeButtonClicked(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            if (Switch1State && Switch2State)
            {
                bool fail = false;
                for (int x = -44; x <= 44; x++)
                {
                    for (int y = -44; y <= 44; y++)
                    {
                        Point tileToWarhead = RedeWorld.nukeGroundZero.ToTileCoordinates();
                        int type = Main.tile[tileToWarhead.X + x, tileToWarhead.Y + y].TileType;
                        if (Main.tile[tileToWarhead.X + x, tileToWarhead.Y + y] != null && Main.tile[tileToWarhead.X + x, tileToWarhead.Y + y].HasTile)
                        {
                            if (Main.tileDungeon[type] || type == 88 || type == 21 || type == 26 || type == 107 || type == 108 || type == 111 || type == 226 || type == 237 || type == 221 || type == 222 || type == 223 || type == 211)
                                fail = true;
                            if (!TileLoader.CanExplode(tileToWarhead.X + x, tileToWarhead.Y + y))
                                fail = true;
                        }
                    }
                }
                if (fail)
                {
                    string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Other.WarheadConditions1");
                    Main.NewText(Language.GetTextValue(status), Color.White);
                    return;
                }
                if (ButtonState < 2 && Vector2.Distance(RedeWorld.nukeGroundZero, new Vector2(Main.spawnTileX * 16, Main.spawnTileY * 16)) > (Main.maxTilesX / 8 * 16) && RedeWorld.nukeGroundZero.Y < (Main.worldSurface * 16f))
                {
                    if (ButtonState == 1)
                        SoundEngine.PlaySound(CustomSounds.Switch1.WithPitchOffset(-1f));
                    ++ButtonState;
                }
                else if (ButtonState < 2)
                {
                    string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Other.WarheadConditions2");
                    Main.NewText(Language.GetTextValue(status), Color.White);
                }
            }
        }
        private void CloseMenu(UIMouseEvent evt, UIElement listeningElement)
        {
            if (ButtonState != 2)
            {
                ButtonState = 0;
                UISystem.SetInactive<NukeDetonationUI>();
            }
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (ButtonState != 2 && (!Main.LocalPlayer.releaseInventory || !Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<NuclearWarheadTile>(), TileReachCheckSettings.Simple)))
            {
                ButtonState = 0;
                UISystem.SetInactive<NukeDetonationUI>();
            }

            switch (ButtonState)
            {
                case 0:
                    ButtonSprite.SetImage(Request<Texture2D>("Redemption/UI/NukeDetonationUI_Button1"));
                    break;
                case 1:
                    ButtonSprite.SetImage(Request<Texture2D>("Redemption/UI/NukeDetonationUI_Button2"));
                    break;
                case 2:
                    ButtonSprite.SetImage(Request<Texture2D>("Redemption/UI/NukeDetonationUI_Button3"));
                    break;
            }

            if (ButtonState == 2)
            {
                ++Timer;

                if (Timer > 60)
                {
                    ButtonState = 3;
                    Timer = 0;
                    RedeWorld.nukeCountdownActive = true;
                    RedeWorld.SyncData();
                    UISystem.SetInactive<NukeDetonationUI>();
                }
            }
            else
                Timer = 0;
        }

        Asset<Texture2D> lightTex;
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (BgSprite.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;

            base.Draw(spriteBatch);

            lightTex ??= Request<Texture2D>("Redemption/UI/NukeDetonationUI_BG_Light");
            Rectangle bounds = BgSprite.GetDimensions().ToRectangle();

            if (!Switch1State)
                spriteBatch.Draw(lightTex.Value, new Vector2(bounds.X + 44f, bounds.Y + 296.5f), null, Color.White, 0, lightTex.Size() / 2, 1.05f, 0, 0);
            if (!Switch2State)
                spriteBatch.Draw(lightTex.Value, new Vector2(bounds.X + 80.5f, bounds.Y + 296.5f), null, Color.White, 0, lightTex.Size() / 2, 1.05f, 0, 0);
        }
    }
}
