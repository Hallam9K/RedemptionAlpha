using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.NPCs.Bastion.Noza;
using Redemption.Textures;
using Redemption.UI;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion
{
    public class ShadyDemon : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 12;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.width = 42;
            NPC.height = 60;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            DialogueBoxStyle = DEMON;
        }

        public override bool HasTalkButton() => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindlerAccept);
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(2);
        public override string HasPortrait(Player player) => "Swindler";

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => RedeQuest.demonSwindlerSpoken;
        public override bool CheckActive() => false;

        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Demon.Value : null;
        private static readonly SoundStyle voice = CustomSounds.SkeleVoice;

        readonly DialogueChain chain = new();
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            int nearestPlayer = NPC.GetNearestAlivePlayer();
            if (!RedeQuest.demonSwindlerSpoken && !RedeQuest.BastionRaidEvent && !RedeQuest.BastionDefendEvent && NPC.ai[0] == 0 && nearestPlayer >= 0 && Main.player[nearestPlayer].active && NPC.DistanceSQ(Main.player[nearestPlayer].Center) < 100 * 100)
            {
                NPC.ai[0] = 1;
                NPC.netUpdate = true;
            }
            if (NPC.ai[0] == 1)
            {
                if (AITimer++ == 5 && chain.Dialogue.Count == 0)
                {
                    if (RedeWorld.GetAlignment() >= 0)
                    {
                        string s1 = Mod.GetLocalization("Cutscene.ShadyDemon.Good0").Value;
                        string s2 = Mod.GetLocalization("Cutscene.ShadyDemon.Good1").Value;
                        string s3 = Mod.GetLocalization("Cutscene.ShadyDemon.Good2").Value;
                        string s4 = Mod.GetLocalization("Cutscene.ShadyDemon.Good3").Value;
                        string s5 = Mod.GetLocalization("Cutscene.ShadyDemon.Good4").Value;

                        chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s4, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s5, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                    }
                    else
                    {
                        string s1 = Mod.GetLocalization("Cutscene.ShadyDemon.0").Value;
                        string s2 = Mod.GetLocalization("Cutscene.ShadyDemon.1").Value;
                        string s3 = Mod.GetLocalization("Cutscene.ShadyDemon.2").Value;
                        string s4 = Mod.GetLocalization("Cutscene.ShadyDemon.3").Value;
                        string s5 = Mod.GetLocalization("Cutscene.ShadyDemon.4").Value;
                        string s6 = Mod.GetLocalization("Cutscene.ShadyDemon.5").Value;

                        chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s4, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s5, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s6, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                    }
                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                    chain.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(chain);
                }
                if (AITimer >= 10000)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeQuest.demonSwindlerSpoken = true;
                        RedeQuest.SyncData();
                    }

                    NPC.ai[2] = 0;
                    NPC.ai[0] = 2;
                    AITimer = 0;
                    NPC.netUpdate = true;
                }
                if (AITimer >= 5 && !RedeHelper.BossActive())
                {
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                }
                if (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) > 2000 * 2000)
                {
                    ChatUI.Remove(chain);
                    chain.Dialogue.Clear();
                    //UISystem.SetInactive<ChatUI>();
                    NPC.ai[2] = 0;
                    NPC.ai[0] = 0;
                    AITimer = 0;
                    NPC.netUpdate = true;
                }
            }

            NPC host = Main.npc[(int)NPC.ai[3]];
            if (((host == null || !host.active || host.type != NPCType<Noza_Sitting>()) && !NPC.AnyNPCs(NPCType<Noza.Noza>())) || RedeQuest.eymenVar == 13 || RedeQuest.BastionRaidEvent || RedeQuest.BastionDefend)
            {
                NPC.active = false;
            }
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    NPC.ai[2] = 1;
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 10000;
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

            Player player = Main.LocalPlayer;

            if (RedeQuest.TemplarsLeft)
            {
                if (RedeQuest.demonSwindlerSpoken)
                {
                    if (RedeWorld.GetAlignment() >= 0)
                        return Mod.GetLocalization("Dialogue.ShadyDemon.Chat2G").Value;
                    else
                        return Mod.GetLocalization("Dialogue.ShadyDemon.Chat2B").Value;
                }
                else
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeQuest.demonSwindlerSpoken = true;
                        RedeQuest.SyncData();
                    }
                    return Mod.GetLocalization("Dialogue.ShadyDemon.Chat2").Value;
                }
            }
            if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindlerAccept))
                return Mod.GetLocalization("Dialogue.ShadyDemon.Chat1").Value;
            else
                return Mod.GetLocalization("Dialogue.ShadyDemon.Chat0").Value;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.ShadyDemon").Value)
            });
        }

        public override void FindFrame(int frameHeight)
        {
            if (Main.LocalPlayer.talkNPC == NPC.whoAmI || NPC.ai[2] == 1)
            {
                if (NPC.frame.Y < 6 * frameHeight)
                    NPC.frame.Y = 6 * frameHeight;

                if (++NPC.frameCounter >= 10)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 11 * frameHeight)
                        NPC.frame.Y = 6 * frameHeight;
                }
            }
            else
            {
                if (++NPC.frameCounter >= 10)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 5 * frameHeight)
                        NPC.frame.Y = 0;
                }
            }
        }

        #region Buttons
        public sealed class ExchangeButton_ShadyDemon : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindlerAccept) ? Mod.GetLocalization("DialogueBox.Exchange").Value : Mod.GetLocalization("DialogueBox.Noza.Accept").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => (npc.type == NPCType<ShadyDemon>() || (npc.type == NPCType<DemonDealer>() && npc.ai[0] == 6)) && !RedeGlobalButton.talkActive;

            public override void OnClick(NPC npc, Player player)
            {
                if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindlerAccept))
                {
                    SoundEngine.PlaySound(SoundID.Chat);

                    Main.npcChatText = Mod.GetLocalization("Dialogue.ShadyDemon.ChatAccept").Value;

                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindlerAccept);
                    return;
                }
                SoundEngine.PlaySound(SoundID.MenuTick);
                TradeUI.DisplayTradeUI(npc.type);
            }
        }
        public sealed class Button0_ShadyDemon : HangingButtonBase
        {
            public override int NPCType => NPCType<ShadyDemon>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.ShadyDemon.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindler0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.ShadyDemon.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindler0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_ShadyDemon : HangingButtonBase
        {
            public override int NPCType => NPCType<ShadyDemon>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.ShadyDemon.B0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindler1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.ShadyDemon.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindler1);
            }
        }
        public sealed class Button2_ShadyDemon : HangingButtonBase
        {
            public override int NPCType => NPCType<ShadyDemon>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.ShadyDemon.C" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindler2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.ShadyDemon.C" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindler2);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button3_ShadyDemon : HangingButtonBase
        {
            public override int NPCType => NPCType<ShadyDemon>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeper1);
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 3;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.ShadyDemon.D" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindler3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 3;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.ShadyDemon.D" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindler3);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        #endregion
    }
}