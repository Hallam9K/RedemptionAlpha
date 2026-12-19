using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Items.Usable;
using Redemption.Textures;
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

namespace Redemption.UI.Blackjack
{
    public class BlackjackUI : UIState
    {
        private readonly UIImage BgSprite = new(Request<Texture2D>("Redemption/UI/Blackjack/BlackjackUI", AssetRequestMode.ImmediateLoad));
        private readonly UIImage BgSprite2 = new(Request<Texture2D>("Redemption/UI/Blackjack/BlackjackUI2", AssetRequestMode.ImmediateLoad));
        private readonly UIImage Info = new(Request<Texture2D>("Redemption/UI/Blackjack/BlackjackUI_Info", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton ButtonStart = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button4", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton ButtonHit = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button1", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton ButtonStay = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button3", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton UpButton100 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_UpArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton DownButton100 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_DownArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton UpButton1000 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_UpArrow", AssetRequestMode.ImmediateLoad));
        private readonly UIImageButton DownButton1000 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_DownArrow", AssetRequestMode.ImmediateLoad));

        public Vector2 lastScreenSize;

        public int GameState = 0;
        public int BetAmount = 0;
        public int BetAmountValue = 0;
        public int BetRaise = 0;
        public string ResultsText;
        public int ResultsID = 0;
        public int ResultsTimer = 0;
        public string CollectText;
        public int CollectTimer = 0;
        private int CardTimer;
        private int CardFlipID;
        private int CardFlipID2;
        private int CardFlipTimer;
        private int PlayerValue;
        private int DealerValue;
        private int PredictedDealerValue;
        private bool ChoseAce;
        private int ChosenAceValue;
        private bool ChoseJack;
        private int ChosenJackValue;
        private int JackVisual;

        const float WIDTH = 1272;
        const float HEIGHT = 458;

        const float INFO_WIDTH = 328;
        const float INFO_HEIGHT = 468;

        const float BUTTON_WIDTH = 180;
        const float BUTTON_HEIGHT = 80;

        public override void OnInitialize()
        {
            lastScreenSize = new Vector2(Main.screenWidth, Main.screenHeight);

            BgSprite.Width.Set(WIDTH, 0f);
            BgSprite.Height.Set(HEIGHT, 0f);
            BgSprite.Top.Set(((Main.screenHeight / 2f) - (HEIGHT / 2f) + 160) - 50, 0f);
            BgSprite.Left.Set((Main.screenWidth / 2f) - (WIDTH / 2f), 0f);

            BgSprite2.Width.Set(WIDTH, 0f);
            BgSprite2.Height.Set(HEIGHT - 200, 0f);
            BgSprite2.Top.Set(((Main.screenHeight / 2f) - ((HEIGHT - 200) / 2f) - 160) - 50, 0f);
            BgSprite2.Left.Set((Main.screenWidth / 2f) - (WIDTH / 2f), 0f);

            Info.Width.Set(INFO_WIDTH, 0f);
            Info.Height.Set(INFO_HEIGHT, 0f);
            Info.Top.Set(0, 0f);
            Info.Left.Set(WIDTH - 300, 0f);
            BgSprite2.Append(Info);

            ButtonStart.Left.Set(-(BUTTON_WIDTH / 2), 0.5f);
            ButtonStart.Top.Set(368, 0f);
            ButtonStart.Width.Set(BUTTON_WIDTH, 0f);
            ButtonStart.Height.Set(BUTTON_HEIGHT, 0f);
            ButtonStart.SetVisibility(1, .9f);
            ButtonStart.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button4_Hover", AssetRequestMode.ImmediateLoad));
            ButtonStart.OnLeftClick += ButtonStartClicked;
            BgSprite.Append(ButtonStart);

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

            Append(BgSprite);
            Append(BgSprite2);
        }
        private void UpButton100Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState > 1 || BetAmount >= RuneCount())
                return;

