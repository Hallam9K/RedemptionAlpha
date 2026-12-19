using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Helpers;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.NPCs.Templar;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion.Balvath
{
    public class ElderBalvath_Gatekeeper : ElderBalvath_DHN
    {
        public override string Texture => "Redemption/NPCs/Bastion/Balvath/ElderBalvath_DHN";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 7;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.UsesNewTargetting[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 500;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
            ElementID.NPCFire[Type] = true;
        }

        public override void SetDefaults()
        {
            OutsideArena = true;
            base.SetDefaults();
            NPC.dontTakeDamage = true;
            DefaultHeadFrame = 2;
            NPC.townNPC = true;
            TownNPCStayingHomeless = true;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;

            DialogueBoxStyle = DEMON;
        }

        private static bool WillLeave() => RedeQuest.balvathGatekeeperVar == 6 || RedeBossDowned.downedEymen;
        private static bool CanTellRaid() => (RedeQuest.eymenVar >= 9 && RedeQuest.eymenVar <= 10) || RedeQuest.nozaVar >= 3;

        public override bool HasTalkButton() => (RedeQuest.balvathGatekeeperVar >= 4 || (RedeQuest.eymenVar == 10 && RedeQuest.balvathGatekeeperVar >= 2)) && RedeQuest.balvathGatekeeperVar < 10;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(1);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Demon.Value : null;
        public static readonly SoundStyle voice = CustomSounds.DemonVoice;
        readonly DialogueChain chain = new();

        public override bool CanChat()
        {
            if (AIState == ActionState.Alert)
                return false;
            if (RedeQuest.balvathGatekeeperVar >= 10)
                return AIState is ActionState.GatekeeperPreFight;
            return RedeQuest.balvathGatekeeperVar > 0 && AIState != ActionState.GatekeeperOpenGate;
        }
        public override bool CheckActive() => WillLeave();

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        public override bool NeedSaving() => !WillLeave();
        public override void LoadData(TagCompound tag)
        {
            HornType = tag.GetShort("HornType");
            BeardType = tag.GetShort("BeardType");
            ClothType = tag.GetShort("ClothType");
            FrontWeaponType = tag.GetInt("FWeapon");
            BackWeaponType = tag.GetInt("BWeapon");
        }

        public override void SaveData(TagCompound tag)
        {
            tag["HornType"] = HornType;
            tag["BeardType"] = BeardType;
            tag["ClothType"] = ClothType;
            tag["FWeapon"] = FrontWeaponType;
            tag["BWeapon"] = BackWeaponType;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<GorbavFigurine>()));
            npcLoot.Add(ItemDropRule.Food(ItemType<DevilCake>(), 150));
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

            switch (RedeQuest.balvathGatekeeperVar)
            {
                case 0 or 1:
                    return Mod.GetLocalization("Dialogue.ElderBalvath.Chat0").Value;
                default:
                    WeightedRandom<string> chat = new(Main.rand);

                    if (RedeQuest.balvathGatekeeperVar is 5 or 6)
                    {
                        chat.Add(Mod.GetLocalization("Dialogue.ElderBalvath.Chat4").Value);
                        chat.Add(Mod.GetLocalization("Dialogue.ElderBalvath.Chat5").Value);
                        chat.Add(Mod.GetLocalization("Dialogue.ElderBalvath.Chat6").Value);
                        chat.Add(Mod.GetLocalization("Dialogue.ElderBalvath.Chat7").Value);
                        return chat;
                    }

                    if (RedeQuest.DemonHireable)
                        return Mod.GetLocalization("Dialogue.ElderBalvath.ChatGateKeeperHiring").Value;

                    chat.Add(Mod.GetLocalization("Dialogue.ElderBalvath.Chat2").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.ElderBalvath.Chat3").Value);
                    chat.Add("...");

                    return chat;
            }
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo) => 0;
        public override void OnKill()
        {
            if (RedeQuest.balvathGatekeeperVar < 11)
            {
                RedeQuest.balvathGatekeeperVar = 11;
                RedeQuest.SyncData();
            }
        }

        bool setSpawn;
        static bool openGate;
        public override bool PreAI()
        {
            if (WillLeave() && (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent))
            {
                Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.GorbavRun"), new Color(50, 125, 255));

                NPC.active = false;
                return false;
            }

            if (!setSpawn)
            {
                NPC.homeTileX = (int)(NPC.position.X / 16);
                NPC.homeTileY = (int)(NPC.position.Y / 16);
                setSpawn = true;
                NPC.netUpdate = true;
            }

            // In case of specific scenario where player gives book and starts raid, realises Gor'bav the GOAT attacks, and leaves and rejoins world to avoid killing him
            if (RedeQuest.balvathGatekeeperVar == 10 && RedeQuest.eymenVar == 10 && RedeQuest.balvathGatekeeperGaveBook)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    RedeQuest.balvathGatekeeperVar = 5;
                    RedeQuest.SyncData();
                }

                DefaultHeadFrame = 2;

                NPC.target = -1;

                NPC.townNPC = true;
                TownNPCStayingHomeless = true;
                AIState = ActionState.Idle;
                AITimer = 0;
                NPC.dontTakeDamage = true;
                NPC.friendly = true;
                NPC.netUpdate = true;
            }
            //

            if (RedeQuest.balvathGatekeeperVar == 7)
            {
                if (RedeQuest.BastionDefendEvent)
                    NPC.friendly = true;
                NPC.townNPC = false;
                NPC.dontTakeDamage = false;
            }
            if (RedeQuest.balvathGatekeeperVar < 10)
            {
                if (!RedeQuest.BastionDefendEvent)
                    NPC.spriteDirection = RedeGen.bastionLeftSide ? 1 : -1;

                if (AIState != ActionState.Idle && AIState != ActionState.GatekeeperIntro && !RedeQuest.BastionDefendEvent)
                {
                    AIState = ActionState.Idle;
                    NPC.netUpdate = true;
                }

                // If Priest is near
                if (TimerRand >= 0 && AIState != ActionState.GatekeeperPreFight)
                {
                    int priest = NPC.FindFirstNPC(NPCType<TemplarPriest>());
                    if (priest >= 0 && Main.npc[priest].active && Main.npc[priest].localAI[0] == 3 && NPC.Sight(Main.npc[priest], NPC.GetVisionRange() / 2, true, true))
                    {
                        EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 60);

                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();
                        //UISystem.SetInactive<ChatUI>();

                        string s1 = Mod.GetLocalization("Cutscene.ElderBalvath.Priest0").Value;

                        chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);

                        AITimer = 5;
                        TimerRand = -1;
                        AIState = ActionState.GatekeeperIntro;
                        NPC.netUpdate = true;

                        Main.npc[priest].ai[2] = 1;
                        Main.npc[priest].netUpdate = true;
                        return base.PreAI();
                    }
                }

                int nearestPlayer = NPC.GetNearestAlivePlayer();
                if (RedeQuest.balvathGatekeeperVar == 0 && AIState != ActionState.GatekeeperIntro && nearestPlayer >= 0 && NPC.Sight(Main.player[nearestPlayer], 500, true, true))
                {
                    AIState = ActionState.GatekeeperIntro;
                    NPC.netUpdate = true;
                }

                if ((openGate || RedeQuest.balvathGatekeeperVar == 3) && !BastionArea.frontGateOpened && AIState != ActionState.GatekeeperOpenGate)
                {
                    if (!RedeHelper.ChatOpen(NPC))
                    {
                        AIState = ActionState.GatekeeperOpenGate;
                        NPC.netUpdate = true;
                    }
                }
            }
            else
            {
                if (RedeQuest.BastionRaidEvent)
                {
                    AITimer = 0;
                    AIState = ActionState.GatekeeperPreFight;
                }
            }
            switch (AIState)
            {
                case ActionState.Idle:
                    if (RedeQuest.BastionDefendEvent)
                    {
                        NPC.friendly = true;
                        NPC.dontTakeDamage = false;
                        SightCheck();
                    }

                    AITimer = 0;

                    // Reset position offscreen if moved
                    if (!NPC.Hitbox.Intersects(new Rectangle(NPC.homeTileX * 16, NPC.homeTileY * 16, 32, 32)))
                    {
                        if (!MiscHelper.IsNpcOnscreen(NPC.Center) && Vector2.Distance(Main.screenPosition + new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), new Vector2(NPC.homeTileX, NPC.homeTileY) * 16) > Main.screenWidth / 2 + 100)
                        {
                            NPC.position = new Vector2(NPC.homeTileX, NPC.homeTileY) * 16;
                        }
                    }

                    if (Main.LocalPlayer.talkNPC == -1 || Main.npc[Main.LocalPlayer.talkNPC].whoAmI != NPC.whoAmI)
                        DefaultHeadFrame = 2;

                    break;
                case ActionState.GatekeeperIntro:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.7f;
                    if (NPC.velocity.X > -0.1f && NPC.velocity.X < 0.1f)
                        NPC.velocity.X = 0f;

                    int nearestPlayer = NPC.GetNearestAlivePlayer();
                    if (nearestPlayer >= 0)
                        NPC.LookAtEntity(Main.player[nearestPlayer]);

                    if (AITimer++ == 4 && chain.Dialogue.Count == 0)
                    {
                        EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 60);

                        string s1 = Mod.GetLocalization("Cutscene.ElderBalvath.0").Value;
                        string s2 = Mod.GetLocalization("Cutscene.ElderBalvath.1").Value;
                        string s3 = Mod.GetLocalization("Cutscene.ElderBalvath.2").Value;

                        chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }

                    if (AITimer >= 4000)
                    {
                        HeadFrame = 0;
                        BodyFrame = 1;
                        LegsFrame = 0;

                        AITimer = 0;
                        if (TimerRand == -1)
                        {
                            if (RedeQuest.balvathGatekeeperVar < 10 && Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.balvathGatekeeperVar = 10;
                                RedeQuest.SyncData();
                            }

                            AIState = ActionState.GatekeeperPreFight;
                        }
                        else
                        {
                            AIState = ActionState.Idle;

                            if (RedeQuest.balvathGatekeeperVar < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.balvathGatekeeperVar = 1;
                                RedeQuest.SyncData();
                            }
                        }

                        NPC.netUpdate = true;
                    }

                    if (!RedeHelper.BossActive())
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.None);
                    break;
                case ActionState.GatekeeperOpenGate:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.7f;
                    if (NPC.velocity.X > -0.1f && NPC.velocity.X < 0.1f)
                        NPC.velocity.X = 0f;

                    if (AITimer++ < 30)
                        NPC.velocity.X = 2 * NPC.spriteDirection;

                    if (AITimer >= 4)
                    {
                        NPC.spriteDirection = RedeGen.bastionLeftSide ? -1 : 1;
                        HeadFrame = 3;
                        BodyFrame = 2;

                        if (AITimer < 8)
                        {
                            NewHeadRotation -= 0.2f * NPC.spriteDirection;
                            NewBodyRotation -= 0.01f * NPC.spriteDirection;
                        }
                    }

                    if (AITimer == 4)
                    {
                        string s1 = Mod.GetLocalization("Cutscene.ElderBalvath.Open0").Value;

                        chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }

                    if (AITimer >= 4000)
                    {
                        NewHeadRotation = 0;
                        NewBodyRotation = 0;
                        HeadFrame = 0;
                        BodyFrame = 1;

                        NPC.velocity.X = RedeGen.bastionLeftSide ? -2 : 2;
                    }
                    if (AITimer >= 4030)
                    {
                        HeadFrame = 0;
                        BodyFrame = 1;
                        LegsFrame = 0;

                        AITimer = 0;
                        AIState = ActionState.Idle;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            BastionArea.frontGateOpened = true;
                            if (RedeQuest.balvathGatekeeperVar < 4)
                                RedeQuest.balvathGatekeeperVar = 4;
                            RedeQuest.SyncData();
                        }

                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.GatekeeperPreFight:
                    if (!RedeHelper.ChatOpen(NPC))
                    {
                        nearestPlayer = NPC.GetNearestAlivePlayer();
                        if (nearestPlayer >= 0 && NPC.Sight(Main.player[nearestPlayer], 1200, false, false, true))
                        {
                            DefaultHeadFrame = 2;

                            NPC.target = nearestPlayer;
                            moveTo = NPC.FindGround(20);

                            AIState = ActionState.Alert;
                            AITimer = 0;
                            NPC.dontTakeDamage = false;
                            NPC.friendly = false;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
            }
            return base.PreAI();
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 4000;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    EmoteBubble.NewBubble(EmoteID.DebuffSilence, new WorldUIAnchor(NPC), 120);
                    HeadFrame = 2;
                    break;
                case "b":
                    EmoteBubble.NewBubble(EmoteID.EmotionAnger, new WorldUIAnchor(NPC), 120);
                    HeadFrame = 3;
                    BodyFrame = 0;
                    LegsFrame = 5;
                    break;
            }
        }

        #region Buttons
        public sealed class Button0_BalvathGatekeeper : HangingButtonBase
        {
            public override int NPCType => NPCType<ElderBalvath_Gatekeeper>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.ElderBalvath.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BalvathGatekeeper0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 4;
                Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BalvathGatekeeper0);
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_BalvathGatekeeper : HangingButtonBase
        {
            public override int NPCType => NPCType<ElderBalvath_Gatekeeper>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => CanTellRaid() && RedeQuest.balvathGatekeeperVar is 5 or 6;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.ElderBalvath.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BalvathGatekeeper1) ? Color.Gray : null;

            public override string Description(NPC npc, Player player)
            {
                if (!RevealRequirements(npc))
                    return Mod.GetLocalization("DialogueBox.ElderBalvath.BDesc").Value;
                return base.Description(npc, player);
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 4;
                Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    if (RedeQuest.balvathGatekeeperVar < 6)
                    {
                        RedeQuest.balvathGatekeeperVar = 6;
                        RedeQuest.SyncData();
                    }

                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BalvathGatekeeper1);
                    TalkID = 0;
                }
            }
        }
        public sealed class OfferButton_BalvathGatekeeper : ChatButton
        {
            public override double Priority => 20.0;
            public override string Text(NPC npc, Player player)
            {
                bool offering = player.HasItem(ItemID.Book) || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BalvathGatekeeper0);
                return offering ? Mod.GetLocalization("DialogueBox.Offer").WithFormatArgs(Lang.GetItemNameValue(ItemID.Book)).Value : "???";
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<ElderBalvath_Gatekeeper>() && !RedeGlobalButton.talkActive && RedeQuest.balvathGatekeeperVar < 5 && (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BalvathGatekeeper0) || RedeWorld.GetAlignment() >= 0);
            public override Color? OverrideColor(NPC npc, Player player) => player.HasItem(ItemID.Book) ? RedeColor.QuestMarkerColour : Color.Gray;

            public override void OnClick(NPC npc, Player player)
            {
                if (!player.HasItem(ItemID.Book))
                    return;

                if (player.ConsumeItem(ItemID.Book))
                {
                    SoundEngine.PlaySound(SoundID.Chat);

                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.OfferBook").Value;
                    SaveLine(npc, Main.npcChatText);

                    RedeQuest.balvathGatekeeperGaveBook = true;
                    if (RedeQuest.balvathGatekeeperVar < 5)
                    {
                        RedeQuest.balvathGatekeeperVar = 5;
                        RedeQuest.SyncData();
                    }
                }
            }
        }
        public sealed class WhatButton_BalvathGatekeeper : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => RedeQuest.balvathGatekeeperVar <= 1 ? Mod.GetLocalization("DialogueBox.What").Value : Mod.GetLocalization("DialogueBox.ElderBalvath.Open").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<ElderBalvath_Gatekeeper>() && (RedeQuest.balvathGatekeeperVar < 3 || (RedeQuest.balvathGatekeeperGaveBook && !BastionArea.frontGateOpened));
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                if (RedeQuest.balvathGatekeeperGaveBook)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.ChatOpen2").Value;

                    openGate = true;
                    if (RedeQuest.balvathGatekeeperVar < 3)
                    {
                        RedeQuest.balvathGatekeeperVar = 3;
                        RedeQuest.SyncData();
                    }
                    return;
                }
                if (RedeQuest.balvathGatekeeperVar <= 1)
                {
                    (npc.ModNPC as ElderBalvath_Gatekeeper).DefaultHeadFrame = 3;
                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.Chat1").Value;

                    if (RedeQuest.balvathGatekeeperVar < 2)
                    {
                        RedeQuest.balvathGatekeeperVar = 2;
                        RedeQuest.SyncData();
                    }
                }
                else
                {
                    (npc.ModNPC as ElderBalvath_Gatekeeper).DefaultHeadFrame = 3;
                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.ChatOpen1").Value;
                }
            }
        }
        public sealed class OfferServiceButton_BalvathGatekeeper : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player) => player.HasItemInAnyInventory(ItemType<Godslayer>()) ? Mod.GetLocalization("DialogueBox.DemonSpirit.Present").Value : Mod.GetLocalization("DialogueBox.DemonSpirit.OfferService").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<ElderBalvath_Gatekeeper>() && !RedeGlobalButton.talkActive && RedeQuest.balvathGatekeeperVar < 3;
            public override Color? OverrideColor(NPC npc, Player player) => (RedeWorld.GetAlignment() >= 0 && RedeQuest.demonSpiritVar < 4) && !player.HasItemInAnyInventory(ItemType<Godslayer>()) ? Color.Gray : null;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if ((RedeWorld.GetAlignment() >= 0 && RedeQuest.demonSpiritVar < 4) && !player.HasItemInAnyInventory(ItemType<Godslayer>()))
                {
                    (npc.ModNPC as ElderBalvath_Gatekeeper).DefaultHeadFrame = 3;
                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.ChatOfferDenied").Value;
                    return;
                }
                (npc.ModNPC as ElderBalvath_Gatekeeper).DefaultHeadFrame = 0;
                if (player.HasItemInAnyInventory(ItemType<Godslayer>()))
                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.ChatOfferGodslayer").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.ChatOfferService").Value;

                if (RedeQuest.balvathGatekeeperVar < 3)
                {
                    RedeQuest.balvathGatekeeperVar = 3;
                    RedeQuest.SyncData();
                }
            }
        }
        public sealed class FightButton_BalvathGatekeeper : ChatButton
        {
            public override double Priority => 110.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Fight").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<ElderBalvath_Gatekeeper>() && !RedeGlobalButton.talkActive && RedeQuest.balvathGatekeeperVar < 5;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextCaution;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                (npc.ModNPC as ElderBalvath_Gatekeeper).DefaultHeadFrame = 3;

                if (RedeQuest.balvathGatekeeperVar < 10)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.Fight").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.ElderBalvath.Fight2").Value;

                if (RedeQuest.balvathGatekeeperVar < 10)
                {
                    RedeQuest.balvathGatekeeperVar = 10;
                    RedeQuest.SyncData();
                }

                npc.Redemption().HideAllButtons = true;
                npc.ai[0] = 5;
                npc.ai[1] = 0;
                npc.netUpdate = true;
            }
        }
        #endregion
    }
}