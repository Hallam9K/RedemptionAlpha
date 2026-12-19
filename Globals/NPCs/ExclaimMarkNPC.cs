using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Quest;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.Templar;
using Redemption.NPCs.Templar.Eymen;
using Redemption.UI.CookingMinigame;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Redemption.Globals.NPCs
{
    public class ExclaimMarkNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.type == NPCType<Eymen_NPC>() || entity.type == NPCType<Eymen_NPC_Watchtower>() || entity.type == NPCType<Noza_Sitting>() || entity.type == NPCType<BalvathBouncer>() || entity.type == NPCType<TemplarPriest>() || entity.type == NPCType<AnglonTemplar_DHN>() || entity.type == NPCType<TemplarSmith>() || entity.type == NPCType<TemplarChef>();
        }
        public bool markerActive;
        private int questFrame;
        private int questCounter;
        public override void ResetEffects(NPC npc)
        {
            markerActive = false;
        }

        public static bool HasMealItem(Player player)
        {
            return player.HasItem(ItemType<TemplarSandwich>()) || player.HasItem(ItemType<TemplarStew>()) || player.HasItem(ItemType<TemplarSalad>());
        }

        public override void PostAI(NPC npc)
        {
            switch (npc.ModNPC)
            {
                case BalvathBouncer:
                    if (Main.myPlayer == Main.LocalPlayer.whoAmI && Main.LocalPlayer.RedemptionQuest().followingBouncer)
                        break;
                    if (npc.ai[2] == 0 && RedeQuest.nozaVar == 2 && !Main.LocalPlayer.HasItem(ItemType<TemplarBattlePlans>()))
                        markerActive = true;
                    break;
                case TemplarPriest:
                    if (Main.LocalPlayer.RedemptionQuest().mealPrepVar == 3 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.askedFood && cookingNPC.recievedIngredients.Count > 0 && HasMealItem(Main.LocalPlayer))
                        markerActive = true;

                    if (Main.LocalPlayer.RedemptionQuest().mealPrepVar == 1 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC2) && !cookingNPC2.askedFood)
                        markerActive = true;

                    if (npc.ModNPC is TemplarPriest priest2 && priest2.followingPlayer >= 0 && priest2.followingPlayer == Main.myPlayer)
                        break;
                    if (RedeQuest.eymenVar == 6)
                        markerActive = true;
                    break;
                case TemplarSmith:
                    if (Main.LocalPlayer.RedemptionQuest().mealPrepVar == 3 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC3) && cookingNPC3.askedFood && cookingNPC3.recievedIngredients.Count > 0 && HasMealItem(Main.LocalPlayer))
                        markerActive = true;

                    if (Main.LocalPlayer.RedemptionQuest().mealPrepVar == 1 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC4) && !cookingNPC4.askedFood)
                        markerActive = true;
                    break;
                case AnglonTemplar_DHN:
                    if (npc.type == NPCType<TemplarChef>())
                    {
                        if (Main.LocalPlayer.RedemptionQuest().mealPrepVar == 1 && TemplarChef.CookButton.AskedAllTemplars())
                            markerActive = true;
                        break;
                    }
                    if (Main.LocalPlayer.RedemptionQuest().mealPrepVar == 3 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC5) && cookingNPC5.askedFood && cookingNPC5.recievedIngredients.Count > 0 && HasMealItem(Main.LocalPlayer))
                        markerActive = true;

                    if (Main.LocalPlayer.RedemptionQuest().mealPrepVar == 1 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC6) && !cookingNPC6.askedFood)
                        markerActive = true;
                    break;
                case Eymen_NPC:
                    if (npc.type == NPCType<Eymen_NPC_Watchtower>())
                    {
                        if (RedeQuest.eymenVar == 10)
                            markerActive = true;
                        break;
                    }
                    if (RedeQuest.eymenVar < 5 || RedeQuest.TemplarsLeft)
                        break;

                    if (RedeQuest.eymenVar == 5 || (RedeQuest.eymenVar == 7 && !Main.LocalPlayer.RedemptionQuest().eymenNozaQuestRewardGiven[0]))
                        markerActive = true;

                    if (RedeQuest.eymenVar == 7 && Main.LocalPlayer.RedemptionQuest().eymenNozaQuestRewardGiven[0] && HikariteGem.LandedActive())
                        markerActive = true;

                    if (RedeQuest.eymenVar == 9 && !Main.LocalPlayer.RedemptionQuest().eymenNozaQuestRewardGiven[1])
                        markerActive = true;

                    if (RedeQuest.eymenVar == 9 && Main.LocalPlayer.RedemptionQuest().eymenNozaQuestRewardGiven[1] && !Main.dayTime)
                        markerActive = true;

                    if (RedeQuest.AfterSewers)
                        markerActive = true;
                    break;
                case Noza_Sitting:
                    if (RedeQuest.nozaVar < 1 || RedeQuest.nozaVar >= 10)
                        break;

                    if (RedeQuest.nozaVar == 2 && Main.LocalPlayer.HasItem(ItemType<TemplarBattlePlans>()))
                        markerActive = true;

                    if (RedeQuest.nozaVar == 1)
                        markerActive = true;

                    if (RedeQuest.nozaVar == 3 && Main.LocalPlayer.RedemptionQuest().eymenNozaQuestRewardGiven[0] && HikariteGem.LandedActive())
                        markerActive = true;

                    if (RedeQuest.nozaVar is 5 or 6 && !Main.LocalPlayer.RedemptionQuest().eymenNozaQuestRewardGiven[1])
                        markerActive = true;

                    if (RedeQuest.nozaVar is 5 or 6 && Main.LocalPlayer.RedemptionQuest().eymenNozaQuestRewardGiven[1] && !Main.dayTime)
                        markerActive = true;

                    if (npc.ai[0] == -10)
                        markerActive = true;

                    break;
            }
        }

        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (++questCounter >= 4)
            {
                questCounter = 0;
                if (questFrame++ > 1)
                    questFrame = 0;
            }
        }
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (markerActive)
            {
                Texture2D questMark = Request<Texture2D>("Redemption/Textures/QuestMark").Value;
                int Height = questMark.Height / 3;
                int y = Height * questFrame;
                Rectangle rect = new(0, y, questMark.Width, Height);
                Vector2 origin = new(questMark.Width / 2f, Height / 2f);
                float scaleOffset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi * 2f) / 6f;
                float opacity = 1;
                float xOffset = 0;
                float yOffset = 0;
                if (npc.type == NPCType<Eymen_NPC>())
                {
                    opacity = TentPlayer.fadeAmount;
                    xOffset = 4;
                }
                else if (npc.type == NPCType<Eymen_NPC_Watchtower>())
                {
                    xOffset = 4;
                }
                else if (npc.type == NPCType<TemplarPriest>())
                {
                    yOffset = 20;
                }
                else if (npc.type == NPCType<TemplarChef>())
                {
                    yOffset = 18;
                }
                else if (npc.type == NPCType<TemplarSmith>())
                {
                    xOffset = 6;
                }
                else if (npc.type == NPCType<Noza_Sitting>())
                {
                    if (npc.ai[0] != -10)
                        xOffset = 10;
                }

                spriteBatch.Draw(questMark, npc.Top - screenPos - new Vector2(-xOffset, 20 + yOffset), new Rectangle?(rect), npc.GetAlpha(RedeColor.QuestMarkerColour) * opacity, 0, origin, 1 + scaleOffset, 0, 0);
            }
        }
    }
    public class ExclaimMarkNPCMisc : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.type == NPCType<Daerel>() || entity.type == NPCType<Zephos>() || entity.type == NPCType<Fallen>();
        }
        public bool[] exclaimationMark = new bool[6];
        public bool adviceMarkerActive;
        public override void LoadData(NPC npc, TagCompound tag)
        {
            for (int k = 0; k < exclaimationMark.Length; k++)
                exclaimationMark[k] = tag.GetBool("exMark" + k);
        }
        public override void SaveData(NPC npc, TagCompound tag)
        {
            for (int k = 0; k < exclaimationMark.Length; k++)
                tag["exMark" + k] = exclaimationMark[k];
        }
        private int questFrame;
        private int questCounter;
        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (++questCounter >= 4)
            {
                questCounter = 0;
                if (questFrame++ > 1)
                    questFrame = 0;
            }
        }
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            adviceMarkerActive = false;
            bool mark = false;
            for (int k = 0; k < exclaimationMark.Length; k++)
            {
                if (exclaimationMark[k])
                {
                    if (exclaimationMark[4] && (NPC.FindFirstNPC(NPCType<Fallen>()) == -1 || !Main.LocalPlayer.HasItemInAnyInventory(ItemType<GolemEye>())))
                        continue;
                    if (exclaimationMark[0] && (npc.type == NPCType<Daerel>() || npc.type == NPCType<Zephos>()))
                        continue;

                    mark = true;
                    break;
                }
            }
            if (npc.type == NPCType<Daerel>() || npc.type == NPCType<Zephos>())
            {
                if (!exclaimationMark[0] && NPC.downedGolemBoss && RedeWorld.newbGone && !RedeBossDowned.downedNebuleus && NPC.FindFirstNPC(NPCID.Nurse) >= 0)
                    mark = true;

                for (int k = 0; k < RedeQuest.adviceUnlocked.Length; k++)
                {
                    if (RedeQuest.adviceUnlocked[k] && !RedeQuest.adviceSeen[k])
                    {
                        if (k == (int)RedeQuest.Advice.UkkoEye && (NPC.FindFirstNPC(NPCType<Fallen>()) == -1 || !Main.LocalPlayer.HasItemInAnyInventory(ItemType<GolemEye>())))
                            continue;
                        mark = true;
                        adviceMarkerActive = true;
                        break;
                    }
                }
            }
            if (mark)
            {
                Texture2D questMark = Request<Texture2D>("Redemption/Textures/QuestMark").Value;
                int Height = questMark.Height / 3;
                int y = Height * questFrame;
                Rectangle rect = new(0, y, questMark.Width, Height);
                Vector2 origin = new(questMark.Width / 2f, Height / 2f);
                float scaleOffset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi * 2f) / 6f;
                spriteBatch.Draw(questMark, npc.Top - screenPos - new Vector2(0, 20), new Rectangle?(rect), npc.GetAlpha(RedeColor.QuestMarkerColour), 0, origin, 1 + scaleOffset, 0, 0);
            }
        }
    }
}