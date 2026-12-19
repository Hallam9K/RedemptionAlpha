using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Helpers;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Quest;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.HM;
using Redemption.NPCs.Templar;
using Redemption.Textures;
using Redemption.UI;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion.Skivix
{
    public class Skivix : ModRedeNPC
    {
        public static Asset<Texture2D> brewingAni;
        public static Asset<Texture2D> potAni;
        public static Asset<Texture2D> madAni;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            brewingAni = Request<Texture2D>(Texture + "_Brewing");
            potAni = Request<Texture2D>(Texture + "_Pot");
            madAni = Request<Texture2D>(Texture + "_Mad");
        }
        public override void Unload()
        {
            brewingAni = null;
            potAni = null;
            madAni = null;
        }
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 5;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.TownNPCBestiaryPriority.Add(Type);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 22),
                PortraitPositionYOverride = 0,
                SpriteDirection = -1
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.width = 40;
            NPC.height = 54;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.chaseable = false;

            DialogueBoxStyle = DEMON;
        }
        public override bool HasTalkButton() => NPC.ai[0] != MAD;
        public override bool HasLeftHangingButton(Player player)
        {
            return RedeGlobalButton.talkActive && ConvoType is 0 && (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix0) || !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix1));
        }
        public override HangingButtonParams LeftHangingButton(Player player)
        {
            int count = 2;
            if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix0))
                count--;
            if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix1))
                count--;
            return new(count);
        }
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive && ConvoType is 0;
        public override HangingButtonParams RightHangingButton(Player player) => new(2);
        public override string HasPortrait(Player player) => "Skivix";

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => NPC.ai[1] != 1;
        public override bool CheckActive()
        {
            return false;
        }

        const byte STIRRING = 0, IDLE = 1, CROSSARM = 2, MAD = 3;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Rectangle frame = texture.Frame(2, 4, NPC.frame.X, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (NPC.ai[0] == MAD)
            {
                texture = madAni;
                frame = texture.Frame(1, 5, 0, NPC.frame.Y);
                origin = frame.Size() / 2;
                spriteBatch.Draw(texture.Value, NPC.Center - new Vector2(0, 8) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }

            if (NPC.ai[0] == STIRRING)
            {
                texture = brewingAni;
                frame = texture.Frame(1, 5, 0, NPC.frame.Y);
                origin = frame.Size() / 2;
                spriteBatch.Draw(texture.Value, NPC.Center - new Vector2(0, 8) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            }
            else
            {
                spriteBatch.Draw(texture.Value, NPC.Center - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }

            texture = potAni;
            frame = texture.Frame(2, 5, NPC.ai[0] == STIRRING ? 0 : 1, NPC.frame.Y);
            origin = frame.Size() / 2;
            spriteBatch.Draw(texture.Value, NPC.Center - new Vector2(26, -6) - screenPos, frame, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }
        static bool AwayFromHut;
        static int ConvoType;
        static int SubConvoType;
        static int ConvoChoice;
        static bool WallOfFleshMoment;

        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Demon.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice.WithPitchOffset(.4f);
        private static readonly SoundStyle spiritVoice = CustomSounds.DemonVoice;
        readonly DialogueChain chain = new();

        public override void AI()
        {
            NPC.spriteDirection = -1;
            if (RedeQuest.TemplarsLeft)
                NPC.active = false;

            switch (NPC.ai[0])
            {
                case STIRRING:
                    if (!NPC.Hitbox.Intersects(new((RedeGen.ImpHutPoint.X + 29) * 16, (RedeGen.ImpHutPoint.Y + 61) * 16, 31 * 16, 18 * 16)))
                        AwayFromHut = true;
                    else
                        AwayFromHut = false;

                    Lighting.AddLight(NPC.Center + new Vector2(26, -6), .8f, .4f, .8f);

                    Point lavaPoint = (NPC.Bottom - new Vector2(0, 1)).ToTileCoordinates();
                    Tile lavaTile = Framing.GetTileSafely(lavaPoint);
                    if (lavaTile.LiquidType == LiquidID.Lava && lavaTile.LiquidAmount > 0)
                    {
                        WorldGen.EmptyLiquid(lavaPoint.X, lavaPoint.Y);
                        WorldGen.EmptyLiquid(lavaPoint.X + 5, lavaPoint.Y);
                        WorldGen.EmptyLiquid(lavaPoint.X - 5, lavaPoint.Y);
                    }
                    break;
                case MAD:
                    if (RedeQuest.DemonSpiritLeftFort && RedeQuest.skivixVar <= 15 && !RedeQuest.TemplarsLeft && MiscHelper.IsNpcOnscreen(NPC.Center) && !NPC.AnyNPCs(NPCType<DemonSpirit>()))
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 60, (int)NPC.Center.Y - 50, NPCType<DemonSpirit>());

                    if (RedeQuest.DemonSpiritLeftFort && !RedeQuest.demonSpiritQuest && RedeQuest.skivixVar <= 15)
                    {
                        if (NPC.ai[1] == 1)
                        {
                            int spiritWhoAmI = NPC.FindFirstNPC(NPCType<DemonSpirit>());
                            if (spiritWhoAmI > -1)
                            {
                                NPC spirit = Main.npc[spiritWhoAmI];

                                if (NPC.ai[2]++ == 60 && chain.Dialogue.Count == 0)
                                {
                                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Skivix.0");
                                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.Skivix.1");
                                    string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.Skivix.2");
                                    string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.Skivix.3");
                                    string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.Skivix.4");
                                    string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.Skivix.5");

                                    chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(spirit, s2, Color.Orange, Color.DarkRed, spiritVoice, .05f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(spirit, s4, Color.Orange, Color.DarkRed, spiritVoice, .05f, 1f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s5, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(spirit, s6, Color.Orange, Color.DarkRed, spiritVoice, .05f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if (NPC.ai[2] >= 10000)
                                {
                                    NPC.ai[2] = 0;
                                    NPC.ai[1] = 2;
                                    NPC.netUpdate = true;
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        RedeQuest.skivixVar = 16;
                                        RedeQuest.SyncData();
                                    }
                                }
                                if (NPC.ai[2] >= 60 && !RedeHelper.BossActive())
                                {
                                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Low, 800, 1200, 800);
                                }
                            }
                            else
                            {
                                ChatUI.Remove(chain);
                                chain.Dialogue.Clear();
                                //UISystem.SetInactive<ChatUI>();
                                NPC.ai[1] = 0;
                                NPC.ai[2] = 0;
                                NPC.netUpdate = true;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeQuest.skivixVar = 16;
                                    RedeQuest.SyncData();
                                }
                            }
                            int nearestPlayer = NPC.GetNearestAlivePlayer();
                            if (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) > 2000 * 2000)
                            {
                                ChatUI.Remove(chain);
                                chain.Dialogue.Clear();
                                //UISystem.SetInactive<ChatUI>();
                                NPC.ai[1] = 0;
                                NPC.ai[2] = 0;
                                NPC.netUpdate = true;
                            }
                        }
                        else
                        {
                            int nearestPlayer = NPC.GetNearestAlivePlayer();
                            if (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) < 500 * 500)
                            {
                                if (Main.LocalPlayer.talkNPC == NPC.whoAmI)
                                    Main.CloseNPCChatOrSign();

                                NPC.ai[1] = 1;
                                NPC.ai[2] = 0;
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    break;
            }

            if (!WallOfFleshMoment)
            {
                int wall = NPC.FindFirstNPC(NPCID.WallofFlesh);
                if (wall >= 0 && Main.npc[wall].Center.X > NPC.Center.X - 200 && Main.npc[wall].Center.X < NPC.Center.X + 200)
                {
                    DialogueChain chain = new();
                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.What"), Color.Orange, Color.DarkRed, voice, .01f, 2.5f, .5f, true, bubble: Bubble));
                    ChatUI.Display();
                    ChatUI.Add(chain);

                    WallOfFleshMoment = true;
                }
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
            NPC.ai[2] = 10000;
        }

        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[0] is STIRRING or MAD)
                NPC.frame.X = 0;
            else
                NPC.frame.X = (int)NPC.ai[0] - 1;

            if (++NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y >= 5)
                    NPC.frame.Y = 0;
            }
        }

        public static string savedLine;
        public override string GetChat()
        {
            /*if (Main.npc.Length > 0)
            {
                int _ = 0;
            }  */  
            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            if (ConvoType != 0 && string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (NPC.ai[0] is MAD)
            {
                int priest = NPC.FindFirstNPC(NPCType<TemplarPriest>());
                if (priest >= 0 && NPC.DistanceSQ(Main.npc[priest].Center) <= 1800 * 1800)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.ChatPriest");

                return Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.ChatMad0");
            }
            if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SkivixSpoken))
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SkivixSpoken);
                return Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat0");
            }

            if (RedeQuest.skivixVar == 10)
            {
                if (RedeQuest.skivixVar < 11)
                {
                    RedeQuest.skivixVar = 11;
                    RedeQuest.SyncData();
                }

                Main.LocalPlayer.QuickSpawnItem(NPC.GetSource_GiftOrReward(), ItemID.GuideVoodooDoll);
                Main.npcChatCornerItem = ItemID.GuideVoodooDoll;

                return Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.ChatLetter");
            }

            if (AwayFromHut)
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.ChatAway"), 10);

            string s1 = "";
            if (BasePlayer.HasArmorSet(Mod, player, "Common Guard", true) || BasePlayer.HasArmorSet(Mod, player, "Common Guard", false))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat2");
            else if (BasePlayer.HasArmorSet(Mod, player, "Devilish", true) || BasePlayer.HasArmorSet(Mod, player, "Devilish", false))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat2A");
            else if (BasePlayer.HasArmorSet(Mod, player, "Shinkite", true) || BasePlayer.HasArmorSet(Mod, player, "Shinkite", false))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat2B");
            else if (BasePlayer.HasHelmet(player, ItemType<ErhanHelmet>(), true))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat2C");
            else if (BasePlayer.HasHelmet(player, ItemID.DemonHorns, true) || BasePlayer.HasHelmet(player, ItemID.DevilHorns, true))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat2D");
            else if (BasePlayer.HasArmorSet(Mod, player, "Witch", true))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat2E");
            else if (BasePlayer.HasArmorSet(Mod, player, "Hikarite", true) || BasePlayer.HasArmorSet(Mod, player, "Hikarite", false) || BasePlayer.HasChestplate(player, ItemType<TemplarTabard>(), true))
                s1 = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat2F");

            if (!string.IsNullOrEmpty(s1))
                chat.Add(s1, 2);

            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat1"));
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat3"));
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat4"));
            if (CrossMod.CrossMod.Spooky.Enabled)
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.Chat5"), 1.5);

            return chat;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            TownNPCUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<Skivix_Sitting>()]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Skivix"))
            });
        }
        public sealed class WhoAreYouButton_Skivix : TalkButtonBase
        {
            protected override int YOffset => 0;
            protected override bool LeftSide => true;
            protected override string DialogueType(NPC npc) => "Skivix.1";
            protected override bool VisibleRequirement(NPC npc) => true;
            protected override bool ActiveRequirement(NPC npc) => ConvoType is 0 && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix0);
            protected override int NPCType => NPCType<Skivix>();
            public override bool DisableOnClick => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix0);
            public override Color? SafeOverrideColor => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix0) ? Color.Gray : null;
            public override void OnSafeClick(NPC npc, Player player)
            {
                ConvoType = 1;
            }
            public override void PostClick() => savedLine = Main.npcChatText;
        }
        public sealed class SpecialSomeoneButton_Skivix : TalkButtonBase
        {
            protected override int YOffset => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix0) ? 0 : 1;
            protected override bool LeftSide => true;
            protected override string DialogueType(NPC npc) => "Skivix.2";
            protected override bool VisibleRequirement(NPC npc) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix0);
            protected override bool ActiveRequirement(NPC npc) => ConvoType is 0 && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix1);
            protected override int NPCType => NPCType<Skivix>();
            public override bool DisableOnClick => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix1);
            public override Color? SafeOverrideColor => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix1) ? Color.Gray : null;
            public override void OnSafeClick(NPC npc, Player player)
            {
                ConvoType = 2;
            }
            public override void PostClick() => savedLine = Main.npcChatText;
        }
        public sealed class SignButton_Skivix : TalkButtonBase
        {
            protected override int YOffset => 0;
            protected override bool LeftSide => false;
            protected override string DialogueType(NPC npc) => "Skivix.3";
            protected override bool VisibleRequirement(NPC npc) => true;
            protected override bool ActiveRequirement(NPC npc) => ConvoType is 0;
            public override Color? SafeOverrideColor => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix3) ? Color.Gray : null;
            protected override int NPCType => NPCType<Skivix>();

            public override void OnSafeClick(NPC npc, Player player)
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix3);
            }
        }
        public sealed class HelpButton_Skivix : TalkButtonBase
        {
            protected override int YOffset => 1;
            protected override bool LeftSide => false;
            protected override string DialogueType(NPC npc) => "Skivix.4";
            protected override bool VisibleRequirement(NPC npc) => true;
            protected override bool ActiveRequirement(NPC npc) => ConvoType is 0;
            protected override int NPCType => NPCType<Skivix>();
            public override bool DisableOnClick => RedeQuest.skivixQuest;
            public override Color? SafeOverrideColor => RedeQuest.skivixQuest ? Color.Gray : RedeColor.QuestMarkerColour;
            public override void OnSafeClick(NPC npc, Player player)
            {
                Main.npcChatCornerItem = ItemType<RedHotSpice>();
            }
        }

        public sealed class WhatsUpButton_Skivix : ChatButton // Also Demon Spirit button
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player)
            {
                if (RedeQuest.DemonSpiritLeftFort && RedeQuest.demonSpiritQuest)
                    return Language.GetTextValue("Mods.Redemption.DialogueBox.Skivix.DemonSpirit");
                return Language.GetTextValue("Mods.Redemption.DialogueBox.Skivix.5");
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player)
            {
                if (RedeQuest.DemonSpiritLeftFort && RedeQuest.demonSpiritQuest)
                    return npc.type == NPCType<Skivix>() && npc.ai[0] == MAD;

                return npc.type == NPCType<Skivix>() && npc.ai[0] == MAD && ConvoType is 0 && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix2);
            }
            public override Color? OverrideColor(NPC npc, Player player) => null;

            public override void OnClick(NPC npc, Player player)
            {
                if (RedeQuest.DemonSpiritLeftFort && RedeQuest.demonSpiritQuest)
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.DemonSpirit");
                    return;
                }
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Skivix2))
                    return;

                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.skivixQuest)
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.5Alt");
                else
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.5");

                ConvoType = 5;
                savedLine = Main.npcChatText;
            }
        }

        public sealed class ConvoButton1_Skivix : ChatButton
        {
            public override double Priority => 1.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Skivix." + ConvoType + "A" + SubConvoType);
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Skivix>() && (ConvoType == 5 || RedeGlobalButton.talkActive) && ConvoType != 0 && !Hide();

            private static bool Hide()
            {
                bool hidden = false;
                switch (ConvoType)
                {
                    case 1:
                        if (ConvoChoice != 1)
                            hidden |= SubConvoType is 1 or 2;
                        break;
                    case 2:
                        if (SubConvoType == 1)
                            hidden |= RedeQuest.demonSpiritVar == 0;
                        break;
                    case 5:
                        if (SubConvoType == 2)
                            hidden |= !RedeQuest.skivixQuest;
                        break;
                }
                return hidden;
            }

            public override void OnClick(NPC npc, Player player)
            {
                ConvoChoice = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix." + ConvoType + "A" + SubConvoType);

                switch (ConvoType)
                {
                    case 1:
                        switch (SubConvoType)
                        {
                            case 0:
                                SubConvoType++;
                                break;
                            case 1:
                                SubConvoType++;
                                break;
                            default:
                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix0);
                                SubConvoType = 0;
                                ConvoType = 0;
                                break;
                        }
                        break;
                    case 2:
                        switch (SubConvoType)
                        {
                            case 0:
                                SubConvoType++;
                                break;
                            case 1:
                                SubConvoType++;
                                break;
                            default:
                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix1);
                                SubConvoType = 0;
                                ConvoType = 0;
                                ConvoChoice = 0;

                                Main.npcChatCornerItem = ItemType<DivorceLetter>();
                                player.QuickSpawnItem(npc.GetSource_Loot(), ItemType<DivorceLetter>());
                                break;
                        }
                        break;
                    case 5:
                        switch (SubConvoType)
                        {
                            case 0:
                                if (!RedeQuest.skivixQuest)
                                {
                                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix2);
                                    SubConvoType = 0;
                                    ConvoType = 0;
                                    ConvoChoice = 0;
                                }
                                else
                                {
                                    SubConvoType++;
                                    Main.npcChatText += Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.5X0Extra");
                                }
                                break;
                            default:
                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix2);
                                SubConvoType = 0;
                                ConvoType = 0;
                                ConvoChoice = 0;
                                break;
                        }
                        break;
                }
                savedLine = Main.npcChatText;
            }
        }
        public sealed class ConvoButton2_Skivix : ChatButton
        {
            public override double Priority => 2.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Skivix." + ConvoType + "B" + SubConvoType);
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Skivix>() && (ConvoType == 5 || RedeGlobalButton.talkActive) && ConvoType != 0 && !Hide();

            private static bool Hide()
            {
                bool hidden = false;
                switch (ConvoType)
                {
                    case 1:
                        if (ConvoChoice == 1)
                            hidden |= SubConvoType is 1;
                        hidden |= SubConvoType is 2;
                        break;
                    case 2:
                        if (SubConvoType == 0)
                            hidden |= ConvoChoice is 2;
                        else if (SubConvoType == 1)
                            hidden |= ConvoChoice != 1;
                        else if (SubConvoType == 2)
                            hidden |= ConvoChoice is 3;
                        break;
                    case 5:
                        if (SubConvoType == 2)
                            hidden |= !RedeQuest.skivixQuest;
                        break;
                }
                return hidden;
            }

            public override void OnClick(NPC npc, Player player)
            {
                ConvoChoice = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix." + ConvoType + "B" + SubConvoType);

                switch (ConvoType)
                {
                    case 1:
                        switch (SubConvoType)
                        {
                            case 0:
                                SubConvoType = 0;
                                ConvoType = 0;
                                ConvoChoice = 0;
                                break;
                            case 1:
                                Main.CloseNPCChatOrSign();
                                SubConvoType = 0;
                                ConvoType = 0;
                                ConvoChoice = 0;
                                break;
                        }
                        break;
                    case 2:
                        switch (SubConvoType)
                        {
                            case 0:
                                ConvoChoice = 2;
                                break;
                            case 1:
                                SubConvoType++;
                                break;
                            case 2:
                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix1);

                                SubConvoType = 0;
                                ConvoType = 0;
                                ConvoChoice = 0;
                                break;
                        }
                        break;
                    case 5:
                        switch (SubConvoType)
                        {
                            case 0:
                                if (!RedeQuest.skivixQuest)
                                {
                                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix2);
                                    SubConvoType = 0;
                                    ConvoType = 0;
                                    ConvoChoice = 0;
                                }
                                else
                                {
                                    SubConvoType++;
                                    Main.npcChatText += Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.5X0Extra");
                                }
                                break;
                            default:
                                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix2);
                                SubConvoType = 0;
                                ConvoType = 0;
                                ConvoChoice = 0;
                                break;
                        }
                        break;
                }
                savedLine = Main.npcChatText;
            }
        }
        public sealed class ConvoButton3_Skivix : ChatButton
        {
            public override double Priority => 3.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Skivix." + ConvoType + "C" + SubConvoType);
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Skivix>() && (ConvoType == 5 || RedeGlobalButton.talkActive) && ConvoType != 0 && !Hide();

            private static bool Hide()
            {
                return ConvoType switch
                {
                    1 => SubConvoType != 0,
                    2 => SubConvoType == 2,
                    5 => SubConvoType == 1,
                    _ => false,
                };
            }

            public override void OnClick(NPC npc, Player player)
            {
                ConvoChoice = 3;
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix." + ConvoType + "C" + SubConvoType);

                switch (ConvoType)
                {
                    case 1:
                        SubConvoType++;
                        break;
                    case 2:
                        SubConvoType = 0;
                        ConvoType = 0;
                        ConvoChoice = 0;
                        break;
                    case 5:
                        if (!RedeQuest.skivixQuest)
                        {
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Skivix2);
                            SubConvoType = 0;
                            ConvoType = 0;
                            ConvoChoice = 0;
                        }
                        else
                        {
                            SubConvoType++;
                            Main.npcChatText += Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.5X0Extra");
                        }
                        break;
                }
                savedLine = Main.npcChatText;
            }
        }
        public sealed class QuestButton_Skivix : ChatButton
        {
            public override double Priority => 50.0;
            public override string Text(NPC npc, Player player)
            {
                if (player.HasItem(ItemType<RedHotSpice>()))
                    return Language.GetTextValue("Mods.Redemption.DialogueBox.Offer", Lang.GetItemNameValue(ItemType<RedHotSpice>()));
                return "???";
            }
            public override Color? OverrideColor(NPC npc, Player player)
            {
                return player.HasItem(ItemType<RedHotSpice>()) ? RedeColor.QuestMarkerColour : Color.Gray;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Skivix>() && !RedeQuest.skivixQuest && !RedeGlobalButton.talkActive && npc.ai[0] == STIRRING;
            public override void OnClick(NPC npc, Player player)
            {
                if (!player.HasItem(ItemType<RedHotSpice>()))
                    return;

                SoundEngine.PlaySound(SoundID.Chat);
                player.ConsumeItem(ItemType<RedHotSpice>());

                Main.npcChatCornerItem = ItemType<DeviousStew>();
                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<DeviousStew>());

                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.QuestComplete");

                RedeWorld.Alignment += 0;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.SkivixQuest"), 240, 30, 0, Color.DarkGoldenrod);

                RedeQuest.skivixQuest = true;
                RedeQuest.SyncData();
            }
        }
        public sealed class FireBouquetButton_Skivix : ChatButton
        {
            public override double Priority => 60.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Offer", Lang.GetItemNameValue(ItemType<FireBouquet>()));
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Skivix>() && !RedeGlobalButton.talkActive && player.HasItem(ItemType<FireBouquet>()) && npc.ai[0] == STIRRING;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                SoundEngine.PlaySound(SoundID.Grab);
                player.ConsumeItem(ItemType<DivorceLetter>());
                player.ConsumeItem(ItemType<FireBouquet>());

                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Skivix.BouquetQuest");

                if (RedeQuest.skivixVar < 3)
                {
                    RedeQuest.demonSpiritQuest = true;
                    RedeQuest.skivixVar = 3;
                    RedeQuest.SyncData();
                }
            }
        }
        public sealed class RecallButton_Skivix : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Offer", Lang.GetItemNameValue(ItemID.RecallPotion));
            public override string Description(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Skivix.RecallDescription");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Skivix>() && !RedeGlobalButton.talkActive && AwayFromHut;
            public override Color? OverrideColor(NPC npc, Player player) => player.HasItem(ItemID.RecallPotion) ? null : Color.Gray;

            public override void OnClick(NPC npc, Player player)
            {
                if (!player.HasItem(ItemID.RecallPotion))
                    return;
                SoundEngine.PlaySound(SoundID.MenuTick);
                if (player.ConsumeItem(ItemID.RecallPotion))
                {
                    Main.CloseNPCChatOrSign();

                    SoundEngine.PlaySound(SoundID.Item3, npc.position);
                    for (int i = 0; i < 30; i++)
                        Dust.NewDust(npc.position, npc.width, npc.height, DustID.MagicMirror);

                    Vector2 pos = new(((RedeGen.ImpHutPoint.X + 37) * 16) + 29, ((RedeGen.ImpHutPoint.Y + 74) * 16) + 0);
                    npc.position = pos - npc.Size;
                    npc.netUpdate = true;

                    for (int i = 0; i < 30; i++)
                        Dust.NewDust(npc.position, npc.width, npc.height, DustID.MagicMirror);
                }
            }
        }
    }
}