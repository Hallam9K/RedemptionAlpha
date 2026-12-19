using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.UI;
using Redemption.Items.Quest;
using Redemption.NPCs.Templar;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;
using static Redemption.DrawHelper;
using static Redemption.UI.CookingMinigame.CookingMinigameNPC;
using static Redemption.UI.CookingMinigame.CookingMinigameUI;

namespace Redemption.UI.CookingMinigame
{
    public class CookingMinigameUI : AutoUIState
    {
        private readonly UIPanel BgPanel = new();
        private readonly UIPanel FoodPanel = new();
        private readonly UIImage FoodOrder = new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingPaper"));

        private readonly UIIngredient[] IngredientsIcon = new UIIngredient[21]
        {
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients")),
            new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients"))
        };

        private readonly UIImage CookingTable = new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingTable"));
        private readonly UICookingBowl CookingBowl = new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingBowl"));
        private readonly UICookingStewPot CookingStewPot = new(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingStewPot"));
        private readonly UIImageButton Button1 = new(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button4"));
        private readonly UIImageButton InfoButton = new(Request<Texture2D>("Redemption/UI/CookingMinigame/InfoButton"));

        private int CookingType;
        const int STEW = 0, BREAD = 1, SALAD = 2;
        public void DisplayCookingMinigame(int cookingType)
        {
            CookingType = cookingType;
            UISystem.SetActive<CookingMinigameUI>();
        }

        public int GameState = 0;
        public float PlatePosX = 0;
        public float LastStackPosX = 0;
        public float PlateOffsetX = 0;
        public float StackOffsetY = 0;
        public float FullSandwichOffsetX = 0;
        public string ResultsText;
        public int ResultsID = 0;
        public int ResultsTimer = 0;

        bool canBeDropped = false;
        int fallingFood = 0;
        float fallingFoodLandY = 0;
        int fallingTimer = 0;
        bool missed;

        const float WIDTH = 1200;
        const float HEIGHT = 700;

        const float TABLE_WIDTH = 304 * 2;
        const float TABLE_HEIGHT = 88 * 2;

        const float BOWL_WIDTH = 128;
        const float BOWL_HEIGHT = 126;

        const float POT_WIDTH = 100 * 2;
        const float POT_HEIGHT = 92 * 2;

        const float PAPER_WIDTH = 234;
        const float PAPER_HEIGHT = 314;

        const float INGREDIENT_WIDTH = 40;
        const float INGREDIENT_HEIGHT = 36;

        const float BUTTON_WIDTH = 180;
        const float BUTTON_HEIGHT = 80;

        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = VAlign = 0.5f;

            BgPanel.Width.Set(WIDTH, 0f);
            BgPanel.Height.Set(HEIGHT, 0f);
            BgPanel.Top.Set(0, 0f);
            BgPanel.Left.Set(0, 0f);
            BgPanel.HAlign = .5f;
            BgPanel.VAlign = .5f;
            BgPanel.BackgroundColor = new Color(31, 41, 75) * 0.4f;
            BgPanel.BorderColor = Color.White * .7f;

            CookingTable.Width.Set(TABLE_WIDTH, 0f);
            CookingTable.Height.Set(TABLE_HEIGHT, 0f);
            CookingTable.Top.Set(100, 0.5f);
            CookingTable.Left.Set(-(TABLE_WIDTH / 2) - 150, 0.5f);
            BgPanel.Append(CookingTable);

            CookingStewPot.Width.Set(POT_WIDTH, 0f);
            CookingStewPot.Height.Set(POT_HEIGHT, 0f);
            CookingStewPot.Top.Set(100, 0.5f);
            CookingStewPot.Left.Set(-(TABLE_WIDTH / 2) + 460, 0.5f);
            CookingStewPot.SetVisibility(1f, 1f);
            CookingStewPot.OnLeftClick += CookingStewPotClicked;
            CookingStewPot.OnMouseOver += CookingStewPot_OnMouseOver;
            CookingStewPot.OnMouseOut += CookingStewPot_OnMouseOut;
            BgPanel.Append(CookingStewPot);

            CookingBowl.Width.Set(BOWL_WIDTH, 0f);
            CookingBowl.Height.Set(BOWL_HEIGHT, 0f);
            CookingBowl.Top.Set(12, 0.5f);
            CookingBowl.Left.Set(-(TABLE_WIDTH / 2) + 225, 0.5f);
            CookingBowl.SetVisibility(0, 0);
            CookingBowl.OnLeftClick += CookingBowl_OnLeftClick;
            BgPanel.Append(CookingBowl);

            Button1.Left.Set(-(BUTTON_WIDTH + 100) + WIDTH, 0);
            Button1.Top.Set(400, 0f);
            Button1.Width.Set(BUTTON_WIDTH, 0f);
            Button1.Height.Set(BUTTON_HEIGHT, 0f);
            Button1.SetVisibility(1, .9f);
            Button1.SetHoverImage(Request<Texture2D>("Redemption/UI/SlotsMachine/SlotsUI_Button4_Hover"));
            Button1.OnLeftClick += Button1Clicked;
            BgPanel.Append(Button1);

            InfoButton.Left.Set(WIDTH - 340, 0);
            InfoButton.Top.Set(80, 0f);
            InfoButton.Width.Set(36, 0f);
            InfoButton.Height.Set(32, 0f);
            InfoButton.SetVisibility(1, .9f);
            InfoButton.SetHoverImage(Request<Texture2D>("Redemption/UI/CookingMinigame/InfoButton_Hover"));
            BgPanel.Append(InfoButton);

            FoodPanel.Width.Set(198, 0f);
            FoodPanel.Height.Set(270, 0f);
            FoodPanel.Top.Set(0, 0.2f);
            FoodPanel.Left.Set(0, 0.13f);
            FoodPanel.BackgroundColor = new Color(108, 73, 124) * 0.4f;
            FoodPanel.BorderColor = Color.White * .7f;
            BgPanel.Append(FoodPanel);

            int row = 0;
            int col = 0;
            for (int i = 0; i < IngredientsIcon.Length; i++)
            {
                IngredientsIcon[i].FoodType = i;
                IngredientsIcon[i].Left.Set(row * (40 + 6), 0);
                IngredientsIcon[i].Top.Set(col * (36 + 6), 0);
                IngredientsIcon[i].Width.Set(INGREDIENT_WIDTH, 0f);
                IngredientsIcon[i].Height.Set(INGREDIENT_HEIGHT, 0f);
                IngredientsIcon[i].SetVisibility(1, .8f);
                IngredientsIcon[i].OnLeftClick += IngredientsClicked;
                FoodPanel.Append(IngredientsIcon[i]);

                row++;
                if (row > 3)
                {
                    row = 0;
                    col++;
                }
            }

            FoodOrder.Width.Set(PAPER_WIDTH, 0f);
            FoodOrder.Height.Set(PAPER_HEIGHT, 0f);
            FoodOrder.Top.Set(80, 0f);
            FoodOrder.Left.Set(-(BUTTON_WIDTH + 120) + WIDTH, 0f);
            BgPanel.Append(FoodOrder);

            Append(BgPanel);
        }
        private void IngredientsClicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if ((listeningElement as UIIngredient).Color != Color.White)
                return;
            if (GameState > 0)
                return;
            if (CookingType == STEW && bowlFrame == 0)
                return;
            if (spoonFrame != -1)
                return;

            SoundEngine.PlaySound(SoundID.Grab.WithPitchOffset(.3f));
            Main.isMouseLeftConsumedByUI = true;

            if (CookingType == BREAD)
            {
                for (int i = 0; i < slices.Length; i++)
                {
                    if (slices[i].Active && slices[i].Held)
                    {
                        slices[i].Type = (listeningElement as UIIngredient).FoodType + 1;
                        break;
                    }
                    if (!slices[i].Active)
                    {
                        slices[i] = new IngredientSlice(true, true, Main.MouseScreen, (listeningElement as UIIngredient).FoodType + 1);
                        break;
                    }
                }
            }
            else
            {
                for (int i = 0; i < droppableIngredients.Length; i++)
                {
                    if (droppableIngredients[i].Active && droppableIngredients[i].Held)
                    {
                        droppableIngredients[i].Type = (listeningElement as UIIngredient).FoodType + 1;
                        break;
                    }
                    if (!droppableIngredients[i].Active)
                    {
                        droppableIngredients[i] = new DroppableIngredient(true, true, Main.MouseScreen, (listeningElement as UIIngredient).FoodType + 1);
                        break;
                    }
                }
            }
        }
        private void Button1Clicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (GameState != 0)
                return;
            if (StackOffsetY == 0)
                return;

