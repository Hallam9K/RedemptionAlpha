using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class SpiritAutomaton : ModRedeNPC
    {
        public ref float AIState => ref NPC.ai[0];
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.width = 30;
            NPC.height = 44;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[2] { GetInstance<RuinedKingdomBiome>().Type, GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = KINGDOM;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.SpiritAutomaton").Value)
            });
        }
        public override bool HasTalkButton() => KingdomArea.spiritAutomatonRep >= 4;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(2);
        public override string HasPortrait(Player player) => "Spirit";

        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Kingdom.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice.WithPitchOffset(-0.4f);
        readonly DialogueChain chain = new();

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];
            NPC.LookAtEntity(player);

            NPC.velocity *= 0.94f;

            NPC.alpha += Main.rand.Next(-10, 11);
            switch (AIState)
            {
                case 1:
                    Rectangle activeZone = new((SoullessArea.Offset.X + 1598) * 16, (SoullessArea.Offset.Y + 305) * 16, 36 * 16, 27 * 16);
                    if (player.active && !player.dead && (player.Hitbox.Intersects(activeZone) || player.DistanceSQ(NPC.Center) <= 100 * 100))
                    {
                        AIState = 2;
                        NPC.netUpdate = true;
                    }

                    NPC.alpha = 255;
                    break;
                case 2:
                    int nearestPlayer = NPC.GetNearestAlivePlayer();

                    if (AITimer++ == 90 && chain.Dialogue.Count == 0)
                    {
                        EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(NPC), 240);

                        string s1 = Mod.GetLocalization("Cutscene.SpiritAutomaton.0").Value;

                        chain.Add(new(NPC, s1, Color.LightBlue, Color.DarkBlue, voice, .03f, 2f, 0, false, bubble: Bubble, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) > 2000 * 2000)
                    {
                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();
						//UISystem.SetInactive<ChatUI>();
						AITimer = 0;
                        AIState = 0;
                        NPC.netUpdate = true;
                    }

                    if (AITimer >= 300 && chain.Dialogue.Count == 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) < 300 * 300)
                    {
                        AITimer = 0;
                        AIState = 3;
                        NPC.netUpdate = true;
                    }
                    NPC.alpha--;
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 80, 255);
                    break;
                case 3:
                    nearestPlayer = NPC.GetNearestAlivePlayer();

                    if (AITimer++ == 10 && chain.Dialogue.Count == 0)
                    {
                        string s2 = Mod.GetLocalization("Cutscene.SpiritAutomaton.1").Value;
                        string s3 = Mod.GetLocalization("Cutscene.SpiritAutomaton.2").Value;
                        string s4 = Mod.GetLocalization("Cutscene.SpiritAutomaton.3").Value;

                        chain.Add(new(NPC, s2, Color.LightBlue, Color.DarkBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s3, Color.LightBlue, Color.DarkBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s4, Color.LightBlue, Color.DarkBlue, voice, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 10 && !RedeHelper.BossActive())
                    {
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                    }
                    if (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) > 2000 * 2000)
                    {
                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();
						//UISystem.SetInactive<ChatUI>();
						AITimer = 0;
                        AIState = 0;
                        NPC.netUpdate = true;
                    }

                    if (AITimer >= 4000 && chain.Dialogue.Count == 0)
                    {
                        if (KingdomArea.spiritAutomatonRep < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            KingdomArea.spiritAutomatonRep = 1;
                            KingdomArea.SyncData();
                        }

                        AITimer = 1;
                        AIState = 0;
                        NPC.netUpdate = true;
                    }
                    NPC.alpha--;
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 80, 255);
                    break;
                default:
                    if (AITimer++ == 0)
                    {
                        NPC.velocity.Y -= 4;
                        for (int i = 0; i < 25; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.Center, 2, 2, DustID.DungeonSpirit, 0f, 0f, 100, default, 2);
                            Main.dust[dustIndex].velocity *= 2f;
                            Main.dust[dustIndex].noGravity = true;
                        }
                        DustHelper.DrawDustImage(NPC.Center, DustID.DungeonSpirit, 0.5f, "Redemption/Effects/DustImages/DeadRingerDust", 2, true, 0);
                    }
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 80, 120);
                    break;
            }
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 10000;
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 4 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }

        public static int TalkID;
        public static int CurrentTalk;
        public override bool CanChat() => AIState == 0;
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

            if (KingdomArea.spiritAutomatonRep <= 1)
                return Mod.GetLocalization("Dialogue.SpiritAutomaton.Chat0").Value;

            return RedeQuest.spiritAutomatonQuest ? Mod.GetLocalization("Dialogue.SpiritAutomaton.Chat0C").Value : Mod.GetLocalization("Dialogue.SpiritAutomaton.Chat0B").Value;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (!RedeQuest.spiritAutomatonQuest)
            {
                Asset<Texture2D> bigFlareAni = CommonTextures.BigFlare;
                spriteBatch.Draw(bigFlareAni.Value, NPC.Center - screenPos, null, NPC.GetAlpha(new Color(195, 231, 231)) * .6f, 0, bigFlareAni.Size() / 2, NPC.scale * NPC.Opacity * .8f, effects, 0);
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }

        #region Buttons
        public class SpiritAutomatonIntroButton1 : ChatButton
        {
            public override double Priority => 1.0;
            public override string Text(NPC npc, Player player)
            {
                return KingdomArea.spiritAutomatonRep switch
                {
                    2 => Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritAutomaton.1"),
                    3 => Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritAutomaton.2"),
                    _ => Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritAutomaton.0"),
                };
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<SpiritAutomaton>() && KingdomArea.spiritAutomatonRep < 4;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                switch (KingdomArea.spiritAutomatonRep)
                {
                    default:
                        EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(npc), 240);
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritAutomaton.Chat1");
                        SaveLine(npc, Main.npcChatText);
                        KingdomArea.spiritAutomatonRep = 2;
                        KingdomArea.SyncData();
                        break;
                    case 2:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritAutomaton.Chat2");
                        SaveLine(npc, Main.npcChatText);
                        KingdomArea.spiritAutomatonRep = 3;
                        KingdomArea.SyncData();
                        break;
                    case 3:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritAutomaton.Chat3");
                        SaveLine(npc, Main.npcChatText);
                        KingdomArea.spiritAutomatonRep = 4;
                        KingdomArea.SyncData();
                        break;
                }
            }
        }
        public sealed class Button0_SpiritAutomaton : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritAutomaton>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritAutomaton.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritAutomaton0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritAutomaton.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritAutomaton0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_SpiritAutomaton : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritAutomaton>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritAutomaton.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritAutomaton1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritAutomaton.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritAutomaton1);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button2_SpiritAutomaton : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritAutomaton>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 3;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritAutomaton.C" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritAutomaton2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 3;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                switch (TalkID)
                {
                    default:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritAutomaton.C" + TalkID).Value;
                        break;
                    case 1:
                        if (KingdomArea.smelteryLit)
                            Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritAutomaton.C1").WithFormatArgs(Mod.GetLocalization("Dialogue.SpiritAutomaton.C1B").Value).Value;
                        else
                            Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritAutomaton.C1").WithFormatArgs(Mod.GetLocalization("Dialogue.SpiritAutomaton.C1A").Value).Value;
                        break;
                }
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritAutomaton2);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button3_SpiritAutomaton : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritAutomaton>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.spiritAutomatonQuest;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 4;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritAutomaton.D" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritAutomaton3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 4;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritAutomaton.D" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritAutomaton3);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class QuestButton_SpiritAutomaton : ChatButton
        {
            public override double Priority => 90.0;
            public static bool clicked;
            public override string Text(NPC npc, Player player)
            {
                if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                    return "???";
                return !clicked || RedeQuest.spiritAutomatonQuest ? Language.GetTextValue("Mods.Redemption.DialogueBox.Crux") : Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritAutomaton.Quest");
            }
            public override string Description(NPC npc, Player player) => player.RedemptionAbility().SpiritwalkerActive ? string.Empty : Language.GetTextValue("Mods.Redemption.DialogueBox.RequestCruxDescription");

            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<SpiritAutomaton>() && KingdomArea.spiritAutomatonRep >= 4 && !RedeGlobalButton.talkActive && !player.HasItem(ItemType<CruxCardTheCoffin>());
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                    return Color.Gray;

                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new((byte)(180 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                    return;

                if (RedeQuest.spiritAutomatonQuest)
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    if (RequestCruxButton.CheckForCard(player))
                    {
                        player.QuickSpawnItem(npc.GetSource_Loot(), ItemType<CruxCardTheCoffin>());
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritAutomaton.CruxDialogue");
                        Main.npcChatCornerItem = ItemType<CruxCardTheCoffin>();
                    }
                    else
                    {
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritAutomaton.NoCruxDialogue");
                        Main.npcChatCornerItem = ItemType<EmptyCruxCard>();
                    }
                    return;
                }

                if (clicked)
                    player.GetModPlayer<PlayerTransition>().ActivateTransition("SoullessSub_AutomatonQuest");
                else
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritAutomaton.Quest");
                    clicked = true;
                }
            }
        }
        public sealed class RepeatMemeoryButton_SpiritAutomaton : ChatButton
        {
            public override double Priority => 95.0;
            public override string Text(NPC npc, Player player)
            {
                return Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritAutomaton.Replay");
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<SpiritAutomaton>() && !RedeGlobalButton.talkActive && RedeQuest.spiritAutomatonQuest && Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new((byte)(180 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                    return;

                player.GetModPlayer<PlayerTransition>().ActivateTransition("SoullessSub_AutomatonQuest");
            }
        }
        #endregion
    }
}