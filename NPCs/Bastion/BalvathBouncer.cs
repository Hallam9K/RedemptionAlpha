using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Helpers;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Quest;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Bastion.Skivix;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.NPCs.Templar;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Templar;
using Redemption.UI;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using static Redemption.NPCs.DHN.NPCWeaponManager;

namespace Redemption.NPCs.Bastion
{
    public class BalvathBouncer : DynamicNPC
    {
        public enum ActionState
        {
            Idle,
            NozaCutscene = 10,
            Quest,
            QuestRawr,
            QuestEnd,
            Recall,
            Alert,
            Punch,
            KnockedDown,
            EymenVictim = 21
        }
        private static bool IsQuestState(float ai) => ai is (int)ActionState.Quest or (int)ActionState.QuestRawr or (int)ActionState.Recall or (int)ActionState.QuestEnd;
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float BouncerType => ref NPC.ai[2];
        public ref float TimerRand => ref NPC.localAI[0];

        public float[] oldRot = new float[6];
        public Vector2[] oldPos = new Vector2[6];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 16;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 500;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 32),
                PortraitPositionYOverride = 0,
                Velocity = 1
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
            ElementID.NPCFire[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.width = 50;
            NPC.height = 78;
            NPC.damage = 160;
            NPC.defense = 140;
            NPC.lifeMax = 30000;
            NPC.knockBackResist = 0.2f;
            NPC.npcSlots = 0;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.lavaImmune = true;
            Banner = NPC.type;
            BannerItem = ItemType<BalvathBanner>();
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            DialogueBoxStyle = DEMON;

            NPC.Redemption().visionRange = 1400;

            SetFrameCounts(14, 0, 3, 3);
            SetOrigins(new(-4, 4), new(0, 16), new(0, -16), new(-1, -21));

            AddWeaponToBackHand(CreateWeapon(WeaponType<Empty_DNW>(), true), new(4, 30));
            AddWeaponToFrontHand(CreateWeapon(WeaponType<Empty_DNW>(), true), new(4, 30));

            tailChain = new BalvathTailPhys();
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Demon.Value : null;
        public static readonly SoundStyle voice = CustomSounds.DemonVoice;
        private static readonly SoundStyle nozaVoice = CustomSounds.Voice.WithPitchOffset(.3f);

        public override bool HasTalkButton()
        {
            return BouncerType switch
            {
                0 => RedeQuest.BastionAccess && RedeQuest.nozaVar > 2,
                3 => RedeQuest.BastionAccess && RedeQuest.demonSwindlerSpoken,
                _ => false,
            };
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player)
        {
            return BouncerType switch
            {
                0 => new(2),
                3 => new(2),
                _ => new(),
            };
        }
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams RightHangingButton(Player player)
        {
            return BouncerType switch
            {
                0 => new(1),
                3 => new(1),
                _ => new(),
            };
        }
        public override string HasPortrait(Player player)
        {
            return BouncerType switch
            {
                0 => "Rhulek",
                _ => "",
            };
        }

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => NPC.ai[0] != 10 && !QuestVersionActive() && !IsQuestState((float)AIState) && (AIState is not ActionState.Alert and not ActionState.Punch and not ActionState.EymenVictim and not ActionState.KnockedDown);
        public override bool CheckActive() => false;
        public override bool CheckDead()
        {
            if (AIState is ActionState.KnockedDown)
            {
                if (NPC.life < 1)
                    NPC.life = 1;
                NPC.netUpdate = true;
                return true;
            }
            NPC.life = 1;
            NPC.dontTakeDamage = true;

            AIState = ActionState.KnockedDown;

            NPC.netUpdate = true;
            return false;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (NPC.friendly)
                modifiers.FinalDamage *= .25f;
        }
        private static IPhysChain tailChain;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                /*if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < 3; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BalvathBouncerGore" + (i + 1)).Type, 1);
                    for (int i = 0; i < 4; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BalvathGore6").Type, 1);
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BalvathBouncerGore2").Type, 1);
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BalvathBouncerGore3").Type, 1);
                }*/
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);

            if (RedeQuest.BastionRaid || RedeQuest.BastionDefendEvent && AIState is ActionState.Idle)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        public override void OnKill()
        {
            if (!NPC.friendly && (RedeQuest.BastionRaid || RedeQuest.BastionDefendEvent) && BouncerType == 0 && RedeQuest.balvathBouncerVar < 10)
            {
                RedeQuest.balvathBouncerVar = 10;
                RedeQuest.SyncData();
            }
        }

        public string setName;
        public override void ModifyTypeName(ref string typeName)
        {
            switch (BouncerType)
            {
                case 0:
                    setName = Mod.GetLocalization("NPCs.BalvathBouncer.Name1").Value;
                    typeName = setName + Mod.GetLocalization("NPCs.BalvathBouncer.Title").Value;
                    break;
                case 3:
                    setName = Mod.GetLocalization("NPCs.BalvathBouncer.Name4").Value;
                    typeName = setName + Mod.GetLocalization("NPCs.BalvathBouncer.Title").Value;
                    break;
            }
        }