            SoundEngine.PlaySound(SoundID.MenuTick);

            fallingTimer = 0;
            GameState = 3;
        }
        private void CookingBowl_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (CookingType != STEW)
                return;
            if (spoonFrame == -1)
                return;

            SoundEngine.PlaySound(SoundID.Item3.WithPitchOffset(-0.5f));
            bowlFrame = 1;
            spoonFrame = -1;
        }
        private void CookingStewPot_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
        {
            if (CookingType != STEW)
                return;

            if (spoonFrame == -1)
                spoonFrame = 0;
        }
        private void CookingStewPot_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
        {
            if (CookingType != STEW)
                return;

            if (spoonFrame == 0 && bowlFrame == 0)
                spoonFrame = -1;
        }
        private void CookingStewPotClicked(UIMouseEvent evt, UIElement listeningElement)
        {
            if (CookingType != STEW || (bowlFrame == 1 && spoonFrame == -1))
                return;

            if (bowlFrame == 0 && spoonFrame == 0)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                SoundEngine.PlaySound(SoundID.Item3.WithPitchOffset(-0.5f));
                spoonFrame = 1;
            }
            if (bowlFrame == 1 && spoonFrame == 0)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                SoundEngine.PlaySound(SoundID.Grab);
                spoonFrame = -1;
            }
        }

        public static MouseState curMouse;
        public static MouseState oldMouse;
        public static bool MouseClicked => curMouse.LeftButton == ButtonState.Pressed && oldMouse.LeftButton == ButtonState.Released;
        public static bool RightMouseClicked => curMouse.RightButton == ButtonState.Pressed && oldMouse.RightButton == ButtonState.Released;

        public override void Update(GameTime gameTime)
        {
            if (!UISystem.IsActive<CookingMinigameUI>())
            {
                return;
            }

            base.Update(gameTime);

            if (!Main.LocalPlayer.releaseInventory)
            {
                ResetGame();
                UISystem.SetInactive<CookingMinigameUI>();
            }

            if (Main.LocalPlayer.velocity.Y <= 0)
            {
                Main.LocalPlayer.position = Main.LocalPlayer.oldPosition;
                Main.LocalPlayer.velocity *= 0;
            }
            switch (CookingType)
            {
                default:
                    CookingStewPot.SetImage(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingStewPot2"));
                    CookingStewPot.disabled = CookingType != STEW || spoonFrame == 1 || (bowlFrame != 0 && spoonFrame == -1);
                    CookingBowl.disabled = spoonFrame != 1;
                    for (int i = 0; i < IngredientsIcon.Length; i++)
                    {
                        if (i < 8)
                            IngredientsIcon[i].Color = Color.White;
                        else
                            IngredientsIcon[i].Color = Color.Black;
                    }
                    break;
                case BREAD:
                    CookingStewPot.SetImage(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingStewPot"));
                    for (int i = 0; i < IngredientsIcon.Length; i++)
                    {
                        if (i >= 8 && i < 16)
                            IngredientsIcon[i].Color = Color.White;
                        else
                            IngredientsIcon[i].Color = Color.Black;
                    }
                    break;
                case SALAD:
                    CookingStewPot.SetImage(Request<Texture2D>("Redemption/UI/CookingMinigame/CookingStewPot"));
                    for (int i = 0; i < IngredientsIcon.Length; i++)
                    {
                        if (i >= 16 || i is 4 or 6 or 10 or 11 or 12)
                            IngredientsIcon[i].Color = Color.White;
                        else
                            IngredientsIcon[i].Color = Color.Black;
                    }
                    break;
            }

            canBeDropped = false;
            Rectangle bounds = BgPanel.GetDimensions().ToRectangle();
            Rectangle bowlBounds = CookingBowl.GetDimensions().ToRectangle();
            switch (GameState)
            {
                default:
                    switch (CookingType)
                    {
                        default:
                            float x = Main.MouseScreen.X % Main.screenPosition.X;
                            float y = Main.MouseScreen.Y % Main.screenPosition.Y;
                            for (int i = 0; i < droppableIngredients.Length; i++)
                            {
                                if (droppableIngredients[i].Active && droppableIngredients[i].Held)
                                {
                                    if (x >= PlatePosX - 200 && x <= PlatePosX + 200 && y <= bowlBounds.Y + 100 && y >= bowlBounds.Y - 300)
                                    {
                                        canBeDropped = true;
                                        if (Main.mouseLeft)
                                        {
                                            droppableIngredients[i].Held = false;
                                            droppableIngredients[i].OldPosition = droppableIngredients[i].Position;
                                            droppableIngredients[i].ScaleX = 1;
                                            droppableIngredients[i].ScaleY = 1;
                                            droppableIngredients[i].Rotation = 0;
                                            fallingFood = i;
                                            fallingTimer = 0;
                                            if (x < PlatePosX - 60 || x > PlatePosX + 60)
                                            {
                                                missed = true;
                                                fallingFoodLandY = bowlBounds.Y + 100;
                                            }
                                            else
                                            {
                                                missed = false;
                                                LastStackPosX = slices[i].Position.X;
                                                fallingFoodLandY = bowlBounds.Y + 100;
                                                StackOffsetY += 1;
                                            }
                                            GameState = 1;
                                        }
                                    }
                                }
                            }
                            break;
                        case BREAD:
                            x = Main.MouseScreen.X % Main.screenPosition.X;
                            y = Main.MouseScreen.Y % Main.screenPosition.Y;
                            for (int i = 0; i < slices.Length; i++)
                            {
                                if (slices[i].Active && slices[i].Held)
                                {
                                    if (x >= PlatePosX - 200 && x <= PlatePosX + 200 && y <= bowlBounds.Y + 100 && y >= bowlBounds.Y - 300)
                                    {
                                        canBeDropped = true;
                                        if (Main.mouseLeft)
                                        {
                                            int sliceHeight = 16;
                                            if (slices[i].Type is 9 or 10 or 12 or 13)
                                                sliceHeight = 8;

                                            slices[i].Held = false;
                                            slices[i].OldPosition = slices[i].Position;
                                            slices[i].ScaleX = 1;
                                            slices[i].ScaleY = 1;
                                            slices[i].Rotation = 0;
                                            fallingFood = i;
                                            fallingTimer = 0;
                                            if (x < PlatePosX - 50 || x > PlatePosX + 50)
                                            {
                                                missed = true;
                                                fallingFoodLandY = bowlBounds.Y - sliceHeight + 72 + 44;
                                            }
                                            else
                                            {
                                                if (LastStackPosX > 0 && (x < LastStackPosX - 80 || x > LastStackPosX + 80))
                                                {
                                                    missed = true;
                                                    fallingFoodLandY = bowlBounds.Y - sliceHeight + 72 + 44;
                                                }
                                                else
                                                {
                                                    missed = false;
                                                    LastStackPosX = slices[i].Position.X;
                                                    fallingFoodLandY = bowlBounds.Y - sliceHeight + 72 - (StackOffsetY - 12);
                                                    StackOffsetY += sliceHeight;
                                                }
                                            }

                                            GameState = 1;
                                        }
                                    }
                                }
                            }
                            break;
                    }
                    break;
                case 1:
                    fallingTimer += 2;
                    switch (CookingType)
                    {
                        default:
                            droppableIngredients[fallingFood].Position.Y = MathHelper.Lerp(droppableIngredients[fallingFood].OldPosition.Y, fallingFoodLandY, EaseFunction.EaseCubicIn.Ease(fallingTimer / 60f));
                            droppableIngredients[fallingFood].ScaleX = MathHelper.Lerp(1, 0, EaseFunction.EaseCubicIn.Ease(fallingTimer / 60f));
                            droppableIngredients[fallingFood].ScaleY = MathHelper.Lerp(1, 0, EaseFunction.EaseCubicIn.Ease(fallingTimer / 60f));
                            if (fallingTimer >= 60)
                            {
                                int accuracy = (int)MathHelper.Lerp(100, 0, Math.Abs(droppableIngredients[fallingFood].Position.X - PlatePosX) / 60);
                                accuracy = (int)MathHelper.Clamp(accuracy, 0, 100);

                                if (missed)
                                {
                                    resultTextColor = Color.Orange;
                                    ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Missed");
                                }
                                else
                                {
                                    resultTextColor = BaseUtility.MultiLerpColor(accuracy / 100f, Color.Red, Color.Yellow, Color.Green);

                                    if (accuracy >= 70)
                                        SoundEngine.PlaySound(SoundID.ResearchComplete);
                                    else if (accuracy < 50)
                                        SoundEngine.PlaySound(SoundID.Research);

                                    if (accuracy >= 90)
                                    {
                                        SoundEngine.PlaySound(SoundID.Item47.WithPitchOffset(0.4f));
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Perfect");
                                    }
                                    else if (accuracy >= 80 && accuracy < 90)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Great");
                                    else if (accuracy >= 70 && accuracy < 80)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Good");
                                    else if (accuracy >= 60 && accuracy < 70)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Nice");
                                    else if (accuracy >= 50 && accuracy < 60)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Decent");
                                    else if (accuracy >= 30 && accuracy < 50)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Bad");
                                    else
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Terrible");
                                }

                                foreach (NPC npc in Main.ActiveNPCs)
                                {
                                    if (npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.wantedIngredients != null && cookingNPC.wantedIngredients.Count != 0)
                                    {
                                        if (CookingType == SALAD)
                                        {
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Carrots2)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.DriedBerries;
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Tomatoes2)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.CheeseCrumbs;
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.WildHerbs)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.RoastedNuts;
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Spinach)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.WildHerbs;
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Lettuce2)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.Spinach;

                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Carrots)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.Carrots2;
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Lettuce)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.Lettuce2;
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Onions)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.Onions2;
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Peppers)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.Peppers2;
                                            if (droppableIngredients[fallingFood].Type == (int)Ingredients.Tomatoes)
                                                droppableIngredients[fallingFood].Type = (int)Ingredients.Tomatoes2;
                                        }
                                        cookingNPC.recievedIngredients.Add((Ingredients)droppableIngredients[fallingFood].Type);

                                        float score = accuracy / 100f;
                                        if (accuracy >= 90)
                                            score = 1;

                                        cookingNPC.foodScore *= score;
                                        Main.LocalPlayer.RedemptionQuest().mealPrepScore2 = cookingNPC.foodScore;
                                        break;
                                    }
                                }

                                SoundEngine.PlaySound(SoundID.NPCDeath1.WithPitchOffset(-0.2f));
                                fallingTimer = 0;
                                GameState = 2;
                            }
                            break;
                        case BREAD:
                            slices[fallingFood].Position.Y = MathHelper.Lerp(slices[fallingFood].OldPosition.Y, fallingFoodLandY, EaseFunction.EaseCubicIn.Ease(fallingTimer / 60f));
                            if (fallingTimer >= 60)
                            {
                                int accuracy = (int)MathHelper.Lerp(100, 0, Math.Abs(slices[fallingFood].Position.X - PlatePosX) / 50);
                                accuracy = (int)MathHelper.Clamp(accuracy, 0, 100);

                                if (missed)
                                {
                                    resultTextColor = Color.Orange;
                                    ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Missed");
                                }
                                else
                                {
                                    resultTextColor = BaseUtility.MultiLerpColor(accuracy / 100f, Color.Red, Color.Yellow, Color.Green);

                                    if (accuracy >= 70)
                                        SoundEngine.PlaySound(SoundID.ResearchComplete);
                                    else if (accuracy < 50)
                                        SoundEngine.PlaySound(SoundID.Research);

                                    if (accuracy >= 95)
                                    {
                                        SoundEngine.PlaySound(SoundID.Item47.WithPitchOffset(0.4f));
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Perfect");
                                    }
                                    else if (accuracy >= 80 && accuracy < 95)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Great");
                                    else if (accuracy >= 70 && accuracy < 80)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Good");
                                    else if (accuracy >= 60 && accuracy < 70)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Nice");
                                    else if (accuracy >= 50 && accuracy < 60)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Decent");
                                    else if (accuracy >= 30 && accuracy < 50)
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Bad");
                                    else
                                        ResultsText = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Terrible");
                                }

                                foreach (NPC npc in Main.ActiveNPCs)
                                {
                                    if (npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.wantedIngredients != null && cookingNPC.wantedIngredients.Count != 0)
                                    {
                                        cookingNPC.recievedIngredients.Add((Ingredients)slices[fallingFood].Type);

                                        float score = accuracy / 100f;
                                        if (accuracy >= 95)
                                            score = 1;

                                        cookingNPC.foodScore *= score;
                                        Main.LocalPlayer.RedemptionQuest().mealPrepScore2 = cookingNPC.foodScore;
                                        break;
                                    }
                                }

                                SoundEngine.PlaySound(SoundID.NPCDeath1.WithPitchOffset(.4f));
                                fallingTimer = 0;
                                GameState = 2;
                            }
                            break;
                    }
                    break;
                case 2:
                    fallingTimer += 2;
                    switch (CookingType)
                    {
                        default:
                            break;
                        case BREAD:
                            if (fallingTimer <= 20)
                            {
                                slices[fallingFood].ScaleY = MathHelper.Lerp(1, .5f, EaseFunction.EaseCubicOut.Ease(fallingTimer / 20f));
                                slices[fallingFood].ScaleX = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCubicOut.Ease(fallingTimer / 20f));
                            }
                            else
                            {
                                slices[fallingFood].ScaleY = MathHelper.Lerp(.5f, 1f, EaseFunction.EaseCubicIn.Ease((fallingTimer - 20) / 20f));
                                slices[fallingFood].ScaleX = MathHelper.Lerp(1.5f, 1f, EaseFunction.EaseCubicIn.Ease((fallingTimer - 20) / 20f));
                            }
                            break;
                    }
                    if (fallingTimer >= 40)
                        GameState = 0;
                    break;
                case 3:
                    if (CookingType != BREAD)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing.WithPitchOffset(-.5f));

                        fallingTimer = 0;
                        GameState = 5;
                        break;
                    }
                    fallingTimer += 2;
                    topBunY = MathHelper.Lerp(-1200, 0, EaseFunction.EaseCubicIn.Ease(fallingTimer / 120f));
                    if (fallingTimer >= 120)
                    {
                        SoundEngine.PlaySound(SoundID.ResearchComplete.WithPitchOffset(.3f));
                        SoundEngine.PlaySound(SoundID.NPCDeath1.WithPitchOffset(.6f));
                        fallingTimer = 0;
                        GameState = 4;
                    }
                    break;
                case 4:
                    fallingTimer += 2;
                    if (fallingTimer <= 20)
                    {
                        topBunScaleY = MathHelper.Lerp(0, -0.5f, EaseFunction.EaseCubicOut.Ease(fallingTimer / 20f));
                        topBunScaleX = MathHelper.Lerp(0, 0.5f, EaseFunction.EaseCubicOut.Ease(fallingTimer / 20f));
                    }
                    else if (fallingTimer <= 40 && fallingTimer > 20)
                    {
                        topBunScaleY = MathHelper.Lerp(-0.5f, 0f, EaseFunction.EaseCubicIn.Ease((fallingTimer - 20) / 20f));
                        topBunScaleX = MathHelper.Lerp(0.5f, 0f, EaseFunction.EaseCubicIn.Ease((fallingTimer - 20) / 20f));
                    }
                    if (fallingTimer >= 120)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing.WithPitchOffset(-.5f));

                        fallingTimer = 0;
                        GameState = 5;
                    }
                    break;
                case 5:
                    fallingTimer += 2;
                    if (fallingTimer <= 60)
                        FullSandwichOffsetX = MathHelper.Lerp(0, -1200, EaseFunction.EaseCubicInOut.Ease(fallingTimer / 60f));

                    if (fallingTimer >= 90)
                    {
                        GameState = 6;

                        ResetGame();
                        bool finished = true;
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.wantedIngredients != null && cookingNPC.wantedIngredients.Count != 0)
                            {
                                cookingNPC.wantedIngredientsCopy = new List<Ingredients>(cookingNPC.wantedIngredients);
                                cookingNPC.wantedIngredients.Clear();
                                break;
                            }
                        }
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.wantedIngredients != null && cookingNPC.wantedIngredients.Count != 0)
                            {
                                finished = false;
                                break;
                            }
                        }
                        switch (Main.LocalPlayer.RedemptionQuest().mealPrepFoodType)
                        {
                            default:
                                Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("MealPrep"), ItemType<TemplarStew>());
                                break;
                            case 1:
                                Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("MealPrep"), ItemType<TemplarSandwich>());
                                break;
                            case 2:
                                Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("MealPrep"), ItemType<TemplarSalad>());
                                break;
                        }
                        if (finished)
                        {
                            bowlFrame = 0;
                            FullSandwichOffsetX = 0;
                            GameState = 0;
                            ResetGame();
                            Main.LocalPlayer.RedemptionQuest().mealPrepScore = 1;
                            Main.LocalPlayer.RedemptionQuest().mealPrepVar = 3;
                            UISystem.SetInactive<CookingMinigameUI>();
                        }
                        else
                        {
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing);
                        }
                    }
                    break;
                case 6:
                    fallingTimer += 2;
                    if (fallingTimer >= 120)
                        FullSandwichOffsetX = MathHelper.Lerp(-1200, 0, EaseFunction.EaseCubicInOut.Ease((fallingTimer - 120) / 60f));

                    if (fallingTimer >= 180)
                        GameState = 0;
                    break;
            }

            if (!string.IsNullOrEmpty(ResultsText))
            {
                ResultsTimer += 2;
                if (ResultsTimer <= 30)
                {
                    resultTextScale = MathHelper.Lerp(0, .5f, EaseFunction.EaseQuadOut.Ease(ResultsTimer / 30f));
                }
                else
                {
                    if (ResultsTimer <= 60)
                        resultTextScale = MathHelper.Lerp(.5f, 0, EaseFunction.EaseCubicIn.Ease((ResultsTimer - 30) / 30f));
                    else
                        resultTextScale = 0;
                }
                if (ResultsTimer > 60)
                {
                    ResultsTimer = 0;
                    ResultsText = "";
                }
            }
        }

        void ResetGame()
        {
            bowlFrame = 0;
            spoonFrame = -1;
            StackOffsetY = 0;
            LastStackPosX = 0;
            for (int i = 0; i < slices.Length; i++)
            {
                slices[i].Active = false;
                slices[i].Held = false;
            }
            for (int i = 0; i < droppableIngredients.Length; i++)
            {
                droppableIngredients[i].Active = false;
                droppableIngredients[i].Held = false;
            }
        }

        void Results(int id)
        {
        }

        public IngredientSlice[] slices = new IngredientSlice[10];
        public struct IngredientSlice(bool active, bool held, Vector2 position, int type = 0, float rotation = 0, float scaleX = 1, float scaleY = 1)
        {
            public bool Active = active;
            public bool Held = held;
            public Vector2 Position = position;
            public Vector2 OldPosition = position;
            public int Type = type;
            public float Rotation = rotation;
            public float ScaleX = scaleX;
            public float ScaleY = scaleY;
        }
        public DroppableIngredient[] droppableIngredients = new DroppableIngredient[10];
        public struct DroppableIngredient(bool active, bool held, Vector2 position, int type = 0, float rotation = 0, float scaleX = 1, float scaleY = 1)
        {
            public bool Active = active;
            public bool Held = held;
            public Vector2 Position = position;
            public Vector2 OldPosition = position;
            public int Type = type;
            public float Rotation = rotation;
            public float ScaleX = scaleX;
            public float ScaleY = scaleY;
        }

        Asset<Texture2D> cookingBuns;
        Asset<Texture2D> cookingBowls;
        Asset<Texture2D> cookingSlices;
        Asset<Texture2D> cookingSpoon;
        Asset<Texture2D> cookingIngredients;

        float resultTextScale;
        Color resultTextColor;
        float topBunY;
        float topBunScaleX;
        float topBunScaleY;
        int bowlFrame;
        int spoonFrame = -1;

        private SpriteBatchState state;
        public override void Draw(SpriteBatch spriteBatch)
        {
            Main.LocalPlayer.mouseInterface = true;

            spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth + 1, Main.screenHeight + 1), Color.Black * .9f);

            state = spriteBatch.SaveState();
            spriteBatch.End();
            spriteBatch.Begin(state.SpriteSortMode, state.BlendState, SamplerState.PointClamp, state.DepthStencilState, state.RasterizerState, state.Effect, state.Matrix);

            base.Draw(spriteBatch);

            Rectangle bounds = BgPanel.GetDimensions().ToRectangle();
            Vector2 textPos;
            float textLength;
            float textHeight;
            string text;

            switch (CookingType)
            {
                default:
                    cookingBowls ??= Request<Texture2D>("Redemption/UI/CookingMinigame/CookingBowl");
                    cookingIngredients ??= Request<Texture2D>("Redemption/UI/CookingMinigame/CookingIngredients");
                    cookingSpoon ??= Request<Texture2D>("Redemption/UI/CookingMinigame/CookingSpoon");
                    if (CookingType == SALAD)
                        bowlFrame = 2;

                    Rectangle bowlRect = CookingBowl.GetDimensions().ToRectangle();
                    Rectangle rect = cookingBowls.Frame(1, 3, 0, bowlFrame);
                    PlatePosX = bowlRect.X + PlateOffsetX + (rect.Width / 2);
                    spriteBatch.Draw(cookingBowls.Value, new Vector2(PlatePosX + FullSandwichOffsetX, bowlRect.Y + rect.Height / 2), rect, Color.White, 0, rect.Size() / 2, 1, 0, 0);

                    if (spoonFrame >= 0)
                    {
                        Rectangle rect2 = cookingSpoon.Frame(2, 1, spoonFrame, 0);
                        spriteBatch.Draw(cookingSpoon.Value, Main.MouseScreen - new Vector2(-10, 30), rect2, Color.White, 0, rect2.Size() / 2, .5f, 0, 0);
                    }

                    if (droppableIngredients != null)
                    {
                        for (int i = 0; i < droppableIngredients.Length; i++)
                        {
                            if (!droppableIngredients[i].Active)
                                continue;
                            Vector2 pos = droppableIngredients[i].Position;
                            float scaleXWave = (float)(1 + (Math.Sin(Main.GlobalTimeWrappedHourly * 5) / 10));
                            float scaleYWave = (float)(1 + (Math.Sin(Main.GlobalTimeWrappedHourly * 5) / 20));
                            if (droppableIngredients[i].Held)
                            {
                                float xWave = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 4) * 50);
                                float rotationWave = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 4) / 10);

                                pos = new Vector2((Main.MouseScreen.X % Main.screenPosition.X) + xWave, 364 + 6);
                                droppableIngredients[i].ScaleX = scaleXWave;
                                droppableIngredients[i].ScaleY = scaleYWave;
                                droppableIngredients[i].Rotation = rotationWave;
                                pos.X = MathHelper.Clamp(pos.X, PlatePosX - 150, PlatePosX + 150);
                                pos.Y = bowlRect.Y - 200 + 6;

                                droppableIngredients[i].Position = pos;
                            }
                            Vector2 scale = new(droppableIngredients[i].ScaleX, droppableIngredients[i].ScaleY);

                            Rectangle foodRect = cookingIngredients.Frame(1, 21, 0, droppableIngredients[i].Type - 1, 0, -2);
                            if (canBeDropped && droppableIngredients[i].Held)
                            {
                                Vector2 teleOrigin = new(0, CommonTextures.FadeTelegraphCap.Height() / 2);
                                spriteBatch.Draw(CommonTextures.FadeTelegraphCap.Value, pos - new Vector2(0, 4), null, Color.Purple * .05f * scaleXWave, MathHelper.PiOver2, teleOrigin, new Vector2(2 * scaleXWave, .5f * scaleYWave) * .5f, 0, 0);
                                spriteBatch.Draw(CommonTextures.FadeTelegraphCap.Value, pos - new Vector2(0, 4), null, Color.MediumPurple * .1f * scaleXWave, MathHelper.PiOver2, teleOrigin, new Vector2(3 * scaleXWave, .5f * scaleYWave) * .5f, 0, 0);
                            }

                            spriteBatch.Draw(cookingIngredients.Value, pos + new Vector2(FullSandwichOffsetX, 0), foodRect, Color.White, droppableIngredients[i].Rotation, foodRect.Size() / 2, scale, 0, 0);
                        }
                    }
                    break;
                case BREAD:
                    cookingBuns ??= Request<Texture2D>("Redemption/UI/CookingMinigame/CookingBuns");
                    cookingSlices ??= Request<Texture2D>("Redemption/UI/CookingMinigame/CookingSlices");

                    bowlRect = CookingBowl.GetDimensions().ToRectangle();
                    rect = cookingBuns.Frame(1, 2, 0, 0);
                    PlatePosX = bowlRect.X + PlateOffsetX + (rect.Width / 2);
                    spriteBatch.Draw(cookingBuns.Value, new Vector2(PlatePosX + FullSandwichOffsetX, bowlRect.Y + 72 + (rect.Height / 2)), rect, Color.White, 0, rect.Size() / 2, 1, 0, 0);

                    if (slices != null)
                    {
                        for (int i = 0; i < slices.Length; i++)
                        {
                            if (!slices[i].Active)
                                continue;
                            Vector2 pos = slices[i].Position;
                            float scaleXWave = (float)(1 + (Math.Sin(Main.GlobalTimeWrappedHourly * 5) / 10));
                            float scaleYWave = (float)(1 + (Math.Sin(Main.GlobalTimeWrappedHourly * 5) / 20));
                            if (slices[i].Held)
                            {
                                float xWave = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 3) * 10);
                                float rotationWave = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 4) / 40);

                                pos = new Vector2((Main.MouseScreen.X % Main.screenPosition.X) + xWave, 364 + 6);
                                slices[i].ScaleX = scaleXWave;
                                slices[i].ScaleY = scaleYWave;
                                slices[i].Rotation = rotationWave;
                                pos.X = MathHelper.Clamp(pos.X, PlatePosX - 150, PlatePosX + 150);
                                pos.Y = bowlRect.Y - 200 + 6;

                                slices[i].Position = pos;
                            }
                            Vector2 scale = new(slices[i].ScaleX, slices[i].ScaleY);

                            Rectangle foodRect = cookingSlices.Frame(1, 8, 0, slices[i].Type - 9, 0, -2);
                            if (canBeDropped && slices[i].Held)
                            {
                                Vector2 teleOrigin = new(0, CommonTextures.FadeTelegraphCap.Height() / 2);
                                spriteBatch.Draw(CommonTextures.FadeTelegraphCap.Value, pos - new Vector2(0, 4), null, Color.Purple * .05f * scaleXWave, MathHelper.PiOver2, teleOrigin, new Vector2(2 * scaleXWave, 1 * scaleYWave) * .5f, 0, 0);
                                spriteBatch.Draw(CommonTextures.FadeTelegraphCap.Value, pos - new Vector2(0, 4), null, Color.MediumPurple * .1f * scaleXWave, MathHelper.PiOver2, teleOrigin, new Vector2(3 * scaleXWave, 1 * scaleYWave) * .5f, 0, 0);
                            }

                            spriteBatch.Draw(cookingSlices.Value, pos + new Vector2(FullSandwichOffsetX, 0), foodRect, Color.White, slices[i].Rotation, foodRect.Size() / 2, scale, 0, 0);
                        }

                        if (GameState >= 3 && GameState < 6)
                        {
                            rect = cookingBuns.Frame(1, 2, 0, 1);
                            spriteBatch.Draw(cookingBuns.Value, new Vector2(PlatePosX + FullSandwichOffsetX, (bowlRect.Y + 72 + (rect.Height / 2)) - StackOffsetY - 24 + topBunY), rect, Color.White, 0, rect.Size() / 2 + new Vector2(0, (rect.Height / 2) - 8), new Vector2(1 + topBunScaleX, 1 + topBunScaleY), 0, 0);
                        }
                    }
                    break;
            }

            spriteBatch.End();
            spriteBatch.Begin(state);

            text = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.NextOrder");
            textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .7f);
            textHeight = (int)(FontAssets.DeathText.Value.MeasureString(text).Y * .7f);
            Rectangle orderButtonRect = Button1.GetDimensions().ToRectangle();
            textPos = new(orderButtonRect.X + (orderButtonRect.Width / 2) - 24, orderButtonRect.Y + (orderButtonRect.Height / 2) - 10);

            Color textColor = Color.White;
            if (StackOffsetY == 0 || GameState != 0)
                textColor = Color.Gray;

            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textPos, textColor, 0, new Vector2(textLength, textHeight) / 2, new Vector2(.7f));

            if (InfoButton.IsMouseHovering)
            {
                string infoType = "Bread";
                if (CookingType == STEW)
                    infoType = "Stew";
                else if (CookingType == SALAD)
                    infoType = "Salad";
                text = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Info." + infoType);
                textLength = FontAssets.MouseText.Value.MeasureString(text).X;
                textHeight = FontAssets.MouseText.Value.MeasureString(text).Y;
                textPos = new(bounds.X + 620, bounds.Y + 156);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, textPos, Color.Yellow, 0, new Vector2(textLength, textHeight) / 2, new Vector2(1));
            }

            Rectangle ingredRect = FoodPanel.GetDimensions().ToRectangle();
            text = Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.0");
            textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X * .5f);
            textHeight = (int)(FontAssets.DeathText.Value.MeasureString(text).Y * .5f);
            textPos = new(ingredRect.X + (ingredRect.Width / 2) - 28, ingredRect.Y - 8);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textPos, Color.White, 0, new Vector2(textLength, textHeight) / 2, new Vector2(.5f));

            if (!string.IsNullOrEmpty(ResultsText))
            {
                textPos = new Vector2(Main.screenWidth / 2, Main.screenHeight / 2);

                Asset<Texture2D> flare = CommonTextures.BigFlare;
                Vector2 origin = flare.Size() / 2;
                spriteBatch.Draw(flare.Value, textPos - new Vector2(0, 8), null, resultTextColor.WithAlpha(0) * (resultTextScale * 2), 0, origin, 1 + resultTextScale, 0, 0);

                text = ResultsText;
                textLength = (int)(FontAssets.DeathText.Value.MeasureString(text).X);
                textHeight = (int)(FontAssets.DeathText.Value.MeasureString(text).Y);
                origin = new Vector2(textLength / 2, textHeight / 2);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textPos - new Vector2(0, 0), resultTextColor * (resultTextScale * 5), 0, origin, new Vector2(1 + resultTextScale));
            }

            #region Food Orders
            Rectangle orderRect = FoodOrder.GetDimensions().ToRectangle();

            textPos = new(orderRect.X, orderRect.Y + 104);
            List<Ingredients> firstOrder = new();
            string name = "";
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.wantedIngredients != null && cookingNPC.wantedIngredients.Count != 0)
                {
                    name = npc.GivenOrTypeName;
                    firstOrder.AddRange(cookingNPC.wantedIngredients);
                    break;
                }
            }
            if (firstOrder != null && firstOrder.Count != 0)
            {
                float spacing = 24;
                if (firstOrder.Count >= 7)
                    spacing = 16;

                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, name + ":", textPos + new Vector2(14, -10), Color.White, 0, Vector2.Zero, Vector2.One, 290);
                for (int i = 0; i < firstOrder.Count; i++)
                {
                    string num = (i + 1) + ". ";
                    if (CookingType != BREAD)
                        num = "- ";

                    ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, num + IngredientToString(firstOrder[i]), textPos + new Vector2(14, -10 + ((1 + i) * spacing)), Color.White, 0, Vector2.Zero, Vector2.One, 290);
                }
            }
            #endregion
        }

        public static string IngredientToString(Ingredients ingredient)
        {
            return ingredient switch
            {
                Ingredients.Mutton => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Mutton"),
                Ingredients.Beef => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Beef"),
                Ingredients.Chicken or Ingredients.ChickenSlices => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Chicken"),
                Ingredients.Mushroom => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Mushroom"),
                Ingredients.Carrots or Ingredients.Carrots2 => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Carrots"),
                Ingredients.Potatoes => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Potatoes"),
                Ingredients.Onions or Ingredients.Onions2 => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Onions"),
                Ingredients.Celery => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Celery"),
                Ingredients.Cheese => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Cheese"),
                Ingredients.CheeseCrumbs => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.CheeseCrumbs"),
                Ingredients.Ham => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Ham"),
                Ingredients.Lettuce or Ingredients.Lettuce2 => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Lettuce"),
                Ingredients.Tomatoes or Ingredients.Tomatoes2 => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Tomatoes"),
                Ingredients.Peppers or Ingredients.Peppers2 => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Peppers"),
                Ingredients.Sausages => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Sausages"),
                Ingredients.Bacon => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Bacon"),
                Ingredients.Spinach => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.Spinach"),
                Ingredients.WildHerbs => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.WildHerbs"),
                Ingredients.RoastedNuts => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.RoastedNuts"),
                Ingredients.DriedBerries => Language.GetTextValue("Mods.Redemption.UI.CookingMinigameUI.Ingredients.DriedBerries"),
                _ => "",
            };
        }
    }
    public class UIIngredient : UIImageButton
    {
        public int FoodType = 0;
        public Color Color = Color.White;
        public UIIngredient(Asset<Texture2D> texture) : base(texture)
        {
            _texture = texture;
            Width.Set(_texture.Width(), 0f);
            Height.Set(_texture.Height(), 0f);
        }

        public override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();
            Rectangle rect = _texture.Frame(1, 21, 0, FoodType);
            Vector2 origin = rect.Size() / 2;
            float scale = 1;
            if (IsMouseHovering && Color == Color.White)
            {
                scale = 1.2f;

                int foodType = FoodType + 1;
                if (foodType == (int)Ingredients.Carrots2)
                    foodType = (int)Ingredients.DriedBerries;
                if (foodType == (int)Ingredients.Tomatoes2)
                    foodType = (int)Ingredients.CheeseCrumbs;
                if (foodType == (int)Ingredients.WildHerbs)
                    foodType = (int)Ingredients.RoastedNuts;
                if (foodType == (int)Ingredients.Spinach)
                    foodType = (int)Ingredients.WildHerbs;
                if (foodType == (int)Ingredients.Lettuce2)
                    foodType = (int)Ingredients.Spinach;

                Main.LocalPlayer.mouseInterface = true;
                Main.hoverItemName = IngredientToString((Ingredients)foodType);
            }
            spriteBatch.Draw(_texture.Value, dimensions.Position() + origin, rect, Color * (base.IsMouseHovering ? _visibilityActive : _visibilityInactive), 0, origin, scale, 0, 0);
        }
        public override void MouseOver(UIMouseEvent evt)
        {
            if (Color == Color.White)
                base.MouseOver(evt);
        }
    }
    public class UICookingBowl : UIImageButton
    {
        public bool disabled;
        public UICookingBowl(Asset<Texture2D> texture) : base(texture)
        {
            _texture = texture;
            Width.Set(_texture.Width(), 0f);
            Height.Set(_texture.Height(), 0f);
        }
        public override void MouseOver(UIMouseEvent evt)
        {
            if (!disabled)
            {
                base.MouseOver(evt);
                disabled = true;
            }
        }
    }
    public class UICookingStewPot : UIImageButton
    {
        public bool disabled;
        public UICookingStewPot(Asset<Texture2D> texture) : base(texture)
        {
            _texture = texture;
            Width.Set(_texture.Width(), 0f);
            Height.Set(_texture.Height(), 0f);
        }
        public override void MouseOver(UIMouseEvent evt)
        {
            if (!disabled)
            {
                base.MouseOver(evt);
                disabled = true;
            }
        }
    }
    public class CookingMinigameNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return lateInstantiation && (entity.type == NPCType<AnglonTemplar_DHN>() || entity.type == NPCType<TemplarPriest>() || entity.type == NPCType<TemplarSmith>() || entity.townNPC);
        }
        public bool askedFood;
        public List<Ingredients> wantedIngredients = new();
        public List<Ingredients> wantedIngredientsCopy = new();
        public List<Ingredients> recievedIngredients = new();
        public float foodScore = 1;
        public enum Ingredients
        {
            None,
            // Stew
            Mutton,
            Beef,
            Chicken,
            Mushroom,
            Carrots,
            Potatoes,
            Onions,
            Celery,
            // Bread
            Cheese,
            Ham,
            Lettuce,
            Tomatoes,
            Peppers,
            ChickenSlices,
            Sausages,
            Bacon,
            // Salad
            Lettuce2,
            Spinach,
            WildHerbs,
            Tomatoes2,
            Carrots2,
            Onions2,
            Peppers2,
            RoastedNuts,
            CheeseCrumbs,
            DriedBerries,
        }
        public override void ResetEffects(NPC npc)
        {
            if (Main.LocalPlayer.RedemptionQuest().mealPrepVar is 0)
                askedFood = false;
        }
    }
}