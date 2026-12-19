using JetBrains.Annotations;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Usable.Potions;
using Redemption.UI.Dialect;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class RyoganTimeshifter_Sitting : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 16;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.width = 40;
            NPC.height = 56;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.direction = 1;
            NPC.spriteDirection = NPC.direction;

            DialogueBoxStyle = KINGDOM;
        }

        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(2);

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;

        public override bool CheckActive() => false;

        public override void AI()
        {
            if (RedeBossDowned.foolDeath >= 7)
                NPC.active = false;
        }

        public static int TalkID;
        public static int CurrentTalk;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (TalkID <= 0)
                CurrentTalk = 0;

            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter0) && DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter1) && DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter2) && DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter3))
                return Mod.GetLocalization("Dialogue.RyoganTimeshifter.Chat1").Value;

            if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TimeshifterSpoken))
            {
                Main.LocalPlayer.QuickSpawnItem(NPC.GetSource_GiftOrReward(), ItemType<GoldLeafTea>());
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TimeshifterSpoken);
            }
            return Mod.GetLocalization("Dialogue.RyoganTimeshifter.Chat0").Value;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.direction = 1;
            NPC.spriteDirection = NPC.direction;
            if (++NPC.frameCounter >= 10)
            {
                if (NPC.frame.Y <= 4 * frameHeight)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 4 * frameHeight)
                    {
                        NPC.frame.Y = 0;
                        if (Main.rand.NextBool(10))
                            NPC.frame.Y = 5 * frameHeight;
                    }
                }
                else
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 12 * frameHeight)
                    {
                        NPC.frame.Y = 0;
                    }
                }
            }
        }
        #region Buttons
        public sealed class Button0_Timeshifter : HangingButtonBase
        {
            public override int NPCType => NPCType<RyoganTimeshifter_Sitting>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.RyoganTimeshifter.A0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.RyoganTimeshifter.A0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter0);
            }
        }
        public sealed class Button1_Timeshifter : HangingButtonBase
        {
            public override int NPCType => NPCType<RyoganTimeshifter_Sitting>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk == 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.RyoganTimeshifter.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.RyoganTimeshifter.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter1);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button2_Timeshifter : HangingButtonBase
        {
            public override int NPCType => NPCType<RyoganTimeshifter_Sitting>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk == 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.RyoganTimeshifter.C" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                if (TalkID == 1 && !player.RedemptionPlayerBuff().ChickenForm)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.RyoganTimeshifter.C1Start").Value;
                    Main.npcChatText += Mod.GetLocalization("Dialogue.RyoganTimeshifter.C1").Value;
                }
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.RyoganTimeshifter.C" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter2);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button3_Timeshifter : HangingButtonBase
        {
            public override int NPCType => NPCType<RyoganTimeshifter_Sitting>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeBossDowned.downedFool;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.RyoganTimeshifter.D0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.RyoganTimeshifter.D0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Timeshifter3);
            }
        }
        #endregion
    }
}