using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.NPCs.DHN;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Templar;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace Redemption.NPCs.Templar
{
    public class Buck : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 2;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.TownNPCBestiaryPriority.Add(Type);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                SpriteDirection = -1,
                Position = new Vector2(0, 6),
                PortraitPositionYOverride = 6,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.width = 30;
            NPC.height = 50;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.chaseable = false;
            NPC.behindTiles = true;

            DialogueBoxStyle = EPIDOTRA;
        }

        public override bool NeedSaving() => true;
        public bool SawErhanKill;
        public bool SawErhanFight;
        public override void LoadData(TagCompound tag)
        {
            SawErhanKill = tag.GetBool("SawErhanKill");
            SawErhanFight = tag.GetBool("SawErhanFight");
        }
        public override void SaveData(TagCompound tag)
        {
            tag["SawErhanKill"] = SawErhanKill;
            tag["SawErhanFight"] = SawErhanFight;
        }

        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<HolyBible>(), ItemType<HolyBible_Force>()], [ItemType<NoblesHalberd>(), ItemType<AnglonicHalberd>()]], ["Buck.AttuneBible", "Buck.HalberdMend"], ["Buck.UnattuneBible"]);

        public override string HasPortrait(Player player) => "Buck";

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => NPC.ai[2] <= 0 && !SawErhanKill;
        public override bool CheckActive()
        {
            return false;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Rectangle frame = texture.Frame(1, 2, 0, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2 + new Vector2(12 * NPC.spriteDirection, 0);
            var effects = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 pos = new(0, -4);
            if (NPC.ai[0] == 1)
                pos = new(0, 2);
            spriteBatch.Draw(texture.Value, NPC.Center + pos - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }
        static bool AwayFromChapel;
        public static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Epidotra.Value : null;
        public static readonly SoundStyle voice = CustomSounds.Voice;
        public override void AI()
        {
            if (RedeBossDowned.GoldenGateway)
            {
                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.Departed", Lang.GetNPCNameValue(Type));
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 125, 255));
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), new Color(50, 125, 255));

                NPC.active = false;
                return;
            }
            if (SawErhanKill)
            {
                NPC.ai[0] = 1;
                NPC.behindTiles = false;

                if (NPC.ai[1] < 2 && NPC.Sight(Main.LocalPlayer, 800, false, true))
                    NPC.ai[1] = 2;

                if (NPC.ai[1] >= 2)
                {
                    NPC.LookAtEntity(Main.LocalPlayer);

                    if (NPC.ai[1]++ == 5)
                    {
                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Buck.0");

                        DialogueChain chain = new();
                        chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .05f, 2f, 0, false, bubble: Bubble, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (NPC.ai[1] >= 400)
                    {
                        NPC.SetDefaults(NPCType<Buck_DHN>());
                        NPC.ai[0] = 2;
                        NPC.position.Y += 6;
                        NPC.netUpdate = true;
                    }
                }
                return;
            }
            if (NPC.ai[1] == 1)
            {
                NPC.ai[0] = 1;
                if (Main.LocalPlayer.talkNPC != NPC.whoAmI)
                {
                    NPC.SetDefaults(NPCType<Buck_DHN>());
                    NPC.ai[0] = 2;
                    NPC.position.Y += 6;
                    NPC.netUpdate = true;
                }
                return;
            }
            if (!NPC.Hitbox.Intersects(new(RedeGen.TemplarPoint.X * 16, RedeGen.TemplarPoint.Y * 16, 40 * 16, 40 * 16)))
                AwayFromChapel = true;
            else
                AwayFromChapel = false;

            Point npcPoint = NPC.Center.ToTileCoordinates();
            if (NPC.ai[2] <= 0 && (Framing.GetTileSafely(npcPoint.X, npcPoint.Y).TileType == TileID.Benches || Framing.GetTileSafely(npcPoint.X, npcPoint.Y).TileType == TileType<WoodPewTile>()))
                NPC.ai[0] = 0;
            else
            {
                if (NPC.ai[0] != 1)
                {
                    EmoteBubble.NewBubble(EmoteID.EmotionAnger, new WorldUIAnchor(NPC), 120);
                    NPC.ai[0] = 1;
                    NPC.netUpdate = true;
                }
            }
            int erhan = NPC.FindFirstNPC(NPCType<Erhan>());
            if (erhan < 0)
                erhan = NPC.FindFirstNPC(NPCType<ErhanSpirit>());
            if (erhan >= 0 && Main.npc[erhan].active && NPC.Sight(Main.npc[erhan], 800, false, false))
            {
                NPC.ai[2] = 300;
                if (NPC.ai[0] != 1)
                {
                    EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 280);
                    NPC.ai[0] = 1;
                    NPC.netUpdate = true;
                }
                if (Main.npc[erhan].ai[0] > 0 && NPC.ai[0] != 2)
                {
                    SawErhanFight = true;
                    NPC.ai[0] = 2;
                    NPC.netUpdate = true;
                }
            }
            NPC.ai[2]--;

            if (NPC.ai[0] == 0)
            {
                NPC.behindTiles = true;
                NPC.spriteDirection = 1;
            }
            else
            {
                NPC.behindTiles = false;
                NPC.LookAtEntity(Main.LocalPlayer);
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.homeless = false;
                NPC.homeTileX = -1;
                NPC.homeTileY = -1;
                NPC.netUpdate = true;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            if (NPC.type == NPCType<Buck>())
                NPC.ai[1] = 5000;
        }

        public override void PostAI()
        {
            if (!Main.rand.NextBool(60))
                return;
            int sparkle = Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y), NPC.width, NPC.height,
                DustID.SilverCoin, 0, 0, 20);
            Main.dust[sparkle].velocity *= 0;
            Main.dust[sparkle].noGravity = true;
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                NPC.frame.Y = 1;
                return;
            }
            NPC.frame.Y = (int)NPC.ai[0];
        }

        public static int TalkID;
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
            if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BuckSpoken))
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BuckSpoken);
                return Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat0");
            }
            if (player.RedemptionQuest().buckFought && RedeWorld.GetAlignment() < 0)
                return Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat10");

            if (player.HasItem(ItemType<NoblesHalberd>()))
                return Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat12");

            if (player.ZoneTowerNebula || player.ZoneTowerSolar || player.ZoneTowerStardust || player.ZoneTowerVortex)
                return Mod.GetLocalization("Dialogue.Buck.Chat13").Value;

            if (Main.pumpkinMoon)
                return Mod.GetLocalization("Dialogue.Buck.Chat15").Value;
            if (Main.snowMoon)
                return Mod.GetLocalization("Dialogue.Buck.Chat16").Value;
            if (Main.bloodMoon)
                return Mod.GetLocalization("Dialogue.Buck.Chat14").Value;

            WeightedRandom<string> chat = new(Main.rand);

            if (AwayFromChapel)
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat8"), 3);

            string s1 = "";
            if (BasePlayer.HasArmorSet(Mod, player, "Common Guard", true) || BasePlayer.HasArmorSet(Mod, player, "Common Guard", false))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat9");
            else if (BasePlayer.HasArmorSet(Mod, player, "Iron Realm", true) || BasePlayer.HasArmorSet(Mod, player, "Iron Realm", false))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat9A");
            else if (BasePlayer.HasHelmet(player, ItemType<ErhanHelmet>(), true))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat9B");

            if (!string.IsNullOrEmpty(s1))
                chat.Add(s1, 2);

            string s2 = "";
            if (player.ZoneCorrupt || player.ZoneCrimson)
                s2 = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat11");
            else if (player.InModBiome<WastelandPurityBiome>())
                s2 = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat11A");
            else if (player.ZoneHallow)
                s2 = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat11B");

            if (!string.IsNullOrEmpty(s2))
                chat.Add(s2, 2);

            if (Main.dayTime)
            {
                if (Main.time >= 37800 || Main.time <= 10800)
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat3"));

                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat2"));
            }
            else
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat4"));
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat7"));
            }
            if (Main.bloodMoon)
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat5"));
            if (player.townNPCs >= 2f)
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat6"));
            else
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Chat1"));

            return chat;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<Buck_DHN>()], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Buck"))
            });
        }

        #region Buttons
        public sealed class Button0_Buck : HangingButtonBase
        {
            public override int NPCType => NPCType<Buck>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Buck.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Buck0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.Buck.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Buck0);
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_Buck : HangingButtonBase
        {
            public override int NPCType => NPCType<Buck>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => TalkID > 1 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Buck0);

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Buck.B0").Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Buck1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Buck1);
                if (NPC.downedMoonlord)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.Buck.B0C").Value;
                    SaveLine(npc, Main.npcChatText);
                    return;
                }
                if (NPC.downedPlantBoss)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.Buck.B0B").Value;
                    SaveLine(npc, Main.npcChatText);
                    return;
                }
                if (Main.hardMode)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.Buck.B0A").Value;
                    SaveLine(npc, Main.npcChatText);
                    return;
                }
                Main.npcChatText = Mod.GetLocalization("Dialogue.Buck.B0").Value;
                SaveLine(npc, Main.npcChatText);
            }
        }
        public sealed class Button2_Buck : HangingButtonBase
        {
            public override int NPCType => NPCType<Buck>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Buck.C0").Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Buck2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Buck.C0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Buck2);
            }
        }
        public sealed class StatusButton_Buck : ChatButton
        {
            public override double Priority => 4.0;
            public override string Text(NPC npc, Player player)
            {
                string text = Mod.GetLocalization("DialogueBox.Buck.Status").Value;
                if (dialogueLine > 0)
                    text += " (" + Mod.GetLocalization("DialogueBox.Continue").Value + ")";
                return text;
            }

            public override string Description(NPC npc, Player player) => string.Empty;

            private static byte StatusAvailable()
            {
                if (NPC.downedBoss1 && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus0))
                    return 1;
                if (RedeWorld.DayNightCount > 10 && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus1))
                    return 2;
                if ((Main.slimeRain || NPC.downedSlimeKing) && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus2))
                    return 3;
                if (RedeBossDowned.downedErhan && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus3))
                    return 4;
                return 0;
            }

            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Buck>() && !RedeGlobalButton.talkActive && StatusAvailable() > 0;
            public override Color? OverrideColor(NPC npc, Player player) => null;

            static int dialogueLine;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                switch (StatusAvailable())
                {
                    case 1:
                        switch (dialogueLine)
                        {
                            default:
                                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup1A");
                                dialogueLine = 1;
                                break;
                            case 1:
                                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup1B");
                                dialogueLine = 2;
                                break;
                            case 2:
                                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup1C");
                                dialogueLine = 0;
                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus0);
                                break;
                        }
                        break;
                    case 2:
                        switch (dialogueLine)
                        {
                            default:
                                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup2A");
                                dialogueLine = 1;
                                break;
                            case 1:
                                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup2B");
                                dialogueLine = 2;
                                break;
                            case 2:
                                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup2C");
                                dialogueLine = 0;
                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus1);

                                Main.npcChatCornerItem = ItemID.YuumaTheBlueTiger;
                                player.QuickSpawnItem(npc.GetSource_Loot(), ItemID.YuumaTheBlueTiger);

                                break;
                        }
                        break;
                    case 3:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup3A");
                        dialogueLine = 0;
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus2);
                        break;
                    case 4:
                        if (npc.ModNPC is Buck buck && buck.SawErhanFight)
                        {
                            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup4A2");
                            dialogueLine = 0;
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus3);
                        }
                        else
                        {
                            switch (dialogueLine)
                            {
                                default:
                                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup4A");
                                    dialogueLine = 1;
                                    break;
                                case 1:
                                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Checkup4B");
                                    dialogueLine = 0;
                                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BuckStatus3);
                                    break;
                            }
                        }
                        break;
                }
            }
        }
        public sealed class RecallButton_Buck : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Offer", Lang.GetItemNameValue(ItemID.RecallPotion));
            public override string Description(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Buck.RecallDescription");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Buck>() && !RedeGlobalButton.talkActive && AwayFromChapel;
            public override Color? OverrideColor(NPC npc, Player player) => player.HasItem(ItemID.RecallPotion) ? null : Color.Gray;

            public override void OnClick(NPC npc, Player player)
            {
                if (!player.HasItem(ItemID.RecallPotion))
                    return;
                SoundEngine.PlaySound(SoundID.MenuTick);
                if (player.ConsumeItem(ItemID.RecallPotion))
                {
                    Main.CloseNPCChatOrSign();

                    npc.SetDefaults(NPCType<Buck_DHN>());
                    npc.boss = false;
                    npc.position.Y += 6;
                    (npc.ModNPC as DynamicNPC).HideWeapon[1] = true;
                    npc.ai[0] = 3;
                    npc.netUpdate = true;
                }
            }
        }
        public sealed class FightButton_Buck : ChatButton
        {
            public override double Priority => 110.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Fight");
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Buck>() && !RedeGlobalButton.talkActive && (RedeWorld.GetAlignment() < 0 || RedeBossDowned.ErhanSlain || RedeBossDowned.CalaviaSlain);
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextNegative;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (player.RedemptionQuest().buckFought)
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Fight2");
                else
                {
                    player.RedemptionQuest().buckFought = true;
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Buck.Fight");
                }

                npc.Redemption().HideAllButtons = true;
                npc.ai[1] = 1;
                npc.netUpdate = true;
            }
        }
        #endregion
    }
}