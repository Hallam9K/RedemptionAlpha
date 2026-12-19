using BetterDialogue.UI;
using log4net.Core;
using Microsoft.Xna.Framework.Media;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.Minibosses.Calavia;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Redemption.Globals.Players.DialoguePlayer;

namespace Redemption.UI.Dialect
{
    public class RedeGlobalButton : GlobalChatButton
    {
        public static ModRedeNPC redeNPC = null;
        public static bool talkActive;
        public static int talkID;

        public override void ModifyPosition(ChatButton chatButton, NPC npc, Player player, ref Vector2 position)
        {
            if (npc is null)
                return;

            ModRedeNPC redeNPC = null;
            if (npc.IsRedeNPC(ref redeNPC) && redeNPC.DialogueBoxStyle is ModRedeNPC.LIDEN or ModRedeNPC.OMEGA)
                position.Y -= 4;

            base.ModifyPosition(chatButton, npc, player, ref position);
        }

        public static void HangingButtonPosition(ChatButton chatButton, NPC npc, Player player, ref Vector2 position, int YOffset, bool rightSide = false)
        {
            ModRedeNPC redeNPC = null;
            if (npc.IsRedeNPC(ref redeNPC) && redeNPC.DialogueBoxStyle is ModRedeNPC.LIDEN or ModRedeNPC.OMEGA)
                position.Y += 4;

            int textLength = (int)FontAssets.MouseText.Value.MeasureString(ChatButtonLoader.GetText(chatButton, npc, player)).X;
            position.X = (Main.screenWidth / 2) - 150 - (textLength / 2) + (rightSide ? 300 : 0);
            position.Y += 56 + (46 * YOffset);
        }

        public override void ModifyText(ChatButton chatButton, NPC npc, Player player, ref string buttonText)
        {
            if (npc is null)
                return;

            if (chatButton == ChatButton.Exit && talkActive)
                buttonText = Language.GetTextValue("Mods.Redemption.DialogueBox.Back");
            if (npc.type == NPCType<KS3Sitting>() && chatButton == ChatButton.Shop)
                buttonText = Language.GetTextValue("Mods.Redemption.DialogueBox.KS3.6");
        }
        public override void ModifyColor(ChatButton chatButton, NPC npc, Player player, ref Color buttonTextColor)
        {
            if (npc is null)
                return;

            if (chatButton == ChatButton.Shop)
            {
                if (npc.type == NPCType<KS3Sitting>() && RedeQuest.slayerRep < 4)
                    buttonTextColor = Color.Gray;
                if (npc.type == NPCType<TBot>() && chatButton == ChatButton.Shop && Main.hardMode && !TBot.warheadKnown && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.AdamShop))
                    buttonTextColor = RedeColor.QuestMarkerColour;
            }
        }
        public override bool PreClick(ChatButton chatButton, NPC npc, Player player)
        {
            if (npc is null)
                return base.PreClick(chatButton, npc, player);

            if (chatButton == ChatButton.Exit && talkActive)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                talkID = 0;
                talkActive = false;
                return false;
            }
            if (chatButton == ChatButton.Shop)
            {
                if (npc.type == NPCType<KS3Sitting>() && RedeQuest.slayerRep < 4)
                {
                    Main.npcChatCornerItem = 0;
                    SoundEngine.PlaySound(SoundID.Chat);
                    if (RedeQuest.slayerRep == 2)
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.6B");
                    else if (RedeQuest.slayerRep == 3)
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.6C");
                    else
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.6");
                    return false;
                }
                if (npc.type == NPCType<TBot>() && Main.hardMode && !TBot.warheadKnown && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.AdamShop))
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TBot.NewShop");
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.AdamShop);
                    return false;
                }

                if (Main.LocalPlayer.Redemption().twoLoversBlessing && Main.ShopHelper._currentPriceAdjustment < .85f)
                {
                    Main.LocalPlayer.currentShoppingSettings.PriceAdjustment *= .8f;
                }

                if (npc.RedemptionNPCBuff().wellFed4)
                    Main.LocalPlayer.currentShoppingSettings.PriceAdjustment *= .75f;

                /*if (Main.LocalPlayer.Redemption().twoLoversBlessing && Main.LocalPlayer.currentShoppingSettings.PriceAdjustment < 1)
                {
                    Main.LocalPlayer.currentShoppingSettings.PriceAdjustment *= .9f;
                }*/
            }
            return base.PreClick(chatButton, npc, player);
        }
        public override void OnClick(ChatButton chatButton, NPC npc, Player player)
        {
            if (npc is null)
                return;

            if (npc.type == NPCID.Nurse && chatButton == ChatButton.NurseHeal && player.RedemptionRad().radiationLevel >= 1)
            {
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Nurse.Radiation");
                int AdamID = NPC.FindFirstNPC(NPCType<TBot>());
                if (AdamID >= 0)
                    Main.npcChatText += Language.GetTextValue("Mods.Redemption.Dialogue.Nurse.Radiation2", Main.npc[AdamID].GivenName);
            }
        }
        public override bool? IsActive(ChatButton chatButton, NPC npc, Player player)
        {
            if (chatButton != ChatButton.Exit && npc.Redemption().HideAllButtons)
                return false;
            if (chatButton == ChatButton.TownNPCHappiness && Main.LocalPlayer.currentShoppingSettings.HappinessReport == string.Empty)
                return false;
            if (chatButton == ChatButton.Shop || chatButton == ChatButton.TownNPCHappiness)
            {
                if (talkActive)
                    return false;
                if ((npc.type == NPCType<Zephos>() || npc.type == NPCType<Daerel>()) && RedeQuest.wayfarerVars[0] < 4)
                    return false;
                if (npc.type == NPCType<ForestNymph_Friendly>() || npc.type == NPCType<Calavia_NPC>())
                    return false;
                if (npc.type == NPCType<Newb>() && RedeBossDowned.downedNebuleus)
                    return false;
                if (npc.ModNPC is TreebarkDryad && RedeBossDowned.downedTreebark)
                    return false;
                if (npc.ModNPC is SmokerDemon && !(Main.masterMode && GetTalkStateLocal(TalkType.SmokerDemon1)))
                    return false;
            }
            if (chatButton != ChatButton.Exit && chatButton is not ReviveButton && npc.IsRedeNPC(ref redeNPC) && redeNPC.HasReviveButton())
                return false;
            return null;
        }
    }
}