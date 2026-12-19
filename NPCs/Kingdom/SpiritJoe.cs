using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity.Dev;
using Redemption.Items.Placeable.Furniture.Misc;
using Redemption.Items.Usable;
using Redemption.NPCs.Bosses.Fool;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Misc;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.NPCs.Kingdom
{
    public class SpiritJoe : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Joe the Bard");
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
            NPC.width = 42;
            NPC.height = 60;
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
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.SpiritJoe").Value)
            });
        }
        public override bool HasTalkButton() => true;
        public override bool HasCruxButton(Player player) => !player.Redemption().usedSpiritBanjo && !player.HasItem(ItemType<SpiritBanjo>());
        public override void CruxButton(Player player)
        {
            if (KingdomArea.joeRep >= 2)
            {
                player.QuickSpawnItem(NPC.GetSource_GiftOrReward(), ItemType<SpiritBanjo>());
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritJoe.CruxDialogue").Value;
                Main.npcChatCornerItem = ItemType<SpiritBanjo>();
                return;
            }
            int offering = player.FindItem(ItemType<DoppelsSword>());
            if (offering >= 0)
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritJoe.OfferCruxDialogue2").Value;
            else
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritJoe.OfferCruxDialogue").Value;
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(2);
        public override string HasPortrait(Player player) => "Spirit";

        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Kingdom.Value : null;
        private static readonly SoundStyle voice = CustomSounds.JoeVoice;
        private static readonly SoundStyle voiceFool = CustomSounds.CuteVoice.WithPitchOffset(-0.8f);
        readonly DialogueChain chain = new();

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        Vector2 swordPos;
        bool lookAtPlayer;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            NPC.LookAtEntity(player);

            NPC.velocity *= 0.94f;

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

            #region Dylith Cutscene
            int foolID = -1;
            foreach (NPC fools in Main.ActiveNPCs)
            {
                if (fools.type == NPCType<FoolBoss_NPC>() && fools.ai[0] == (int)FoolBoss_NPC.Location.Joe)
                {
                    foolID = fools.whoAmI;
                    break;
                }
            }
            if (KingdomArea.joeRep is <= 1 or 3 && foolID >= 0 && Main.npc[foolID].active)
            {
                NPC.ai[0] = 1;

                NPC fool = Main.npc[foolID];
                if (AITimer == 5 && chain.Dialogue.Count == 0)
                {
                    EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(fool), 120);

                    fool.ai[1] = 2;
                    fool.netUpdate = true;

                    string s1 = Mod.GetLocalization("Cutscene.Joe.Dylith0").Value;
                    string s1B = Mod.GetLocalization("Cutscene.Joe.Dylith0B").Value;
                    string s2 = Mod.GetLocalization("Cutscene.Joe.Dylith1").Value;
                    string s3 = Mod.GetLocalization("Cutscene.Joe.Dylith2").Value;
                    string s4 = Mod.GetLocalization("Cutscene.Joe.Dylith3").Value;
                    string s4B = Mod.GetLocalization("Cutscene.Joe.Dylith3B").Value;
                    string s5 = Mod.GetLocalization("Cutscene.Joe.Dylith4").Value;
                    string s6 = Mod.GetLocalization("Cutscene.Joe.Dylith5").Value;
                    string s7 = Mod.GetLocalization("Cutscene.Joe.Dylith6").Value;
                    string s8 = Mod.GetLocalization("Cutscene.Joe.Dylith7").Value;
                    string s9 = Mod.GetLocalization("Cutscene.Joe.Dylith8").Value;
                    string s10 = Mod.GetLocalization("Cutscene.Joe.Dylith9").Value;
                    string s11 = Mod.GetLocalization("Cutscene.Joe.Dylith10").Value;
                    string s12 = Mod.GetLocalization("Cutscene.Joe.Dylith11").Value;

                    if (FoolBoss_NPC.joeHeardAboutDoppel)
                    {
                        chain.Add(new(NPC, s1B, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble));
                    }
                    else
                    {
                        chain.Add(new(NPC, s1, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble));
                    }
                    chain.Add(new(fool, s2, Color.White, Color.Gray, voiceFool, .04f, 2f, 0, false, bubble: Bubble));
                    if (KingdomArea.garethRep >= 3)
                        chain.Add(new(fool, s3, Color.White, Color.Gray, voiceFool, .04f, 2f, 0, false, bubble: Bubble));

                    if (FoolBoss_NPC.joeHeardAboutDoppel)
                    {
                        chain.Add(new(NPC, s4B, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble));
                    }
                    else
                    {
                        chain.Add(new(NPC, s4, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(fool, s5, Color.White, Color.Gray, voiceFool, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(fool, s6, Color.White, Color.Gray, voiceFool, .04f, 2f, 0.5f, true, bubble: Bubble))
                             .Add(new(NPC, s7, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0.5f, true, bubble: Bubble));
                    }
                    chain.Add(new(fool, s8, Color.White, Color.Gray, voiceFool, .04f, 2f, 0, false, bubble: Bubble))
                        .Add(new(NPC, s9, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble))
                        .Add(new(fool, s10, Color.White, Color.Gray, voiceFool, .04f, 2f, 0, false, bubble: Bubble))
                        .Add(new(NPC, s11, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble))
                        .Add(new(fool, s12, Color.White, Color.Gray, voiceFool, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 1));

                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                    chain.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(chain);
                }

                if (AITimer >= 10000)
                {
                    fool.ai[1] = 0;
                    fool.netUpdate = true;

                    byte num = (byte)(KingdomArea.joeRep == 3 ? 4 : 2);
                    if (KingdomArea.joeRep < num && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        KingdomArea.joeRep = num;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }

                    NPC.ai[0] = 0;
                    AITimer = 1;
                    NPC.netUpdate = true;
                }
                if (AITimer >= 5)
                {
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                }
                if (AITimer > 5 && chain.Dialogue.Count == 0)
                {
                    fool.ai[1] = 0;
                    fool.netUpdate = true;

                    ChatUI.Remove(chain);
                    chain.Dialogue.Clear();
					//UISystem.SetInactive<ChatUI>();
					NPC.ai[0] = 0;
                    AITimer = 1;
                    NPC.netUpdate = true;
                }

                NPC.alpha += Main.rand.Next(-10, 11);
                NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
                NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
                return;
            }
            #endregion

            #region Steel Sword Cutscene
            if (KingdomArea.joeRep <= 2 && AITimer % 10 == 0 && NPC.ai[0] == 0 && SteelSwordNearMe())
            {
                EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 120);

                AITimer = 1;
                NPC.ai[0] = 1;
                NPC.netUpdate = true;
            }
            if (NPC.ai[0] == 1)
            {
                if (!lookAtPlayer)
                {
                    if (swordPos != Vector2.Zero && swordPos.RightOf(NPC.Center))
                    {
                        NPC.spriteDirection = 1;
                        NPC.direction = 1;
                    }
                    else
                    {
                        NPC.spriteDirection = -1;
                        NPC.direction = -1;
                    }
                }

                if (AITimer == 5 && chain.Dialogue.Count == 0)
                {
                    string s1 = Mod.GetLocalization("Cutscene.Joe.Sword0").Value;
                    string s2 = Mod.GetLocalization("Cutscene.Joe.Sword1").Value;
                    string s3 = Mod.GetLocalization("Cutscene.Joe.Sword2").Value;
                    string s4 = Mod.GetLocalization("Cutscene.Joe.Sword3").Value;
                    string s5 = Mod.GetLocalization("Cutscene.Joe.Sword4").Value;
                    string s6 = Mod.GetLocalization("Cutscene.Joe.Sword5").Value;

                    chain.Add(new(NPC, s1, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s2, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s3, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s4, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s5, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s6, Color.LightGreen, Color.DarkGreen, voice, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 1));

                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                    chain.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(chain);
                }

                if (swordPos != Vector2.Zero && NPC.DistanceSQ(swordPos) > 100 * 100)
                    NPC.Move(swordPos, 3, 20);

                if (AITimer >= 10000)
                {
                    byte num = (byte)(KingdomArea.joeRep == 2 ? 4 : 3);
                    if (KingdomArea.joeRep < num && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        KingdomArea.joeRep = num;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }

                    NPC.ai[0] = 2;
                    AITimer = 1;
                    NPC.netUpdate = true;
                }
                if (AITimer >= 5)
                {
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                }
                int nearestPlayer = NPC.GetNearestAlivePlayer();
                if ((AITimer > 5 && chain.Dialogue.Count == 0) || (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) > 2000 * 2000))
                {
                    ChatUI.Remove(chain);
                    chain.Dialogue.Clear();
					//UISystem.SetInactive<ChatUI>();
					NPC.ai[0] = 0;
                    AITimer = 1;
                    NPC.netUpdate = true;
                }
            }
            #endregion

            if (KingdomArea.joeRep == 0 && !Main.dedServ)
            {
                if (AITimer == 20)
                {
                    string s1 = Mod.GetLocalization("Cutscene.Joe.0").Value;
                    string s2 = Mod.GetLocalization("Cutscene.Joe.1").Value;
                    string s3 = Mod.GetLocalization("Cutscene.Joe.2").Value;
                    string s4 = Mod.GetLocalization("Cutscene.Joe.3").Value;

                    DialogueChain chain = new();
                    chain.Add(new(NPC, s1, Color.LightGreen, Color.DarkGreen, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s2, Color.LightGreen, Color.DarkGreen, voice, .05f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s3, Color.LightGreen, Color.DarkGreen, voice, .05f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s4, Color.LightGreen, Color.DarkGreen, voice, .05f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                    chain.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(chain);
                }
                if (AITimer >= 20)
                {
                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                }
                if (AITimer >= 2000)
                {
                    if (KingdomArea.joeRep < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        KingdomArea.joeRep = 1;
                        if (Main.netMode != NetmodeID.SinglePlayer)
                            NetMessage.SendData(MessageID.WorldData);
                    }
                }
            }
            NPC.alpha += Main.rand.Next(-10, 11);
            NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
        }

        private bool SteelSwordNearMe()
        {
            for (int x = -50; x <= 50; x++)
            {
                for (int y = -50; y <= 50; y++)
                {
                    Point npcPos = NPC.Center.ToTileCoordinates();
                    Tile tile = Framing.GetTileSafely(npcPos.X + x, npcPos.Y + y);
                    if (tile.TileType == TileType<DoppelsSwordTile>())
                    {
                        swordPos = new Point(npcPos.X + x, npcPos.Y + y).ToWorldCoordinates();
                        return true;
                    }
                }
            }
            return false;
        }

        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    lookAtPlayer = true;
                    break;
                case "b":
                    int foolID = -1;
                    foreach (NPC fools in Main.ActiveNPCs)
                    {
                        if (fools.type == NPCType<FoolBoss_NPC>() && fools.ai[0] == (int)FoolBoss_NPC.Location.Joe)
                        {
                            foolID = fools.whoAmI;
                            break;
                        }
                    }
                    if (foolID >= 0)
                        EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(Main.npc[foolID]), 120);
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 10000;
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 15)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 4 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }

        public static int TalkID;
        public static int CurrentTalk;
        public override bool CanChat()
        {
            return KingdomArea.joeRep != 0 && NPC.ai[0] != 1;
        }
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
            WeightedRandom<string> chat = new();
            if (BasePlayer.HasArmorSet(Mod, player, "Joe's", true) || BasePlayer.HasArmorSet(Mod, player, "Joe's", false))
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat1"), 2);
            if (BasePlayer.HasChestplate(player, ItemType<HallamHoodie>(), true) || BasePlayer.HasLeggings(player, ItemType<HallamLeggings>(), true))
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat2"), 2);
            if (player.HeldItem.type == ItemType<JoesBanjo>())
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat3"));
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat0"));

            if (KingdomArea.joeRep >= 2)
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat4"), 3);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat5"), 3);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat6"), 3);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat7"), 3);
                if (!NPC.AnyNPCs(NPCType<FoolBoss_NPC>()))
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.SpiritJoe.Chat8"), 3);
            }

            return chat;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }

        #region Buttons
        public sealed class Button0_Joe : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritJoe>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritJoe.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritJoe.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_Joe : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritJoe>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => CurrentTalk == 1 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe0);
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritJoe.B0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritJoe.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe1);
            }
        }
        public sealed class Button2_Joe : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritJoe>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => (CurrentTalk == 1 && TalkID == 2) || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe0);
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritJoe.C0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritJoe.C0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe2);
            }
        }
        public sealed class Button3_Joe : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritJoe>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe0);
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritJoe.D" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritJoe.D" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritJoe3);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        #endregion
    }
}