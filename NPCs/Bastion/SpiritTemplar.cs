using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Templar;
using Redemption.Textures;
using Redemption.Tiles.Natural.SpiritCorpses;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion
{
    public class SpiritTemplar : ModRedeNPC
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
            NPC.width = 30;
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
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.SpiritTemplar").Value)
            });
        }

        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Cave.Value : null;
        private static readonly SoundStyle voice = CustomSounds.JoeVoice;

        private Vector2 gatewayPos = (RedeGen.GoldenGatewayPoint + new Point16(75, 28)).ToWorldCoordinates();
        private bool NearGateway() => NPC.DistanceSQ(gatewayPos) < 900 * 900;
        public static bool request;

        public override bool HasTalkButton() => RedeQuest.eymenVar >= 7;
        public override bool HasCruxButton(Player player) => RedeQuest.eymenVar >= 7 && !player.HasItem(ItemType<CruxCardTemplar>());
        public override string CruxButtonText(Player player)
        {
            if (request && !NearGateway() && !RedeQuest.spiritTemplarQuest)
                return Mod.GetLocalization("DialogueBox.AcceptTask").Value;
            return base.CruxButtonText(player);
        }
        public override void CruxButton(Player player)
        {
            if (RedeQuest.spiritTemplarQuest)
            {
                RequestCruxButton.RequestCrux(NPC, player, ItemType<CruxCardTemplar>(), "SpiritTemplar.NoCruxDialogue2", "SpiritTemplar.CruxDialogue2");
                return;
            }
            if (NearGateway())
            {
                if (RequestCruxButton.CheckForCard(player))
                {
                    player.QuickSpawnItem(NPC.GetSource_Loot(), ItemType<CruxCardTemplar>());
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritTemplar.CruxDialogue");
                    Main.npcChatCornerItem = ItemType<CruxCardTemplar>();

                    NPC.ai[0] = 4;
                    NPC.netUpdate = true;
                }
                else
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritTemplar.NoCruxDialogue");
                    Main.npcChatCornerItem = ItemType<EmptyCruxCard>();
                }
                return;
            }
            Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritTemplar.OfferCruxDialogue").Value;
            if (request)
            {
                Point npcPos = NPC.Center.ToTileCoordinates();
                for (int x = -40; x <= 40; x++)
                {
                    for (int y = -40; y <= 40; y++)
                    {
                        int type = Framing.GetTileSafely(npcPos.X + x, npcPos.Y + y).TileType;
                        if (type == TileType<TemplarRemainsTile_Soulful>())
                            WorldGen.KillTile(npcPos.X + x, npcPos.Y + y);
                    }
                }
            }
            request = true;
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(1);

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<Spellsong>(), ItemType<Spellsong_Spirit>()]]);

        public override string HasPortrait(Player player) => "Spirit";

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            NPC.LookAtEntity(player);

            NPC.velocity *= 0.94f;
            NPC.rotation = NPC.velocity.X * 0.05f;

            switch (NPC.ai[0])
            {
                case 3:
                    int priest = NPC.FindFirstNPC(NPCType<TemplarPriest>());
                    if (priest >= 0 && Main.npc[priest].active && Main.npc[priest].DistanceSQ(NPC.Center) < 2000 * 2000)
                        NPC.LookAtEntity(Main.npc[priest]);
                    else
                        NPC.ai[0] = 0;
                    break;
                // Into gateway epic fail
                case 4:
                    int gateway = NPC.FindFirstNPC(NPCType<GoldenPortal>());
                    if (gateway >= 0 && Main.npc[gateway].active && !RedeHelper.ChatOpen(NPC))
                    {
                        NPC.LookAtEntity(Main.npc[gateway]);
                        if (NPC.DistanceSQ(Main.npc[gateway].Center) < 40 * 40)
                        {
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.spiritTemplarQuest = true;
                                RedeQuest.SyncData();
                            }

                            SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, NPC.position);
                            NPC.velocity = NPC.Center.DirectionFrom(Main.npc[gateway].Center) * 20;

                            AITimer = 1;
                            NPC.ai[0] = 5;
                            NPC.netUpdate = true;
                        }
                        else
                            NPC.Move(Main.npc[gateway].Center, 3, 20);
                    }
                    NPC.alpha += Main.rand.Next(-10, 11);
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
                    NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
                    return;
                case 5:
                    gateway = NPC.FindFirstNPC(NPCType<GoldenPortal>());
                    if (gateway >= 0 && Main.npc[gateway].active)
                        NPC.LookAtEntity(Main.npc[gateway]);

                    if (AITimer == 60)
                    {
                        DialogueChain chain = new();
                        chain.Add(new(NPC, Mod.GetLocalization("Cutscene.SpiritTemplar.0").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.SpiritTemplar.1").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.SpiritTemplar.2").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.SpiritTemplar.3").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.SpiritTemplar.4").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.SpiritTemplar.5").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.SpiritTemplar.6").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.SpiritTemplar.7").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 5000)
                    {
                        AITimer = 1;
                        NPC.ai[0] = 6;
                        NPC.netUpdate = true;
                    }

                    NPC.velocity *= .98f;
                    break;
                case 6:
                    gateway = NPC.FindFirstNPC(NPCType<GoldenPortal>());
                    NPC.Move(Main.npc[gateway].Center, 3, 20, reverse: true);
                    if (AITimer++ >= 120)
                    {
                        AITimer = 1;
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                // Adios
                case 2:
                    NPC.velocity.Y += .1f;
                    NPC.alpha += 4;
                    if (NPC.alpha >= 255)
                        NPC.active = false;

                    return;
                case 1:
                    if (!RedeHelper.ChatOpen(NPC))
                    {
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
            }

            if (AITimer++ == 0)
            {
                NPC.velocity.Y -= 3;

                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center, 2, 2, DustID.DungeonSpirit, 0f, 0f, 100, default, 2);
                    Main.dust[dustIndex].velocity *= 2f;
                    Main.dust[dustIndex].noGravity = true;
                }
                DustHelper.DrawDustImage(NPC.Center, DustID.DungeonSpirit, 0.5f, "Redemption/Effects/DustImages/DeadRingerDust", 2, true, 0);
            }
            NPC.alpha += Main.rand.Next(-10, 11);
            NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 5000;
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
        public override bool CanChat() => NPC.ai[0] < 2;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            if (NearGateway() && !RedeQuest.spiritTemplarQuest)
                return Mod.GetLocalization("Dialogue.SpiritTemplar.Chat2").Value;

            if (RedeQuest.eymenVar >= 7)
            {
                if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarSpiritSpoken))
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarSpiritSpoken);
                    return Mod.GetLocalization("Dialogue.SpiritTemplar.Chat0").Value;
                }

                if (BasePlayer.HasArmorSet(Mod, player, "Hikarite", true) || BasePlayer.HasArmorSet(Mod, player, "Hikarite", false) || BasePlayer.HasChestplate(player, ItemType<TemplarTabard>(), true))
                    chat.Add(Mod.GetLocalization("Dialogue.SpiritTemplar.Chat4").Value);

                if (player.HeldItem.type == ItemType<BlindJustice>())
                    chat.Add(Mod.GetLocalization("Dialogue.SpiritTemplar.Chat5").Value, 3);

                if (RedeQuest.spiritTemplarQuest)
                    chat.Add(Mod.GetLocalization("Dialogue.SpiritTemplar.Chat3").Value);
                else
                    chat.Add(Mod.GetLocalization("Dialogue.SpiritTemplar.Chat1").Value);

                return chat;
            }
            else
            {
                NPC.ai[0] = 1;
                NPC.netUpdate = true;
                return Mod.GetLocalization("Dialogue.SpiritTemplar.Chat0B").Value;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }

        public sealed class Button0_SpiritTemplar : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritTemplar>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritTemplar.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritTemplar0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritTemplar.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritTemplar0);
                    TalkID = 0;
                }
            }
        }
    }
}