using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Items;
using Redemption.Items.Usable;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Bastion;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Redemption.UI.SlotsMachine
{
    public class SlotsUI : UIState
    {
        private readonly UIImage BgSprite = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Info = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Info", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton Button1 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button1", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton Button2 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button2", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton Button3 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button3", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton Button4 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button4", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton UpButton100 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_UpArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton DownButton100 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_DownArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton UpButton1000 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_UpArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton DownButton1000 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_DownArrow", AssetRequestMode.ImmediateLoad));

        public Vector2 lastScreenSize;

        public int GameState = 0;
        public int BetAmount = 0;
        public int BetAmountValue = 0;
        public float PayOutMultiplier = 0;
        public int PayOut = 0;
        public int RerollCount = 0;
        public string ResultsText;
        public int ResultsID = 0;
        public int ResultsTimer = 0;
        public bool ResultTriple;
        public int ResultTripleID;
        public string CollectText;
        public int CollectTimer;
        public int[] ScrollTimer = new int[3];
        public int[] ButtonTimer = new int[4];
        public bool[] ButtonState = new bool[4];

        const float WIDTH = 1272;
        const float HEIGHT = 592;

        const float INFO_WIDTH = 356;
        const float INFO_HEIGHT = 448;

        const float BUTTON_WIDTH = 180;
        const float BUTTON_HEIGHT = 80;

        const int MAX_SCROLL_TIME = 36000;
        const int SCROLL_END_TIME = 60;

        public override void OnInitialize()
        {
            lastScreenSize = new Vector2(Main.screenWidth, Main.screenHeight);

            BgSprite.Width.Set(WIDTH, 0f);
            BgSprite.Height.Set(HEIGHT, 0f);
            BgSprite.Top.Set((Main.screenHeight / 2f) - (HEIGHT / 2f), 0f);
            BgSprite.Left.Set((Main.screenWidth / 2f) - (WIDTH / 2f), 0f);

            Info.Width.Set(INFO_WIDTH, 0f);
            Info.Height.Set(INFO_HEIGHT, 0f);
            Info.Top.Set(52, 0f);
            Info.Left.Set(WIDTH - 300 + 10, 0f);
            BgSprite.Append(Info);

            Button1.Left.Set(344, 0f);
            Button1.Top.Set(396, 0f);
            Button1.Width.Set(BUTTON_WIDTH, 0f);
            Button1.Height.Set(BUTTON_HEIGHT, 0f);
            Button1.SetVisibility(1, 1);
            Button1.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button1_Hover", AssetRequestMode.ImmediateLoad));
            Button1.OnLeftClick += Button1Clicked;
            BgSprite.Append(Button1);

            Button2.Left.Set(548, 0f);
            Button2.Top.Set(396, 0f);
            Button2.Width.Set(BUTTON_WIDTH, 0f);
            Button2.Height.Set(BUTTON_HEIGHT, 0f);
            Button2.SetVisibility(1, 1);
            Button2.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button2_Hover", AssetRequestMode.ImmediateLoad));
            Button2.OnLeftClick += Button2Clicked;
            BgSprite.Append(Button2);

            Button3.Left.Set(752, 0f);
            Button3.Top.Set(396, 0f);
            Button3.Width.Set(BUTTON_WIDTH, 0f);
            Button3.Height.Set(BUTTON_HEIGHT, 0f);
            Button3.SetVisibility(1, 1);
            Button3.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button3_Hover", AssetRequestMode.ImmediateLoad));
            Button3.OnLeftClick += Button3Clicked;
            BgSprite.Append(Button3);

            Button4.Left.Set(552, 0f);
            Button4.Top.Set(496, 0f);
            Button4.Width.Set(176, 0f);
            Button4.Height.Set(76, 0f);
            Button4.SetVisibility(1, 1);
            Button4.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button4_Hover", AssetRequestMode.ImmediateLoad));
            Button4.OnLeftClick += Button4Clicked;
            BgSprite.Append(Button4);

            UpButton100.Left.Set(142 - 6 - 18, 0f);
            UpButton100.Top.Set((HEIGHT / 2) + 20 - 24 - 10, 0f);
            UpButton100.Width.Set(30, 0f);
            UpButton100.Height.Set(20, 0f);
            UpButton100.SetVisibility(1, .8f);
            UpButton100.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_UpArrow_Hover", AssetRequestMode.ImmediateLoad));
            UpButton100.OnLeftClick += UpButton100Clicked;
            BgSprite.Append(UpButton100);

            DownButton100.Left.Set(142 - 6 - 18, 0f);
            DownButton100.Top.Set((HEIGHT / 2) + 20 + 24 - 10, 0f);
            DownButton100.Width.Set(30, 0f);
            DownButton100.Height.Set(20, 0f);
            DownButton100.SetVisibility(1, .8f);
            DownButton100.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_DownArrow_Hover", AssetRequestMode.ImmediateLoad));
            DownButton100.OnLeftClick += DownButton100Clicked;
            BgSprite.Append(DownButton100);

            UpButton1000.Left.Set(142 - 6 + 18, 0f);
            UpButton1000.Top.Set((HEIGHT / 2) + 20 - 24 - 10, 0f);
            UpButton1000.Width.Set(30, 0f);
            UpButton1000.Height.Set(20, 0f);
            UpButton1000.SetVisibility(1, .8f);
            UpButton1000.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_UpArrow_Hover", AssetRequestMode.ImmediateLoad));
            UpButton1000.OnLeftClick += UpButton1000Clicked;
            BgSprite.Append(UpButton1000);

            DownButton1000.Left.Set(142 - 6 + 18, 0f);
            DownButton1000.Top.Set((HEIGHT / 2) + 20 + 24 - 10, 0f);
            DownButton1000.Width.Set(30, 0f);
            DownButton1000.Height.Set(20, 0f);
            DownButton1000.SetVisibility(1, .8f);
            DownButton1000.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_DownArrow_Hover", AssetRequestMode.ImmediateLoad));
            DownButton1000.OnLeftClick += DownButton1000Clicked;
            BgSprite.Append(DownButton1000);

            UIImageButton closeButton = new(Request<Texture2D>("Redemption/UI/ButtonClosePlaceholder", AssetRequestMode.ImmediateLoad));

            closeButton.Width.Set(22, 0f);
            closeButton.Height.Set(22, 0f);
            closeButton.Left.Set(WIDTH - 300 - 30, 0f);
            closeButton.Top.Set(8, 0f);

            closeButton.OnLeftClick += CloseMenu;
            BgSprite.Append(closeButton);

            Append(BgSprite);
        }
        private void UpButton100Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState > 0 || BetAmount >= RuneCount() || RerollCount > 0)
                return;

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            BetAmount += 100;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void DownButton100Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState > 0 || BetAmount <= 0 || RerollCount > 0)
                return;

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            BetAmount -= 100;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void UpButton1000Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState > 0 || BetAmount >= RuneCount() || RerollCount > 0)
                return;

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            BetAmount += 1000;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void DownButton1000Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState > 0 || BetAmount <= 0 || RerollCount > 0)
                return;

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            BetAmount -= 1000;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void Button1Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (ButtonState[0])
                return;
            if (GameState == 2)
                return;

            SoundEngine.PlaySound(CustomSounds.Switch1.WithPitchOffset(.5f).WithVolumeScale(.6f));
            Button1.SetVisibility(0, 0);
            Button1.SetHoverImage(Redemption.EmptyTex);
            ButtonState[0] = true;
            ButtonTimer[0] = 2;
            if (ScrollTimer[0] > SCROLL_END_TIME)
                ScrollTimer[0] = SCROLL_END_TIME;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void Button2Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (ButtonState[1])
                return;
            if (GameState == 2)
                return;

            SoundEngine.PlaySound(CustomSounds.Switch1.WithPitchOffset(.5f).WithVolumeScale(.6f));
            Button2.SetVisibility(0, 0);
            Button2.SetHoverImage(Redemption.EmptyTex);
            ButtonState[1] = true;
            ButtonTimer[1] = 2;
            if (ScrollTimer[1] > SCROLL_END_TIME)
                ScrollTimer[1] = SCROLL_END_TIME;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void Button3Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (ButtonState[2])
                return;
            if (GameState == 2)
                return;

            SoundEngine.PlaySound(CustomSounds.Switch1.WithPitchOffset(.5f).WithVolumeScale(.6f));
            Button3.SetVisibility(0, 0);
            Button3.SetHoverImage(Redemption.EmptyTex);
            ButtonState[2] = true;
            ButtonTimer[2] = 2;
            if (ScrollTimer[2] > SCROLL_END_TIME)
                ScrollTimer[2] = SCROLL_END_TIME;
            Main.isMouseLeftConsumedByUI = true;
        }

        private void Button4Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (ButtonState[3])
                return;
            if (GameState == 0 && ((BetAmount < 10 && BetAmountValue < 10) || BetAmount > RuneCount()))
                return;
            if (GameState == 2)
                return;

            SoundEngine.PlaySound(CustomSounds.Switch1.WithPitchOffset(.5f).WithVolumeScale(.6f));
            Button4.SetVisibility(0, 0);
            Button4.SetHoverImage(Redemption.EmptyTex);
            ButtonState[3] = true;
            ButtonTimer[3] = 2;

            switch (GameState)
            {
                case 0:
                    if (ScrollTimer[0] <= 0 && ScrollTimer[1] <= 0 && ScrollTimer[2] <= 0)
                    {
                        GameState = 1;
                        if (RerollCount > 0)
                            RerollCount--;
                        else
                        {
                            BetAmountValue = BetAmount;
                            BetRuneChips(BetAmount);
                            SoundEngine.PlaySound(SoundID.Coins);
                        }

                        for (int i = 0; i < ScrollTimer.Length; i++)
                        {
                            ScrollTimer[i] = 36000;
                        }
                    }
                    break;
                case 3:
                    GameState = 0;
                    collectTextColor = BaseUtility.MultiLerpColor(PayOutMultiplier / 66f, Color.White, Color.Yellow, Color.Orange, Color.Red, Color.Red, Color.Red);
                    CollectText = Language.GetTextValue("Mods.Redemption.UI.SlotsUI.RuneChips", (int)(BetAmountValue * PayOutMultiplier));
                    if (PayOutMultiplier > 1)
                    {
                        SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(.5f));
                    }
                    SoundEngine.PlaySound(SoundID.CoinPickup);
                    Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Slots"), ItemType<RuneChip>(), (int)(BetAmountValue * PayOutMultiplier));

                    if (RedeHelper.Chance((int)(BetAmountValue * PayOutMultiplier) / 100000f))
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Slots"), ItemType<GoldPlatedChip>());

                    PayOutMultiplier = 0;
                    BetAmountValue = BetAmount;
                    break;
            }
            Main.isMouseLeftConsumedByUI = true;
        }
        private void CloseMenu(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState == 0)
                BetAmountValue = 0;

            IngameFancyUI.Close();
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (!Main.LocalPlayer.releaseInventory || !Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<SlotsMachineTile>(), TileReachCheckSettings.Simple))
            {
                if (GameState == 0)
                    BetAmountValue = 0;
                IngameFancyUI.Close();
            }

            // Spinning
            for (int i = 0; i < ScrollTimer.Length; i++)
            {
                if (ScrollTimer[i] > 0)
                {
                    ScrollTimer[i]--;
                    if (ScrollTimer[i] > MAX_SCROLL_TIME - 30)
                    {
                        symbolY[i] += (int)MathHelper.Lerp(30, 0, (ScrollTimer[i] - (float)MAX_SCROLL_TIME + 30) / 30f);
                        symbolOpacity[i] = MathHelper.Lerp(.2f, 1, (ScrollTimer[i] - (float)MAX_SCROLL_TIME + 30) / 30f);
                    }
                    else if (ScrollTimer[i] <= SCROLL_END_TIME)
                    {
                        symbolY[i] += (int)MathHelper.Lerp(1, 30, ScrollTimer[i] / (float)SCROLL_END_TIME);
                        symbolOpacity[i] = MathHelper.Lerp(1, .2f, ScrollTimer[i] / (float)SCROLL_END_TIME);
                    }
                    else
                        symbolY[i] += 30;

                    if (symbolY[i] >= 1800)
                        symbolY[i] = 0;
                }
                else
                {
                    symbolOpacity[i] = 1;
                    if (symbolY[i] % 180 != 0)
                    {
                        if (symbolY[i] % 2 == 0)
                            symbolY[i]++;
                        symbolY[i]++;
                    }
                }
            }
            //
            if (GameState == 2)
            {
                Results(ResultsID);
            }
            for (int i = 0; i < ButtonState.Length; i++)
            {
                if (ButtonState[i])
                {
                    if (ButtonTimer[i] > 0)
                        ButtonTimer[i]--;
                    else
                    {
                        if (ScrollTimer[0] <= 0 && ScrollTimer[1] <= 0 && ScrollTimer[2] <= 0 && symbolY[0] % 180 == 0 && symbolY[1] % 180 == 0 && symbolY[2] % 180 == 0)
                        {
                            switch (i)
                            {
                                case 0:
                                    ButtonState[0] = false;
                                    Button1.SetVisibility(1, 1);
                                    Button1.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button1_Hover", AssetRequestMode.ImmediateLoad));
                                    break;
                                case 1:
                                    ButtonState[1] = false;
                                    Button2.SetVisibility(1, 1);
                                    Button2.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button2_Hover", AssetRequestMode.ImmediateLoad));
                                    break;
                                case 2:
                                    ButtonState[2] = false;
                                    Button3.SetVisibility(1, 1);
                                    Button3.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button3_Hover", AssetRequestMode.ImmediateLoad));
                                    break;
                                case 3:
                                    ButtonState[3] = false;
                                    Button4.SetVisibility(1, 1);
                                    Button4.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button4_Hover", AssetRequestMode.ImmediateLoad));
                                    break;
                            }

                            if (GameState == 1)
                            {
                                ResultsID = 0;
                                ResultsTimer = 0;
                                ResultTriple = SetTripleResult();
                                GameState = 2;
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(CollectText))
            {
                CollectTimer++;
                if (CollectTimer <= 30)
                    collectTextScale = MathHelper.Lerp(0, .5f, EaseFunction.EaseQuadOut.Ease(CollectTimer / 30f));
                else
                {
                    if (CollectTimer <= 60)
                        collectTextScale = MathHelper.Lerp(.5f, 0, EaseFunction.EaseCubicIn.Ease((CollectTimer - 30) / 30f));
                    else
                        collectTextScale = 0;
                }
                if (CollectTimer > 60)
                {
                    CollectTimer = 0;
                    CollectText = "";
                }
            }

            BetAmount = (int)MathHelper.Clamp(BetAmount, 0, RuneCount());
        }

        const int CIRCLE = 180 * 9;
        const int SPIRAL = 180 * 1;
        const int WICCAN = 180 * 4;
        const int OMEGA = 180 * 6;
        const int CROSS = 180 * 3;
        const int SULFUR = 180 * 2;
        const int BRIMSTONE = 180 * 7;
        const int SIX = 180 * 5;
        const int CHICKEN = 0;
        const int CHICKEN2 = 180 * 10;
        const int EYE = 180 * 8;

        const float CIRCLE_VALUE = 0.25f;
        const float SPIRAL_VALUE = 0.5f;
        const float WICCAN_VALUE = 0.75f;
        //const float OMEGA_VALUE = 3f;
        const float CROSS_VALUE = 6f;
        const float SULFUR_VALUE = 9f;
        const float BRIMSTONE_VALUE = 12f;
        const float SIX_VALUE = 66f;

        int goodResultCounter;
        void Results(int id)
        {
            if (ResultsTimer++ == 0)
            {
                resultTextColor = Color.Yellow;
                if (symbolY[id] is CHICKEN or CHICKEN2)
                {
                    ResultsText = Language.GetTextValue("Mods.Redemption.UI.SlotsUI.BonusSpin") + "!";
                    resultTextColor = Color.Pink;
                }
                if (symbolY[id] is OMEGA)
                {
                    ResultsText = Language.GetTextValue("Mods.Redemption.UI.SlotsUI.Coupon") + "!";
                    resultTextColor = Color.PaleVioletRed;

                    Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Slots"), ItemType<CasinoCoupon>());
                }
                if (symbolY[id] is CIRCLE)
                    ResultsText = "+0.25x!";
                if (symbolY[id] is SPIRAL)
                    ResultsText = "+0.5x!";
                if (symbolY[id] is WICCAN)
                    ResultsText = "+0.75x!";

                if (ResultTripleID == 1 && symbolY[id] is EYE)
                    ResultsText = "+0.188x!";
                if (ResultTripleID == 2 && symbolY[id] is EYE)
                    ResultsText = "+0.375x!";
                if (ResultTripleID == 3 && symbolY[id] is EYE)
                    ResultsText = "+0.563x!";

                if (id == 2)
                {
                    if (symbolY[0] is CROSS or EYE && symbolY[1] is CROSS or EYE && symbolY[2] is CROSS or EYE)
                        ResultsText = "+" + ValueMulti(CROSS_VALUE) + "x!";
                    else if (symbolY[0] is SULFUR or EYE && symbolY[1] is SULFUR or EYE && symbolY[2] is SULFUR or EYE)
                        ResultsText = "+" + ValueMulti(SULFUR_VALUE) + "x!";
                    else if (symbolY[0] is BRIMSTONE or EYE && symbolY[1] is BRIMSTONE or EYE && symbolY[2] is BRIMSTONE or EYE)
                        ResultsText = "+" + ValueMulti(BRIMSTONE_VALUE) + "x!";
                    else if (symbolY[0] is SIX or EYE && symbolY[1] is SIX or EYE && symbolY[2] is SIX or EYE)
                        ResultsText = "+" + ValueMulti(SIX_VALUE) + "x!";
                }

                if (!string.IsNullOrEmpty(ResultsText) || ResultTriple)
                {
                    if (symbolY[id] is CHICKEN or CHICKEN2)
                        SoundEngine.PlaySound(CustomSounds.ChickenCluck.WithSelectedVariant(1).WithPitchOffset(.3f));

                    switch (goodResultCounter)
                    {
                        default:
                            SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(-0.2f));
                            break;
                        case 1:
                            SoundEngine.PlaySound(SoundID.ResearchComplete);
                            break;
                        case 2:
                            SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(0.4f));
                            if (ResultTriple)
                            {
                                resultTextColor = Color.Orange;
                                SoundEngine.PlaySound(SoundID.Item47.WithPitchOffset(0.2f));
                                if (symbolY[2] == SIX)
                                {
                                    SoundEngine.PlaySound(SoundID.Item47.WithPitchOffset(0.4f));
                                    SoundEngine.PlaySound(CustomSounds.Muehehehe);
                                    resultTextColor = Color.Red;
                                }
                            }
                            break;
                    }
                    goodResultCounter++;
                }
                else
                    SoundEngine.PlaySound(SoundID.Research);
            }
            if (ResultsTimer <= 15)
                symbolScale[id] = MathHelper.Lerp(0, .2f, EaseFunction.EaseQuadOut.Ease(ResultsTimer / 15f));
            else
            {
                if (ResultsTimer <= 30)
                    symbolScale[id] = MathHelper.Lerp(.2f, 0, EaseFunction.EaseQuadIn.Ease((ResultsTimer - 15) / 15f));
                else
                    symbolScale[id] = 0;
            }
            resultTextScale = symbolScale[id];
            if (ResultsTimer > 30)
            {
                symbolScale[id] = 0;
                ResultsText = "";
                ResultsTimer = 0;
                ResultsID++;
                if (ResultsID > 2)
                {
                    PayOutMultiplier += SetPayoutMultiplier();
                    PayOutMultiplier = (float)Math.Round(PayOutMultiplier, 2);

                    goodResultCounter = 0;
                    if (PayOutMultiplier > 0 && RerollCount <= 0)
                        GameState = 3;
                    else
                    {
                        if (RerollCount <= 0)
                            BetAmountValue = BetAmount;
                        GameState = 0;
                    }
                }
            }
        }
        bool SetTripleResult()
        {
            ResultTripleID = 0;
            int circleCount = 0;
            int spiralCount = 0;
            int wiccanCount = 0;
            int eyeCount = 0;
            for (int i = 0; i < symbolY.Length; i++)
            {
                if (symbolY[i] == CIRCLE)
                    circleCount++;
                if (symbolY[i] == SPIRAL)
                    spiralCount++;
                if (symbolY[i] == WICCAN)
                    wiccanCount++;
                if (symbolY[i] == EYE)
                    eyeCount++;
            }

            if (circleCount >= 2 || spiralCount >= 2 || wiccanCount >= 2 || eyeCount >= 2)
            {
                for (int i = 0; i < symbolY.Length; i++)
                {
                    if (circleCount >= 2 && symbolY[i] == EYE)
                    {
                        ResultTripleID = 1;
                        return true;
                    }
                    else if (spiralCount >= 2 && symbolY[i] == EYE)
                    {
                        ResultTripleID = 2;
                        return true;
                    }
                    else if (wiccanCount >= 2 && symbolY[i] == EYE)
                    {
                        ResultTripleID = 3;
                        return true;
                    }
                    else if (eyeCount >= 2 && symbolY[i] == CIRCLE)
                    {
                        ResultTripleID = 1;
                        return true;
                    }
                    else if (eyeCount >= 2 && symbolY[i] == SPIRAL)
                    {
                        ResultTripleID = 2;
                        return true;
                    }
                    else if (eyeCount >= 2 && symbolY[i] == WICCAN)
                    {
                        ResultTripleID = 3;
                        return true;
                    }
                }
            }

            if (symbolY[0] is CIRCLE && symbolY[1] is CIRCLE && symbolY[2] is CIRCLE)
                return true;
            if (symbolY[0] is SPIRAL && symbolY[1] is SPIRAL && symbolY[2] is SPIRAL)
                return true;
            if (symbolY[0] is WICCAN && symbolY[1] is WICCAN && symbolY[2] is WICCAN)
                return true;
            else if (symbolY[0] is CROSS or EYE && symbolY[1] is CROSS or EYE && symbolY[2] is CROSS or EYE)
                return true;
            else if (symbolY[0] is SULFUR or EYE && symbolY[1] is SULFUR or EYE && symbolY[2] is SULFUR or EYE)
                return true;
            else if (symbolY[0] is BRIMSTONE or EYE && symbolY[1] is BRIMSTONE or EYE && symbolY[2] is BRIMSTONE or EYE)
                return true;
            else if (symbolY[0] is SIX or EYE && symbolY[1] is SIX or EYE && symbolY[2] is SIX or EYE)
                return true;

            return false;
        }
        float SetPayoutMultiplier()
        {
            float multi = 0;
            int circleCount = 0;
            int spiralCount = 0;
            int wiccanCount = 0;
            int eyeCount = 0;
            for (int i = 0; i < symbolY.Length; i++)
            {
                if (symbolY[i] == CIRCLE)
                {
                    multi += CIRCLE_VALUE;
                    circleCount++;
                }
                if (symbolY[i] == SPIRAL)
                {
                    multi += SPIRAL_VALUE;
                    spiralCount++;
                }
                if (symbolY[i] == WICCAN)
                {
                    multi += WICCAN_VALUE;
                    wiccanCount++;
                }
                if (symbolY[i] == EYE)
                    eyeCount++;

                if (symbolY[i] is CHICKEN or CHICKEN2)
                    RerollCount++;
            }

            if (circleCount >= 2 || spiralCount >= 2 || wiccanCount >= 2 || eyeCount >= 2)
            {
                for (int i = 0; i < symbolY.Length; i++)
                {
                    if (circleCount >= 2 && symbolY[i] == EYE)
                        multi += CIRCLE_VALUE * .75f;
                    else if (spiralCount >= 2 && symbolY[i] == EYE)
                        multi += SPIRAL_VALUE * .75f;
                    else if (wiccanCount >= 2 && symbolY[i] == EYE)
                        multi += WICCAN_VALUE * .75f;
                    else if (eyeCount >= 2 && symbolY[i] == CIRCLE)
                        multi += 0.625f;
                    else if (eyeCount >= 2 && symbolY[i] == SPIRAL)
                        multi += 1.25f;
                    else if (eyeCount >= 2 && symbolY[i] == WICCAN)
                        multi += 1.875f;

                }
            }

            if (symbolY[0] is CROSS or EYE && symbolY[1] is CROSS or EYE && symbolY[2] is CROSS or EYE)
                multi += ValueMulti(CROSS_VALUE);
            else if (symbolY[0] is SULFUR or EYE && symbolY[1] is SULFUR or EYE && symbolY[2] is SULFUR or EYE)
                multi += ValueMulti(SULFUR_VALUE);
            else if (symbolY[0] is BRIMSTONE or EYE && symbolY[1] is BRIMSTONE or EYE && symbolY[2] is BRIMSTONE or EYE)
                multi += ValueMulti(BRIMSTONE_VALUE);
            else if (symbolY[0] is SIX or EYE && symbolY[1] is SIX or EYE && symbolY[2] is SIX or EYE)
                multi += ValueMulti(SIX_VALUE);

            return multi;
        }

        float ValueMulti(float multi)
        {
            if (symbolY[0] is EYE)
                multi *= .75f;
            if (symbolY[1] is EYE)
                multi *= .75f;
            if (symbolY[2] is EYE)
                multi *= .75f;
            return multi;
        }

        static int RuneCount()
        {
            int runeAmt = 0;
            foreach (Item item in Main.LocalPlayer.inventory)
            {
                if (item.type == ItemType<RuneChip>())
                    runeAmt += item.stack;
            }
            foreach (Item item in Main.LocalPlayer.bank.item)
            {
                if (item.type == ItemType<RuneChip>())
                    runeAmt += item.stack;
            }
            foreach (Item item in Main.LocalPlayer.bank2.item)
            {
                if (item.type == ItemType<RuneChip>())
                    runeAmt += item.stack;
            }
            foreach (Item item in Main.LocalPlayer.bank3.item)
            {
                if (item.type == ItemType<RuneChip>())
                    runeAmt += item.stack;
            }
            foreach (Item item in Main.LocalPlayer.bank4.item)
            {
                if (item.type == ItemType<RuneChip>())
                    runeAmt += item.stack;
            }
            return runeAmt;
        }
        static void BetRuneChips(int amt)
        {
            foreach (Item item in Main.LocalPlayer.inventory)
            {
                if (item.type == ItemType<RuneChip>())
                {
                    while (item.stack >= 0)
                    {
                        amt--;
                        item.stack--;
                        if (item.stack <= 0)
                        {
                            item.TurnToAir();
                            break;
                        }
                        if (amt < 1)
                            return;
                    }
                }
            }
            foreach (Item item in Main.LocalPlayer.bank.item)
            {
                if (item.type == ItemType<RuneChip>())
                {
                    amt--;
                    item.stack--;
                    if (item.stack <= 0)
                        item.TurnToAir();
                }
                if (amt < 1)
                    return;
            }
            foreach (Item item in Main.LocalPlayer.bank2.item)
            {
                if (item.type == ItemType<RuneChip>())
                {
                    amt--;
                    item.stack--;
                    if (item.stack <= 0)
                        item.TurnToAir();
                }
                if (amt < 1)
                    return;
            }
            foreach (Item item in Main.LocalPlayer.bank3.item)
            {
                if (item.type == ItemType<RuneChip>())
                {
                    amt--;
                    item.stack--;
                    if (item.stack <= 0)
                        item.TurnToAir();
                }
                if (amt < 1)
                    return;
            }
            foreach (Item item in Main.LocalPlayer.bank4.item)
            {
                if (item.type == ItemType<RuneChip>())
                {
                    amt--;
                    item.stack--;
                    if (item.stack <= 0)
                        item.TurnToAir();
                }
                if (amt < 1)
                    return;
            }
            return;
        }

        Asset<Texture2D> backTex;
        Asset<Texture2D> symbolTex;
        readonly int[] symbolY = new int[3];
        readonly float[] symbolOpacity = new float[3] { 1, 1, 1 };
        readonly float[] symbolScale = new float[3];
        float collectTextScale;
        float resultTextScale;
        Color resultTextColor;
        Color collectTextColor;
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (lastScreenSize != new Vector2(Main.screenWidth, Main.screenHeight))
            {
                lastScreenSize = new Vector2(Main.screenWidth, Main.screenHeight);
                BgSprite.Left.Pixels = (Main.screenWidth / 2f) - (WIDTH / 2f);
                BgSprite.Top.Pixels = (Main.screenHeight / 2f) - (HEIGHT / 2f);
                BgSprite.Recalculate();
            }

            Main.LocalPlayer.mouseInterface = true;

            spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth + 1, Main.screenHeight + 1), Color.Black * .5f);

            float left = BgSprite.Left.Pixels;
            backTex ??= Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Back");
            Rectangle rect = backTex.Frame(1, 2, 0, Main.LocalPlayer.miscCounter % 6 <= 3 ? 1 : 0);
            spriteBatch.Draw(backTex.Value, new Vector2(left + 300, BgSprite.Top.Pixels + 140), rect, Color.White, 0, Vector2.Zero, 1, 0, 0);

            symbolTex ??= Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Icons");
            rect = new(0, symbolY[0], 136, 180);
            Vector2 origin = rect.Size() / 2;
            spriteBatch.Draw(symbolTex.Value, origin + new Vector2(left + 364, BgSprite.Top.Pixels + 144), rect, Color.White * symbolOpacity[0], 0, origin, 1 + symbolScale[0], 0, 0);
            rect = new(0, symbolY[1], 136, 180);
            origin = rect.Size() / 2;
            spriteBatch.Draw(symbolTex.Value, origin + new Vector2(left + 568, BgSprite.Top.Pixels + 144), rect, Color.White * symbolOpacity[1], 0, origin, 1 + symbolScale[1], 0, 0);
            rect = new(0, symbolY[2], 136, 180);
            origin = rect.Size() / 2;
            spriteBatch.Draw(symbolTex.Value, origin + new Vector2(left + 772, BgSprite.Top.Pixels + 144), rect, Color.White * symbolOpacity[2], 0, origin, 1 + symbolScale[2], 0, 0);

            base.Draw(spriteBatch);

            // Rune Count
            string text = RuneCount().ToString();
            Vector2 textpos = new(left + 142, BgSprite.Top.Pixels + (HEIGHT / 2) - 118);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, textpos + new Vector2(0, -10 - 16), Color.White, 0, Vector2.Zero, Vector2.One);
            text = (RuneCount() - BetAmount).ToString();
            textpos = new(left + 142, BgSprite.Top.Pixels + (HEIGHT / 2) - 118);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, textpos + new Vector2(0, -10 + 16), Color.Gray, 0, Vector2.Zero, Vector2.One);
            //

            // Betting Amount
            textpos = new(left + 78, BgSprite.Top.Pixels + (HEIGHT / 2) - 38);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, Language.GetTextValue("Mods.Redemption.UI.SlotsUI.BettingAmount"), textpos + new Vector2(10, 0), Color.White, 0, Vector2.Zero, Vector2.One);

            text = BetAmount.ToString();
            float textLength = (int)(FontAssets.MouseText.Value.MeasureString(text).X);
            textpos = new(left + 142, BgSprite.Top.Pixels + (HEIGHT / 2) + 10);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, textpos + new Vector2(10 - (textLength / 2), 0), Color.White, 0, Vector2.Zero, Vector2.One);
            //

            // Payout
            textpos = new(left + 82, BgSprite.Top.Pixels + (HEIGHT / 2) + 100);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, Language.GetTextValue("Mods.Redemption.UI.SlotsUI.Payout"), textpos + new Vector2(44, 20), Color.White, 0, Vector2.Zero, Vector2.One);

            text = PayOutMultiplier.ToString() + "x";
            textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .75f);
            textpos = new(left + 142, BgSprite.Top.Pixels + (HEIGHT / 2) + 140);
            Color textColor = BaseUtility.MultiLerpColor(PayOutMultiplier / 66f, Color.White, Color.Yellow, Color.Orange, Color.Red, Color.Red, Color.Red);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos + new Vector2(10 - (textLength / 2), 0), textColor, 0, Vector2.Zero, new Vector2(.75f));
            //

            // Rerolls
            text = Language.GetTextValue("Mods.Redemption.UI.SlotsUI.Rerolls", RerollCount);
            textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .75f);
            textpos = new(left + 422, BgSprite.Top.Pixels + (HEIGHT / 2) + 200);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos + new Vector2(10 - (textLength / 2), 0), Color.White, 0, Vector2.Zero, new Vector2(.75f));
            //

            // Spin Button Text
            if (GameState != 1 && GameState != 2)
            {
                text = GameState == 3 ? Language.GetTextValue("Mods.Redemption.UI.SlotsUI.Collect") : Language.GetTextValue("Mods.Redemption.UI.SlotsUI.Spin");
                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .75f);
                textpos = new(BgSprite.Left.Pixels + (WIDTH / 2), BgSprite.Top.Pixels + (HEIGHT / 2) + 210);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos - new Vector2(textLength / 2, 0), GameState == 3 ? Main.DiscoColor : Color.LightGray, 0, Vector2.Zero, new Vector2(.75f));
            }
            //

            if (!string.IsNullOrEmpty(ResultsText))
            {
                Asset<Texture2D> flare = CommonTextures.BigFlare;
                origin = flare.Size() / 2;
                spriteBatch.Draw(flare.Value, new Vector2(BgSprite.Left.Pixels + (WIDTH / 2), BgSprite.Top.Pixels + (HEIGHT / 2) + 8), null, resultTextColor.WithAlpha(0) * (resultTextScale * 5), 0, origin, 1 + resultTextScale, 0, 0);

                text = ResultsText;
                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X);
                float textHeight = (int)(FontAssets.DeathText.Value.MeasureString(text).Y);
                textpos = new(BgSprite.Left.Pixels + (WIDTH / 2), BgSprite.Top.Pixels + (HEIGHT / 2) + 20);
                origin = new Vector2(textLength / 2, textHeight / 2);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos - new Vector2(0, 0), resultTextColor * (resultTextScale * 5), 0, origin, new Vector2(1 + resultTextScale));
            }
            if (!string.IsNullOrEmpty(CollectText))
            {
                Asset<Texture2D> flare = CommonTextures.BigFlare;
                origin = flare.Size() / 2;
                spriteBatch.Draw(flare.Value, new Vector2(BgSprite.Left.Pixels + (WIDTH / 2), BgSprite.Top.Pixels + (HEIGHT / 2) + 8), null, collectTextColor.WithAlpha(0) * (collectTextScale * 2), 0, origin, 1 + collectTextScale, 0, 0);

                text = CollectText;
                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X);
                float textHeight = (int)(FontAssets.DeathText.Value.MeasureString(text).Y);
                textpos = new(BgSprite.Left.Pixels + (WIDTH / 2), BgSprite.Top.Pixels + (HEIGHT / 2) + 20);
                origin = new Vector2(textLength / 2, textHeight / 2);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos - new Vector2(0, 0), collectTextColor * (collectTextScale * 2), 0, origin, new Vector2(1 + collectTextScale));
            }

            if (UpButton100.IsMouseHovering)
            {
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+100", Main.MouseWorld - Main.screenPosition + new Vector2(10, 10), Color.White, 0, Vector2.Zero, Vector2.One);
            }
            if (DownButton100.IsMouseHovering)
            {
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "-100", Main.MouseWorld - Main.screenPosition + new Vector2(10, 10), Color.White, 0, Vector2.Zero, Vector2.One);
            }
            if (UpButton1000.IsMouseHovering)
            {
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+1000", Main.MouseWorld - Main.screenPosition + new Vector2(10, 10), Color.White, 0, Vector2.Zero, Vector2.One);
            }
            if (DownButton1000.IsMouseHovering)
            {
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "-1000", Main.MouseWorld - Main.screenPosition + new Vector2(10, 10), Color.White, 0, Vector2.Zero, Vector2.One);
            }
            if (BetAmount < 10 && GameState == 0 && RerollCount <= 0 && Button4.IsMouseHovering)
            {
                text = Language.GetTextValue("Mods.Redemption.UI.SlotsUI.MinBet");
                textLength = (int)FontAssets.MouseText.Value.MeasureString(text).X;
                textpos = new(BgSprite.Left.Pixels + (WIDTH / 2), BgSprite.Top.Pixels + (HEIGHT / 2) + 290);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, textpos - new Vector2((textLength / 2) - 4, 0), Color.Red, 0, Vector2.Zero, new Vector2(1));
            }

            #region Info
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 28);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+0.25x " + Language.GetTextValue("Mods.Redemption.UI.SlotsUI.PerSymbol"), textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 68);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+0.5x  " + Language.GetTextValue("Mods.Redemption.UI.SlotsUI.PerSymbol"), textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 112);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+0.75x " + Language.GetTextValue("Mods.Redemption.UI.SlotsUI.PerSymbol"), textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 152);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, Language.GetTextValue("Mods.Redemption.UI.SlotsUI.Coupon") + " " + Language.GetTextValue("Mods.Redemption.UI.SlotsUI.PerSymbol"), textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 192);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+6x", textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 244);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+9x", textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 294);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+12x", textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 336);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "+66x", textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 376);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, Language.GetTextValue("Mods.Redemption.UI.SlotsUI.BonusSpin"), textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            textpos = new(left + Info.Left.Pixels + 128, BgSprite.Top.Pixels + Info.Top.Pixels + 416);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, Language.GetTextValue("Mods.Redemption.UI.SlotsUI.Substitute"), textpos + new Vector2(10, -10), Color.White, 0, Vector2.Zero, Vector2.One);
            #endregion
        }
    }
}