        private bool QuestVersionActive()
        {
            bool b = false;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.type == NPC.type && IsQuestState(npc.ai[0]))
                {
                    b = !IsQuestState(NPC.ai[0]) && npc.ai[2] == 0;
                    break;
                }
            }
            return b;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(TimerRand);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            TimerRand = reader.ReadSingle();
        }

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        private int runCooldown;
        int pecBounce;
        bool bounceLine;
        bool bounceLine2;

        readonly DialogueChain chain = new();

        bool inactiveFromQuest;
        bool questBaubleFailed;
        static int failCountTooFar;
        static int failCountTooClose;
        public override bool PreAI()
        {
            if (QuestVersionActive())
            {
                if (!inactiveFromQuest)
                {
                    Main.TeleportEffect(NPC.Hitbox, 3, side: TeleportationSide.Entry);
                    inactiveFromQuest = true;
                }
                NPC.ShowNameOnHover = false;
                return false;
            }
            if (inactiveFromQuest)
            {
                Main.TeleportEffect(NPC.Hitbox, 3, side: TeleportationSide.Exit);
                NPC.ShowNameOnHover = true;
                inactiveFromQuest = false;
            }
            return base.PreAI();
        }
        public float[] doorVars = new float[3];
        public override void SafeAI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            NPC.LookByVelocity();
            if (BouncerType == 3 && NPC.Sight(player, 400, false, true))
                NPC.LookAtEntity(player);

            // Boing boing boing boing
            bool isArenaBouncer = BouncerType == 2 && RedeQuest.eymenVar != 12;
            if (isArenaBouncer || (!IsQuestState((int)AIState) && !RedeQuest.BastionAccess && !RedeQuest.BastionRaidEvent && NPC.friendly && (RedeQuest.balvathBouncerVar != 1 || !Main.LocalPlayer.HasItemInAnyInventory(ItemType<Godslayer>()))))
            {
                foreach (Projectile target in Main.ActiveProjectiles)
                {
                    if (target.aiStyle != ProjAIStyleID.Hook)
                        continue;

                    if (target.velocity.Length() == 0 || !NPC.Hitbox.Intersects(target.Hitbox))
                        continue;

                    SoundEngine.PlaySound(SoundID.Item150, NPC.position);
                    float speed = target.velocity.Length();
                    if (speed < 6)
                        speed = 6;
                    target.velocity = NPC.DirectionTo(target.oldPosition) * speed;
                }
                if (!Main.LocalPlayer.invis && Main.LocalPlayer.Hitbox.Intersects(NPC.Hitbox))
                {
                    if (pecBounce % 5 == 0 && AIState != ActionState.NozaCutscene)
                    {
                        if (!bounceLine2 && RedeQuest.balvathBouncerVar == 1 && BouncerType == 0)
                        {
                            Dialogue dialogue = new(NPC, Mod.GetLocalization("Cutscene.BalvathBouncer.Boing4").Value, Color.Orange, Color.DarkRed, voice, .02f, .5f, 2, true, bubble: Bubble);
                            ChatUI.Display();
                            ChatUI.Add(dialogue);

                            bounceLine2 = true;
                        }
                        else if (!bounceLine)
                        {
                            Dialogue dialogue = new(NPC, Mod.GetLocalization("Cutscene.BalvathBouncer.Boing" + BouncerType).Value, Color.Orange, Color.DarkRed, voice, .02f, .5f, 2, true, bubble: Bubble);
                            ChatUI.Display();
                            ChatUI.Add(dialogue);

                            bounceLine = true;
                        }
                    }
                    pecBounce++;
                    SoundEngine.PlaySound(SoundID.Item150, Main.LocalPlayer.position);
                    float speed = Main.LocalPlayer.velocity.Length() * 1.5f;
                    if (speed < 6)
                        speed = 6;
                    Main.LocalPlayer.velocity = NPC.DirectionTo(Main.LocalPlayer.oldPosition) * speed;
                    Main.LocalPlayer.velocity.Y *= .7f;
                }
            }

            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.7f;
                    if (NPC.velocity.X > -0.1f && NPC.velocity.X < 0.1f)
                        NPC.velocity.X = 0f;

                    NewArmRot[0] = 0;
                    NewArmRot[1] = 0;

                    extraExtraArmFrame[0] = 0;
                    extraExtraArmFrame[1] = 0;

                    NPC.dontTakeDamage = true;
                    if (RedeQuest.BastionRaidEvent && BouncerType == 0)
                    {
                        NPC.friendly = false;
                        SightCheck();
                    }
                    if (RedeQuest.BastionDefendEvent && BouncerType == 0)
                    {
                        SightCheck();
                    }

                    break;
                case ActionState.NozaCutscene:

                    int nozaWhoAmI = NPC.FindFirstNPC(NPCType<Noza_Sitting>());
                    if (nozaWhoAmI > -1)
                    {
                        NPC noza = Main.npc[nozaWhoAmI];

                        if (NPC.ai[1]++ == 5 && chain.Dialogue.Count == 0)
                        {
                            string s1 = Mod.GetLocalization("Cutscene.BalvathBouncer.B0").Value;
                            string s2 = Mod.GetLocalization("Cutscene.BalvathBouncer.N0").Value;
                            string s3 = Mod.GetLocalization("Cutscene.BalvathBouncer.N1").Value;
                            string s4 = Mod.GetLocalization("Cutscene.BalvathBouncer.B1").Value;
                            string s5 = Mod.GetLocalization("Cutscene.BalvathBouncer.N2").Value;
                            string s6 = Mod.GetLocalization("Cutscene.BalvathBouncer.N3").Value;
                            string s7 = Mod.GetLocalization("Cutscene.BalvathBouncer.B2").Value;

                            chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(noza, s2, Color.IndianRed, Color.DarkRed, nozaVoice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(noza, s3, Color.IndianRed, Color.DarkRed, nozaVoice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, s4, Color.Orange, Color.DarkRed, voice, .04f, 2.5f, 0, false, bubble: Bubble))
                                 .Add(new(noza, s5, Color.IndianRed, Color.DarkRed, nozaVoice, .04f, 2.5f, 0, false, bubble: Bubble))
                                 .Add(new(noza, s6, Color.IndianRed, Color.DarkRed, nozaVoice, .04f, 2.5f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, s7, Color.Orange, Color.DarkRed, voice, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                            chain.OnEndTrigger += Chain_OnEndTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                        if (NPC.ai[1] >= 10000)
                        {
                            noza.ai[0] = 8;
                            noza.netUpdate = true;

                            NPC.ai[0] = 0;
                            NPC.ai[1] = 0;
                            NPC.netUpdate = true;
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.balvathBouncerVar = 2;
                                RedeQuest.SyncData();
                            }
                        }
                        if (NPC.ai[1] >= 5 && !RedeHelper.BossActive())
                        {
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                        }
                    }
                    else
                    {
                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();
                        //UISystem.SetInactive<ChatUI>();
                        NPC.ai[0] = 0;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeQuest.balvathBouncerVar = 2;
                            RedeQuest.SyncData();
                        }
                    }
                    int nearestPlayer = NPC.GetNearestAlivePlayer();
                    if (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) > 2000 * 2000)
                    {
                        nozaWhoAmI = NPC.FindFirstNPC(NPCType<Noza_Sitting>());
                        if (nozaWhoAmI > -1)
                        {
                            Main.npc[nozaWhoAmI].active = false;
                        }

                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();
                        //UISystem.SetInactive<ChatUI>();
                        NPC.ai[0] = 0;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Quest:
                    if (AITimer++ == 0)
                        Main.TeleportEffect(NPC.Hitbox, 3, side: TeleportationSide.Exit);

                    if (AITimer == 5)
                    {
                        Point tentPoint = Point.Zero;
                        for (int x = 0; x < Main.maxTilesX; x++)
                        {
                            for (int y = 0; y < Main.worldSurface; y++)
                            {
                                Tile tile = Framing.GetTileSafely(x, y);
                                if (!tile.HasTile || tile.TileType != TileType<CommandTentTile>())
                                    continue;
                                tentPoint = new Point(x + 8, y + 8);
                                break;
                            }
                            if (tentPoint != Point.Zero)
                                break;
                        }
                        bool templarSight = false;
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (npc.ModNPC is not AnglonTemplar_DHN)
                                continue;
                            if (npc.Sight(player, 2000, false, true))
                            {
                                templarSight = true;
                                break;
                            }
                        }
                        if (NPC.DistanceSQ(tentPoint.ToWorldCoordinates()) <= 600 * 600 || templarSight)
                        {
                            if (failCountTooFar > 0)
                            {
                                MultipleFailChat(failCountTooFar);
                            }
                            else
                            {
                                string s1 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestTooClose0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestTooClose1").Value;
                                string s3 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestTooClose2").Value;

                                chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble));
                                if (templarSight)
                                    chain.Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .03f, 2.5f, 0, false, bubble: Bubble));
                                chain.Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }

                            questBaubleFailed = true;
                            failCountTooFar++;
                        }
                        else if (NPC.DistanceSQ(tentPoint.ToWorldCoordinates()) >= 4000 * 4000 && !player.InModBiome<TemplarCampBiome>())
                        {
                            if (failCountTooClose > 0)
                            {
                                MultipleFailChat(failCountTooClose);
                            }
                            else
                            {
                                string s1 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestTooFar0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestTooFar1").Value;

                                chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }

                            questBaubleFailed = true;
                            failCountTooClose++;
                        }
                        else
                        {
                            string s0 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestSuccessAfterFailing0").Value;
                            string s1 = Mod.GetLocalization("Cutscene.BalvathBouncer.Quest0").Value;
                            string s2 = Mod.GetLocalization("Cutscene.BalvathBouncer.Quest1").Value;
                            string s3 = Mod.GetLocalization("Cutscene.BalvathBouncer.Quest2").Value;
                            string s4 = Mod.GetLocalization("Cutscene.BalvathBouncer.Quest3").Value;
                            string s5 = Mod.GetLocalization("Cutscene.BalvathBouncer.Quest4").Value;

                            if (failCountTooClose >= 2 || failCountTooFar >= 2)
                                chain.Add(new(NPC, s0, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble));

                            chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, s4, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, s5, Color.Orange, Color.DarkRed, voice, .03f, 1f, 1.5f, true, bubble: Bubble, endID: 1));
                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                            chain.OnEndTrigger += Chain_OnEndTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                    }
                    if (chain.Dialogue.Count > 0 && player.DistanceSQ(NPC.Center) > 400 * 400 && AITimer < 5000)
                    {
                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();

                        string s0 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestRunOff").Value;

                        chain.Add(new(NPC, s0, Color.Orange, Color.DarkRed, voice, .03f, 1f, 1.5f, true, bubble: Bubble, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);

                        AITimer = 10000 - 60;
                        NPC.netUpdate = true;
                    }
                    if (AITimer >= 10000)
                    {
                        AITimer = 0;
                        if (questBaubleFailed)
                        {
                            Item.NewItem(NPC.GetSource_GiftOrReward(), NPC.Hitbox, ItemType<SpiritLinkedBauble>(), noGrabDelay: true);

                            AddWeaponToFrontHand(CreateWeapon<RecallPotion_DNW>(), new(4, 30));
                            ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));

                            AIState = ActionState.Recall;
                        }
                        else
                        {
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.templarsDistracted = true;
                                RedeQuest.SyncData();
                            }

                            AIState = ActionState.QuestRawr;
                        }
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.QuestRawr:
                    ArmsFrame[0] = 0;
                    ArmsFrame[1] = 0;

                    if (AITimer == 0)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 15;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - new Vector2(0, 24), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 1000f);

                            Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                            succModProj.effectColor = Color.DarkRed;
                        }
                        SoundEngine.PlaySound(CustomSounds.Roar1, NPC.position);
                        DefaultHeadFrame = 2;
                    }
                    if (AITimer > 80)
                    {
                        ArmsFrame[0] = 0;
                        ArmsFrame[1] = 0;
                        DefaultHeadFrame = 0;
                    }
                    else
                    {
                        ArmsFrame[0] = 2;
                        ArmsFrame[1] = 2;
                    }

                    if (AITimer++ % 80 == 0)
                    {
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (npc.type != NPCType<AnglonTemplar_DHN>())
                                continue;

                            if (npc.SupportsNPCTargets && !npc.Redemption().ignoreNewTargeting && npc.localAI[0] == (int)AnglonTemplar_DHN.ActionState.TownNPC)
                            {
                                npc.Redemption().canTargetDontTakeDamage = true;
                                npc.target = NPC.WhoAmIToTargettingIndex;
                                npc.ai[1] = 0;
                                npc.localAI[0] = (int)AnglonTemplar_DHN.ActionState.Alert;
                                npc.netUpdate = true;
                            }
                        }
                    }
                    foreach (NPC target in Main.ActiveNPCs)
                    {
                        if (target.target != NPC.WhoAmIToTargettingIndex)
                            continue;

                        if (target.velocity.Length() == 0 || !NPC.Hitbox.Intersects(target.Hitbox))
                            continue;

                        SoundEngine.PlaySound(SoundID.Item150, NPC.position);
                        float speed = target.velocity.Length();
                        if (speed < 6)
                            speed = 6;
                        target.velocity = NPC.DirectionTo(target.oldPosition) * speed;
                    }

                    Vector2 targetPos = RedeGen.TemplarPoint.ToWorldCoordinates() + new Vector2(20 * 16, 36 * 16);
                    //Dust.NewDustPerfect(targetPos, DustID.FireworkFountain_Blue);

                    if (AITimer >= 80 && NPC.velocity.X == 0 && NPC.DistanceSQ(targetPos) > 100 * 100)
                        runCooldown++;

                    // Swag through tiles
                    if (runCooldown >= 10)
                    {
                        if (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false) || Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                        {
                            NPC.noTileCollide = true;
                            AfterimageOpacity = 1;
                            if (NPC.Center.Y + 60 < targetPos.Y && MathHelper.Distance(NPC.Center.X, targetPos.X) < 100)
                                NPC.Move(targetPos, 20, 1);
                            else
                                NPC.velocity = NPC.GetArcVel(targetPos, .3f, 20, 300, 10);
                        }

                        if (!Collision.SolidCollision(NPC.position - new Vector2(16), NPC.width + 8, NPC.height + 8) || NPC.DistanceSQ(targetPos) < 100 * 100)
                            runCooldown = 0;
                    }
                    else
                        NPC.noTileCollide = false;

                    if (AfterimageOpacity > 0)
                        AfterimageOpacity -= .05f;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, targetPos.Y);
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

                    // Leap
                    if (AITimer == 60)
                    {
                        AfterimageOpacity = 1;
                        NPC.velocity = NPC.GetArcVel(targetPos, .3f, 20, 300, 10);
                    }

                    if (AITimer >= 60)
                        NPCHelper.HorizontallyMove(NPC, targetPos, 0.2f, 5f, 24, 24, false);

                    if (player.HasItemInAnyInventory(ItemType<TemplarBattlePlans>()) && TentPlayer.fadeAmount <= 0)
                    {
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 100, (int)NPC.Center.Y + 600, NPCType<Eymen_Bouncer_Cutscene>(), target: NPC.WhoAmIToTargettingIndex);

                        AfterimageOpacity = 0;
                        NPC.noTileCollide = false;

                        AITimer = 0;
                        AIState = ActionState.QuestEnd;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.QuestEnd:
                    NPC.velocity.X = 0;
                    NPC.noTileCollide = false;

                    AITimer++;

                    if (AITimer == 270)
                    {
                        EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 120);
                    }

                    if (AITimer >= 270)
                    {
                        int eymenID = NPC.FindFirstNPC(NPCType<Eymen_Bouncer_Cutscene>());
                        if (eymenID >= 0)
                            NPC.LookAtEntity(Main.npc[eymenID]);
                    }

                    if (AITimer >= 340)
                    {
                        AfterimageOpacity = 0;
                        NPC.noTileCollide = false;
                        AddWeaponToFrontHand(CreateWeapon<RecallPotion_DNW>(), new(4, 30));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));

                        AIState = ActionState.Recall;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Recall:
                    if (Weapon[1].CurrentMove == null)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeQuest.templarsDistracted = false;
                            RedeQuest.SyncData();
                        }

                        NPC.active = false;
                    }
                    break;
                case ActionState.Alert:
                    SightCheck(true);
                    NPC.dontTakeDamage = false;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        extraExtraArmFrame[0] = 0;
                        extraExtraArmFrame[1] = 0;

                        runCooldown = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 2;

                    AITimer++;

                    if (MiscHelper.CheckCircularCollision(NPC.Center, 300, attacker.Hitbox) && AITimer >= 60)
                    {
                        moveTo = NPC.Center;
                        AIState = ActionState.Punch;

                        AITimer = 0;
                        TimerRand = 0;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

                    float dist = 70;

                    targetPos = attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0);
                    if (NPC.Center.X > targetPos.X - 20 && NPC.Center.X < targetPos.X + 20)
                        NPC.velocity.X *= .5f;
                    else
                        NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0), 0.1f, 4f * GetMoveSpeed(), 16, 30, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;

                case ActionState.Punch:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        NPC.Redemption().ignoreNewTargeting = false;
                        if (!SightCheck())
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            runCooldown = 0;
                            AIState = ActionState.Idle;
                            NPC.netUpdate = true;
                            break;
                        }
                    }
                    NPC.LookAtEntity(attacker);

                    float moveSpeed = 5f;

                    switch (TimerRand)
                    {
                        default:
                            extraExtraArmFrame[0] = 2;
                            extraExtraArmFrame[1] = 2;

                            if (AITimer++ >= 20)
                            {
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            extraExtraArmFrame[0] = 2;
                            extraExtraArmFrame[1] = 2;
                            BodyFrame = 2;

                            moveSpeed = 6f;

                            AITimer++;
                            if (AITimer >= 10 && AITimer <= 25)
                            {
                                BodyFrame = 0;
                                BodyRotation = .2f * NPC.spriteDirection;
                                NewArmRot[0] = -(MathHelper.PiOver2 - .3f) * NPC.spriteDirection;
                                extraExtraArmFrame[0] = 1;

                                Vector2 blastPos = NPC.Center + ArmsPos[0] + RedeHelper.OffsetWithRotation(NewArmRot[0], 0, 60);
                                Rectangle hitbox = new((int)blastPos.X - 20, (int)blastPos.Y - 20, 40, 40);
                                NPC.RedemptionHitbox().CreateExtendedHitbox(hitbox);
                                DamageInHitbox(hitbox, NPC.damage, 6f, false, 15);
                            }
                            if (AITimer == 10)
                            {
                                AfterimageOpacity = 1;

                                SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(.4f), NPC.position);

                                Vector2 blastPos = NPC.Center + ArmsPos[0] + RedeHelper.OffsetWithRotation(NewArmRot[0], 0, 60);

                                RedeParticleManager.CreatePulseParticle(blastPos, new Vector2(NPC.velocity.X * 1.1f, 0), 0, new Vector2(.2f, .4f), Color.Orange * .75f, 1, 0.05f, 20);
                                RedeParticleManager.CreatePulseParticle(blastPos, new Vector2(NPC.velocity.X, 0), 0, new Vector2(.3f, .5f), Color.Orange * .5f, 1, 0.05f, 20);

                                NPC.velocity.X += 6 * NPC.spriteDirection;
                                NPC.velocity.Y -= 1 * NPC.spriteDirection;
                            }
                            if (AITimer >= 25 && AITimer <= 35)
                            {
                                BodyFrame = 0;
                                BodyRotation = .2f * NPC.spriteDirection;
                                NewArmRot[1] = -(MathHelper.PiOver2 - .3f) * NPC.spriteDirection;
                                extraExtraArmFrame[1] = 0;

                                Vector2 blastPos = NPC.Center + ArmsPos[1] + RedeHelper.OffsetWithRotation(NewArmRot[1], 0, 60);
                                Rectangle hitbox = new((int)blastPos.X - 20, (int)blastPos.Y - 20, 40, 40);
                                NPC.RedemptionHitbox().CreateExtendedHitbox(hitbox);
                                DamageInHitbox(hitbox, NPC.damage, 6f, false, 15);
                            }
                            if (AITimer == 25)
                            {
                                NewArmRot[0] = 0;

                                AfterimageOpacity = 1;

                                SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(.5f), NPC.position);

                                Vector2 blastPos = NPC.Center + ArmsPos[1] + RedeHelper.OffsetWithRotation(NewArmRot[1], 0, 30);

                                RedeParticleManager.CreatePulseParticle(blastPos, new Vector2(NPC.velocity.X * 1.1f, 0), 0, new Vector2(.2f, .4f), Color.Orange * .75f, 1, 0.05f, 20);
                                RedeParticleManager.CreatePulseParticle(blastPos, new Vector2(NPC.velocity.X, 0), 0, new Vector2(.3f, .5f), Color.Orange * .5f, 1, 0.05f, 20);

                                NPC.velocity.X += 8 * NPC.spriteDirection;
                                NPC.velocity.Y -= 1 * NPC.spriteDirection;
                            }
                            if (AITimer >= 35)
                            {
                                AITimer = 0;

                                NewArmRot[0] = 0;
                                NewArmRot[1] = 0;

                                BodyRotation = 0;

                                extraExtraArmFrame[0] = 0;
                                extraExtraArmFrame[1] = 0;

                                TimerRand = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;

                                NPC.netUpdate = true;
                            }
                            break;
                    }

                    if (AfterimageOpacity > 0)
                        AfterimageOpacity -= .05f;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);

                    dist = 70;

                    targetPos = attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0);
                    NPCHelper.HorizontallyMove(NPC, targetPos, 0.1f, moveSpeed * GetMoveSpeed(), 16, 30, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;

                case ActionState.EymenVictim:
                    switch (TimerRand)
                    {
                        default:
                            break;
                        case 1:
                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X *= 0.7f;
                            if (NPC.velocity.X > -0.1f && NPC.velocity.X < 0.1f)
                                NPC.velocity.X = 0f;

                            extraExtraArmFrame[0] = 2;
                            extraExtraArmFrame[1] = 2;
                            BodyFrame = 2;
                            NewArmRot[0] = 0;
                            NewArmRot[1] = -MathHelper.PiOver2 * NPC.spriteDirection;

                            if (AITimer++ >= 10)
                            {
                                string s0 = Mod.GetLocalization("Cutscene.BalvathBouncer.Owie").Value;

                                chain.Add(new(NPC, s0, Color.Orange, Color.DarkRed, voice, .02f, .5f, 1f, true, bubble: Bubble));
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                if (!Main.dedServ)
                                {
                                    SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(-0.8f), NPC.position);
                                }
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 3;

                                Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(NPC.Hitbox);
                                ParticleOrchestraSettings particleOrchestraSettings = default;
                                particleOrchestraSettings.PositionInWorld = positionInWorld;
                                ParticleOrchestraSettings settings = particleOrchestraSettings;
                                ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings);

                                Vector2 drawPos = NPC.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                                Vector2 randVel = Vector2.One.RotatedByRandom(MathHelper.TwoPi);
                                RedeParticleManager.CreateSlashParticle(drawPos, randVel * 400, 3f, new(120, 150, 250, 255), 12);
                                RedeDraw.SpawnExplosion(NPC.Center, new(120, 150, 250), 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());

                                for (int i = 0; i < 15; i++)
                                {
                                    RedeParticleManager.CreateSpeedParticle(NPC.Center - (Vector2.Normalize(randVel) * 50f) + RedeHelper.Spread(60), RedeHelper.PolarVector(Main.rand.Next(30, 81), randVel.ToRotation()), 1f, new(120, 150, 250, 0), .92f, 40, extension: 150);
                                }

                                if (NPC.HasBuff<DamnationDebuff>() && Main.netMode != NetmodeID.MultiplayerClient)
                                    NPC.DelBuff(NPC.FindBuffIndex(BuffType<DamnationDebuff>()));

                                extraExtraArmFrame[0] = 0;
                                extraExtraArmFrame[1] = 0;
                                NewArmRot[0] = 0;
                                NewArmRot[1] = 0;

                                NPC.velocity.Y -= 4;
                                NPC.velocity.X += 20;

                                AIState = ActionState.KnockedDown;
                                AITimer = 0;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.KnockedDown:
                    if (!NPC.dontTakeDamage)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.netUpdate = true;
                    }

                    NPC.frameCounter = 0;
                    NPC.velocity.X *= 0.9f;

                    NPC.behindTiles = true;

                    if (NPC.velocity.Y == 0)
                    {
                        NPC.rotation = MathHelper.PiOver2 * NPC.spriteDirection;
                    }
                    else
                    {
                        NPC.rotation += .2f * NPC.spriteDirection;
                    }
                    break;
            }

            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
            {
                oldRot[k] = oldRot[k - 1];
                oldPos[k] = oldPos[k - 1];
            }
            oldRot[0] = NPC.rotation;
            oldPos[0] = NPC.Center;

            FindFrame();

            if (IsQuestState((int)AIState))
            {
                if ((!player.ZoneOverworldHeight && !player.ZoneSkyHeight) || player.dead || !player.RedemptionQuest().followingBouncer)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeQuest.templarsDistracted = false;
                        RedeQuest.SyncData();
                    }

                    NPC.active = false;
                }
                return;
            }

            if (RedeQuest.BastionDefendEvent)
                return;
            NPC host = Main.npc[(int)NPC.ai[3]];
            if ((host == null || !host.active || host.type != NPCType<Noza_Sitting>()) && !NPC.AnyNPCs(NPCType<Noza.Noza>()))
            {
                NPC.active = false;
            }
        }
        private bool SightCheck(bool focused = false)
        {
            if (!NPC.friendly)
            {
                int gotPlayer = NPC.FindClosestPlayer();
                if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange() / (focused ? 10 : 1), false, true))
                {
                    if (NPC.target != gotPlayer)
                    {
                        if (!focused)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                        }
                        moveTo = NPC.FindGround(20);
                        AIState = ActionState.Alert;
                    }
                    NPC.target = gotPlayer;
                    NPC.netUpdate = true;
                    return true;
                }
            }

            bool lineOfSight = false;

            int range = NPC.GetVisionRange();
            if (RedeQuest.BastionDefendEvent)
                range = NPC.GetVisionRange() * 10;
            int gotNPC = SSBase.GetNearestNPC(NPC, NPC.friendly ? 10 : 8, !NPC.friendly);
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], range / (focused ? 10 : 1), false, lineOfSight))
            {
                if (NPC.TranslatedTargetIndex != gotNPC)
                {
                    if (!focused)
                    {
                        AITimer = 0;
                        TimerRand = 0;
                    }
                    moveTo = NPC.FindGround(20);
                    AIState = ActionState.Alert;
                }
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                NPC.netUpdate = true;
                return true;
            }
            return false;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            int nozaWhoAmI = NPC.FindFirstNPC(NPCType<Noza_Sitting>());
            switch (signature)
            {
                case "a":
                    if (nozaWhoAmI > -1)
                    {
                        Main.npc[nozaWhoAmI].ai[0] = 2;
                        Main.npc[nozaWhoAmI].netUpdate = true;
                    }
                    break;
                case "b": // Angry
                    DefaultHeadFrame = 3;
                    extraExtraArmFrame[0] = 2;
                    extraExtraArmFrame[1] = 2;
                    break;
                case "c": // Closed Eyes
                    DefaultHeadFrame = 1;
                    extraExtraArmFrame[0] = 0;
                    extraExtraArmFrame[1] = 1;
                    break;
                case "d": // Default
                    DefaultHeadFrame = 0;
                    extraExtraArmFrame[0] = 0;
                    extraExtraArmFrame[1] = 0;
                    break;
                case "n0": // Noza Standing Idle
                    if (nozaWhoAmI > -1 && Main.npc[nozaWhoAmI].ai[0] > 3)
                    {
                        Main.npc[nozaWhoAmI].ai[0] = 4;
                        Main.npc[nozaWhoAmI].netUpdate = true;
                    }
                    break;
                case "n1": // Noza Blah
                    if (nozaWhoAmI > -1 && Main.npc[nozaWhoAmI].ai[0] > 3)
                    {
                        Main.npc[nozaWhoAmI].ai[0] = 5;
                        Main.npc[nozaWhoAmI].netUpdate = true;
                    }
                    break;
                case "n2": // Noza Laugh
                    if (nozaWhoAmI > -1 && Main.npc[nozaWhoAmI].ai[0] > 3)
                    {
                        Main.npc[nozaWhoAmI].ai[0] = 6;
                        Main.npc[nozaWhoAmI].netUpdate = true;
                    }
                    break;
                case "n3": // Noza Hmm
                    if (nozaWhoAmI > -1 && Main.npc[nozaWhoAmI].ai[0] > 3)
                    {
                        Main.npc[nozaWhoAmI].ai[0] = 7;
                        Main.npc[nozaWhoAmI].netUpdate = true;
                    }
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            if (AIState is ActionState.QuestRawr or ActionState.QuestEnd)
                return;
            NPC.ai[1] = 10000;
        }
        private void MultipleFailChat(int count)
        {
            if (count == 1)
            {
                string s1 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestMessUp0").Value;
                string s2 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestMessUp1").Value;

                chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                     .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                chain.OnEndTrigger += Chain_OnEndTrigger;
                ChatUI.Display();
                ChatUI.Add(chain);
            }
            else if (count == 10)
            {
                string s1 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestMessUp5").Value;
                string s2 = Mod.GetLocalization("Cutscene.BalvathBouncer.QuestMessUp6").Value;

                chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                     .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                chain.OnEndTrigger += Chain_OnEndTrigger;
                ChatUI.Display();
                ChatUI.Add(chain);
            }
            else
            {
                string s = Main.rand.Next(3) switch
                {
                    1 => Mod.GetLocalization("Cutscene.BalvathBouncer.QuestMessUp3").Value,
                    2 => Mod.GetLocalization("Cutscene.BalvathBouncer.QuestMessUp4").Value,
                    _ => Mod.GetLocalization("Cutscene.BalvathBouncer.QuestMessUp2").Value,
                };
                chain.Add(new(NPC, s, Color.Orange, Color.DarkRed, voice, .03f, 1.5f, 0.5f, true, bubble: Bubble, endID: 1));
                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                chain.OnEndTrigger += Chain_OnEndTrigger;
                ChatUI.Display();
                ChatUI.Add(chain);
            }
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
            WeightedRandom<string> chat = new(Main.rand);

            if (BouncerType == 3)
            {
                if (NPC.direction == -1 && !RedeQuest.demonSwindlerSpoken)
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.Chat0").Value, 10);
                if (RedeQuest.BastionAccess)
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.Chat1").Value);

                int bartender = NPC.FindFirstNPC(NPCType<DemonBartender>());
                if (bartender >= 0 && Main.npc[bartender].ai[3] == (int)DemonBartender.Bartender.Viv)
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.Chat2").Value);

                chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.Chat3").Value);
                return chat;
            }
            if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
            {
                switch (BouncerType)
                {
                    default:
                        break;
                    case 3:
                        return Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.ChatRaid").Value;
                    case 1:
                        return Mod.GetLocalization("Dialogue.BalvathBouncer.ChatRaid1").Value;
                }
            }

            if (RedeQuest.BastionAccess)
            {
                if (BouncerType == 0)
                {
                    if (NPC.AnyNPCs(NPCType<DemonPortal2>()))
                        return Mod.GetLocalization("Dialogue.BalvathBouncer.Chat5").Value;
                    if (RedeQuest.nozaVar == 2 && player.HasItemInAnyInventory(ItemType<TemplarBattlePlans>()))
                        return Mod.GetLocalization("Dialogue.BalvathBouncer.Quest1Complete").Value;
                    if (RedeQuest.nozaVar > 2)
                        return Mod.GetLocalization("Dialogue.BalvathBouncer.Chat4").Value;
                }
                if (BouncerType == 2)
                {
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.ArenaGuard.Chat1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.ArenaGuard.Chat2").Value);
                }
                else if (BouncerType == 1)
                {
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Hat.Chat0").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Hat.Chat1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Hat.Chat2").Value);
                    if (RedeQuest.nozaVar > 0)
                        chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Hat.Chat3").Value);
                }
                else
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Chat2").Value);

                chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Chat1").Value);
                chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Chat3").Value);
                return chat;
            }
            else
            {
                if (BouncerType == 0 && RedeQuest.balvathBouncerVar == 0 && player.Center.X > NPC.Center.X)
                    return Mod.GetLocalization("Dialogue.BalvathBouncer.ChatBehind").Value;

                if (BouncerType == 2)
                {
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.ArenaGuard.Chat0").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.ArenaGuard.Chat1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.ArenaGuard.Chat2").Value);
                    return chat;
                }
                else if (BouncerType == 1)
                {
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Hat.Chat0").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Hat.Chat1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Hat.Chat2").Value);
                    if (RedeQuest.nozaVar > 0)
                        chat.Add(Mod.GetLocalization("Dialogue.BalvathBouncer.Hat.Chat3").Value);
                    return chat;
                }
            }
            return Mod.GetLocalization("Dialogue.BalvathBouncer.Chat0").Value;
        }

        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = tailChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = new Vector2(-3f * NPC.spriteDirection, 4f);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;
            if (AIState is ActionState.KnockedDown)
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0].Y += 20;

            if (NPC.IsABestiaryIconDummy)
            {
                if (Weapon[0] != null)
                {
                    ArmsRotation[0] = Weapon[0].DefaultHeldArmRotation * NPC.spriteDirection;
                    ArmsFrame[0] = Weapon[0].DefaultHeldArmFrame;
                }
                if (Weapon[1] != null)
                {
                    ArmsRotation[1] = Weapon[1].DefaultHeldArmRotation * NPC.spriteDirection;
                    ArmsFrame[1] = Weapon[1].DefaultHeldArmFrame;
                }
                BodyFrame = 1;
                NPC.frameCounter += NPC.velocity.X * 0.5f;

                if (NPC.frameCounter >= 3 || NPC.frameCounter <= -3)
                {
                    LegsFrame++;
                    NPC.frameCounter = 0;

                    if (LegsFrame > _walkingLegFrameCount)
                        LegsFrame = 2;
                    if (LegsFrame < 2)
                        LegsFrame = (sbyte)_walkingLegFrameCount;
                }
                if (Weapon[0] != null)
                    Weapon[0].Rotation = Weapon[0].DefaultHeldRotation * NPC.spriteDirection;
                if (Weapon[1] != null)
                    Weapon[1].Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;
            }
        }
        protected sbyte DefaultHeadFrame = 0;
        float swayTimer;
        float extraArmRot;
        readonly sbyte[] extraArmFrame = new sbyte[2];
        readonly sbyte[] extraExtraArmFrame = new sbyte[2];
        public readonly float[] NewArmRot = new float[2];

        protected int starsFrame;
        protected int starsCounter;
        void FindFrame()
        {
            if (AIState is ActionState.KnockedDown)
            {
                if (NPC.velocity.Y == 0)
                {
                    HeadFrame = 1;
                    LegsFrame = 1;
                    BodyFrame = 1;
                    ArmsFrame[1] = 0;
                    ArmsRotation[1] = -MathHelper.PiOver2 * NPC.spriteDirection;
                    ArmsRotation[0] = 0;
                }
                if (++starsCounter >= 10)
                {
                    starsCounter = 0;
                    if (++starsFrame > 3)
                    {
                        starsCounter = 0;
                        starsFrame = 0;
                    }
                }
                return;
            }

            HeadFrame = DefaultHeadFrame;
            BodyFrame = 1;

            if (NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    extraArmFrame[0] = extraExtraArmFrame[0];
                    extraArmFrame[1] = extraExtraArmFrame[1];
                    extraArmRot = 0;
                    LegsFrame = 0;
                    ArmsRotation[1] = 0;
                }
                else
                {
                    extraArmFrame[0] = (sbyte)(extraExtraArmFrame[0] > 0 ? extraExtraArmFrame[0] : 2);
                    extraArmFrame[1] = (sbyte)(extraExtraArmFrame[1] > 0 ? extraExtraArmFrame[1] : 1);

                    swayTimer += NPC.velocity.X * 1.5f;
                    if (LegsFrame < 2)
                        LegsFrame = 2;

                    if ((NPC.velocity.X <= 3 && NPC.spriteDirection == -1) || (NPC.velocity.X >= 3 && NPC.spriteDirection == 1))
                        BodyFrame = 0;
                    else
                        BodyFrame = 2;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter >= 3 || NPC.frameCounter <= -3)
                    {
                        if ((NPC.frameCounter < 0 && NPC.spriteDirection == -1) || (NPC.frameCounter >= 0 && NPC.spriteDirection == 1))
                            LegsFrame++;
                        else
                            LegsFrame--;

                        NPC.frameCounter = 0;

                        extraArmRot = -(float)(Math.Sin(swayTimer / 20) / 6) * 1.4f;

                        if (LegsFrame > _walkingLegFrameCount)
                            LegsFrame = 2;
                        if (LegsFrame < 2)
                            LegsFrame = (sbyte)_walkingLegFrameCount;
                    }
                }
            }
            else
            {
                extraArmRot = 0;
                NPC.rotation = NPC.velocity.X * 0.05f;
                LegsFrame = 1;
                if (NPC.velocity.Y <= 0)
                {
                    ArmsFrame[0] = 2;
                    ArmsFrame[1] = 2;
                }
                else
                {
                    ArmsFrame[0] = 0;
                    ArmsFrame[1] = 0;
                    extraArmRot = -NPC.velocity.Y * 0.05f * -NPC.spriteDirection;
                }
            }

            HeadRotation = 0;

            if (Weapon[0] != null)
            {
                ArmsRotation[0] = Weapon[0].DefaultHeldArmRotation * NPC.spriteDirection - extraArmRot;
                ArmsFrame[0] = extraArmFrame[0] > 0 ? extraArmFrame[0] : Weapon[0].DefaultHeldArmFrame;
            }
            if (Weapon[1] != null)
            {
                ArmsRotation[1] = Weapon[1].DefaultHeldArmRotation * NPC.spriteDirection + extraArmRot;
                ArmsFrame[1] = extraArmFrame[1] > 0 ? extraArmFrame[1] : Weapon[1].DefaultHeldArmFrame;
            }

            if (NewArmRot[0] != 0)
                ArmsRotation[0] = NewArmRot[0];
            if (NewArmRot[1] != 0)
                ArmsRotation[1] = NewArmRot[1];

            Weapon[0]?.Rotation = Weapon[0].DefaultHeldRotation * NPC.spriteDirection;
            Weapon[1]?.Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;
        }

        protected override void SetHeldOffset()
        {
            HeldOffset[0] = ArmsFrame[0] switch
            {
                1 => new(4, 0),
                2 => new(4, -6),
                _ => Vector2.Zero,
            };
            HeldOffset[1] = ArmsFrame[1] switch
            {
                1 => new(7, -1),
                2 => new(8, -8),
                _ => Vector2.Zero,
            };
        }
        protected override void SetHeldRotationOffset()
        {
            HeldRotationOffset[0] = ArmsFrame[0] switch
            {
                2 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
            HeldRotationOffset[1] = ArmsFrame[1] switch
            {
                2 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
        }
        protected override void SetTiltedBodyOffset()
        {
            _tiltedBodyOffset = BodyFrame switch
            {
                0 => 6,
                2 => -4,
                _ => 0,
            };
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (QuestVersionActive())
                return false;

            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            Vector2 pos = NPC.Center - screenPos;
            if (AIState is ActionState.KnockedDown)
            {
                SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                Asset<Texture2D> stars = CommonTextures.StunVisual;
                Rectangle starsRect = stars.Frame(1, 4, 0, starsFrame);
                Vector2 starsOrigin = starsRect.Size() / 2;

                pos = NPC.Center + new Vector2(0, 40) - screenPos;

                spriteBatch.Draw(stars.Value, NPC.Center - new Vector2(-24 * NPC.spriteDirection, 0) - screenPos, starsRect, NPC.GetAlpha(drawColor), 0, starsOrigin, NPC.scale, effects, 0);
            }

            int bouncerID = BouncerType switch
            {
                3 => 2,
                2 => 0,
                _ => (int)BouncerType,
            };
            int bobOffset = LegsFrame switch
            {
                2 or 3 or 4 or 9 or 10 or 11 => -2,
                _ => 0,
            };
            int bobOffset2 = LegsFrame switch
            {
                5 or 12 => -2,
                2 or 9 => 2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldRotationOffset();
            SetHeldOffset();
            SetBodyParams(new Vector2(1, 6 + bobOffset), new Rectangle(bouncerID * 72, (BodyFrame * 38) + 258, 72, 38));
            SetHeadParams(new Vector2(-4, -28 + bobOffset2), new Rectangle(bouncerID * 72, HeadFrame * 30, 72, 30));
            SetLegsParams(new Rectangle(216, LegsFrame * 44, 72, 44));
            SetArmsParams(
                new Vector2(16, -22 + bobOffset2), new Rectangle(bouncerID * 72, (ArmsFrame[0] * 46) + 120, 36, 46),
                new Vector2(-18, -22 + bobOffset2), new Rectangle(36 + (bouncerID * 72), (ArmsFrame[1] * 46) + 120, 36, 46));

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, screenPos, NPC.GetAlpha(drawColor) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i], true);
                }
            }

            DrawDynamicNPC(spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation, true);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, ShieldHitbox.TopLeft() - Main.screenPosition, ShieldHitbox, Color.Red * .5f);
            return false;
        }
        protected override void PostDrawHead(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 pos = NPC.Center - screenPos;
            if (AIState is ActionState.KnockedDown)
            {
                pos = NPC.Center + new Vector2(0, 40) - screenPos;
            }

            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle hornFrame = new(0, 372 + (22 * (int)BouncerType), 72, 22);
            Vector2 hornOrigin = hornFrame.Size() / 2 + new Vector2(-4 * NPC.spriteDirection, 14);
            spriteBatch.Draw(texture.Value, pos + HeadPos, hornFrame, drawColor, NPC.rotation + HeadRotation, hornOrigin, NPC.scale, effects, 0);
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.BalvathBouncer"))
            });
        }
        #region Buttons
        public sealed class RequestAccessButton_BalvathBouncer : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.BalvathBouncer.Request").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<BalvathBouncer>() && npc.ai[2] == 0 && !RedeQuest.BastionAccess && player.Center.X < npc.Center.X;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                if (RedeWorld.GetAlignment() >= 0)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.ChatDeny0").Value;
                    if (RedeQuest.demonSpiritVar >= 5)
                    {
                        Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.ChatDeny1").Value;
                        if (RedeQuest.balvathBouncerVar < 1)
                        {
                            RedeQuest.balvathBouncerVar = 1;
                            RedeQuest.SyncData();
                        }
                    }
                }
                else
                {
                    Main.CloseNPCChatOrSign();

                    // Initiate Cutscene
                    npc.ai[0] = 10;
                    npc.netUpdate = true;
                }
            }
        }
        public sealed class QuestButton_BalvathBouncer : ChatButton
        {
            public override double Priority => 50.0;

            static bool IsFollowingLocalPlayer(Player player) => Main.myPlayer == player.whoAmI && player.RedemptionQuest().followingBouncer;
            public override string Text(NPC npc, Player player)
            {
                if (IsFollowingLocalPlayer(player))
                {
                    return Mod.GetLocalization("DialogueBox.CancelQuest").Value;
                }
                return Mod.GetLocalization("DialogueBox.Quest").Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<BalvathBouncer>() && npc.ai[2] == 0 && RedeQuest.nozaVar == 2 && !player.HasItem(ItemType<TemplarBattlePlans>());
            public override Color? OverrideColor(NPC npc, Player player)
            {
                return IsFollowingLocalPlayer(player) ? null : RedeColor.QuestMarkerColour;
            }

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                if (!IsFollowingLocalPlayer(player))
                {
                    bool anotherPlayerFollowing = false;
                    foreach (Player p in Main.ActivePlayers)
                    {
                        if (p.RedemptionQuest().followingBouncer)
                        {
                            anotherPlayerFollowing = true;
                            break;
                        }
                    }
                    if (anotherPlayerFollowing)
                    {
                        Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.Quest1C").Value;
                    }
                    else
                    {
                        Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.Quest1").Value;
                        player.RedemptionQuest().followingBouncer = true;

                        if (!player.HasItemInAnyInventory(ItemType<SpiritLinkedBauble>()))
                        {
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<SpiritLinkedBauble>());
                            Main.npcChatCornerItem = ItemType<SpiritLinkedBauble>();
                        }
                    }
                }
                else
                {
                    player.RedemptionQuest().followingBouncer = false;
                    Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.Quest1B").Value;
                }
            }
        }
        public sealed class LostBaubleButton_BalvathBouncer : ChatButton
        {
            public override double Priority => 10.0;

            static bool IsFollowingLocalPlayer(Player player) => Main.myPlayer == player.whoAmI && player.RedemptionQuest().followingBouncer;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.BalvathBouncer.LostBauble").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<BalvathBouncer>() && npc.ai[2] == 0 && RedeQuest.nozaVar == 2 && IsFollowingLocalPlayer(player) && !player.HasItemInAnyInventory(ItemType<SpiritLinkedBauble>()) && !player.HasItemInAnyInventory(ItemType<TemplarBattlePlans>());

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.LostBauble").Value;
                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<SpiritLinkedBauble>());
                Main.npcChatCornerItem = ItemType<SpiritLinkedBauble>();
            }
        }
        public sealed class ExchangeButton_BalvathBouncer : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Exchange").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => ((npc.type == NPCType<BalvathBouncer>() && npc.ai[2] == 3) || npc.type == NPCType<Skivix_Sitting>()) && !RedeGlobalButton.talkActive;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (npc.type == NPCType<Skivix_Sitting>())
                {
                    if (player.HasItemInInventoryOrOpenVoidBag(ItemType<CasinoCoupon>()))
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Skivix.Throne.Exchange").Value;
                    else
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Skivix.Throne.ExchangeNoCoupons").Value;
                }
                else
                {
                    if (player.HasItemInInventoryOrOpenVoidBag(ItemType<CasinoCoupon>()))
                        Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.Exchange").Value;
                    else
                        Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.ExchangeNoCoupons").Value;
                }

                SoundEngine.PlaySound(SoundID.MenuTick);
                TradeUI.DisplayTradeUI(npc.type);
            }
        }
        public sealed class Button0_BalvathBouncer : HangingButtonBase
        {
            public override int NPCType => NPCType<BalvathBouncer>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player)
            {
                if (npc.ai[2] == 3)
                    return Mod.GetLocalization("DialogueBox.BalvathBouncer.Thothtoz.A" + TalkID).Value;

                return Mod.GetLocalization("DialogueBox.BalvathBouncer.A" + TalkID).Value;
            }
            public override Color? NewColor(NPC npc, Player player)
            {
                if (npc.ai[2] == 3)
                    return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Thothtoz0) ? Color.Gray : null;

                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Rhulek0) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (npc.ai[2] == 3)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.A" + TalkID).Value;
                    SaveLine(npc, Main.npcChatText);
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Thothtoz0);
                    return;
                }
                int maxLines = 2;
                string s = "Dialogue.BalvathBouncer.A" + TalkID;
                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Rhulek0);
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_BalvathBouncer : HangingButtonBase
        {
            public override int NPCType => NPCType<BalvathBouncer>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player)
            {
                if (npc.ai[2] == 3)
                    return Mod.GetLocalization("DialogueBox.BalvathBouncer.Thothtoz.B0").Value;

                return Mod.GetLocalization("DialogueBox.BalvathBouncer.B0").Value;
            }
            public override Color? NewColor(NPC npc, Player player)
            {
                if (npc.ai[2] == 3)
                    return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Thothtoz1) ? Color.Gray : null;

                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Rhulek1) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (npc.ai[2] == 3)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.B0").Value;
                    SaveLine(npc, Main.npcChatText);
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Thothtoz1);
                    return;
                }
                Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Rhulek1);
            }
        }
        public sealed class Button2_BalvathBouncer : HangingButtonBase
        {
            public override int NPCType => NPCType<BalvathBouncer>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player)
            {
                if (npc.ai[2] == 3)
                    return Mod.GetLocalization("DialogueBox.BalvathBouncer.Thothtoz.C0").Value;

                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Whiskey1))
                    return Mod.GetLocalization("DialogueBox.BalvathBouncer.C0B").Value;
                return Mod.GetLocalization("DialogueBox.BalvathBouncer.C0").Value;
            }
            public override Color? NewColor(NPC npc, Player player)
            {
                if (npc.ai[2] == 3)
                    return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Thothtoz2) ? Color.Gray : null;

                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Rhulek2) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (npc.ai[2] == 3)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.BalvathBouncer.Thothtoz.C0").Value;
                    SaveLine(npc, Main.npcChatText);
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Thothtoz2);
                    return;
                }
                string s = "Dialogue.BalvathBouncer.C0";
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Whiskey1))
                    s += "B";
                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Rhulek2);
            }
        }
        #endregion
    }
}