            if (GameState == 1)
            {
                if (BetRaise >= 1000)
                    return;
                BetRaise += 100;
            }

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            BetAmount += 100;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void DownButton100Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState > 0 || BetAmount <= 0)
                return;

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            BetAmount -= 100;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void UpButton1000Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState > 1 || BetAmount >= RuneCount())
                return;

            if (GameState == 1)
            {
                if (BetRaise >= 1000)
                    return;
                BetRaise += 1000;
            }

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            BetAmount += 1000;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void DownButton1000Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState > 0 || BetAmount <= 0)
                return;

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            BetAmount -= 1000;
            Main.isMouseLeftConsumedByUI = true;
        }
        private void ButtonStartClicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState != 0)
                return;
            if (GameState == 0 && ((BetAmount < 10 && BetAmountValue < 10) || BetAmount > RuneCount()))
                return;

            SoundEngine.PlaySound(SoundID.MenuTick);
            GameState = 1;

            BetRaise = 0;
            BetAmountValue = BetAmount;

            ButtonHit.Left.Set(-(BUTTON_WIDTH / 2) - 100, 0.5f);
            ButtonHit.Top.Set(368, 0f);
            ButtonHit.Width.Set(BUTTON_WIDTH, 0f);
            ButtonHit.Height.Set(BUTTON_HEIGHT, 0f);
            ButtonHit.SetVisibility(1, .9f);
            ButtonHit.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button1_Hover", AssetRequestMode.ImmediateLoad));
            ButtonHit.OnLeftClick += ButtonHitClicked;
            BgSprite.Append(ButtonHit);

            ButtonStay.Left.Set(-(BUTTON_WIDTH / 2) + 100, 0.5f);
            ButtonStay.Top.Set(368, 0f);
            ButtonStay.Width.Set(BUTTON_WIDTH, 0f);
            ButtonStay.Height.Set(BUTTON_HEIGHT, 0f);
            ButtonStay.SetVisibility(1, .9f);
            ButtonStay.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button3_Hover", AssetRequestMode.ImmediateLoad));
            ButtonStay.OnLeftClick += ButtonStayClicked;
            BgSprite.Append(ButtonStay);

            ButtonStart.Remove();

            for (int i = 0; i < playerCards.Length; i++)
            {
                Vector2 pos = new(0, 500 + (i * 50));
                playerCards[i] = new BlackjackCard(true, pos, Main.rand.Next(13), Main.rand.Next(4), i >= 2);
                if (i == 0 && playerCards[i].Value == 10)
                    playerCards[i].Value += Main.rand.Next(1, 3);
            }
            for (int i = 0; i < dealerCards.Length; i++)
            {
                Vector2 pos = new(0, -500 + (i * 50));
                dealerCards[i] = new BlackjackCard(true, pos, Main.rand.Next(13), Main.rand.Next(4), i >= 1);
                if (i == 0 && dealerCards[i].Value == 10)
                    dealerCards[i].Value += Main.rand.Next(1, 3);
            }

            Main.isMouseLeftConsumedByUI = true;
        }
        private void ButtonHitClicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState == 2 && ChoseAce)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                ChosenAceValue = 1;
                ChoseAce = false;
                Main.isMouseLeftConsumedByUI = true;
                return;
            }
            if (GameState == 2 && ChoseJack)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                ChosenJackValue = 1;
                ChoseJack = false;
                Main.isMouseLeftConsumedByUI = true;
                return;
            }

            if (GameState != 1)
                return;
            if (GameState == 1 && (CardTimer < 30 || CardFlipTimer > 0))
                return;

            SoundEngine.PlaySound(SoundID.MenuTick);

            CardFlipID2 = 0;
            bool foundFlip = false;
            for (int i = 0; i < playerCards.Length; i++)
            {
                if (!playerCards[i].Hidden)
                    continue;
                CardFlipID = i;
                foundFlip = true;
                break;
            }
            if (foundFlip)
            {
                SoundEngine.PlaySound(SoundID.DD2_BookStaffCast.WithPitchOffset(1f));
                SoundEngine.PlaySound(SoundID.MenuOpen.WithPitchOffset(-.5f));
                CardFlipTimer = 30;
            }

            Main.isMouseLeftConsumedByUI = true;
        }
        private void ButtonStayClicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState == 2 && ChoseAce)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                ChosenAceValue = 11;
                ChoseAce = false;
                Main.isMouseLeftConsumedByUI = true;
                return;
            }
            if (GameState == 2 && ChoseJack)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                ChosenJackValue = 2;
                ChoseJack = false;
                Main.isMouseLeftConsumedByUI = true;
                return;
            }

            if (GameState != 1)
                return;
            if (GameState == 1 && (CardTimer < 30 || CardFlipTimer > 0))
                return;

            SoundEngine.PlaySound(SoundID.MenuTick);

            BetAmountValue = BetAmount;
            BetRuneChips(BetAmount);
            SoundEngine.PlaySound(SoundID.Coins);

            PredictedDealerValue = 0;
            for (int i = 0; i < dealerCards.Length; i++)
            {
                if (dealerCards[i].Hidden)
                    continue;
                if (dealerCards[i].Value == 10)
                {
                    if (PredictedDealerValue >= 11)
                        PredictedDealerValue /= 2;
                    else
                        PredictedDealerValue *= 2;
                }
                else
                    PredictedDealerValue += GetCardValue(dealerCards[i].Value);
            }

            CardTimer = 0;
            CardFlipTimer = 0;
            GameState = 2;
            CardFlipID = 0;
            ResultsID = 0;
            ResultsTimer = 0;


            Main.isMouseLeftConsumedByUI = true;
        }
        static int GetCardValue(int value)
        {
            if (value >= 9)
                value = 9;
            return value + 1;
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (!Main.LocalPlayer.releaseInventory)
            {
                if (GameState == 0)
                    BetAmountValue = 0;
            }

            if (Main.LocalPlayer.velocity.Y <= 0)
            {
                Main.LocalPlayer.position = Main.LocalPlayer.oldPosition;
                Main.LocalPlayer.velocity *= 0;
            }

            switch (GameState)
            {
                case 1:
                    CardTimer++;
                    if (CardTimer <= 30)
                    {
                        for (int i = 0; i < playerCards.Length; i++)
                        {
                            playerCards[i].Position.Y = MathHelper.Lerp(playerCards[i].OldPosition.Y, 0, EaseFunction.EaseCubicOut.Ease(CardTimer / 30f));
                        }
                        for (int i = 0; i < dealerCards.Length; i++)
                        {
                            dealerCards[i].Position.Y = MathHelper.Lerp(dealerCards[i].OldPosition.Y, 0, EaseFunction.EaseCubicOut.Ease(CardTimer / 30f));
                        }
                    }
                    else
                    {
                        for (int i = 0; i < playerCards.Length; i++)
                            playerCards[i].Position.Y = 0;
                        for (int i = 0; i < dealerCards.Length; i++)
                            dealerCards[i].Position.Y = 0;
                    }
                    break;
                case 2:
                    if (PredictedDealerValue < 16)
                    {
                        if (CardFlipTimer <= 0)
                        {
                            bool foundFlip = false;
                            for (int i = 0; i < dealerCards.Length; i++)
                            {
                                if (!dealerCards[i].Hidden)
                                    continue;
                                CardFlipID2 = i;
                                foundFlip = true;
                                break;
                            }
                            if (foundFlip)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_BookStaffCast.WithPitchOffset(1f));
                                SoundEngine.PlaySound(SoundID.MenuOpen.WithPitchOffset(-.5f));
                                CardFlipTimer = 30;
                            }
                            else
                                PredictedDealerValue = 20;
                        }
                    }
                    else
                    {
                        if (CardFlipTimer <= 0)
                            CardFlipID2 = 0;

                        if (CardTimer++ >= 60)
                            Results(ResultsID);
                    }
                    break;
                case 3:
                    if (PlayerValue > 21 || (PlayerValue <= DealerValue && DealerValue <= 21))
                    {
                        collectTextColor = Color.Red;
                        CollectText = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Loss");
                        if (PlayerValue > 21)
                            CollectText = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Bust") + "\n" + Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Loss");
                        else if (PlayerValue <= 21 && PlayerValue == DealerValue)
                        {
                            collectTextColor = Color.Yellow;
                            CollectText = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Push") + "\n" + Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Tied");

                            SoundEngine.PlaySound(SoundID.CoinPickup);
                            Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Blackjack"), ItemType<RuneChip>(), BetAmountValue);
                        }

                        SoundEngine.PlaySound(SoundID.Research.WithPitchOffset(-.5f));
                    }
                    else
                    {
                        collectTextColor = Color.LightGreen;

                        int payout = BetAmountValue * (PlayerValue == 21 ? 4 : 2);

                        CollectText = Language.GetTextValue("Mods.Redemption.UI.SlotsUI.RuneChips", payout);
                        SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(.5f));
                        SoundEngine.PlaySound(SoundID.CoinPickup);
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Blackjack"), ItemType<RuneChip>(), payout);
                    }
                    BetAmountValue = BetAmount;

                    GameState = 4;
                    break;
                case 4:
                    if (string.IsNullOrEmpty(CollectText))
                        ResetGame();
                    break;
            }

            if (CardFlipID != 0)
            {
                if (CardFlipTimer > 0)
                {
                    if (CardFlipTimer >= 15)
                    {
                        playerCards[CardFlipID].ScaleX = MathHelper.Lerp(0, 1, EaseFunction.EaseCubicOut.Ease((CardFlipTimer - 15) / 15f));
                        playerCards[CardFlipID].ScaleY = MathHelper.Lerp(1.2f, 1, EaseFunction.EaseCubicOut.Ease((CardFlipTimer - 15) / 15f));
                    }
                    else
                    {
                        playerCards[CardFlipID].ScaleX = MathHelper.Lerp(1, 0, EaseFunction.EaseCubicIn.Ease(CardFlipTimer / 15f));
                        playerCards[CardFlipID].ScaleY = MathHelper.Lerp(1f, 1.2f, EaseFunction.EaseCubicOut.Ease(CardFlipTimer / 15f));
                    }

                    if (CardFlipTimer == 15)
                        playerCards[CardFlipID].Hidden = false;

                    CardFlipTimer--;
                }
                else
                {
                    playerCards[CardFlipID].ScaleX = 1;
                    playerCards[CardFlipID].ScaleY = 1;
                }
            }
            if (CardFlipID2 != 0)
            {
                if (CardFlipTimer > 0)
                {
                    if (CardFlipTimer >= 15)
                    {
                        dealerCards[CardFlipID2].ScaleX = MathHelper.Lerp(0, 1, EaseFunction.EaseCubicOut.Ease((CardFlipTimer - 15) / 15f));
                        dealerCards[CardFlipID2].ScaleY = MathHelper.Lerp(1.2f, 1, EaseFunction.EaseCubicOut.Ease((CardFlipTimer - 15) / 15f));
                    }
                    else
                    {
                        dealerCards[CardFlipID2].ScaleX = MathHelper.Lerp(1, 0, EaseFunction.EaseCubicIn.Ease(CardFlipTimer / 15f));
                        dealerCards[CardFlipID2].ScaleY = MathHelper.Lerp(1f, 1.2f, EaseFunction.EaseCubicOut.Ease(CardFlipTimer / 15f));
                    }

                    if (CardFlipTimer == 15)
                    {
                        dealerCards[CardFlipID2].Hidden = false;
                        PredictedDealerValue = 0;
                        for (int i = 0; i < dealerCards.Length; i++)
                        {
                            if (dealerCards[i].Hidden)
                                continue;
                            if (dealerCards[i].Value == 10)
                            {
                                if (PredictedDealerValue >= 11)
                                    PredictedDealerValue /= 2;
                                else
                                    PredictedDealerValue *= 2;
                            }
                            else
                                PredictedDealerValue += GetCardValue(dealerCards[i].Value);
                        }
                    }

                    CardFlipTimer--;
                }
                else
                {
                    dealerCards[CardFlipID2].ScaleX = 1;
                    dealerCards[CardFlipID2].ScaleY = 1;
                }
            }

            if (!string.IsNullOrEmpty(CollectText))
            {
                CollectTimer++;
                if (CollectTimer <= 30)
                {
                    collectTextScale = MathHelper.Lerp(0, .5f, EaseFunction.EaseQuadOut.Ease(CollectTimer / 30f));
                    for (int i = 0; i < playerCards.Length; i++)
                    {
                        playerCards[i].Position.Y = MathHelper.Lerp(0, playerCards[i].OldPosition.Y + 100, EaseFunction.EaseCubicIn.Ease(CollectTimer / 30f));
                    }
                    for (int i = 0; i < dealerCards.Length; i++)
                    {
                        dealerCards[i].Position.Y = MathHelper.Lerp(0, dealerCards[i].OldPosition.Y - 100, EaseFunction.EaseCubicIn.Ease(CollectTimer / 30f));
                    }
                }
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

        void ResetGame()
        {
            PlayerValue = 0;
            DealerValue = 0;
            GameState = 0;
            CardTimer = 0;
            BetAmountValue = 0;
            CardFlipTimer = 0;

            ButtonHit.Remove();
            ButtonStay.Remove();

            ButtonStart.Left.Set(-(BUTTON_WIDTH / 2), 0.5f);
            ButtonStart.Top.Set(368, 0f);
            ButtonStart.Width.Set(BUTTON_WIDTH, 0f);
            ButtonStart.Height.Set(BUTTON_HEIGHT, 0f);
            ButtonStart.SetVisibility(1, .9f);
            ButtonStart.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button4_Hover", AssetRequestMode.ImmediateLoad));
            ButtonStart.OnLeftClick += ButtonStartClicked;
            BgSprite.Append(ButtonStart);

            for (int i = 0; i < playerCards.Length; i++)
                playerCards[i].Visible = false;
            for (int i = 0; i < dealerCards.Length; i++)
                dealerCards[i].Visible = false;
        }

        void Results(int id)
        {
            if (ResultsID < 5)
            {
                if (playerCards[id].Value == 0 && ChosenAceValue == 0)
                {
                    if (!ChoseAce)
                        SoundEngine.PlaySound(SoundID.MenuOpen);
                    ChoseAce = true;
                    return;
                }
                if (playerCards[id].Value == 10 && ChosenJackValue == 0)
                {
                    if (!ChoseJack)
                        SoundEngine.PlaySound(SoundID.MenuOpen);
                    ChoseJack = true;
                    return;
                }
                if (ResultsTimer++ == 0)
                {
                    if (playerCards[id].Value == 0 && ChosenAceValue != 0)
                        PlayerValue += ChosenAceValue;
                    else if (playerCards[id].Value == 10 && ChosenJackValue != 0)
                    {
                        if (ChosenJackValue == 1)
                        {
                            JackVisual = 1;
                            SoundEngine.PlaySound(SoundID.Item71);
                            PlayerValue /= 2;
                        }
                        else
                        {
                            JackVisual = 2;
                            SoundEngine.PlaySound(SoundID.Item105);
                            PlayerValue *= 2;
                        }
                    }
                    else
                        PlayerValue += GetCardValue(playerCards[id].Value);
                    ResultsText = PlayerValue.ToString();
                    resultTextColor = BaseUtility.MultiLerpColor(PlayerValue / 21f, Color.White, Color.Yellow);
                    if (PlayerValue > 21)
                    {
                        SoundEngine.PlaySound(SoundID.Research.WithPitchOffset(-0.8f + (id / 5f)));
                        resultTextColor = Color.Red;
                    }
                    else if (PlayerValue == 21)
                    {
                        SoundEngine.PlaySound(SoundID.Item47.WithPitchOffset(0.4f));
                        SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(-0.4f + (id / 5f)));
                        resultTextColor = Color.LightGreen;
                    }
                    else
                        SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(-0.4f + (id / 5f)));
                }
                if (ResultsTimer <= 15)
                {
                    playerCards[id].ScaleX = MathHelper.Lerp(1, 1.2f, EaseFunction.EaseQuadOut.Ease(ResultsTimer / 15f));
                    playerCards[id].ScaleY = MathHelper.Lerp(1, 1.2f, EaseFunction.EaseQuadOut.Ease(ResultsTimer / 15f));
                }
                else
                {
                    if (ResultsTimer <= 30)
                    {
                        playerCards[id].ScaleX = MathHelper.Lerp(1.2f, 1, EaseFunction.EaseQuadIn.Ease((ResultsTimer - 15) / 15f));
                        playerCards[id].ScaleY = MathHelper.Lerp(1.2f, 1, EaseFunction.EaseQuadIn.Ease((ResultsTimer - 15) / 15f));
                    }
                    else
                    {
                        playerCards[id].ScaleX = 1;
                        playerCards[id].ScaleY = 1;
                    }
                }
                resultTextScale = playerCards[id].ScaleX - 1;
                if (ResultsTimer > 30)
                {
                    JackVisual = 0;
                    ChosenAceValue = 0;
                    ChosenJackValue = 0;
                    playerCards[id].ScaleX = 1;
                    playerCards[id].ScaleY = 1;
                    ResultsText = "";
                    ResultsTimer = 0;

                    if (id + 1 >= playerCards.Length || playerCards[id + 1].Hidden)
                    {
                        CardTimer = 30;
                        ResultsID = 5;
                    }
                    else
                        ResultsID++;
                }
            }
            else
            {
                int dealerID = id - 5;
                if (ResultsTimer++ == 0)
                {
                    if (dealerCards[dealerID].Value == 10)
                    {
                        if (DealerValue >= 11)
                        {
                            JackVisual = 1;
                            SoundEngine.PlaySound(SoundID.Item71);
                            DealerValue /= 2;
                        }
                        else
                        {
                            JackVisual = 2;
                            SoundEngine.PlaySound(SoundID.Item105);
                            DealerValue *= 2;
                        }
                    }
                    else
                        DealerValue += GetCardValue(dealerCards[dealerID].Value);

                    ResultsText = DealerValue.ToString();
                    resultTextColor = BaseUtility.MultiLerpColor(PlayerValue / 21f, Color.White, Color.Yellow);
                    if (DealerValue > 21)
                    {
                        SoundEngine.PlaySound(SoundID.Research.WithPitchOffset(-0.8f + (dealerID / 5f)));
                        resultTextColor = Color.Red;
                    }
                    else if (DealerValue == 21)
                    {
                        SoundEngine.PlaySound(SoundID.Item47.WithPitchOffset(0.4f));
                        SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(-0.4f + (dealerID / 5f)));
                        resultTextColor = Color.LightGreen;
                    }
                    else
                        SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(-0.4f + (dealerID / 5f)));
                }
                if (ResultsTimer <= 15)
                {
                    dealerCards[dealerID].ScaleX = MathHelper.Lerp(1, 1.2f, EaseFunction.EaseQuadOut.Ease(ResultsTimer / 15f));
                    dealerCards[dealerID].ScaleY = MathHelper.Lerp(1, 1.2f, EaseFunction.EaseQuadOut.Ease(ResultsTimer / 15f));
                }
                else
                {
                    if (ResultsTimer <= 60)
                    {
                        dealerCards[dealerID].ScaleX = MathHelper.Lerp(1.2f, 1, EaseFunction.EaseQuadIn.Ease((ResultsTimer - 15) / 15f));
                        dealerCards[dealerID].ScaleY = MathHelper.Lerp(1.2f, 1, EaseFunction.EaseQuadIn.Ease((ResultsTimer - 15) / 15f));
                    }
                    else
                    {
                        dealerCards[dealerID].ScaleX = 1;
                        dealerCards[dealerID].ScaleY = 1;
                    }
                }
                resultTextScale = dealerCards[dealerID].ScaleX - 1;
                if (ResultsTimer > 30)
                {
                    JackVisual = 0;
                    ChosenAceValue = 0;
                    ChosenJackValue = 0;
                    dealerCards[dealerID].ScaleX = 1;
                    dealerCards[dealerID].ScaleY = 1;
                    ResultsText = "";
                    ResultsTimer = 0;

                    if (dealerID + 1 >= dealerCards.Length || dealerCards[dealerID + 1].Hidden)
                    {
                        ResultsID = 0;
                        GameState = 3;
                    }
                    else
                        ResultsID++;
                }
            }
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

        public BlackjackCard[] playerCards = new BlackjackCard[5];
        public BlackjackCard[] dealerCards = new BlackjackCard[5];
        public struct BlackjackCard(bool visible, Vector2 position, int value = 0, int symbol = 0, bool hidden = false, float rotation = 0, float scaleX = 1, float scaleY = 1)
        {
            public bool Visible = visible;
            public Vector2 Position = position;
            public Vector2 OldPosition = position;
            public bool Hidden = hidden;
            public int Value = value;
            public int Symbol = symbol;
            public float Rotation = rotation;
            public float ScaleX = scaleX;
            public float ScaleY = scaleY;
        }

        Asset<Texture2D> cardBackTex;
        Asset<Texture2D> cardsTex;
        float resultTextScale;
        Color resultTextColor;
        float collectTextScale;
        Color collectTextColor;
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (lastScreenSize != new Vector2(Main.screenWidth, Main.screenHeight))
            {
                lastScreenSize = new Vector2(Main.screenWidth, Main.screenHeight);
                BgSprite.Left.Pixels = (Main.screenWidth / 2f) - (WIDTH / 2f);
                BgSprite.Top.Pixels = (Main.screenHeight / 2f) - (HEIGHT / 2f) + 160 - 50;
                BgSprite.Recalculate();
                BgSprite2.Left.Pixels = (Main.screenWidth / 2f) - (WIDTH / 2f);
                BgSprite2.Top.Pixels = (Main.screenHeight / 2f) - ((HEIGHT - 200) / 2f) - 160 - 50;
                BgSprite2.Recalculate();
            }

            Main.LocalPlayer.mouseInterface = true;

            spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth + 1, Main.screenHeight + 1), Color.Black * .5f);

            base.Draw(spriteBatch);

            float left = BgSprite.Left.Pixels;
            float top = BgSprite.Top.Pixels;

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

            if (GameState == 0)
            {
                text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Start");
                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .75f);
                textpos = new(left + (WIDTH / 2) - (BUTTON_WIDTH / 2) + 80, top + ButtonStart.Top.Pixels + (BUTTON_HEIGHT / 2) - 30);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos - new Vector2((textLength / 2) - 4, 0), Color.White, 0, Vector2.Zero, new Vector2(.75f));
                if (BetAmount < 10 && ButtonStart.IsMouseHovering)
                {
                    text = Language.GetTextValue("Mods.Redemption.UI.SlotsUI.MinBet");
                    textLength = (int)FontAssets.MouseText.Value.MeasureString(text).X;
                    textpos = new(left + (WIDTH / 2) - (BUTTON_WIDTH / 2) + 80, top + ButtonStart.Top.Pixels + (BUTTON_HEIGHT / 2) + 40);
                    ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, textpos - new Vector2((textLength / 2) - 10, 0), Color.Red, 0, Vector2.Zero, new Vector2(1));
                }
            }
            if ((GameState == 1 && CardTimer >= 30) || (GameState == 2 && (ChoseAce || ChoseJack)))
            {
                text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Hit");
                if (GameState == 2 && ChoseAce)
                    text = (1).ToString();
                else if (GameState == 2 && ChoseJack)
                    text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Halve");

                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .75f);
                textpos = new((left + (WIDTH / 2) - (BUTTON_WIDTH / 2) + 80) - 100, top + ButtonStart.Top.Pixels + (BUTTON_HEIGHT / 2) - 30);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos - new Vector2((textLength / 2) - 4, 0), Color.White, 0, Vector2.Zero, new Vector2(.75f));

                text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Stay");
                if (GameState == 2 && ChoseAce)
                    text = (11).ToString();
                else if (GameState == 2 && ChoseJack)
                    text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Double");

                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .75f);
                textpos = new((left + (WIDTH / 2) - (BUTTON_WIDTH / 2) + 80) + 100, top + ButtonStart.Top.Pixels + (BUTTON_HEIGHT / 2) - 30);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos - new Vector2((textLength / 2) - 4, 0), Color.White, 0, Vector2.Zero, new Vector2(.75f));

                if (GameState == 2 && (ChoseAce || ChoseJack))
                {
                    text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.AceChoice");
                    if (ChoseJack)
                        text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.JackChoice");

                    textLength = (int)FontAssets.MouseText.Value.MeasureString(text).X * 1.2f;
                    textpos = new(left + (WIDTH / 2) - (BUTTON_WIDTH / 2) + 80, top + ButtonStart.Top.Pixels + (BUTTON_HEIGHT / 2) + 40);
                    ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, textpos - new Vector2((textLength / 2) - 10, 0), Main.DiscoColor, 0, Vector2.Zero, new Vector2(1.2f));
                }
            }

            cardBackTex ??= Request<Texture2D>("Redemption/UI/Blackjack/BlackjackUI_CardBack");
            cardsTex ??= Request<Texture2D>("Redemption/UI/Blackjack/BlackjackUI_Cards");

            if (playerCards != null)
            {
                for (int i = 0; i < playerCards.Length; i++)
                {
                    if (!playerCards[i].Visible)
                        continue;
                    Vector2 pos = playerCards[i].Position + new Vector2(left + 444 + (i * 96), top + 258);
                    Vector2 scale = new(playerCards[i].ScaleX, playerCards[i].ScaleY);
                    if (playerCards[i].Hidden)
                    {
                        spriteBatch.Draw(cardBackTex.Value, pos, null, Color.White, playerCards[i].Rotation, cardBackTex.Size() / 2, scale, 0, 0);
                    }
                    else
                    {
                        Rectangle cardRect = cardsTex.Frame(13, 4, playerCards[i].Value, playerCards[i].Symbol);
                        spriteBatch.Draw(cardsTex.Value, pos, cardRect, Color.White, playerCards[i].Rotation, cardRect.Size() / 2, scale, 0, 0);
                    }
                }
            }
            float left2 = BgSprite2.Left.Pixels;
            float top2 = BgSprite2.Top.Pixels;
            if (dealerCards != null)
            {
                for (int i = 0; i < dealerCards.Length; i++)
                {
                    if (!dealerCards[i].Visible)
                        continue;
                    Vector2 pos = dealerCards[i].Position + new Vector2(left2 + 828 - (i * 96), top2 + 100);
                    Vector2 scale = new(dealerCards[i].ScaleX, dealerCards[i].ScaleY);
                    if (dealerCards[i].Hidden)
                    {
                        spriteBatch.Draw(cardBackTex.Value, pos, null, Color.White, dealerCards[i].Rotation + MathHelper.Pi, cardBackTex.Size() / 2, scale, 0, 0);
                    }
                    else
                    {
                        Rectangle cardRect = cardsTex.Frame(13, 4, dealerCards[i].Value, dealerCards[i].Symbol);
                        spriteBatch.Draw(cardsTex.Value, pos, cardRect, Color.White, dealerCards[i].Rotation + MathHelper.Pi, cardRect.Size() / 2, scale, 0, 0);
                    }
                }
            }

            //
            text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.PlayerCards", Main.LocalPlayer.name);
            textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .75f);
            textpos = new(left + (WIDTH / 2), top + (HEIGHT / 2) - 112);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos + new Vector2(10 - (textLength / 2), 0), Color.White, 0, Vector2.Zero, new Vector2(.75f));
            text = Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.DealerCards");
            textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .75f);
            textpos = new(left2 + (WIDTH / 2), top2 + ((HEIGHT - 200) / 2) + 78);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos + new Vector2(10 - (textLength / 2), 0), Color.White, 0, Vector2.Zero, new Vector2(.75f));
            //

            if (!string.IsNullOrEmpty(ResultsText))
            {
                textpos = new Vector2(left + 444 + (ResultsID * 96), top + 258);
                if (ResultsID >= 5)
                {
                    textpos = new Vector2(left2 + 828 - ((ResultsID - 5) * 96), top2 + 100);
                }

                Asset<Texture2D> flare = CommonTextures.BigFlare;
                Vector2 origin = flare.Size() / 2;
                spriteBatch.Draw(flare.Value, textpos - new Vector2(0, 8), null, resultTextColor.WithAlpha(0) * (resultTextScale * 2), 0, origin, 1 + resultTextScale, 0, 0);

                if (JackVisual == 1)
                {
                    Asset<Texture2D> clash = CommonTextures.BigFlare;
                    Vector2 origin2 = clash.Size() / 2;
                    spriteBatch.Draw(clash.Value, textpos - new Vector2(0, 8), null, Color.Red.WithAlpha(0) * ((resultTextScale / 2) * 6), MathHelper.PiOver4, origin2, new Vector2(1f + resultTextScale, .5f + resultTextScale), 0, 0);
                    spriteBatch.Draw(clash.Value, textpos - new Vector2(0, 8), null, Color.Red.WithAlpha(0) * ((resultTextScale / 2) * 6), MathHelper.PiOver4, origin2, new Vector2(1.5f + resultTextScale, .75f + resultTextScale), 0, 0);
                }
                else if (JackVisual == 2)
                {
                    Asset<Texture2D> swirl = CommonTextures.SpiritPortalTex;
                    Vector2 origin2 = swirl.Size() / 2;
                    spriteBatch.Draw(swirl.Value, textpos - new Vector2(0, 8), null, Color.Cyan.WithAlpha(0f) * (resultTextScale / 2 * 6), Main.GlobalTimeWrappedHourly * 4, origin2, 2 + resultTextScale, 0, 0);
                    spriteBatch.Draw(swirl.Value, textpos - new Vector2(0, 8), null, Color.Cyan.WithAlpha(0f) * (resultTextScale / 2 * 6), Main.GlobalTimeWrappedHourly * 2, origin2, 2.5f + resultTextScale, 0, 0);
                }

                text = ResultsText;
                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X);
                float textHeight = (int)(FontAssets.DeathText.Value.MeasureString(text).Y);
                origin = new Vector2(textLength / 2, textHeight / 2);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos - new Vector2(0, 0), resultTextColor * (resultTextScale * 5), 0, origin, new Vector2(1 + resultTextScale));
            }
            if (!string.IsNullOrEmpty(CollectText))
            {
                textpos = new(left + (WIDTH / 2), top + 100);

                Asset<Texture2D> flare = CommonTextures.BigFlare;
                Vector2 origin = flare.Size() / 2;
                spriteBatch.Draw(flare.Value, textpos + new Vector2(-28), null, collectTextColor.WithAlpha(0) * (collectTextScale * 2), 0, origin, 1 + collectTextScale, 0, 0);

                text = CollectText;
                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X);
                float textHeight = (int)(FontAssets.DeathText.Value.MeasureString(text).Y);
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

            #region Info
            textpos = new(left2 + Info.Left.Pixels + 10, top2 + Info.Top.Pixels + 140);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, Language.GetTextValue("Mods.Redemption.UI.BlackjackUI.Rules"), textpos + new Vector2(10, -10), Color.LightCyan, 0, Vector2.Zero, new Vector2(.87f), 290);
            #endregion
        }
    }
}