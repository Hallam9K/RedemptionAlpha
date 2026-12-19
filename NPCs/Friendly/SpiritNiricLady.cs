using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Quest;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.Textures;
using Redemption.Tiles.Natural.SpiritCorpses;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Friendly
{
    public class SpiritNiricLady : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Old Spirit Lady");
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
            NPC.width = 44;
            NPC.height = 48;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = CAVERN;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundSnow,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.SpiritNiricLady").Value)
            });
        }

        public override bool HasTalkButton() => true;
        public override bool HasCruxButton(Player player) => !player.HasItem(ItemType<CruxCardGladestone>());
        public override string CruxButtonText(Player player)
        {
            bool offering = player.HasItem(ItemID.Diamond);
            return request && offering ? Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritNiricLady.Offer") : Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override void CruxButton(Player player)
        {
            RequestCruxButton.RequestCrux(NPC, player, ItemType<CruxCardGladestone>(), "SpiritNiricLady.NoCruxDialogue", "SpiritNiricLady.CruxDialogue", "SpiritNiricLady.OfferCruxDialogue", ref request, ItemID.Diamond, 6);
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<CantripStaff>(), ItemType<CantripStaff_Cold>()]]);

        public override string HasPortrait(Player player) => "Spirit";

        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Cave.Value : null;
        private static Texture2D Bubble2 => !Main.dedServ ? CommonTextures.TextBubble_Kingdom.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice with { Pitch = 0.5f };
        private NPC ryogan;
        readonly DialogueChain chain = new();

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void AI()
        {
            if (RedeQuest.spiritLadyVar >= 8)
                NPC.active = false;

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            NPC.velocity *= 0.94f;

            if (AITimer == 0)
            {
                NPC.velocity.Y -= 4;

                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center, 2, 2, DustID.DungeonSpirit, 0f, 0f, 100, default, 2);
                    Main.dust[dustIndex].velocity *= 2f;
                    Main.dust[dustIndex].noGravity = true;
                }
                DustHelper.DrawDustImage(NPC.Center, DustID.DungeonSpirit, 0.5f, "Redemption/Effects/DustImages/DeadRingerDust", 2, true, 0);
                AITimer = 1;
            }
            NPC.alpha += Main.rand.Next(-10, 11);
            NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 80, 120);

            if (RedeQuest.spiritLadyVar is 6 && SubworldSystem.IsActive<SoullessSub>() && player.InModBiome<RuinedKingdomBiome>() && !KingdomArea.PlayerInMines(player) && (Main.LocalPlayer.ZoneOverworldHeight || Main.LocalPlayer.ZoneSkyHeight))
            {
                if (RedeQuest.spiritLadyVar < 7 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    RedeQuest.spiritLadyVar = 7;
                    RedeQuest.SyncData();
                }
            }
            if (RedeQuest.spiritLadyVar is 7)
            {
                switch (NPC.ai[0])
                {
                    default:
                        int spiritWhoAmI = NPC.FindFirstNPC(NPCType<SpiritRyoganLady>());
                        if (spiritWhoAmI > -1 && Main.npc[spiritWhoAmI].active)
                        {
                            ryogan = Main.npc[spiritWhoAmI];
                            ryogan.velocity.Y -= 4;
                            NPC.ai[0] = 1;
                            NPC.netUpdate = true;
                        }
                        else
                        {
                            Point pos = NPC.Center.ToPoint() + new Point(-200, 0);
                            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<SpiritRyoganLady>());
                        }
                        break;
                    case 1:
                        if (ryogan != null && ryogan.active && ryogan.ModNPC is SpiritRyoganLady)
                        {
                            bool far = ryogan.DistanceSQ(NPC.Center) > 800 * 800;
                            if (ryogan.DistanceSQ(NPC.Center) > 200 * 200)
                                ryogan.Move(NPC.Center, far ? 30 : 4);

                            if (!far)
                                AITimer++;

                            ryogan.LookAtEntity(NPC);
                            NPC.LookAtEntity(ryogan);

                            if (AITimer == 60 && chain.Dialogue.Count == 0)
                            {
                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.OldSpiritLady.1");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.OldSpiritLady.2");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.OldSpiritLady.3");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.OldSpiritLady.4");
                                string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.OldSpiritLady.5");

                                chain.Add(new(ryogan, s1, Color.LightBlue, Color.DarkBlue, voice, .07f, 2f, 0, false, bubble: Bubble2))
                                     .Add(new(ryogan, s2, Color.LightBlue, Color.DarkBlue, voice, .07f, 2f, 0, false, bubble: Bubble2))
                                     .Add(new(NPC, s3, Color.LightBlue, Color.DarkBlue, voice, .07f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.LightBlue, Color.DarkBlue, voice, .07f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(ryogan, s5, Color.LightBlue, Color.DarkBlue, voice, .07f, 2f, 1f, true, bubble: Bubble2, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 10000)
                            {
                                flarePos = NPC.Center;
                                AITimer = 1;
                                NPC.ai[0] = 2;
                                NPC.netUpdate = true;
                            }
                            if (AITimer >= 60)
                                ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Low, 800, 1200, 800);
                        }
                        else
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();
							//UISystem.SetInactive<ChatUI>();
							NPC.ai[0] = 0;
                            AITimer = 1;
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.spiritLadyVar = 6;
                                RedeQuest.SyncData();
                            }
                        }
                        break;
                    case 2:
                        if (ryogan != null && ryogan.active && ryogan.ModNPC is SpiritRyoganLady)
                        {
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Low, 800, 1200, 800);

                            flarePos = RedeHelper.CenterPoint(NPC.Center, ryogan.Center);
                            ryogan.Move(NPC.Center, 2, 40);
                            NPC.Move(ryogan.Center, 2, 40);
                            if (ryogan.Hitbox.Intersects(NPC.Hitbox))
                            {
                                flareAmt += .02f;
                            }
                            if (flareAmt >= 1)
                            {
                                SoundEngine.PlaySound(CustomSounds.RapturousAdvent);
                                Item.NewItem(NPC.GetSource_Loot(), (int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height, ItemType<BlessingOfTheDepths>());

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.NewLocation with { Pitch = .3f }, NPC.position);

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    RedeWorld.Alignment++;

                                RedeDraw.SpawnExplosion(flarePos, Color.LightBlue, tex: "Redemption/Textures/BigFlare", scale: 1.2f, shakeAmount: 0, noDust: true);
                                RedeDraw.SpawnExplosion(flarePos, Color.White, tex: "Redemption/Textures/BigFlare", scale: 1f, shakeAmount: 0, noDust: true);

                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady0, true);
                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady1, true);
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeQuest.spiritLadyVar = 8;
                                    RedeQuest.SyncData();
                                }
                                ryogan.active = false;
                                NPC.active = false;
                            }
                        }
                        else
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.NewLocation with { Pitch = .3f }, NPC.position);

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                RedeWorld.Alignment++;

                            RedeDraw.SpawnExplosion(flarePos, Color.LightBlue, tex: "Redemption/Textures/BigFlare", scale: 1.2f, shakeAmount: 0, noDust: true);
                            RedeDraw.SpawnExplosion(flarePos, Color.White, tex: "Redemption/Textures/BigFlare", scale: 1f, shakeAmount: 0, noDust: true);

                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady0, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady1, true);
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.spiritLadyVar = 8;
                                RedeQuest.SyncData();
                            }
                            NPC.active = false;
                        }
                        break;
                }
                NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 10;
            }
            else
            {
                NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
                NPC.LookAtEntity(player);
            }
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
        public static bool request;
        public static int TalkID;
        public static int CurrentTalk;

        public override bool CanChat() => RedeQuest.spiritLadyVar != 7;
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

            if (RedeQuest.spiritLadyVar < 1 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                RedeQuest.spiritLadyVar = 1;
                RedeQuest.SyncData();
            }
            return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritNiricLady.Dialogue");
        }
        private float flareAmt;
        private Vector2 flarePos;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (RedeQuest.spiritLadyVar < 8)
            {
                Asset<Texture2D> bigFlareAni = CommonTextures.BigFlare;
                spriteBatch.Draw(bigFlareAni.Value, NPC.Center - screenPos, null, NPC.GetAlpha(new Color(195, 231, 231)) * .6f, 0, bigFlareAni.Size() / 2, NPC.scale * NPC.Opacity * .8f, effects, 0);
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);

            if (flareAmt > 0)
            {
                spriteBatch.Draw(CommonTextures.BigFlare.Value, flarePos - screenPos, null, NPC.GetAlpha(Color.LightBlue with { A = 0 }) * flareAmt, NPC.rotation, CommonTextures.BigFlare.Size() / 2, NPC.scale * flareAmt, 0, 0f);
            }
            return false;
        }
        public sealed class Button0_SpiritNiricLady : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritNiricLady>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritNiricLady.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritNiricLady0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 4;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritNiricLady.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritNiricLady0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_SpiritNiricLady : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritNiricLady>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritNiricLady.B0").Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritNiricLady1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritNiricLady.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritNiricLady1);
            }
        }
        public sealed class Button2_SpiritNiricLady : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritNiricLady>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => (RedeBossDowned.downedAutomaton || RedeBossDowned.downedFool) && DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritNiricLady1);
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritNiricLady.C" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritNiricLady2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritNiricLady.C" + TalkID).Value;
                if (RedeBossDowned.downedFool)
                {
                    TalkID++;
                    if (TalkID >= maxLines)
                    {
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritNiricLady2);
                        CurrentTalk = 0;
                        TalkID = 0;
                    }
                }
                else
                    CurrentTalk = 0;
                SaveLine(npc, Main.npcChatText);
            }
        }
        public sealed class BaubleButton_SpiritNiricLady : ChatButton
        {
            public override double Priority => 20.0;
            public override string Text(NPC npc, Player player)
            {
                if (RedeQuest.spiritLadyVar is 3 && !player.HasItemInAnyInventory(ItemType<EmptyBauble>()))
                    return "???";

                return RedeQuest.spiritLadyVar switch
                {
                    3 => Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritNiricLady.7A"),
                    4 => Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritNiricLady.7B"),
                    5 => Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritNiricLady.7C"),
                    _ => "???",
                };
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<SpiritNiricLady>() && !RedeGlobalButton.talkActive && RedeQuest.spiritLadyVar <= 5;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (RedeQuest.spiritLadyVar is 3 && !player.HasItemInAnyInventory(ItemType<EmptyBauble>()))
                    return Color.Gray;

                return RedeQuest.spiritLadyVar < 3 ? Color.Gray : RedeColor.QuestMarkerColour;
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (RedeQuest.spiritLadyVar is 3 && !player.HasItemInAnyInventory(ItemType<EmptyBauble>()))
                    return;
                if (RedeQuest.spiritLadyVar < 3)
                    return;
                SoundEngine.PlaySound(SoundID.Chat);
                switch (RedeQuest.spiritLadyVar)
                {
                    default:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritNiricLady.ChatBauble");
                        if (RedeQuest.spiritLadyVar < 4)
                        {
                            RedeQuest.spiritLadyVar = 4;
                            RedeQuest.SyncData();
                        }
                        break;
                    case 4:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritNiricLady.ChatBauble2");
                        if (RedeQuest.spiritLadyVar < 5)
                        {
                            RedeQuest.spiritLadyVar = 5;
                            RedeQuest.SyncData();
                        }
                        break;
                    case 5:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritNiricLady.ChatBauble3");

                        if (RedeQuest.spiritLadyVar < 6)
                        {
                            RedeQuest.spiritLadyVar = 6;
                            RedeQuest.SyncData();
                        }

                        Point npcPos = npc.Center.ToTileCoordinates();
                        for (int x = -40; x <= 40; x++)
                        {
                            for (int y = -40; y <= 40; y++)
                            {
                                int type = Framing.GetTileSafely(npcPos.X + x, npcPos.Y + y).TileType;
                                if (type == TileType<NiricAutomatonRemainsTile>())
                                    WorldGen.KillTile(npcPos.X + x, npcPos.Y + y);
                            }
                        }
                        break;
                }
            }
        }
    }
}