using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Usable;
using Redemption.NPCs.Kingdom.Alrok;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using static Terraria.Player;

namespace Redemption.NPCs.Kingdom
{
    public class GarethGhost : ModRedeNPC
    {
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
            NPC.width = 34;
            NPC.height = 70;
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
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.GarethGhost").Value)
            });
        }

        public override bool HasCruxButton(Player player) => true;
        public override void CruxButton(Player player)
        {
            Main.npcChatText = Mod.GetLocalization("Dialogue.GarethGhost.OfferCruxDialogue").Value;
        }

        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);
        public override string HasPortrait(Player player) => "Spirit";

        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Kingdom.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice with { Pitch = -1f };
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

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
            if (KingdomArea.garethRep == 0 && !Main.dedServ)
            {
                if (AITimer == 20)
                {
                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Gareth.0");
                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.Gareth.1");
                    string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.Gareth.2");
                    string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.Gareth.3");

                    DialogueChain chain = new();
                    chain.Add(new(NPC, s1, Color.LightSkyBlue, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s2, Color.LightSkyBlue, Color.DarkSlateBlue, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s3, Color.LightSkyBlue, Color.DarkSlateBlue, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s4, Color.LightSkyBlue, Color.DarkSlateBlue, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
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
                    if (KingdomArea.garethRep < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        KingdomArea.garethRep = 1;
                        if (Main.netMode != NetmodeID.SinglePlayer)
                            NetMessage.SendData(MessageID.WorldData);
                    }
                }
            }
            NPC.alpha += Main.rand.Next(-10, 11);
            NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 2000;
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
            return KingdomArea.garethRep != 0;
        }
        public override string GetChat()
        {
            int item = ItemType<BlessingOfAKing>();
            ItemSpaceStatus status = Main.LocalPlayer.ItemSpace(new Item(item));

            if (KingdomArea.garethRep >= 4 && !Main.LocalPlayer.Redemption().usedKingBlessing && !Main.LocalPlayer.HasItemInAnyInventory(ItemType<BlessingOfAKing>()) && Main.LocalPlayer.CanPullItem(new Item(item), status))
                Main.LocalPlayer.QuickSpawnItem(NPC.GetSource_GiftOrReward(), ItemType<BlessingOfAKing>());

            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (TalkID <= 0)
                CurrentTalk = 0;

            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            WeightedRandom<string> chat = new();
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.GarethGhost.Chat0"));
            return chat;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }

        #region Buttons
        public sealed class Button0_Gareth : HangingButtonBase
        {
            public override int NPCType => NPCType<GarethGhost>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk == 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.GarethGhost.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.GarethGhost0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.GarethGhost.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.GarethGhost0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_Gareth : HangingButtonBase
        {
            public override int NPCType => NPCType<GarethGhost>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.GarethGhost.B0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.GarethGhost1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.GarethGhost.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.GarethGhost1);
            }
        }
        public sealed class Button2_Gareth : HangingButtonBase
        {
            public override int NPCType => NPCType<GarethGhost>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk == 1;

            public override string NewText(NPC npc, Player player)
            {
                if (KingdomArea.garethRep == 3)
                    return Mod.GetLocalization("DialogueBox.GarethGhost.C2").Value;
                return Mod.GetLocalization("DialogueBox.GarethGhost.C" + TalkID).Value;
            }
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.GarethGhost2) ? Color.Gray : (KingdomArea.garethRep == 3 ? RedeColor.QuestMarkerColour : null);

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = KingdomArea.garethRep >= 4 ? 1 : 2;
                if (KingdomArea.garethRep == 3)
                {
                    SoundEngine.PlaySound(CustomSounds.RapturousAdvent);
                    Item.NewItem(npc.GetSource_Loot(), (int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, ItemType<BlessingOfAKing>());

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        RedeWorld.Alignment++;

                    if (KingdomArea.garethRep < 4 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        KingdomArea.garethRep = 4;
                        if (Main.netMode != NetmodeID.SinglePlayer)
                            NetMessage.SendData(MessageID.WorldData);
                    }
                    Main.npcChatText = Mod.GetLocalization("Dialogue.GarethGhost.C2").Value;
                    SaveLine(npc, Main.npcChatText);
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.GarethGhost2);
                    return;
                }
                CurrentTalk = 2;
                if (TalkID == 1)
                {
                    if (KingdomArea.garethRep < 3)
                    {
                        if (KingdomArea.garethRep < 2 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            KingdomArea.garethRep = 2;
                            if (Main.netMode != NetmodeID.SinglePlayer)
                                NetMessage.SendData(MessageID.WorldData);
                        }
                    }
                }
                Main.npcChatText = Mod.GetLocalization("Dialogue.GarethGhost.C" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.GarethGhost2);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        #endregion
    }
}