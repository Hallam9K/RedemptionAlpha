using BetterDialogue.UI;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Quest;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.Ragnos;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.Templar;
using Redemption.UI.CookingMinigame;
using Redemption.UI.Dialect;
using System;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;
using static BetterDialogue.UI.DialogueStyle;
using static Redemption.NPCs.Bastion.DemonBartender;

namespace Redemption.NPCs
{
    public class TalkButton : ChatButton
    {
        public override string Text(NPC npc, Player player)
        {
            if (npc.type == NPCType<SpiritAssassin>() && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritAssassinSpoken))
                return Mod.GetLocalization("DialogueBox.SpiritAssassin.What").Value;

            return Mod.GetLocalization("DialogueBox.Talk").Value;
        }
        public override bool IsActive(NPC npc, Player player) => !RedeGlobalButton.talkActive && npc.IsRedeNPC(ref RedeGlobalButton.redeNPC) && RedeGlobalButton.redeNPC.HasTalkButton();
        public override double Priority => 3.0;
        public override void OnClick(NPC npc, Player player)
        {
            if (npc.type == NPCType<SunkenCaptain>())
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SunkenCaptain.1").Value;
                return;
            }
            else if (npc.type == NPCType<DemonBartender>() && npc.ai[3] == (int)Bartender.Whiskey && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.PaidWhiskey))
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.Talk").Value;
                return;
            }
            else if (npc.type == NPCType<SpiritAssassin>() && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritAssassinSpoken))
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritAssassin.WhatDialogue").Value;
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritAssassinSpoken);
                return;
            }
            else if (npc.type == NPCType<SkullDiggerFriendly>())
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SkullDigger.Talk").Value;
                return;
            }

            Main.npcChatCornerItem = 0;
            RedeGlobalButton.talkActive = true;
            SoundEngine.PlaySound(SoundID.MenuTick);
        }
    }
    public class AttuneButton : ChatButton
    {
        public static bool HoldingAttunedItem(Player player)
        {
            ModRedeNPC.AttuneButtonParams attunes = RedeGlobalButton.redeNPC.Attunements(player);
            if (attunes.Items == null || attunes.Items.Count == 0)
                return false;
            for (int i = 0; i < attunes.Items.Count; i++)
            {
                if (player.HasItem(attunes.Items[i][1]))
                    return true;
            }

            return false;
        }
        public static int GetFirstAttunableItem(Player player, out int index)
        {
            ModRedeNPC.AttuneButtonParams attunes = RedeGlobalButton.redeNPC.Attunements(player);
            if (attunes.Items == null || attunes.Items.Count == 0)
            {
                index = -1;
                return -1;
            }
            for (int i = 0; i < attunes.Items.Count; i++)
            {
                if (player.HasItem(attunes.Items[i][0]))
                {
                    index = i;
                    return attunes.Items[i][0];
                }
            }
            index = -1;
            return -1;
        }
        public static int GetFirstAttunableResult(Player player, out int index)
        {
            ModRedeNPC.AttuneButtonParams attunes = RedeGlobalButton.redeNPC.Attunements(player);
            if (attunes.Items == null || attunes.Items.Count == 0)
            {
                index = -1;
                return -1;
            }
            for (int i = 0; i < attunes.Items.Count; i++)
            {
                if (player.HasItem(attunes.Items[i][0]))
                {
                    index = i;
                    return attunes.Items[i][1];
                }
            }
            index = -1;
            return -1;
        }
        public static int GetFirstAttunableResultToClear(Player player, out int index)
        {
            ModRedeNPC.AttuneButtonParams attunes = RedeGlobalButton.redeNPC.Attunements(player);
            if (attunes.Items == null || attunes.Items.Count == 0)
            {
                index = -1;
                return -1;
            }
            for (int i = 0; i < attunes.Items.Count; i++)
            {
                if (player.HasItem(attunes.Items[i][1]))
                {
                    index = i;
                    return attunes.Items[i][1];
                }
            }
            index = -1;
            return -1;
        }
        public static int GetFirstAttunableItemFromClear(Player player, out int index)
        {
            ModRedeNPC.AttuneButtonParams attunes = RedeGlobalButton.redeNPC.Attunements(player);
            if (attunes.Items == null || attunes.Items.Count == 0)
            {
                index = -1;
                return -1;
            }
            for (int i = 0; i < attunes.Items.Count; i++)
            {
                if (player.HasItem(attunes.Items[i][1]))
                {
                    index = i;
                    return attunes.Items[i][0];
                }
            }
            index = -1;
            return -1;
        }

        public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
        {
            if (npc is null)
                return;

            Cache.PrepareCache(Main.npcChatText, (Color)OverrideColor(npc, player));
            int amountOfLines = Cache.AmountOfLines;

            int textLength = (int)FontAssets.MouseText.Value.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;
            position.X = (Main.screenWidth / 2) + 171 - (textLength / 2);
            position.Y -= 51 + (amountOfLines * 30);
        }

        public override string Text(NPC npc, Player player)
        {
            return HoldingAttunedItem(player) && GetFirstAttunableItem(player, out _) < 0 ? Mod.GetLocalization("DialogueBox.AttuneClear").Value : Mod.GetLocalization("DialogueBox.Attune").WithFormatArgs(Lang.GetItemNameValue(GetFirstAttunableItem(player, out _))).Value;
        }
        public override bool IsActive(NPC npc, Player player) => npc.IsRedeNPC(ref RedeGlobalButton.redeNPC) && (GetFirstAttunableItem(player, out _) >= 0 || HoldingAttunedItem(player));

        public override double Priority => 200.0;

        public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextAttune;

        private static void Attunement(Player player, int type, int newType)
        {
            int staff = player.FindItem(type);
            if (staff >= 0)
            {
                SoundEngine.PlaySound(SoundID.Research);

                Item item = player.inventory[staff];
                int prefix = item.prefix;
                bool favourited = item.favorited;
                item.ChangeItemType(newType);
                item.prefix = prefix;
                item.favorited = favourited;

                Main.npcChatCornerItem = newType;
                return;
            }
        }

        public override void OnClick(NPC npc, Player player)
        {
            ModRedeNPC.AttuneButtonParams attunes = RedeGlobalButton.redeNPC.Attunements(player);

            SoundEngine.PlaySound(SoundID.MenuTick);
            if (GetFirstAttunableItem(player, out int index) >= 0)
            {
                Attunement(player, GetFirstAttunableItem(player, out _), GetFirstAttunableResult(player, out _));
                if (attunes.AttuneLine != null && attunes.AttuneLine.Count > index && !string.IsNullOrEmpty(attunes.AttuneLine[index]))
                    Main.npcChatText = Mod.GetLocalization("Dialogue." + attunes.AttuneLine[index]).Value;
                return;
            }
            if (HoldingAttunedItem(player))
            {
                Attunement(player, GetFirstAttunableResultToClear(player, out _), GetFirstAttunableItemFromClear(player, out int index2));
                if (attunes.UnattuneLine != null && attunes.UnattuneLine.Count > index2 && !string.IsNullOrEmpty(attunes.UnattuneLine[index2]))
                    Main.npcChatText = Mod.GetLocalization("Dialogue." + attunes.UnattuneLine[index2]).Value;
                return;
            }
        }
    }
    public class ReviveButton : ChatButton
    {
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.RevivialPotion");
        public override bool IsActive(NPC npc, Player player) => !RedeGlobalButton.talkActive && npc.IsRedeNPC(ref RedeGlobalButton.redeNPC) && RedeGlobalButton.redeNPC.HasReviveButton();
        public override double Priority => 50.0;

        public override Color? OverrideColor(NPC npc, Player player)
        {
            if (!player.HasItemInInventoryOrOpenVoidBag(ItemType<RevivalPotion>()))
                return Color.Gray;

            return null;
        }
        public override void OnClick(NPC npc, Player player)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            if (player.ConsumeItem(ItemType<RevivalPotion>(), false, true))
            {
                SoundEngine.PlaySound(SoundID.Item3, npc.position);
                Main.npcChatCornerItem = 0;

                switch (npc.ModNPC)
                {
                    case Ragnos ragnos:
                        ragnos.Revived();
                        WeightedRandom<string> chat = new(Main.rand);
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Revived1"));
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Revived2"));
                        Main.npcChatText = chat;
                        break;
                    case Daerel daerel:
                        daerel.Revived();
                        chat = new(Main.rand);
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Daerel.Revived1"));
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Daerel.Revived2"));
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Daerel.Revived3"));
                        Main.npcChatText = chat;
                        break;
                    case Zephos zephos:
                        zephos.Revived();
                        chat = new(Main.rand);
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Zephos.Revived1"));
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Zephos.Revived2"));
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Zephos.Revived3"));
                        Main.npcChatText = chat;
                        break;
                    case TBot tbot:
                        tbot.Revived();
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TBot.Revived");
                        break;
                }
                return;
            }
            Main.npcChatCornerItem = ItemType<RevivalPotion>();
            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.General.NoRevivialPotion");
        }
    }
    public class RequestCruxButton : ChatButton
    {
        public static bool CheckForCard(Player player) => player.Redemption().cruxPack || player.ConsumeItem(ItemType<EmptyCruxCard>());

        public override double Priority => 90.0;
        public override string Text(NPC npc, Player player)
        {
            if (!player.RedemptionAbility().SpiritwalkerActive)
                return "???";

            if (npc.IsRedeNPC(ref RedeGlobalButton.redeNPC))
                return RedeGlobalButton.redeNPC.CruxButtonText(player);
            return Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override string Description(NPC npc, Player player) => player.RedemptionAbility().SpiritwalkerActive ? string.Empty : Language.GetTextValue("Mods.Redemption.DialogueBox.RequestCruxDescription");
        public override bool IsActive(NPC npc, Player player) => !RedeGlobalButton.talkActive && npc.IsRedeNPC(ref RedeGlobalButton.redeNPC) && RedeGlobalButton.redeNPC.HasCruxButton(player);
        public override Color? OverrideColor(NPC npc, Player player)
        {
            if (!player.RedemptionAbility().SpiritwalkerActive)
                return Color.Gray;

            float mouseTextColorFactor = Main.mouseTextColor / 255f;
            return new((byte)(180 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), Main.mouseTextColor);
        }
        public override void OnClick(NPC npc, Player player)
        {
            if (!player.RedemptionAbility().SpiritwalkerActive)
                return;

            SoundEngine.PlaySound(SoundID.Chat);
            if (npc.IsRedeNPC(ref RedeGlobalButton.redeNPC))
                RedeGlobalButton.redeNPC.CruxButton(player);
        }

        public static void RequestCrux(NPC npc, Player player, int cruxCard, string noCrux, string cruxGiven)
        {
            if (CheckForCard(player))
            {
                player.QuickSpawnItem(npc.GetSource_Loot(), cruxCard);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue." + cruxGiven);
                Main.npcChatCornerItem = cruxCard;
            }
            else
            {
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue." + noCrux);
                Main.npcChatCornerItem = ItemType<EmptyCruxCard>();
            }
        }
        public static void RequestCrux(NPC npc, Player player, int cruxCard, string noCrux, string cruxGiven, string noOffering, ref bool request, int offeringItem, int stack = 1)
        {
            int offering = player.FindItem(offeringItem);
            if (request && offering >= 0 && player.inventory[offering].stack >= stack)
            {
                if (CheckForCard(player))
                {
                    player.inventory[offering].stack -= stack;
                    if (player.inventory[offering].stack <= 0)
                        player.inventory[offering] = new Item();

                    if (npc.type == NPCType<SpiritAssassin>())
                        player.QuickSpawnItem(npc.GetSource_Loot(), ItemType<InvisibilityCloak>());
                    else if (npc.type == NPCType<SpiritCommonGuard>())
                        player.QuickSpawnItem(npc.GetSource_Loot(), ItemType<AnglonicLongsword>());

                    player.QuickSpawnItem(npc.GetSource_Loot(), cruxCard);
                    if (npc.type == NPCType<SpiritGathicMan>())
                    {
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue." + cruxGiven, player.Male ? Language.GetTextValue("Mods.Redemption.Dialogue.General.Lad") : Language.GetTextValue("Mods.Redemption.Dialogue.General.Lass"));
                    }
                    else
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue." + cruxGiven);

                    Main.npcChatCornerItem = cruxCard;
                }
                else
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue." + noCrux);
                    Main.npcChatCornerItem = ItemType<EmptyCruxCard>();
                }
            }
            else
            {
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue." + noOffering);
                Main.npcChatCornerItem = offeringItem;
            }
            request = true;
        }
    }
    public sealed class GiveFoodButton : ChatButton
    {
        public override double Priority => 110.0;
        public override string Text(NPC npc, Player player)
        {
            return Mod.GetLocalization("DialogueBox.AnglonicTemplar.GiveFood").Value;
        }
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player)
        {
            if (npc.ModNPC is AnglonTemplar_DHN or TemplarPriest or TemplarSmith)
                return false;
            if (player.RedemptionQuest().mealPrepVar is 3 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.askedFood && cookingNPC.recievedIngredients.Count > 0 && ExclaimMarkNPC.HasMealItem(player))
                return true;
            return false;
        }
        public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;

        public override void OnClick(NPC npc, Player player)
        {
            if (!npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC))
                return;

            if (cookingNPC.askedFood)
            {
                if (cookingNPC.recievedIngredients.Count > 0)
                {
                    switch (player.RedemptionQuest().mealPrepFoodType)
                    {
                        default:
                            player.ConsumeItem(ItemType<TemplarStew>());
                            break;
                        case 1:
                            player.ConsumeItem(ItemType<TemplarSandwich>());
                            break;
                        case 2:
                            player.ConsumeItem(ItemType<TemplarSalad>());
                            break;
                    }

                    SoundEngine.PlaySound(SoundID.Grab);
                    SoundEngine.PlaySound(SoundID.Chat);

                    // Five. Hundred. Lines of dialogue.
                    //string line = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.Start" + Main.rand.Next(5)).Value;
                    int correctIngredientCount = 0;
                    if (cookingNPC.recievedIngredients.Count >= cookingNPC.wantedIngredientsCopy.Count)
                    {
                        for (int i = 0; i < cookingNPC.recievedIngredients.Count; i++)
                        {
                            if (cookingNPC.wantedIngredientsCopy.Contains(cookingNPC.recievedIngredients[i]))
                                correctIngredientCount++;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < cookingNPC.wantedIngredientsCopy.Count; i++)
                        {
                            if (cookingNPC.recievedIngredients.Contains(cookingNPC.wantedIngredientsCopy[i]))
                                correctIngredientCount++;
                        }
                    }
                    if (correctIngredientCount != cookingNPC.wantedIngredientsCopy.Count)
                    {
                        player.RedemptionQuest().mealPrepScore *= .75f;

                        EmoteBubble.NewBubble(EmoteID.EmoteSadness, new WorldUIAnchor(npc), 180);
                        //line = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.StartBad" + Main.rand.Next(4)).Value;
                        //line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.WrongIngredients" + Main.rand.Next(3)).Value;
                    }
                    else
                    {
                        if (player.RedemptionQuest().mealPrepFoodType == 1 && !cookingNPC.recievedIngredients.SequenceEqual(cookingNPC.wantedIngredientsCopy))
                        {
                            player.RedemptionQuest().mealPrepScore *= .9f;
                            //line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.WrongArrangement" + Main.rand.Next(3)).Value;
                        }

                        if (cookingNPC.foodScore >= 0.8f)
                        {
                            EmoteBubble.NewBubble(EmoteID.EmotionLove, new WorldUIAnchor(npc), 180);
                            npc.AddBuff(BuffType<WellFed4>(), 86400);
                            //line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScorePerfect" + Main.rand.Next(4)).Value;
                        }
                        else if (cookingNPC.foodScore <= 0.3f)
                        {
                            EmoteBubble.NewBubble(EmoteID.EmoteAnger, new WorldUIAnchor(npc), 180);
                            player.RedemptionQuest().mealPrepScore *= .6f;
                            //if (player.RedemptionQuest().mealPrepFoodType == 1)
                            //    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScoreBad" + Main.rand.Next(4)).Value;
                            //else
                            //    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScoreBad2").Value;
                        }
                        else
                        {
                            EmoteBubble.NewBubble(EmoteID.EmoteHappiness, new WorldUIAnchor(npc), 180);
                            npc.AddBuff(BuffType<WellFed4>(), 86400 / 2);
                        }
                    }

                    //Main.npcChatText = line;
                    cookingNPC.recievedIngredients.Clear();

                    bool finished = true;
                    foreach (NPC cookNPC in Main.ActiveNPCs)
                    {
                        if (cookNPC.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC2) && cookingNPC2.recievedIngredients.Count > 0)
                        {
                            finished = false;
                            break;
                        }
                    }
                    if (finished)
                    {
                        if (player.RedemptionQuest().mealPrepVar < 4)
                            player.RedemptionQuest().mealPrepVar = 4;

                        player.RedemptionQuest().mealPrepCount++;
                    }
                }
                return;
            }
        }
    }
}