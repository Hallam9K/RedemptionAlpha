using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.CrossMod;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Templar;
using Redemption.Projectiles.Minions;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using Redemption.UI;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Redemption.NPCs.Bosses.Erhan
{
    [AutoloadBossHead]
    public class Erhan : ModRedeNPC
    {
        private Asset<Texture2D> ArmsTex;
        private Asset<Texture2D> HeadTex;
        private Asset<Texture2D> FallTex;
        private Asset<Texture2D> GroundedTex;
        private Asset<Texture2D> BoomedTex;
        public enum ActionState
        {
            Begin,
            Idle,
            Attacks,
            Fallen,
            Death,
            Bible,
            BibleAttacks,
            AAAAAAAAAAAH
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public int AITimer
        {
            get => (int)NPC.ai[1];
            set => NPC.ai[1] = value;
        }

        public ref float TimerRand => ref NPC.ai[2];

        public float[] oldrot = new float[5];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Erhan, Anglonic High Priest");
            Main.npcFrameCount[NPC.type] = 6;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 36),
                PortraitPositionYOverride = 8
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCHoly[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 2600;
            NPC.damage = 23;
            NPC.defense = 6;
            NPC.knockBackResist = 0f;
            NPC.width = 34;
            NPC.height = 60;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(0, 1, 25, 0);
            NPC.SpawnWithHigherTime(30);
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.dontTakeDamage = true;
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossErhan");

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Psychic] *= .9f;
        }
        public static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Epidotra.Value : null;
        public static readonly SoundStyle voice = CustomSounds.JoeVoice with { Pitch = -0.2f };

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
        public override bool CheckActive()
        {
            return AIState != ActionState.Death;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0 && !Spared && AIState == ActionState.Death)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.GoldFlame, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/ErhanGore1").Type, 1);
                for (int i = 0; i < 2; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/ErhanGore2").Type, 1);
                for (int i = 0; i < 10; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(8), Find<ModGore>("Redemption/ErhanGore3").Type, 1);

            }
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance);
            NPC.damage = (int)(NPC.damage * 0.8f);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            int nameIndex = bestiaryEntry.Info.FindIndex(e => e is NamePlateInfoElement);
            if (nameIndex != -1)
            {
                bestiaryEntry.Info[nameIndex] = new NamePlateInfoElement(this.GetLocalizationKey("ShortName"), Type);
                bestiaryEntry.Info.Insert(nameIndex + 1, new NamePlateInfoElement(this.GetLocalizationKey("Title"), Type));
                bestiaryEntry.Icon = new UnlockableNPCEntryIcon(Type, overrideNameKey: this.GetLocalizationKey("DisplayName"));
            }

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.DayTime,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Erhan"))
            });
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.BossBag(ItemType<ErhanBag>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<ErhanTrophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<ErhanRelic>()));

            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<DevilsAdvocate>(), 4));

            LeadingConditionRule notExpertRule = new(new Conditions.NotExpert());

            notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemType<ErhanHelmet>(), 7));

            notExpertRule.OnSuccess(ItemDropRule.FewFromOptions(2, 1,
                ItemType<Bindeklinge>(),
                ItemType<HolyBible>(),
                ItemType<HallowedHandGrenade>(),
                ItemType<ErhanMagnifyingGlass>(),
                ItemType<SacredDagger>()));

            npcLoot.Add(notExpertRule);
        }

        public override void OnKill()
        {
            if (!Spared)
            {
                // Live Buck Reaction
                int buck = NPC.FindFirstNPC(NPCType<Buck>());
                if (buck >= 0 && Main.npc[buck].active && Main.npc[buck].Sight(NPC, 1200, false, false))
                {
                    (Main.npc[buck].ModNPC as Buck)?.SawErhanKill = true;
                    Main.npc[buck].netUpdate = true;
                }

                if (RedeBossDowned.erhanDeath < 3)
                {
                    RedeBossDowned.erhanDeath = 3;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }
            }

            if (!RedeBossDowned.downedErhan)
            {
                string fight = Spared ? Language.GetTextValue("Mods.Redemption.GenericTerms.Words.Fighting") : Language.GetTextValue("Mods.Redemption.GenericTerms.Words.Slaying");
                RedeWorld.Alignment -= Spared ? 1 : 3;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.DemonScroll2", fight), 240, 30, 0, Color.DarkGoldenrod);
            }
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedErhan, -1);
        }
        public override bool ModifyDeathMessage(ref NetworkText customText, ref Color color)
        {
            if (!Spared)
            {
                customText = NetworkText.FromKey(Mod.GetLocalizationKey("StatusMessage.Other.Slain"), NPC.GetFullNetName());
                color = Color.Red;
            }
            return true;
        }
        private void AttackChoice()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int attempts = 0;
            while (attempts == 0)
            {
                if (CopyList == null || CopyList.Count == 0)
                    CopyList = new List<int>(AttackList);
                ID = CopyList[Main.rand.Next(0, CopyList.Count)];
                CopyList.Remove(ID);
                NPC.netUpdate = true;

                if (ID == 4 && AttackNumber <= 5)
                    continue;

                AttackNumber++;
                attempts++;
            }
        }
        private void BibleAttackChoice()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (BibleCopyList == null || BibleCopyList.Count == 0)
                BibleCopyList = new List<int>(BibleAttackList);

            BibleID = BibleCopyList[Main.rand.Next(0, BibleCopyList.Count)];
            BibleCopyList.Remove(BibleID);
            NPC.netUpdate = true;
        }

        private readonly List<int> AttackList = new() { 0, 1, 2, 3, 4 };
        private List<int> CopyList = null;
        private readonly List<int> BibleAttackList = new() { 3, 4, 5, 6 };
        private List<int> BibleCopyList = null;

        private float move;
        private float speed = 6;
        private int AttackNumber;
        private float TimerRand2;
        private bool Spared;
        private float FloatTimer;
        private Vector2 playerOrigin;
        public readonly Vector2 modifier = new(0, -200);

        protected bool spawned = false;
        private int ID { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
        public int BibleID;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(BibleID);
            writer.Write(AttackNumber);
            writer.Write(TimerRand2);
            writer.Write(Spared);
            writer.Write(FloatTimer);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            BibleID = reader.ReadInt32();
            AttackNumber = reader.ReadInt32();
            TimerRand2 = reader.ReadInt32();
            Spared = reader.ReadBoolean();
            FloatTimer = reader.ReadSingle();
        }

        public override bool SpecialNPCTargets(NPC target)
        {
            return NPCLists.Undead.Contains(target.type) || NPCLists.Skeleton.Contains(target.type) || NPCLists.Demon.Contains(target.type);
        }
        public override bool BlacklistNPCTargets(NPC target) => target.townNPC || NPCLists.GoodEnemy.Contains(target.type);

        private static float MoveTargetY(Player player)
        {
            float targetLevel = BaseWorldGen.GetFirstTileFloor((int)player.Center.X / 16, (int)player.Center.Y / 16, true, true) * 16;
            if (targetLevel > player.Center.Y + 350)
                targetLevel = player.Center.Y;

            return targetLevel;
        }

        public override void AI()
        {
            if (!spawned)
            {
                if (!Main.dedServ)
                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

                SoundEngine.PlaySound(SoundID.Item68, NPC.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 14;
                HolyFlare = true;
                TeleGlow = true;
                spawned = true;
                NPC.netUpdate = true;
            }

            TargetPlayerByDefault();

            if (NPC.DespawnHandler(1))
                return;

            Entity attacker = Attacker();
            SetPlayerTarget();
            Player player = GetPlayerTarget();

            if (AIState is not ActionState.Fallen && AIState is not ActionState.Death && AIState is not ActionState.Bible)
            {
                NPC.LookAtEntity(attacker);
                NPC.position.Y += (float)Math.Sin(FloatTimer++ / 15) / 3;
            }

            switch (AIState)
            {
                case ActionState.Begin:
                    TargetPlayer();
                    switch (TimerRand)
                    {
                        case 0:
                            TimerRand = 1;
                            break;
                        case 1:
                            if (RedeBossDowned.erhanDeath <= 0)
                            {
                                if (AITimer == 0)
                                {
                                    ArmType = 2;

                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.1"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier, 1));
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);

                                    AITimer = 1;
                                }
                                if (AITimer >= 129)
                                {
                                    AITimer++;
                                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Medium, 1200, 2400, 1200);
                                }
                                if (AITimer == 130)
                                {
                                    ArmType = 0;

                                    if (PlayerTarget >= 0 && Main.player[PlayerTarget].InModBiome<TemplarCampBiome>())
                                    {
                                        DialogueChain chain = new();
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.TemplarCamp2"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier))
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.TemplarCamp3"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier))
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.TemplarCamp4"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier, 4));
                                        chain.OnEndTrigger += Chain_OnEndTrigger;
                                        ChatUI.Display();
                                        ChatUI.Add(chain);
                                    }
                                    else
                                    {
                                        DialogueChain chain = new();
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.2"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier)) // 174
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.3"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier)) // 248
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.4"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier)) // 186
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.5"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier, 2)); // 248
                                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                        chain.OnEndTrigger += Chain_OnEndTrigger;
                                        ChatUI.Display();
                                        ChatUI.Add(chain);
                                    }
                                }
                                if (AITimer >= 2000)
                                {
                                    player.Redemption().yesChoice = false;
                                    player.Redemption().noChoice = false;

                                    YesNoUI.DisplayYesNoButtons(Main.LocalPlayer, Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.Sorry"), Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.Fight"), new Vector2(0, 28), new Vector2(0, 28), .6f, .6f);

                                    TimerRand = 2;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            else
                            {
                                if (AITimer++ == 0)
                                {
                                    DialogueChain chain = new();
                                    if (PlayerTarget >= 0 && Main.player[PlayerTarget].ZoneUnderworldHeight)
                                    {
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Resummon.Underworld.1"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, .3f, 0, false, null, Bubble, null, modifier));
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Resummon.Underworld.2"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier));
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Resummon.Underworld.3"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier));
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Resummon.Underworld.4"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 1, 0, false, null, Bubble, null, modifier, 4));
                                    }
                                    else
                                    {
                                        FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Erhan.Name", "Mods.Redemption.TitleCard.Erhan.Modifier", 160, true, Color.Goldenrod, Color.Goldenrod, Color.Red, Color.Goldenrod, "Holy Inquisition", "MaestroVGM");

                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Resummon.Normal"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier, 2));
                                    }
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }

                                if (AITimer >= 2000)
                                {
                                    if (!Main.dedServ)
                                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossErhan");

                                    TimerRand = 0;
                                    AITimer = 0;
                                    NPC.dontTakeDamage = false;
                                    AIState = ActionState.Idle;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 2:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Medium, 1200, 2400, 1200);

                            if (player.Redemption().yesChoice)
                            {
                                if (RedeBossDowned.erhanDeath == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeQuest.adviceSeen[(int)RedeQuest.Advice.Erhan] = true;
                                    RedeQuest.SyncData();

                                    RedeBossDowned.erhanDeath = 1;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossErhan")] = 0f;
                                }

                                TimerRand = 3;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            else if (player.Redemption().noChoice)
                            {
                                TimerRand = 4;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Medium, 1200, 2400, 1200);

                            if (AITimer++ == 0)
                            {
                                DialogueChain chain2 = new();
                                chain2.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.7"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 1f, 0.5f, true, null, Bubble, null, modifier))
                                     .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.8"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier))
                                     .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.9"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier, 4));
                                chain2.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain2.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain2);
                            }
                            break;
                        case 4:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Medium, 1200, 2400, 1200);

                            if (AITimer++ == 5)
                            {
                                string ext = Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.6Ext");
                                if (Main.rand.NextBool(10))
                                    ext = Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.6Ext2");

                                string s = Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Intro.6", ext);

                                DialogueChain chain3 = new();
                                chain3.Add(new(NPC, s, Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier, 2));
                                chain3.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain3.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain3);
                            }

                            if (AITimer >= 2000)
                            {
                                FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Erhan.Name", "Mods.Redemption.TitleCard.Erhan.Modifier", 120, false, Color.Goldenrod, Color.Goldenrod, Color.Red, Color.Goldenrod, "Holy Inquisition", "MaestroVGM");

                                if (!Main.dedServ)
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossErhan");

                                if (RedeBossDowned.erhanDeath == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeQuest.adviceSeen[(int)RedeQuest.Advice.Erhan] = true;
                                    RedeQuest.SyncData();

                                    RedeBossDowned.erhanDeath = 1;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                ArmType = 0;
                                HeadFrameY = 0;

                                TimerRand = 0;
                                AITimer = 0;
                                NPC.dontTakeDamage = false;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    if (AITimer++ < 2)
                    {
                        move = NPC.Center.X;
                        speed = 9;
                    }

                    NPC.Move(new Vector2(move, MoveTargetY(player) - 250), speed, 50, false);
                    MoveClamp();
                    if (NPC.DistanceSQ(player.Center) > 800 * 800)
                        speed *= 1.03f;
                    else if (NPC.velocity.Length() > 9 && NPC.DistanceSQ(player.Center) <= 800 * 800)
                        speed *= 0.96f;

                    if (AITimer > 80)
                    {
                        if (AttackNumber != 0 && AttackNumber % 5 == 0)
                        {
                            if (Main.expertMode)
                            {
                                TimerRand = 0;
                                AIState = ActionState.Bible;
                            }
                            else
                                AIState = ActionState.Fallen;
                        }
                        else
                        {
                            AttackChoice();
                            AIState = ActionState.Attacks;
                        }
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Attacks:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (ID)
                    {
                        #region Lightmass
                        case 0:
                            AITimer++;
                            if (AITimer < 60)
                                NPC.Move(new Vector2(player.Center.X + (40 * NPC.spriteDirection), MoveTargetY(player) - 250), 10, 40, false);
                            else
                                NPC.velocity *= 0.96f;

                            if (AITimer == 80)
                                ArmType = 1;
                            if (AttackNumber > 5)
                            {
                                if (AITimer >= 100 && AITimer % (AttackNumber > 10 ? 8 : 12) == 0 && AITimer <= 130)
                                {
                                    TeleGlow = true;
                                    TeleGlowTimer = 0;

                                    for (var i = 0; i < Main.rand.Next(4, 7); i++)
                                        Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage,
                                            new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), SoundID.Item101);
                                }
                            }
                            else
                            {
                                if (AITimer == 100 || (Main.rand.NextBool(2) ? AITimer == 120 : AITimer == -1))
                                {
                                    TeleGlow = true;
                                    TeleGlowTimer = 0;

                                    for (var i = 0; i < Main.rand.Next(4, 7); i++)
                                        Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage,
                                            new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), SoundID.Item101);
                                }
                            }

                            if (AITimer == 140)
                                ArmType = 0;

                            if (AITimer >= 200)
                            {
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        #endregion

                        #region Scorching Rays
                        case 1:
                            if (AITimer++ < 2)
                            {
                                move = NPC.Center.X;
                                speed = 7;
                            }
                            NPC.Move(new Vector2(move, MoveTargetY(player) - 250), speed, 50, false);
                            MoveClamp();
                            if (NPC.DistanceSQ(player.Center) > 800 * 800)
                                speed *= 1.03f;
                            else if (NPC.velocity.Length() > 9 && NPC.DistanceSQ(player.Center) <= 800 * 800)
                                speed *= 0.96f;

                            if (AITimer == 20)
                            {
                                HeadFrameY = 1;
                                ArmType = 2;
                            }

                            if (AITimer == 40)
                                Shoot(new Vector2(player.Center.X, player.Center.Y - 600),
                                    ProjectileType<ScorchingRay>(), (int)(NPC.damage * 1.5f),
                                    new Vector2(Main.rand.NextFloat(-1, 1), 10), SoundID.Item162);

                            if (AITimer >= 70 && AITimer % 30 == 0 && AITimer <= 220)
                                Shoot(new Vector2(player.Center.X + Main.rand.Next(-600, 600), player.Center.Y - 600),
                                        ProjectileType<ScorchingRay>(), (int)(NPC.damage * 1.5f),
                                        new Vector2(Main.rand.NextFloat(-1, 1), 10), SoundID.Item162);

                            if (AttackNumber > 5 && AITimer >= 80 && AITimer % 80 == 0 && AITimer <= 360)
                            {
                                TeleGlow = true;
                                TeleGlowTimer = 0;
                                for (var i = 0; i < Main.rand.Next(4, 7); i++)
                                    Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage,
                                        new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), SoundID.Item101);
                            }
                            if (AITimer == 340)
                            {
                                HeadFrameY = 0;
                                ArmType = 0;
                            }

                            if (AITimer >= 350)
                            {
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        #endregion

                        #region Holy Spears
                        case 2:
                            AITimer++;
                            if (AITimer < 80)
                                NPC.Move(new Vector2(player.Center.X + (40 * NPC.spriteDirection), player.Center.Y - 300), 10, 40, false);
                            else
                                NPC.velocity *= 0.5f;

                            if (AITimer == 80)
                                ArmType = 1;
                            if (AITimer >= 90 && AITimer % 5 == 0 && AITimer <= 130)
                            {
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
                                TimerRand += (float)Math.PI / 15;
                                if (TimerRand > (float)Math.PI)
                                {
                                    TimerRand -= (float)Math.PI * 2;
                                }

                                Shoot(NPC.Center, ProjectileType<HolySpear_Proj>(), NPC.damage,
                                    new Vector2(0.1f, 0).RotatedBy(TimerRand + Math.PI / 2), SoundID.Item125);
                                Shoot(NPC.Center, ProjectileType<HolySpear_Proj>(), NPC.damage,
                                    new Vector2(0.1f, 0).RotatedBy(-TimerRand + Math.PI / 2), SoundID.Item125);

                                Shoot(NPC.Center, ProjectileType<HolySpear_Tele>(), 0,
                                    new Vector2(0.1f, 0).RotatedBy(TimerRand + Math.PI / 2), SoundID.Item1);
                                Shoot(NPC.Center, ProjectileType<HolySpear_Tele>(), 0,
                                        new Vector2(0.1f, 0).RotatedBy(-TimerRand + Math.PI / 2), SoundID.Item1);
                            }
                            if (AttackNumber > 5)
                            {
                                if (AITimer > 130 && AITimer % 5 == 0 && AITimer <= 165)
                                {
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
                                    TimerRand -= (float)Math.PI / 13;
                                    if (TimerRand > (float)Math.PI)
                                    {
                                        TimerRand -= (float)Math.PI * 2;
                                    }

                                    Shoot(NPC.Center, ProjectileType<HolySpear_Proj>(), NPC.damage,
                                        new Vector2(0.1f, 0).RotatedBy(TimerRand + Math.PI / 2), SoundID.Item125, 1);
                                    Shoot(NPC.Center, ProjectileType<HolySpear_Proj>(), NPC.damage,
                                        new Vector2(0.1f, 0).RotatedBy(-TimerRand + Math.PI / 2), SoundID.Item125, 1);

                                    Shoot(NPC.Center, ProjectileType<HolySpear_Tele>(), 0,
                                        new Vector2(0.1f, 0).RotatedBy(TimerRand + Math.PI / 2), SoundID.Item1);
                                    Shoot(NPC.Center, ProjectileType<HolySpear_Tele>(), 0,
                                            new Vector2(0.1f, 0).RotatedBy(-TimerRand + Math.PI / 2), SoundID.Item1);
                                }
                            }
                            if (Main.getGoodWorld && AttackNumber > 5 && AITimer == 110)
                            {
                                TeleGlow = true;
                                TeleGlowTimer = 0;
                                for (var i = 0; i < Main.rand.Next(6, 8); i++)
                                    Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage,
                                        new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), SoundID.Item101, 1);
                            }
                            if (AttackNumber > 5 ? AITimer == 180 : AITimer == 150)
                                ArmType = 0;

                            if (AttackNumber > 5 ? AITimer >= 200 : AITimer >= 160)
                            {
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        #endregion

                        #region Holy Phalanx
                        case 3:
                            AITimer++;
                            if (AITimer < 80)
                                NPC.Move(new Vector2(player.Center.X + (40 * NPC.spriteDirection), MoveTargetY(player) - 270), 10, 40, false);
                            else
                                NPC.velocity *= 0.5f;

                            if (AITimer == 80)
                                ArmType = 1;
                            if (AITimer == 80)
                            {
                                for (int i = 0; i < 2; i++)
                                    Shoot(new Vector2(player.Center.X + 600 * (i == 0 ? -1 : 1), player.Center.Y - 600), ProjectileType<ScorchingRay>(), (int)(NPC.damage * 1.5f), new Vector2(Main.rand.NextFloat(-1, 1), 10), SoundID.Item162);
                            }
                            if (AITimer >= 90 && AITimer % 7 == 0 && AITimer <= 130)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slice3, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item125, NPC.Center);
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<HolyPhalanx_Proj>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, TimerRand * 7, TimerRand * 60, NPC.whoAmI);
                                TimerRand++;
                            }
                            if (AttackNumber >= 5 ? AITimer == 130 : AITimer == 200)
                                ArmType = 0;

                            if (AttackNumber >= 5 ? AITimer == 150 : AITimer >= 220)
                            {
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        #endregion

                        #region Ray of Guidance
                        case 4:
                            if (AITimer++ < 2)
                            {
                                move = NPC.Center.X;
                                speed = 7;
                            }
                            NPC.Move(new Vector2(move, MoveTargetY(player) - 250), speed, 50, false);
                            MoveClamp();
                            if (NPC.DistanceSQ(player.Center) > 800 * 800)
                                speed *= 1.03f;
                            else if (NPC.velocity.Length() > 9 && NPC.DistanceSQ(player.Center) <= 800 * 800)
                                speed *= 0.96f;

                            if (AITimer == 20)
                            {
                                HeadFrameY = 1;
                                ArmType = 2;
                            }

                            if (AITimer == 40)
                            {
                                Shoot(new Vector2(player.Center.X + (Main.rand.NextBool(2) ? 300 : -300), player.Center.Y - 800),
                                    ProjectileType<RayOfGuidance>(), (int)(NPC.damage * 2f),
                                    Vector2.Zero, SoundID.Item162);
                            }

                            if (AttackNumber > 7)
                            {
                                if (AITimer >= 60 && AITimer % 60 == 0 && AITimer <= 360)
                                {
                                    Shoot(new Vector2(player.Center.X + (Main.rand.Next(600, 900) *
                                        (Main.rand.NextBool() ? -1 : 1)), player.Center.Y - 600), ProjectileType<ScorchingRay>(),
                                        (int)(NPC.damage * 1.5f), new Vector2(Main.rand.NextFloat(-1, 1), 10), SoundID.Item162);
                                }
                            }
                            if (AITimer >= 80 && AITimer % 80 == 0 && AITimer <= 360)
                            {
                                TeleGlow = true;
                                TeleGlowTimer = 0;
                                for (var i = 0; i < Main.rand.Next(4, 7); i++)
                                    Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage,
                                        new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), SoundID.Item101);

                            }
                            if (AITimer == 420)
                            {
                                HeadFrameY = 0;
                                ArmType = 0;
                            }

                            if (AITimer >= 440)
                            {
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                            #endregion
                    }
                    break;
                case ActionState.Bible:
                    switch (TimerRand)
                    {
                        case 0:
                            if (AITimer++ < 2)
                            {
                                move = NPC.Center.X;
                                speed = 9;
                            }
                            if (AITimer < 50)
                            {
                                NPC.Move(new Vector2(move, MoveTargetY(player) - 250), speed, 50, false);
                                MoveClamp();
                                if (NPC.DistanceSQ(player.Center) > 800 * 800)
                                    speed *= 1.03f;
                                else if (NPC.velocity.Length() > 9 && NPC.DistanceSQ(player.Center) <= 800 * 800)
                                    speed *= 0.96f;
                            }
                            else
                                NPC.velocity *= 0.8f;

                            if (AITimer == 60)
                            {
                                ArmType = 3;
                                HeadFrameY = 2;
                                BibleAttackChoice();
                                Shoot(NPC.Center + new Vector2(80 * NPC.spriteDirection, 20), ProjectileType<Erhan_Bible>(), NPC.damage, new Vector2(0, -1), CustomSounds.Choir);
                            }
                            if (AITimer == 180)
                            {
                                ArmType = 0;
                                HeadFrameY = 0;
                            }
                            break;
                        case 1:
                            NPC.LookAtEntity(attacker);
                            if (AITimer++ < 2)
                            {
                                move = NPC.Center.X;
                                speed = 9;
                            }
                            NPC.Move(new Vector2(move, MoveTargetY(player) - 300), speed, 50, false);
                            MoveClamp();
                            if (NPC.DistanceSQ(player.Center) > 800 * 800)
                                speed *= 1.03f;
                            else if (NPC.velocity.Length() > 9 && NPC.DistanceSQ(player.Center) <= 800 * 800)
                                speed *= 0.96f;

                            if (AITimer >= 460)
                            {
                                if (AITimer <= 460 + 120 && Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                                {
                                    NPC.Move(player.Center - new Vector2(0, 50), speed * 2, 20, false);
                                    break;
                                }
                                NPC.velocity *= 0;
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Fallen;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NPC.LookAtEntity(player);
                            if (AITimer++ < 2)
                            {
                                playerOrigin = player.Center;

                                for (var i = 0; i < 2; i++)
                                    Shoot(new Vector2(player.Center.X + 800 * (i == 0 ? -1 : 1), player.Center.Y - 600), ProjectileType<ScorchingRay>(), (int)(NPC.damage * 1.5f), new Vector2(Main.rand.NextFloat(-1, 1), 10), SoundID.Item162);

                                NPC.netUpdate = true;
                            }
                            if (AITimer == 100 || AITimer == 200 || AITimer == 300)
                            {
                                for (var i = 0; i < 2; i++)
                                    Shoot(new Vector2(playerOrigin.X + 800 * (i == 0 ? -1 : 1), playerOrigin.Y - 600), ProjectileType<ScorchingRay>(), (int)(NPC.damage * 1.5f), new Vector2(Main.rand.NextFloat(-1, 1), 10), SoundID.Item162);
                            }
                            if (AITimer < 120)
                                NPC.Move(new Vector2(playerOrigin.X + 600, MoveTargetY(player) - 270), 18, 20, false);
                            else if (AITimer >= 80 && AITimer < 220)
                                NPC.velocity *= 0.5f;

                            if (AITimer == 120)
                                ArmType = 1;
                            if (AITimer >= 130 && AITimer % 7 == 0 && AITimer <= 170 && Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slice3, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item125, NPC.Center);

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<HolyPhalanx_Proj>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, TimerRand2 * 7, TimerRand2 * 60, NPC.whoAmI);
                                TimerRand2++;
                                NPC.netUpdate = true;
                            }
                            if (AITimer >= 220)
                            {
                                NPC.Move(new Vector2(playerOrigin.X - 600, MoveTargetY(player) - 270), 6, 40, false);
                            }
                            if (AITimer == 240)
                                ArmType = 0;
                            if (AITimer >= 460)
                            {
                                if (AITimer <= 460 + 120 && Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                                {
                                    NPC.Move(player.Center - new Vector2(0, 50), speed * 2, 30, false);
                                    break;
                                }
                                NPC.velocity *= 0;
                                TimerRand = 0;
                                TimerRand2 = 0;
                                AITimer = 0;
                                AIState = ActionState.Fallen;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Fallen:
                    switch (TimerRand)
                    {
                        case 0:
                            NPC.velocity *= 0.96f;
                            if (NPC.velocity.Length() <= 1)
                            {
                                NPC.velocity.X = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            AITimer++;
                            NPC.noGravity = false;
                            NPC.noTileCollide = false;
                            if ((AITimer > 5 && NPC.velocity.Y == 0) || AITimer > 300)
                            {
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            AITimer++;
                            if (AITimer < 60)
                            {
                                for (int k = 0; k < 3; k++)
                                {
                                    Vector2 vector;
                                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                    vector.X = (float)(Math.Sin(angle) * 100);
                                    vector.Y = (float)(Math.Cos(angle) * 100);
                                    Dust dust2 = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustID.GoldFlame, Scale: 2)];
                                    dust2.noGravity = true;
                                    dust2.velocity = dust2.position.DirectionTo(NPC.Center) * 15f;
                                    Vector2 vector2;
                                    double angle2 = Main.rand.NextDouble() * 2d * Math.PI;
                                    vector2.X = (float)(Math.Sin(angle2) * 200);
                                    vector2.Y = (float)(Math.Cos(angle2) * 200);
                                    Dust dust = Main.dust[Dust.NewDust(NPC.Center + vector2, 2, 2, DustType<DustSpark2>(), newColor: new Color(255, 255, 140, 0), Scale: 1f)];
                                    dust.noGravity = true;
                                    dust.velocity = dust.position.DirectionTo(NPC.Center) * 10f;
                                }
                            }

                            if (AITimer % 20 == 0 && AITimer < 60)
                            {
                                SoundEngine.PlaySound(SoundID.Item28 with { Pitch = TimerRand2 }, NPC.position);
                                TimerRand2 += 0.1f;
                            }

                            if (AITimer == 60)
                            {
                                DustHelper.DrawCircle(NPC.Center, DustID.GoldFlame, 5, 5, 5, 1, 2, nogravity: true);

                                for (var i = 0; i < 4; i++)
                                    Shoot(NPC.Center, ProjectileType<Erhan_HolyShield>(), 0, Vector2.Zero, SoundID.Item29, NPC.whoAmI, i);
                            }

                            if (RedeBossDowned.erhanDeath < 2)
                            {
                                if (AITimer == 60)
                                {
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interval.1"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier)) // 184
                                         .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interval.2"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier)); // 238
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if (AITimer == 500)
                                {
                                    Dialogue d1 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interval.3"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier); // 354
                                    ChatUI.Display();
                                    ChatUI.Add(d1);
                                }
                            }
                            if (AITimer >= (RedeBossDowned.erhanDeath < 2 ? 500 : 360))
                            {
                                if (RedeBossDowned.erhanDeath < 2 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeBossDowned.erhanDeath = 2;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                AttackNumber++;
                                NPC.noGravity = true;
                                NPC.noTileCollide = true;
                                AITimer = 0;
                                TimerRand = 0;
                                TimerRand2 = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Death:

                    if (!Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

                    if (RedeBossDowned.downedErhan)
                    {
                        if (AITimer++ == 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item68, NPC.position);
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 14;
                            TeleGlow = true;
                            HolyFlare = true;
                            NPC.alpha = 255;
                        }
                        if (AITimer >= 5)
                        {
                            NPC.DeathSound = null;
                            Spared = true;
                            NPC.dontTakeDamage = false;
                            NPC.netUpdate = true;

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                NPC.StrikeInstantKill();
                        }
                    }
                    else
                    {
                        switch (TimerRand)
                        {
                            case 0:
                                NPC.noGravity = true;
                                NPC.noTileCollide = true;

                                if (AITimer++ == 0)
                                {
                                    NPC.dontTakeDamage = true;
                                    NPC.netUpdate = true;
                                }
                                if (AITimer < 120)

                                    NPC.Move(new Vector2(player.Center.X - 250 * NPC.spriteDirection, MoveTargetY(player) - 250), 7, 30);
                                else
                                    NPC.velocity *= 0.9f;
                                if (AITimer >= 180)
                                {
                                    ArmType = 0;
                                    HeadFrameY = 0;
                                    NPC.velocity *= 0;
                                    TimerRand = 1;
                                    AITimer = 0;
                                }
                                break;
                            case 1:
                                ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.High, 0, 0, 0);
                                NPC.velocity *= 0.9f;

                                if (AITimer++ == 10)
                                {
                                    ID = 0;
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Defeat.1"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier)) // 176
                                            .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Defeat.2"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier)) // 114
                                            .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Defeat.3"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 1.6f, .3f, true, null, Bubble, null, modifier, 3)); // 166
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if (PlayerTarget >= 0 && Main.player[PlayerTarget].InModBiome<TemplarCampBiome>())
                                {
                                    if (AITimer == 1516)
                                    {
                                        ArmType = 2;
                                        HeadFrameY = 1;

                                        DialogueChain chain = new();
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Defeat.TemplarCamp4"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier, 4));
                                        chain.OnEndTrigger += Chain_OnEndTrigger;
                                        ChatUI.Display();
                                        ChatUI.Add(chain);
                                    }
                                }
                                else
                                {
                                    if (AITimer == 1516)
                                    {
                                        ArmType = 1;

                                        Shoot(NPC.Center + new Vector2(40 * NPC.spriteDirection, -80), ProjectileType<HolyHandGrenadeOfAnglon>(), 0, Vector2.Zero, SoundID.Item30);
                                    }
                                    if (AITimer == 1536)
                                    {
                                        DialogueChain chain = new();
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Defeat.4"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier)) // 116
                                                .Add(new(NPC, "[@f]...", Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2.16f, 0, false, null, Bubble, null, modifier)) // 136
                                                .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Defeat.5"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, .16f, 0, false, null, Bubble, null, modifier)); // 66
                                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                        ChatUI.Display();
                                        ChatUI.Add(chain);
                                    }
                                }

                                if (AITimer >= 3000)
                                {
                                    HeadFrameY = 0;
                                    ArmType = 0;
                                    AITimer = 0;
                                    TimerRand = 2;
                                }
                                break;
                            case 2:
                                ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.High, 0, 0, 0);

                                int dustIndex1 = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0f, 0f, 100, default, 3f);
                                Main.dust[dustIndex1].noGravity = true;
                                Dust dust = Main.dust[dustIndex1];
                                dust.velocity.X = 0f;
                                dust.velocity.Y = -5f;
                                if (AITimer++ >= 80)
                                {
                                    NPC.noGravity = false;
                                    NPC.noTileCollide = false;
                                    if ((AITimer > 85 && (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false))) || AITimer > 300)
                                    {
                                        if (Main.netMode != NetmodeID.MultiplayerClient)
                                        {
                                            for (int i = 0; i < NPC.buffTime.Length; i++)
                                            {
                                                NPC.buffTime[i] = 0;
                                                NPC.buffType[i] = 0;
                                            }

                                            if (Main.netMode == NetmodeID.Server)
                                                NetMessage.SendData(MessageID.NPCBuffs, number: NPC.whoAmI);
                                        }

                                        for (int i = 0; i < 20; i++)
                                        {
                                            int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, Alpha: 100, Scale: 3f);
                                            Main.dust[dustIndex].noGravity = true;
                                            Main.dust[dustIndex].velocity *= 2;
                                        }
                                        AITimer = 0;
                                        TimerRand = 3;
                                    }
                                }
                                break;
                            case 3:
                                NPC.noGravity = false;
                                NPC.noTileCollide = false;
                                NPC.Redemption().BlockFastForwardDialogue = true;
                                NPC.Redemption().mercy = true;

                                if (AITimer++ == 30)
                                {
                                    foreach (NPC npc in Main.ActiveNPCs)
                                    {
                                        if (!npc.friendly || !npc.Redemption().spiritSummon)
                                            continue;

                                        if (npc.target != NPC.WhoAmIToTargettingIndex)
                                            continue;

                                        npc.target = -1;
                                    }

                                    NPC.life = 10;
                                    NPC.dontTakeDamage = false;
                                    NPC.chaseable = false;
                                    NPC.netUpdate = true;

                                    Shoot(NPC.Center, ProjectileType<ProjDeath>(), 0, Vector2.Zero);
                                }
                                if (AITimer == 60)
                                {
                                    Dialogue d1 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Choice.1"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier); // 216
                                    ChatUI.Display();
                                    ChatUI.Add(d1);
                                }
                                if (AITimer == 300)
                                {
                                    Dialogue d2 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Choice.2"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier); // 238
                                    ChatUI.Display();
                                    ChatUI.Add(d2);
                                }
                                if (AITimer == 600)
                                {
                                    Dialogue d3 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Choice.3"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier); // 228
                                    ChatUI.Display();
                                    ChatUI.Add(d3);
                                }
                                if (AITimer == 1200)
                                {
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Choice.4"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, 0, false, null, Bubble, null, modifier, 5)); // 184
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                    Spared = true;
                                    NPC.dontTakeDamage = true;
                                    NPC.netUpdate = true;
                                }
                                if (AITimer == 2384)
                                {
                                    SoundEngine.PlaySound(SoundID.Item68, NPC.position);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 14;
                                    TeleGlow = true;
                                    HolyFlare = true;
                                    NPC.alpha = 255;
                                }
                                if (AITimer >= 2389)
                                {
                                    NPC.DeathSound = null;
                                    NPC.dontTakeDamage = false;
                                    NPC.netUpdate = true;

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                        NPC.StrikeInstantKill();
                                }
                                break;
                        }
                    }
                    break;
                case ActionState.AAAAAAAAAAAH:
                    NPC.velocity *= 0;
                    NPC.position += RedeHelper.Spread(1);
                    ArmType = 2;
                    HeadFrameY = 1;

                    if (AITimer++ >= 220)
                    {
                        ArmType = 0;
                        HeadFrameY = 0;

                        TimerRand = 0;
                        TimerRand2 = 0;
                        AITimer = 0;
                        AIState = ActionState.Fallen;
                        NPC.netUpdate = true;
                    }
                    break;
            }
            if (((AIState is ActionState.Fallen && TimerRand != 0) ||
                (AIState is ActionState.Death && (int)TimerRand == 3)) && TimerRand > 1)
                NPC.behindTiles = true;
            else
                NPC.behindTiles = false;
        }
        public override void PostAI()
        {
            Visuals();
        }
        private void Visuals()
        {
            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
                oldrot[k] = oldrot[k - 1];
            oldrot[0] = NPC.rotation;
            if (HolyFlare)
            {
                HolyFlareTimer++;
                if (HolyFlareTimer > 60)
                {
                    HolyFlare = false;
                    HolyFlareTimer = 0;
                }
            }
            if (TeleGlow)
            {
                TeleGlowTimer += 3;
                if (TeleGlowTimer > 60)
                {
                    TeleGlow = false;
                    TeleGlowTimer = 0;
                }
            }
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "b":
                    if (!Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossErhan");
                    EmoteBubble.NewBubble(1, new WorldUIAnchor(NPC), 200);
                    ArmType = 2;
                    HeadFrameY = 1;
                    break;
                case "c":
                    ArmType = 0;
                    HeadFrameY = 0;
                    break;
                case "f":
                    ID = 1;
                    EmoteBubble.NewBubble(87, new WorldUIAnchor(NPC), 60);
                    break;
                case "g":
                    HeadFrameY = 1;
                    break;
                case "h":
                    AITimer = 3000;
                    break;
                case "j":
                    ArmType = 2;
                    HeadFrameY = 1;
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            switch (ID)
            {
                case 1:
                    AITimer = 129;
                    break;
                case 2:
                    AITimer = 2000;
                    break;
                case 3:
                    AITimer = 1466;
                    break;
                case 4:
                    SoundEngine.PlaySound(SoundID.Item68, NPC.position);
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 14;
                    RedeDraw.SpawnExplosion(NPC.Center, Color.White, 6, 0, scale: 2, noDust: true, tex: "Redemption/Textures/HolyGlow3");
                    RedeDraw.SpawnExplosion(NPC.Center, Color.White, 6, 0, scale: 3, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                    NPC.active = false;
                    break;
                case 5:
                    AITimer = 2383;
                    break;
            }
        }

        public override bool? CanBeHitByProjectile(Projectile projectile)
        {
            if (AIState is ActionState.Death && projectile.type == ProjectileID.FallingStar)
                return false;
            return base.CanBeHitByProjectile(projectile);
        }
        public override bool CanBeHitByNPC(NPC attacker)
        {
            if (AIState is ActionState.Death)
                return false;
            return base.CanBeHitByNPC(attacker);
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.Death && AITimer < 1200)
            {
                modifiers.SetMaxDamage(1);
                if (AITimer > 600)
                {
                    AITimer = 600;
                    NPC.netUpdate = true;
                }
            }
        }

        private bool egged;
        private bool grenaded;
        private bool bibled;
        private bool blindJusted;
        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (!egged && AIState is ActionState.Attacks && (projectile.type == ProjectileType<ChickenEgg_Proj>() || projectile.type == ProjectileType<GoldChickenEgg_Proj>()))
            {
                Dialogue d = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interaction.Egg"), Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier);
                ChatUI.Display();
                ChatUI.Add(d);
                egged = true;
            }
            if (!grenaded && AIState is ActionState.Attacks && (projectile.type == ProjectileType<HallowedHandGrenade_Proj>()))
            {
                string s = Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interaction.Grenade1");
                if (Main.rand.NextBool())
                    s = Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interaction.Grenade2");
                Dialogue d = new(NPC, s, Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier);
                ChatUI.Display();
                ChatUI.Add(d);
                grenaded = true;
            }
            if (!bibled && AIState is ActionState.Attacks && (projectile.type == ProjectileType<HolyBible_Ray>()))
            {
                string s = Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interaction.Bible1");
                if (Main.rand.NextBool())
                    s = Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interaction.Bible2");
                Dialogue d = new(NPC, s, Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier);
                ChatUI.Display();
                ChatUI.Add(d);
                bibled = true;
            }
            if (!blindJusted && AIState is ActionState.Attacks && (projectile.type == ProjectileType<BlindJustice_Proj>()))
            {
                string s = Language.GetTextValue("Mods.Redemption.Cutscene.Erhan.Interaction.BJustice");
                Dialogue d = new(NPC, s, Color.LightGoldenrodYellow, new Color(100, 86, 0), voice, .03f, 2f, .5f, true, null, Bubble, null, modifier);
                ChatUI.Display();
                ChatUI.Add(d);
                blindJusted = true;
            }
        }
        public override bool CheckDead()
        {
            if (AIState is ActionState.Death)
            {
                if (!RedeBossDowned.downedErhan && TimerRand < 3 && AITimer < 60)
                {
                    NPC.life = 1;
                    return false;
                }
                if (!Spared)
                {
                    //UISystem.SetInactive<ChatUI>();
                    ChatUI.Clear();
                }
                return true;
            }
            else
            {
                for (int k = 0; k < NPC.buffImmune.Length; k++)
                    NPC.BecomeImmuneTo(k);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.ClearImmuneToBuffs(out _);

                NPC.dontTakeDamage = true;
                NPC.velocity *= 0;
                NPC.alpha = 0;
                NPC.life = 1;
                AITimer = 0;
                TimerRand = 0;
                AIState = ActionState.Death;
                NPC.netUpdate = true;
                return false;
            }
        }

        private int ArmFrameY;
        private int ArmType;
        private int HeadFrameY;

        protected bool HolyFlare;
        private int HolyFlareTimer;

        protected bool TeleGlow;
        private int TeleGlowTimer;

        public override void FindFrame(int frameHeight)
        {
            if ((AIState is ActionState.Fallen && TimerRand != 0) ||
                (AIState is ActionState.Death && (int)TimerRand == 3))
            {
                if (++NPC.frameCounter >= 10)
                {
                    NPC.frameCounter = 0;
                    ArmFrameY++;
                    if (ArmFrameY > 3)
                        ArmFrameY = 0;
                }
                return;
            }

            ArmFrameY = (NPC.frame.Y / frameHeight) + (6 * ArmType);

            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 5 * frameHeight)
                    NPC.frame.Y = 0 * frameHeight;
            }
        }

        public void MoveClamp()
        {
            Player player = GetAnyPlayerTarget();
            int xFar = 400;
            if (NPC.Center.X < player.Center.X)
            {
                if (move < player.Center.X - xFar)
                {
                    move = player.Center.X - xFar;
                }
                else if (move > player.Center.X - 200)
                {
                    move = player.Center.X - 200;
                }
            }
            else
            {
                if (move > player.Center.X + xFar)
                {
                    move = player.Center.X + xFar;
                }
                else if (move < player.Center.X + 200)
                {
                    move = player.Center.X + 200;
                }
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            ArmsTex ??= Request<Texture2D>(Texture + "_Arms");
            HeadTex ??= Request<Texture2D>(Texture + "_Head");
            FallTex ??= Request<Texture2D>(Texture + "_Fall");
            GroundedTex ??= Request<Texture2D>(Texture + "_Grounded");
            BoomedTex ??= Request<Texture2D>(Texture + "_Boomed");

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;
            Color shaderColor = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.Yellow, Color.Goldenrod * 0.7f, Color.Yellow);

            if (AIState is ActionState.Death && (int)TimerRand == 2)
            {
                Vector2 originBoomed = BoomedTex.Size() / 2f - new Vector2(5 * NPC.spriteDirection, -25);
                spriteBatch.Draw(BoomedTex.Value, NPC.Center - screenPos, null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, originBoomed, NPC.scale, effects, 0);
                return false;
            }
            if ((AIState is ActionState.Fallen && TimerRand != 0) ||
                (AIState is ActionState.Death && (int)TimerRand == 3))
            {
                if (TimerRand <= 1)
                {
                    Vector2 originFall = FallTex.Size() / 2f - new Vector2(3 * NPC.spriteDirection, 7);
                    spriteBatch.Draw(FallTex.Value, NPC.Center - screenPos, null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, originFall, NPC.scale, effects, 0);
                }
                else
                {
                    Rectangle rectGrounded = GroundedTex.Frame(1, 4, 0, ArmFrameY);
                    Vector2 originGrounded = rectGrounded.Size() / 2 - new Vector2(6 * NPC.spriteDirection, 10);
                    spriteBatch.Draw(GroundedTex.Value, NPC.Center - screenPos, rectGrounded, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, originGrounded, NPC.scale, effects, 0);
                }
                return false;
            }
            Rectangle rectHead = HeadTex.Frame(1, 3, 0, HeadFrameY);
            int originHeadOffsetY = -31;
            if (HeadFrameY != 0)
                originHeadOffsetY = -33;
            Vector2 originHead = rectHead.Size() / 2 - new Vector2(6 * NPC.spriteDirection, originHeadOffsetY);

            Rectangle rectArms = ArmsTex.Frame(1, 24, 0, ArmFrameY);
            Vector2 originArms = rectArms.Size() / 2 + new Vector2(3 * NPC.spriteDirection, 13);

            if (!NPC.IsABestiaryIconDummy)
            {
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(HeadTex.Value, oldPos + NPC.Size / 2f - screenPos, rectHead, NPC.GetAlpha(shaderColor) * 0.5f, oldrot[i], originHead, NPC.scale + 0.1f, effects, 0);
                    spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, oldPos + NPC.Size / 2f - screenPos, NPC.frame, NPC.GetAlpha(shaderColor) * 0.5f, oldrot[i], NPC.frame.Size() / 2, NPC.scale + 0.1f, effects, 0);
                    spriteBatch.Draw(ArmsTex.Value, oldPos + NPC.Size / 2f - screenPos, rectArms, NPC.GetAlpha(shaderColor) * 0.5f, oldrot[i], originArms, NPC.scale + 0.1f, effects, 0);
                }

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            spriteBatch.Draw(HeadTex.Value, NPC.Center - screenPos, rectHead, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, originHead, NPC.scale, effects, 0);
            spriteBatch.Draw(ArmsTex.Value, NPC.Center - screenPos, rectArms, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, originArms, NPC.scale, effects, 0);
            return false;
        }

        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            Texture2D flare = Request<Texture2D>("Redemption/Textures/HolyGlow2").Value;
            Rectangle rect = new(0, 0, flare.Width, flare.Height);
            Vector2 origin = new Vector2(flare.Width, flare.Height) / 2f;
            Vector2 position = NPC.Center - screenPos;
            Color colour = Color.Lerp(Color.White, Color.White, 1f / HolyFlareTimer * 10f) * (1f / HolyFlareTimer * 10f);
            if (HolyFlare)
            {
                spriteBatch.Draw(flare, position, new Rectangle?(rect), colour, NPC.rotation, origin, 3f, SpriteEffects.None, 0);
                spriteBatch.Draw(flare, position, new Rectangle?(rect), colour * 0.4f, NPC.rotation, origin, 2.5f, SpriteEffects.None, 0);
            }

            {
                spriteBatch.Draw(flare, position, new Rectangle?(rect), colour, NPC.rotation, origin, 3f, SpriteEffects.None, 0);
                spriteBatch.Draw(flare, position, new Rectangle?(rect), colour * 0.4f, NPC.rotation, origin, 2.5f, SpriteEffects.None, 0);
            }

            Asset<Texture2D> teleportGlow = CommonTextures.HolyGlow3;
            Vector2 origin2 = teleportGlow.Size() / 2;
            Vector2 position2 = NPC.Center - screenPos;
            Color colour2 = Color.Lerp(Color.White, Color.White, 1f / TeleGlowTimer * 10f) * (1f / TeleGlowTimer * 10f);
            if (TeleGlow)
            {
                spriteBatch.Draw(teleportGlow.Value, position2, null, colour2, NPC.rotation, origin2, 2f, 0, 0);
                spriteBatch.Draw(teleportGlow.Value, position2, null, colour2 * 0.4f, NPC.rotation, origin2, 2f, 0, 0);
            }
            spriteBatch.End();
            spriteBatch.BeginDefault();

            if (AIState == ActionState.Death && (int)TimerRand == 3 && AITimer >= 600 && AITimer < 1200)
            {
                int time = (int)MathHelper.Lerp(600 / 60, 1, (AITimer - 600) / 600f);
                string s = Mod.GetLocalization("UI.SpareTimer").WithFormatArgs(time).Value;
                int textLength = (int)FontAssets.MouseText.Value.MeasureString(s).X;
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, s, NPC.Center - new Vector2(textLength / 2, (NPC.height / 2) + 20) - screenPos, Color.White, 0, Vector2.Zero, Vector2.One);
            }
        }

        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.Fallen && (int)TimerRand == 2 && item.DamageType == DamageClass.Melee)
                modifiers.FinalDamage *= 2;
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.Fallen && (int)TimerRand == 2 && projectile.Redemption().TechnicallyMelee)
                modifiers.FinalDamage *= 2;
        }
    }
}
