using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Helpers;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Placeable.Furniture.Bastion;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.UI;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion.Noza
{
    [AutoloadBossHead]
    public class Noza : ModRedeNPC
    {
        public static Asset<Texture2D> Idle;
        public static Asset<Texture2D> Idle_Arm;
        private static Asset<Texture2D> CastSlam;
        private static Asset<Texture2D> GroundSlam;
        private static Asset<Texture2D> GroundSlam_Glow;
        private static Asset<Texture2D> PommelSlam;
        private static Asset<Texture2D> ShoulderBash;
        public static Asset<Texture2D> Dash;
        private static Asset<Texture2D> GrabKick;
        private static Asset<Texture2D> OverheadWhip;
        public static Asset<Texture2D> Sad;
        private static Asset<Texture2D> SideWhip;
        private static Asset<Texture2D> Whip;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            Idle = Request<Texture2D>(Texture + "_Idle");
            Idle_Arm = Request<Texture2D>(Texture + "_Idle_Arm");
            CastSlam = Request<Texture2D>(Texture + "_CastSlam");
            GroundSlam = Request<Texture2D>(Texture + "_GroundSlam");
            GroundSlam_Glow = Request<Texture2D>(Texture + "_GroundSlam_Glow");
            PommelSlam = Request<Texture2D>(Texture + "_PommelSlam");
            ShoulderBash = Request<Texture2D>(Texture + "_ShoulderBash");
            Dash = Request<Texture2D>(Texture + "_Dash");
            GrabKick = Request<Texture2D>(Texture + "_GrabKick");
            OverheadWhip = Request<Texture2D>(Texture + "_OverheadWhip");
            Sad = Request<Texture2D>(Texture + "_Sad");
            SideWhip = Request<Texture2D>(Texture + "_SideWhipAttack");
            Whip = Request<Texture2D>(Texture + "_WhipAttack");
        }
        public override void Unload()
        {
            Idle = null;
            Idle_Arm = null;
            CastSlam = null;
            GroundSlam = null;
            GroundSlam_Glow = null;
            PommelSlam = null;
            ShoulderBash = null;
            Dash = null;
            GrabKick = null;
            OverheadWhip = null;
            Sad = null;
            SideWhip = null;
            Whip = null;
        }


        public Vector2[] oldPos = new Vector2[7];
        public float[] oldrot = new float[7];
        public int[] oldFrame = new int[7];

        public enum ActionState
        {
            Start,
            Idle,
            // Attacks
            ShoulderBash,
            GroundSlam,
            PommelSlam,
            CastAndSlam,
            Whip,
            WhipGrabKick,
            WhipGrabHeadcracker,
            // -------
            VolcanoTime,
            OutOfArena,
            Defeat
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float TimerRand2 => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 10;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Demon);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 24),
                PortraitPositionYOverride = 0
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            ElementID.NPCFire[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 400000;
            NPC.damage = 130;
            NPC.defense = 200;
            NPC.knockBackResist = 0f;
            NPC.width = 46;
            NPC.height = 74;
            NPC.SpawnWithHigherTime(30);
            NPC.npcSlots = 10f;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = null;

            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossNoza");

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Psychic] *= .8f;
            NPC.Redemption().EvEDamageScale = 6;

            tailChain = new NozaTailPhys();
        }
        private static IPhysChain tailChain;

        public static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Demon.Value : null;
        public static readonly SoundStyle voice = CustomSounds.Voice.WithPitchOffset(.3f);
        readonly DialogueChain chain = new();

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], true);
            CommonEnemyUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<Eymen>()], true);
            TownNPCUICollectionInfoProvider provider3 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2, provider3);

            int nameIndex = bestiaryEntry.Info.FindIndex(e => e is NamePlateInfoElement);
            if (nameIndex != -1)
            {
                // Nameplate with "Noza"
                // Nameplate with "Tamer of Evil"
                bestiaryEntry.Info[nameIndex] = new NamePlateInfoElement(this.GetLocalizationKey("ShortName"), Type);
                bestiaryEntry.Info.Insert(nameIndex + 1, new NamePlateInfoElement(this.GetLocalizationKey("Title"), Type));
                bestiaryEntry.Icon = new UnlockableNPCEntryIcon(Type, overrideNameKey: this.GetLocalizationKey("DisplayName"));
            }

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,

                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.Noza").Value)
            });
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }
        public override void OnKill()
        {
            if (!RedeBossDowned.downedNoza)
            {
                RedeWorld.Alignment += 2;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.NozaDefeat"), 300, 30, 0, Color.DarkGoldenrod);
            }
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedNoza, -1);
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<NozaRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<Lavagna>()));

            npcLoot.Add(ItemDropRule.Common(ItemType<NozaTrophy>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<NozasWhip>()));

        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
        }

        private bool HasContactDamage()
        {
            if (KickHitbox)
                return true;
            return AIState switch
            {
                ActionState.ShoulderBash => NPC.velocity.X != 0,
                ActionState.GroundSlam => TimerRand == 4,
                ActionState.PommelSlam => TimerRand == 4,
                _ => false,
            };
        }

        public override bool CanHitNPC(NPC target) => HasContactDamage();
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => HasContactDamage();

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (KickHitbox)
            {
                modifiers.KnockbackImmunityEffectiveness *= 0;
                modifiers.Knockback.Base += 12;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Slam2, target.position);
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);

                for (int i = 0; i < 7; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                    float randomVel = Main.rand.NextFloat(2f, 3f);
                    Vector2 direction = target.Center.DirectionFrom(NPC.Center);
                    Vector2 position = target.Center - direction * 10;
                    RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, .8f, new Color(255, 175, 99).WithAlpha(0));
                }
            }
        }
        public override void SafeModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (KickHitbox)
            {
                modifiers.Knockback += 12;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Slam2, target.position);
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);

                for (int i = 0; i < 7; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                    float randomVel = Main.rand.NextFloat(2f, 3f);
                    Vector2 direction = target.Center.DirectionFrom(NPC.Center);
                    Vector2 position = target.Center - direction * 10;
                    RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, .8f, new Color(255, 175, 99).WithAlpha(0));
                }
            }
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= .5f;
        }

        public override bool CheckActive() => false;

        public const int ARENA_CEILING = 87, ARENA_LEFT = -57, ARENA_RIGHT = 31, ARENA_FLOOR = 113;
        public static Vector2 BastionCenter => new(BastionArea.GetBastionCenter(), RedeGen.BastionPoint.Y * 16);
        public static int ArenaCeiling => (int)BastionCenter.Y + (ARENA_CEILING * 16);
        public static int ArenaLeft => RedeGen.bastionLeftSide ? (int)BastionCenter.X + (-ARENA_RIGHT * 16) : (int)BastionCenter.X + (ARENA_LEFT * 16);
        static int ArenaRight => RedeGen.bastionLeftSide ? (int)BastionCenter.X + (-ARENA_LEFT * 16) : (int)BastionCenter.X + (ARENA_RIGHT * 16);
        static int ArenaFloor => (int)BastionCenter.Y + (ARENA_FLOOR * 16);
        public static int ArenaWidth => (ARENA_RIGHT - ARENA_LEFT) * 16;
        public static Vector2 ArenaPos => new(ArenaLeft, ArenaCeiling);

        public List<int> AttackList = new() { (int)ActionState.ShoulderBash, (int)ActionState.GroundSlam, (int)ActionState.PommelSlam, (int)ActionState.CastAndSlam, (int)ActionState.Whip, (int)ActionState.WhipGrabKick, (int)ActionState.WhipGrabHeadcracker };
        public List<int> CopyList = null;
        void AttackChoice()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int attempts = 0;
            while (attempts == 0)
            {
                if (CopyList == null || CopyList.Count == 0)
                    CopyList = new List<int>(AttackList);
                AIState = (ActionState)CopyList[Main.rand.Next(0, CopyList.Count)];
                CopyList.Remove((int)AIState);
                NPC.netUpdate = true;

                if (AIState is ActionState.PommelSlam && (NPC.life >= (int)(NPC.lifeMax * 0.9f) || Main.rand.NextBool(3)))
                    continue;
                if (AIState is ActionState.WhipGrabHeadcracker && NPC.life >= (int)(NPC.lifeMax * 0.75f))
                    continue;

                attempts++;
            }
        }

        bool KickHitbox;
        Vector2 LockOrigin;
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 1f, .7f, .7f);

            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            KickHitbox = false;

            switch (AIState)
            {
                case ActionState.Start:
                    if (RedeBossDowned.downedNoza)
                    {
                        switch (TimerRand)
                        {
                            default:
                                SwapAnimation(IDLE);

                                NPC.LookAtEntity(attacker);
                                NPC.velocity += new Vector2(-5 * NPC.spriteDirection, -3);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                                break;
                            case 1:
                                if (AITimer++ > 90 || NPC.velocity.Y == 0)
                                {
                                    if (!Main.dedServ)
                                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossNoza");

                                    NPC.velocity.X = 0;

                                    FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Noza.Name", "Mods.Redemption.TitleCard.Noza.Modifier", 90, false, Color.Red, Color.Red, Color.IndianRed, Color.DarkRed, "Cage Match", "Yuri O");

                                    if (RedeBossDowned.nozaDeath < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        RedeBossDowned.nozaDeath = 1;
                                        if (Main.netMode == NetmodeID.Server)
                                            NetMessage.SendData(MessageID.WorldData);
                                    }

                                    NPC.dontTakeDamage = false;
                                    AIState = ActionState.Idle;
                                    AITimer = 0;
                                    TimerRand = 0;
                                    NPC.netUpdate = true;
                                }
                                break;
                        }
                        break;
                    }
                    switch (TimerRand)
                    {
                        default:
                            NPC.boss = false;

                            NPC.spriteDirection = RedeGen.bastionLeftSide ? 1 : -1;

                            if (!Main.dedServ)
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/HikariteAmbush");

                            int nearestPlayer = NPC.FindClosestPlayer();
                            if (nearestPlayer >= 0 && Main.player[nearestPlayer].active && NPC.Sight(Main.player[nearestPlayer], 400, false, true, true))
                            {
                                if (!Main.dedServ)
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossNoza");

                                NPC.boss = true;

                                SwapAnimation(IDLE);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (RedeBossDowned.nozaDeath == 0)
                            {
                                if (AITimer++ == 0)
                                {
                                    NPC.LookAtEntity(player);
                                    string s1 = Mod.GetLocalization("Cutscene.Noza.PreFight5").Value;

                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if (AITimer >= 3600)
                                {
                                    FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Noza.Name", "Mods.Redemption.TitleCard.Noza.Modifier", 90, false, Color.Red, Color.Red, Color.IndianRed, Color.DarkRed, "Cage Match", "Yuri O");

                                    if (RedeBossDowned.nozaDeath < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        RedeBossDowned.nozaDeath = 1;
                                        if (Main.netMode == NetmodeID.Server)
                                            NetMessage.SendData(MessageID.WorldData);
                                    }

                                    NPC.dontTakeDamage = false;
                                    AIState = ActionState.Idle;
                                    AITimer = 0;
                                    TimerRand = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            else
                            {
                                if (AITimer++ >= 60)
                                {
                                    FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Noza.Name", "Mods.Redemption.TitleCard.Noza.Modifier", 90, false, Color.Red, Color.Red, Color.IndianRed, Color.DarkRed, "Cage Match", "Yuri O");

                                    NPC.dontTakeDamage = false;
                                    AIState = ActionState.Idle;
                                    AITimer = 0;
                                    TimerRand = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    NPC.boss = true;

                    NPC.LookAtEntity(attacker);
                    afterimageOpacity -= 0.1f;

                    int idleTime = 120;
                    if (NPC.life <= NPC.lifeMax / 2)
                        idleTime -= 30;
                    if (NPC.life <= NPC.lifeMax / 3)
                        idleTime -= 30;
                    if (NPC.life <= NPC.lifeMax / 4)
                        idleTime -= 30;

                    if (!NPC.Sight(player, -1, false, true, true))
                    {
                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.OutOfArena;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (AITimer++ >= idleTime)
                    {
                        AITimer = 0;
                        TimerRand = 0;
                        if (RedeBossDowned.nozaDeath < 2 && NPC.life <= (int)(NPC.lifeMax * .66f))
                        {
                            AIState = ActionState.VolcanoTime;
                        }
                        else
                            AttackChoice();

                        NPC.netUpdate = true;
                    }
                    break;
                #region Attacks
                case ActionState.ShoulderBash:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            NPC.velocity += new Vector2(-5 * NPC.spriteDirection, -3);
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                if (attacker.Bottom.Y <= NPC.position.Y)
                                {
                                    NPC.velocity.Y = (attacker.Center.Y - NPC.Center.Y) / 16;
                                    NPC.velocity.X -= 2 * NPC.spriteDirection;
                                }

                                NPC.velocity.X = 0;
                                SwapAnimation(SHOULDER_BASH);

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (AITimer++ == 14)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(-1f), NPC.position);

                                NPC.velocity.X = 20 * NPC.spriteDirection;
                                NPC.velocity.Y = 0;
                                NPC.noGravity = true;
                                NPC.netUpdate = true;
                            }

                            if (AITimer > 14)
                                afterimageOpacity += .05f;
                            if (AITimer > 14 && NPC.velocity.X == 0)
                            {
                                if (!Main.dedServ)
                                {
                                    SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.2f), NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.Quake.WithPitchOffset(-0.5f), new Vector2(ArenaPos.X + (ArenaWidth / 2), ArenaCeiling + 50));
                                }

                                PunchCameraModifier camPunch = new(NPC.Center, new Vector2(1f * RedeConfigClient.Instance.ShakeIntensity * NPC.spriteDirection, 0), 20f, 3f, 40, 1600f, "Noza");
                                Main.instance.CameraModifiers.Add(camPunch);

                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Crimstone, -NPC.oldVelocity.X * .7f, -Main.rand.NextFloat(3, 5), Scale: 2);
                                    Main.dust[d].fadeIn = 120;
                                }

                                for (int i = 0; i < 100; i++)
                                {
                                    int d = Dust.NewDust(ArenaPos, ArenaWidth + 16, 4, DustID.Crimstone, 0, 0, Scale: Main.rand.NextFloat(1, 2));
                                    Main.dust[d].velocity.X = Main.rand.NextFloat(-1, 1);
                                    Main.dust[d].velocity.Y = Main.rand.NextFloat(0, 4);
                                    Main.dust[d].fadeIn = 120;
                                }

                                for (int i = 0; i < 20; i++)
                                {
                                    Vector2 pos = ArenaPos + new Vector2(Main.rand.Next(16, ArenaWidth - 16), -20);
                                    Shoot(pos, ProjectileType<Noza_Debris_Proj>(), NPC.damage, Vector2.Zero, 0, Main.rand.Next(60, 181));
                                }

                                NPC.position.X -= 20 * NPC.spriteDirection;

                                NPC.velocity += new Vector2(-2 * NPC.spriteDirection, -4);
                                SwapAnimation(SHOULDER_BASH_END);
                                NPC.frame.Y = 4;

                                NPC.noGravity = false;
                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            afterimageOpacity -= 0.1f;
                            if (NPC.velocity.Y == 0 || AITimer++ >= 120)
                            {
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.GroundSlam:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            if (NPC.DistanceSQ(attacker.Center) > 200 * 200)
                            {
                                SwapAnimation(GROUND_SLAM);
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.velocity += new Vector2(-7 * NPC.spriteDirection, -2);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;
                                SwapAnimation(GROUND_SLAM);

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2: // Jump
                            if (AITimer++ >= 21)
                            {
                                NPC.velocity += new Vector2((NPC.Distance(attacker.Center) / 40) * NPC.spriteDirection, -12);

                                AITimer = 0;
                                if (NPC.life <= NPC.lifeMax / 2 && Main.rand.NextBool())
                                    TimerRand = 13;
                                else
                                    TimerRand = 3;

                                NPC.netUpdate = true;
                            }
                            break;
                        case 3: // Slam Down
                            afterimageOpacity += .02f;
                            if (NPC.velocity.Y >= 0 || AITimer > 0)
                            {
                                if (AITimer == 0)
                                    Glint(new Vector2(5 * NPC.spriteDirection, -24));

                                NPC.velocity *= 0f;
                                NPC.velocity.Y -= 1;
                                if (AITimer++ >= 10)
                                {
                                    SwapAnimation(GROUND_SLAM_END);
                                    NPC.frame.Y = 6;

                                    afterimageOpacity = 1f;
                                    NPC.velocity.X = 0f;
                                    NPC.noGravity = true;
                                    NPC.velocity.Y = 32;

                                    AITimer = 0;
                                    TimerRand = 4;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 4: // Land
                            NPC.frameCounter = 0;
                            if (NPC.velocity.Y == 0 || AITimer++ >= 120)
                            {
                                while (Collision.SolidCollision(NPC.Center - Vector2.One, 2, NPC.height / 2))
                                    NPC.position.Y -= 2;

                                for (int i = 0; i < 2; i++)
                                    Shoot(new Vector2(NPC.Center.X, NPC.Center.Y + 0), ProjectileType<Noza_GroundShock_Proj>(), NPC.damage, Vector2.Zero, i);

                                if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 2000 * 2000)
                                {
                                    if (Main.LocalPlayer.velocity.Y != 0 || Main.LocalPlayer.position.Y < ArenaFloor - 80)
                                        Main.LocalPlayer.AddBuff(BuffType<StunnedDebuff>(), 60);
                                }

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slam2, NPC.Center);
                                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);

                                PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0, 1f * RedeConfigClient.Instance.ShakeIntensity * NPC.spriteDirection), 20f, 3f, 40, 1600f, "Noza");
                                Main.instance.CameraModifiers.Add(camPunch);

                                RedeDraw.SpawnExplosion(NPC.Bottom, Color.IndianRed, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 40f, 1200f);

                                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = Color.Red;
                                }

                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Crimstone, Main.rand.NextFloat(-3, 3), -NPC.oldVelocity.Y * .7f, Scale: Main.rand.NextFloat(1, 2));
                                    Main.dust[d].fadeIn = 120;
                                }

                                NPC.noGravity = false;
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 5: // End
                            afterimageOpacity -= 0.1f;

                            if (AITimer++ >= 40)
                            {
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;

                        // Large AoE Alt
                        case 13: // Slam Down
                            afterimageOpacity += .02f;
                            if (NPC.velocity.Y >= 0 || AITimer > 0)
                            {
                                if (AITimer == 0)
                                {
                                    Glint(new Vector2(5 * NPC.spriteDirection, -24));
                                    SoundEngine.PlaySound(SoundID.Item104.WithPitchOffset(-0.2f), NPC.position);
                                    TelegraphGlow(new Vector2(2 * NPC.spriteDirection, -33), 4);

                                    int groundY = BaseWorldGen.GetFirstTileFloor((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16, noSolidTop: true);
                                    groundY *= 16;
                                    Shoot(new Vector2(NPC.Center.X, groundY), ProjectileType<Noza_BigBlast_Proj>(), (int)(NPC.damage * 1.4f), Vector2.Zero, knockback: 10);
                                }

                                NPC.velocity *= 0f;
                                NPC.velocity.Y -= 1;
                                NPC.position += RedeHelper.Spread(1);
                                if (AITimer++ >= 105)
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.FireExplosion, NPC.position);

                                    SwapAnimation(GROUND_SLAM_END);
                                    NPC.frame.Y = 6;

                                    afterimageOpacity = 1f;
                                    NPC.velocity.X = 0f;
                                    NPC.noGravity = true;
                                    NPC.velocity.Y = 32;

                                    AITimer = 0;
                                    TimerRand = 14;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 14: // Land
                            NPC.frameCounter = 0;
                            if (NPC.velocity.Y == 0 || AITimer++ >= 120)
                            {
                                while (Collision.SolidCollision(NPC.Center - Vector2.One, 2, NPC.height / 2))
                                    NPC.position.Y -= 2;

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slam2, NPC.Center);
                                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);

                                PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0, 1f * RedeConfigClient.Instance.ShakeIntensity * NPC.spriteDirection), 40f, 6f, 60, 1600f, "Noza");
                                Main.instance.CameraModifiers.Add(camPunch);

                                RedeDraw.SpawnExplosion(NPC.Bottom, Color.IndianRed, 0, 0, noDust: true, scale: 5, tex: "Redemption/Textures/BigFlare");
                                RedeDraw.SpawnExplosion(NPC.Bottom, Color.OrangeRed, 0, 0, noDust: true, scale: 7, tex: "Redemption/Textures/BigFlare");

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 80f, 1200f);

                                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = Color.Red;

                                    succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 1000f);

                                    succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = Color.OrangeRed;
                                }

                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Crimstone, Main.rand.NextFloat(-3, 3), -NPC.oldVelocity.Y * .7f, Scale: Main.rand.NextFloat(1, 2));
                                    Main.dust[d].fadeIn = 120;
                                }

                                NPC.noGravity = false;
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.PommelSlam:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            if (NPC.DistanceSQ(attacker.Center) > 200 * 200)
                            {
                                SwapAnimation(POMMEL_SLAM);
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.velocity += new Vector2(-7 * NPC.spriteDirection, -2);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;
                                SwapAnimation(POMMEL_SLAM);

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2: // Jump
                            if (AITimer++ >= 14)
                            {
                                afterimageOpacity = .1f;
                                NPC.velocity += new Vector2((NPC.Distance(attacker.Center) / 40) * NPC.spriteDirection, -12);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3: // Slam Down
                            if (NPC.velocity.Y >= 0 || AITimer > 0)
                            {
                                if (AITimer == 0 && TimerRand2 == 0)
                                {
                                    Glint(new Vector2(5 * NPC.spriteDirection, -24));
                                    SoundEngine.PlaySound(SoundID.Item45.WithPitchOffset(-0.5f).WithVolumeScale(2), NPC.position);
                                    RedeDraw.SpawnExplosion(NPC.Center, Color.Orange, 0, 0, noDust: true, scale: 1, tex: "Redemption/Textures/BigFlare");
                                }

                                for (int i = 0; i < 4; i++)
                                {
                                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Torch, Scale: 2f);
                                    Main.dust[d].velocity.Y -= Main.rand.NextFloat(0, 6);
                                    Main.dust[d].noGravity = true;
                                }

                                NPC.velocity *= 0f;
                                NPC.velocity.Y -= 1;
                                if (AITimer++ >= 60 || TimerRand2 > 0)
                                {
                                    SwapAnimation(POMMEL_SLAM_END);
                                    NPC.frame.Y = 6;

                                    afterimageOpacity = .4f;
                                    NPC.velocity.X = 0f;
                                    NPC.noGravity = true;
                                    NPC.velocity.Y = 32;

                                    TimerRand = 4;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 4: // Land
                            NPC.frameCounter = 0;
                            if (NPC.velocity.Y == 0 || AITimer++ >= 120)
                            {
                                while (Collision.SolidCollision(NPC.Center - Vector2.One, 2, NPC.height / 2))
                                    NPC.position.Y -= 2;

                                int height = Main.rand.Next(450, 551);
                                int width = Main.rand.Next(35, 51);
                                Shoot(NPC.Bottom, ProjectileType<Noza_MagmaPillar>(), (int)(NPC.damage * 1.1f), new Vector2(0, -1), width, height, 0);

                                NPC.noGravity = false;
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 5: // Repeat
                            if (AITimer++ < 10)
                                NPC.frameCounter = 0;

                            afterimageOpacity -= 0.1f;

                            int cd = 35;
                            int max = 2;
                            if (NPC.life < NPC.lifeMax / 2)
                            {
                                cd -= 15;
                                max++;
                            }
                            if (NPC.life < NPC.lifeMax / 4)
                            {
                                cd -= 15;
                                max++;
                            }

                            if (AITimer >= 10 + cd)
                            {
                                NPC.LookAtEntity(attacker);

                                if (TimerRand2++ >= max)
                                {
                                    TimerRand2 = 0;
                                    AITimer = 0;
                                    TimerRand = 6;
                                    NPC.netUpdate = true;
                                }
                                else
                                {
                                    SwapAnimation(POMMEL_SLAM);

                                    AITimer = 0;
                                    TimerRand = 2;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 6: // End
                            afterimageOpacity -= 0.1f;

                            if (AITimer++ >= 15)
                            {
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.CastAndSlam:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            Vector2 arenaCenter = new(ArenaLeft + (ArenaWidth / 2), ArenaFloor);

                            NPC.LookAtEntity(attacker);
                            if (NPC.DistanceSQ(arenaCenter) > 100 * 100)
                                NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(ArenaLeft + (ArenaWidth / 2), ArenaFloor), .2f, 20);

                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                SwapAnimation(CAST_SLAM);

                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (AITimer++ < 7 * 14)
                                NPC.LookAtEntity(attacker);

                            if (AITimer == 7)
                            {
                                Shoot(NPC.Center, ProjectileType<Noza_Fireball_Proj>(), (int)(NPC.damage * 1.1f), new Vector2(0, -8), SoundID.Item123);
                            }
                            if (AITimer == 7 * 9)
                            {
                                SoundEngine.PlaySound(SoundID.Item152, NPC.position);
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, new Vector2(0, -8));
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, new Vector2(.5f, -8));
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, new Vector2(-0.5f, -8));
                            }
                            if (AITimer == 7 * 16)
                                SoundEngine.PlaySound(SoundID.Item153.WithPitchOffset(-0.5f), NPC.position);

                            if (AITimer >= 7 * 19)
                            {
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Whip:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            if (NPC.DistanceSQ(attacker.Center) > 200 * 200)
                            {
                                int speed = 7;
                                if (NPC.DistanceSQ(attacker.Center) > 600 * 600)
                                    speed = 17;

                                NPC.velocity += new Vector2(speed * NPC.spriteDirection, -3);

                                Glint(new Vector2(4, -16));

                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.velocity += new Vector2(-7 * NPC.spriteDirection, -3);

                                Glint(new Vector2(4, -16));

                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (AITimer++ >= 20)
                            {
                                SoundEngine.PlaySound(SoundID.Item152, NPC.position);
                                AITimer = 0;
                                if (Main.rand.NextBool(2))
                                {
                                    SwapAnimation(SIDE_WHIP);
                                    TimerRand = 13;
                                }
                                else
                                {
                                    SwapAnimation(WHIP);
                                    TimerRand = 3;
                                }
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            if (AITimer++ is 0 or 4 or 8)
                            {
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, new Vector2(AITimer, 1));
                            }
                            if (AITimer is 15 or 19 or 23)
                                SoundEngine.PlaySound(SoundID.Item153.WithPitchOffset(-0.2f) with { MaxInstances = 3 }, NPC.position);

                            if (AITimer == 30)
                                SwapAnimation(WHIP_END, true);
                            if (AITimer >= 30 + 14)
                            {
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 13:
                            if (AITimer++ is 0 or 4 or 8)
                            {
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, new Vector2(AITimer, 1));
                            }
                            if (AITimer is 15 or 19 or 23)
                                SoundEngine.PlaySound(SoundID.Item153.WithPitchOffset(-0.2f) with { MaxInstances = 3 }, NPC.position);

                            if (AITimer == 30)
                                SwapAnimation(SIDE_WHIP_END, true);
                            if (AITimer >= 30 + 14)
                            {
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.WhipGrabKick:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            if (NPC.DistanceSQ(attacker.Center) > 200 * 200)
                            {
                                NPC.velocity += new Vector2(7 * NPC.spriteDirection, -3);

                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.velocity += new Vector2(-7 * NPC.spriteDirection, -3);

                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                SwapAnimation(SIDE_WHIP_START);

                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NPC.LookAtEntity(attacker);
                            if (AITimer == 14)
                                Glint(new Vector2(4, -2));

                            if (AITimer++ == 35)
                                SwapAnimation(SIDE_WHIP, true);

                            if (AITimer >= 40)
                            {
                                SwapAnimation(SIDE_WHIP, true);

                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, NPC.DirectionTo(attacker.Center) * 10);
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, (NPC.DirectionTo(attacker.Center) * 10).RotatedBy(.04f), 1);
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, (NPC.DirectionTo(attacker.Center) * 10).RotatedBy(-0.04f), 1);

                                SoundEngine.PlaySound(SoundID.Item152, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item153.WithPitchOffset(-0.2f) with { MaxInstances = 3 }, NPC.position);

                                AITimer = 0;
                                TimerRand = 3;

                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            if (attacker is not Player || (attacker is Player atkPlayer && !atkPlayer.HasBuff<StunnedDebuff>() && !RedeHelper.AnyProjectiles(ProjectileType<Noza_Whip>())))
                            {
                                SwapAnimation(IDLE);
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 4:
                            if (attacker is not Player || (attacker is Player atkPlayer2 && !atkPlayer2.HasBuff<StunnedDebuff>() && !RedeHelper.AnyProjectiles(ProjectileType<Noza_Whip>())))
                            {
                                SwapAnimation(IDLE);
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                                break;
                            }

                            if (AITimer++ == 0)
                                SwapAnimation(GRAB_KICK_START);

                            if (attacker is Player atkPlayer3 && atkPlayer3.HasBuff<StunnedDebuff>() && NPC.DistanceSQ(attacker.Center) < 500 * 500)
                            {
                                if (MiscHelper.CheckConicalCollision(NPC.Center, 2000, MathHelper.PiOver2, MathHelper.PiOver4, attacker.Hitbox))
                                    NPC.velocity -= new Vector2(25 * NPC.spriteDirection, 0);

                                SwapAnimation(GRAB_KICK, true);

                                AITimer = 0;
                                TimerRand = 6;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 6:
                            AITimer++;
                            if (NPC.frame.Y < 9 && AITimer < 21 && attacker is Player atkPlayer4 && atkPlayer4.HasBuff<StunnedDebuff>() && NPC.DistanceSQ(attacker.Center) < 60 * 60)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y = 9;

                                AITimer = 21;
                                NPC.netUpdate = true;
                            }

                            NPC.velocity.X *= .8f;
                            if (AITimer == 22)
                            {
                                afterimageOpacity = 1;
                                SoundEngine.PlaySound(SoundID.Item1, NPC.position);
                                NPC.velocity.X += 15 * NPC.spriteDirection;
                            }
                            if (AITimer >= 21 && AITimer < 21 + 14 + 40)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y = 10;
                                KickHitbox = true;
                            }
                            if (AITimer == 21 + 14 + 40)
                                afterimageOpacity = 0;

                            if (AITimer >= 21 + 35 + 40)
                            {
                                afterimageOpacity = 0;
                                NPC.velocity.X = 0;

                                SwapAnimation(IDLE);

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.WhipGrabHeadcracker:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            Vector2 arenaCenter = new(ArenaLeft + (ArenaWidth / 2), ArenaFloor);

                            NPC.LookAtEntity(attacker);
                            if (NPC.DistanceSQ(arenaCenter) > 100 * 100)
                                NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(ArenaLeft + (ArenaWidth / 2), ArenaFloor - 100), .2f, 80);

                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                SwapAnimation(SIDE_WHIP_START);

                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NPC.LookAtEntity(attacker);
                            if (AITimer == 14)
                                Glint(new Vector2(4, -16));

                            if (AITimer++ == 35)
                                SwapAnimation(SIDE_WHIP, true);

                            if (AITimer >= 40)
                            {
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, NPC.DirectionTo(attacker.Center) * 10);
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, (NPC.DirectionTo(attacker.Center) * 8).RotatedBy(.04f), 1);
                                Shoot(NPC.Center, ProjectileType<Noza_Whip>(), NPC.damage, (NPC.DirectionTo(attacker.Center) * 6).RotatedBy(-0.04f), 1);

                                SoundEngine.PlaySound(SoundID.Item152, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item153.WithPitchOffset(-0.2f) with { MaxInstances = 3 }, NPC.position);

                                AITimer = 0;
                                TimerRand = 3;

                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            if (attacker is not Player || (attacker is Player atkPlayer && !atkPlayer.HasBuff<StunnedDebuff>() && !RedeHelper.AnyProjectiles(ProjectileType<Noza_Whip>())))
                            {
                                SwapAnimation(IDLE);
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 4:
                            if (attacker is not Player || (attacker is Player atkPlayer2 && !atkPlayer2.HasBuff<StunnedDebuff>() && !RedeHelper.AnyProjectiles(ProjectileType<Noza_Whip>())))
                            {
                                SwapAnimation(IDLE);
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                                break;
                            }

                            if (AITimer++ == 0)
                                SwapAnimation(OVERHEAD_WHIP);

                            if (AITimer == 120)
                                SwapAnimation(OVERHEAD_WHIP_END);

                            if (AITimer >= 120 + 14)
                            {
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                #endregion
                case ActionState.VolcanoTime:
                    switch (TimerRand)
                    {
                        default:
                            Vector2 arenaCenter = new(ArenaLeft + (ArenaWidth / 2), ArenaFloor);

                            NPC.LookAtEntity(attacker);
                            if (NPC.DistanceSQ(arenaCenter) > 100 * 100)
                                NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(ArenaLeft + (ArenaWidth / 2), ArenaFloor - 100), .2f, 80);

                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NPC.LookAtEntity(attacker);
                            NPC.dontTakeDamage = true;

                            LockOrigin = NPC.Center;
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, LockOrigin, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);

                            if (AITimer++ == 5)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Noza.MidFight0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.Noza.MidFight1").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, 0f, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 5000)
                            {
                                Point cagePos = new(BastionArea.GetBastionCenter() / 16, RedeGen.BastionPoint.Y);
                                int x = -43;
                                if (RedeGen.bastionLeftSide)
                                    x *= -1;
                                if (Framing.GetTileSafely(cagePos.X + x, cagePos.Y + 39).TileType == TileType<NozaCageLargeTile>())
                                    WorldGen.KillTile(cagePos.X + x, cagePos.Y + 39, noItem: true);

                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y - 800, NPCType<VolcanoMinion>());

                                NPC.direction = 1;
                                NPC.spriteDirection = NPC.direction;
                                NPC.velocity += new Vector2(-7, -3);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, LockOrigin, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);

                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 4:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, LockOrigin, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);
                            if (AITimer <= 60)
                                player.RedemptionScreen().customZoom = (EaseFunction.EaseCubicOut.Ease(AITimer / 60) * .3f) + 1;
                            else
                                player.RedemptionScreen().customZoom = 1.3f;

                            if (AITimer++ == 5)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Noza.MidFight2").Value;
                                string s2 = Mod.GetLocalization("Cutscene.Noza.MidFight3").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, .5f, true, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 240)
                            {
                                SwapAnimation(CAST_SLAM);
                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 5:

                            if (NPC.frame.Y >= 3)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y = 3;
                            }

                            if (!NPC.AnyNPCs(NPCType<VolcanoMinion>()))
                            {
                                if (RedeBossDowned.nozaDeath < 2 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeBossDowned.nozaDeath = 2;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                string s1 = Mod.GetLocalization("Cutscene.Noza.MidFight4").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .0001f, .1f, 2f, true, bubble: Bubble, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                SwapAnimation(SAD);
                                AITimer = 0;
                                TimerRand = 6;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 6:
                            if (AITimer >= 5000)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Noza.MidFight5").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                NPC.frame.Y = 1;
                                AITimer = 0;
                                TimerRand = 7;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 7:
                            if (AITimer >= 5000)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Noza.MidFight6").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                NPC.dontTakeDamage = false;
                                SwapAnimation(IDLE);
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.OutOfArena:
                    NPC.dontTakeDamage = true;
                    if (NPC.Sight(player, -1, false, true, true))
                    {
                        AIState = ActionState.Idle;
                        TimerRand = 0;
                        AITimer = 120;
                        NPC.dontTakeDamage = false;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (AITimer++ == 60)
                    {
                        string s1 = Mod.GetLocalization("Cutscene.Noza.OutOfArena").Value;

                        DialogueChain chain = new();
                        chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, .5f, true, bubble: Bubble, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 300)
                    {
                        if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1200 * 1200)
                            Main.BlackFadeIn = 255;
                        NPC.active = false;
                    }
                    break;
                case ActionState.Defeat:
                    if (TimerRand < 4 && !RedeBossDowned.downedNoza)
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);
                    NPC.dontTakeDamage = true;
                    NPC.noTileCollide = false;
                    NPC.noGravity = false;
                    afterimageOpacity = 0;

                    switch (TimerRand)
                    {
                        default:
                            Vector2 arenaCenter = new(ArenaLeft + (ArenaWidth / 2), ArenaFloor);

                            NPC.LookAtEntity(attacker);
                            if (NPC.DistanceSQ(arenaCenter) > 40 * 40)
                                NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(ArenaLeft + (ArenaWidth / 2), ArenaFloor - 110), .2f, 80);

                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 90 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;

                                AITimer = 0;
                                arenaCenter = new(ArenaLeft + (ArenaWidth / 2), ArenaFloor);
                                if (NPC.DistanceSQ(arenaCenter) > 100 * 100)
                                    TimerRand = 0;
                                else
                                    TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (RedeBossDowned.downedNoza)
                            {
                                SwapAnimation(GROUND_SLAM_END);

                                TimerRand = 4;
                                AITimer = 0;
                                NPC.netUpdate = true;
                                break;
                            }
                            NPC.behindTiles = true;
                            NPC.LookAtEntity(attacker);
                            if (AITimer++ == 5)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Noza.Defeat0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.Noza.Defeat1").Value;
                                string s3 = Mod.GetLocalization("Cutscene.Noza.Defeat2").Value;
                                string s4 = Mod.GetLocalization("Cutscene.Noza.Defeat3").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble, endID: 1))
                                     .Add(new(NPC, s3, Color.IndianRed, Color.DarkRed, voice, .02f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.IndianRed, Color.DarkRed, voice, .02f, 2f, 0, false, bubble: Bubble));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 5000)
                            {
                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            if (AITimer++ % (7 * 7) == 0)
                                SwapAnimation(GROUND_SLAM_END);

                            if (NPC.frame.Y < 3)
                                NPC.frame.Y = 3;

                            if (NPC.frame.Y == 6 && NPC.frameCounter % 7 == 0)
                            {
                                TimerRand2++;

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slam2, NPC.Center);
                                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);

                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += TimerRand2 * 2;

                                RedeDraw.SpawnExplosion(NPC.Bottom, Color.IndianRed, 0, 0, noDust: true, scale: 1, tex: "Redemption/Textures/BigFlare");

                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Crimstone, Main.rand.NextFloat(-3, 3), -NPC.oldVelocity.Y * .7f, Scale: Main.rand.NextFloat(1, 2));
                                    Main.dust[d].fadeIn = 120;
                                }
                            }

                            if (AITimer >= 5000)
                            {
                                Point cagePos = new(BastionArea.GetBastionCenter() / 16, RedeGen.BastionPoint.Y);
                                int x = -14;
                                if (RedeGen.bastionLeftSide)
                                    x *= -1;
                                if (Framing.GetTileSafely(cagePos.X + x, cagePos.Y + 92).TileType == TileType<NozaCageForNozaTile>())
                                    WorldGen.KillTile(cagePos.X + x, cagePos.Y + 92, noItem: true);

                                SoundEngine.PlaySound(CustomSounds.ChainHit, NPC.position);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (cagePos.X + x) * 16 + (RedeGen.bastionLeftSide ? -31 : 31), (cagePos.Y + 92) * 16 + 81, NPCType<NozasCage>(), -1);

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 4:
                            NPC.ShowNameOnHover = false;
                            if (aniType == GROUND_SLAM_END && NPC.frame.Y == 6 && NPC.frameCounter % 7 == 0)
                            {
                                if (RedeBossDowned.downedNoza)
                                {
                                    int cageID = NPC.FindFirstNPC(NPCType<NozasCage>());
                                    if (cageID >= 0)
                                    {
                                        Main.npc[cageID].ai[0] = 1;
                                        Main.npc[cageID].netUpdate = true;
                                    }
                                }
                                TimerRand2++;

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slam2, NPC.Center);
                                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);

                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += TimerRand2 * 2;

                                RedeDraw.SpawnExplosion(NPC.Bottom, Color.IndianRed, 0, 0, noDust: true, scale: 1, tex: "Redemption/Textures/BigFlare");

                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Crimstone, Main.rand.NextFloat(-3, 3), -NPC.oldVelocity.Y * .7f, Scale: Main.rand.NextFloat(1, 2));
                                    Main.dust[d].fadeIn = 120;
                                }
                            }

                            if (!Main.dedServ)
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

                            if (AITimer++ == 180)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Noza.Defeat4").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .02f, 2f, 0.5f, true, bubble: Bubble));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }

                            if (RedeBossDowned.downedNoza && AITimer >= 60)
                            {
                                NPC.behindTiles = true;
                            }

                            if (AITimer >= 400)
                            {
                                NPC.HitSound = null;
                                NPC.dontTakeDamage = false;
                                NPC.netUpdate = true;

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    NPC.StrikeInstantKill();
                            }
                            break;
                    }
                    break;
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
                oldFrame[k] = oldFrame[k - 1];
            }
            oldPos[0] = NPC.Center;
            oldrot[0] = NPC.rotation;
            oldFrame[0] = NPC.frame.Y;

            glintOpacity -= .1f;
            glintOpacity = MathHelper.Clamp(glintOpacity, 0, 2);

            teleGlow -= .04f;
            teleGlow = MathHelper.Max(teleGlow, 0);

            afterimageOpacity = MathHelper.Clamp(afterimageOpacity, 0, 1);
        }
        public override bool? CanFallThroughPlatforms() => true;
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            if (AIState < ActionState.ShoulderBash || AIState > ActionState.WhipGrabHeadcracker)
                AITimer = 5000;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    AITimer = 5000;
                    break;
            }
        }
        public override bool CheckDead()
        {
            if (AIState is ActionState.Defeat)
            {
                if (TimerRand >= 4)
                    return true;
                NPC.life = 1;
                return false;
            }
            else
            {
                NPC.life = 1;
                AITimer = 0;
                TimerRand = 0;
                NPC.frame.X = 0;
                NPC.frame.Y = 0;
                SwapAnimation(IDLE);
                AIState = ActionState.Defeat;
                NPC.netUpdate = true;
                return false;
            }
        }

        public int aniType;
        public const short IDLE = 1, CAST_SLAM = 2, GROUND_SLAM = 3, GROUND_SLAM_END = 4, POMMEL_SLAM = 5, POMMEL_SLAM_END = 6, SHOULDER_BASH = 7, SHOULDER_BASH_END = 8, GRAB_KICK_START = 9, GRAB_KICK = 10, OVERHEAD_WHIP = 11, OVERHEAD_WHIP_END = 12, SAD = 13, SIDE_WHIP_START = 14, SIDE_WHIP = 15, SIDE_WHIP_END = 16, WHIP = 17, WHIP_END = 18;
        private void SwapAnimation(int type = 0, bool noResetFrame = false)
        {
            NPC.frameCounter = 0;
            if (!noResetFrame)
            {
                NPC.frame.Y = 0;
                NPC.frame.X = 0;
            }
            aniType = type;
        }

        Vector2 glintOffset;
        float glintOpacity;
        void Glint(Vector2 offset, float opacity = 1)
        {
            glintOffset = offset;
            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = .5f }, NPC.position);
            glintOpacity = opacity;
        }

        private Vector2 teleGlowOffset;
        private float teleGlow;
        void TelegraphGlow(Vector2 offset, float opacity = 1)
        {
            teleGlowOffset = offset;
            teleGlow = opacity;
        }

        int armCounter;
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = tailChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = new Vector2(4f * NPC.spriteDirection, 2f);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;

            if (NPC.IsABestiaryIconDummy)
                aniType = IDLE;

            int maxFrames = aniType switch
            {
                IDLE => 4,
                CAST_SLAM => 20,
                GROUND_SLAM => 6,
                GROUND_SLAM_END => 12,
                POMMEL_SLAM => 5,
                POMMEL_SLAM_END => 11,
                SHOULDER_BASH => 5,
                SHOULDER_BASH_END => 8,
                GRAB_KICK_START => 7,
                GRAB_KICK => 14,
                OVERHEAD_WHIP => 7,
                OVERHEAD_WHIP_END => 9,
                SAD => 2,
                SIDE_WHIP_START => 3,
                SIDE_WHIP => 7,
                SIDE_WHIP_END => 9,
                WHIP => 5,
                WHIP_END => 7,
                _ => 4,
            };
            int maxCounter = aniType switch
            {
                IDLE or WHIP or SIDE_WHIP => 5,
                _ => 7,
            };
            switch (aniType)
            {
                default:
                    if (++NPC.frameCounter % maxCounter == 0)
                    {
                        if (++NPC.frame.Y >= maxFrames)
                        {
                            if (aniType == 0)
                                NPC.frame.Y = 0;
                            else
                            {
                                switch (aniType)
                                {
                                    default:
                                        SwapAnimation(IDLE);
                                        break;
                                    case SHOULDER_BASH:
                                        NPC.frame.Y = 2;
                                        break;
                                    case GROUND_SLAM:
                                        NPC.frame.Y = 5;
                                        break;
                                    case POMMEL_SLAM:
                                        NPC.frame.Y = 4;
                                        break;
                                    case SIDE_WHIP_START:
                                        NPC.frame.Y = 2;
                                        break;
                                    case SIDE_WHIP:
                                        NPC.frame.Y = 6;
                                        break;
                                    case WHIP:
                                        NPC.frame.Y = 4;
                                        break;
                                    case GRAB_KICK_START:
                                        NPC.frame.Y = 6;
                                        break;
                                    case OVERHEAD_WHIP:
                                        NPC.frame.Y = 6;
                                        break;
                                }
                            }
                        }
                    }
                    break;
                case IDLE:
                    int dashing = 0;
                    if ((NPC.spriteDirection == -1 && NPC.velocity.X > 0) || (NPC.spriteDirection == 1 && NPC.velocity.X < 0))
                        dashing = -1;
                    else if ((NPC.spriteDirection == 1 && NPC.velocity.X > 0) || (NPC.spriteDirection == -1 && NPC.velocity.X < 0))
                        dashing = 1;

                    if (dashing == 1)
                    {
                        if (NPC.frame.Y >= 3)
                            NPC.frame.Y = 0;

                        if (++NPC.frameCounter % maxCounter == 0)
                        {
                            if (++NPC.frame.Y >= 3)
                                NPC.frame.Y = 0;
                        }
                        break;
                    }
                    else if (dashing == -1)
                    {
                        if (NPC.frame.Y < 3)
                            NPC.frame.Y = 3;

                        if (++NPC.frameCounter % maxCounter == 0)
                        {
                            if (++NPC.frame.Y >= 6)
                                NPC.frame.Y = 3;
                        }
                        break;
                    }
                    if (NPC.frame.Y > 3)
                        NPC.frame.Y = 3;

                    if (++NPC.frameCounter % maxCounter == 0)
                    {
                        if (++NPC.frame.Y >= maxFrames)
                        {
                            if (aniType is IDLE)
                                NPC.frame.Y = 0;
                        }
                    }
                    if (aniType is IDLE && ++armCounter >= 7)
                    {
                        armCounter = 0;
                        if (++NPC.frame.X >= 5)
                        {
                            NPC.frame.X = 0;
                            armCounter = -30;
                        }
                    }
                    break;
                case SAD:
                    break;
            }
        }

        void SetDrawParam(ref Texture2D texture, ref Rectangle rect, ref Vector2 origin, ref int frameY)
        {
            switch (aniType)
            {
                default:
                    texture = TextureAssets.Npc[Type].Value;
                    rect = texture.Frame(1, Main.npcFrameCount[Type], 0, frameY);
                    origin = NPC.frame.Size() / 2;
                    break;
                case IDLE:
                    bool dashing = false;
                    if ((NPC.spriteDirection == -1 && NPC.velocity.X > 0) || (NPC.spriteDirection == 1 && NPC.velocity.X < 0))
                        dashing = true;
                    else if ((NPC.spriteDirection == 1 && NPC.velocity.X > 0) || (NPC.spriteDirection == -1 && NPC.velocity.X < 0))
                        dashing = true;

                    if (dashing)
                    {
                        texture = Dash.Value;
                        rect = texture.Frame(1, 6, 0, frameY);
                        origin = rect.Size() / 2 - new Vector2(0, 1);
                        break;
                    }
                    texture = Idle.Value;
                    rect = texture.Frame(1, 4, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(0, 2);
                    break;
                case CAST_SLAM:
                    texture = CastSlam.Value;
                    rect = texture.Frame(1, 20, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(12 * NPC.spriteDirection, 4);
                    break;
                case GROUND_SLAM or GROUND_SLAM_END:
                    texture = GroundSlam.Value;
                    rect = texture.Frame(1, 12, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(3 * NPC.spriteDirection, 1);
                    break;
                case POMMEL_SLAM or POMMEL_SLAM_END:
                    texture = PommelSlam.Value;
                    rect = texture.Frame(1, 11, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(-6 * NPC.spriteDirection, 3);
                    break;
                case SHOULDER_BASH or SHOULDER_BASH_END:
                    texture = ShoulderBash.Value;
                    rect = texture.Frame(1, 8, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(-8 * NPC.spriteDirection, 6);
                    break;
                case GRAB_KICK or GRAB_KICK_START:
                    texture = GrabKick.Value;
                    rect = texture.Frame(1, 14, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(2 * NPC.spriteDirection, 5);
                    break;
                case OVERHEAD_WHIP or OVERHEAD_WHIP_END:
                    texture = OverheadWhip.Value;
                    rect = texture.Frame(1, 9, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(4 * NPC.spriteDirection, 3);
                    break;
                case SAD:
                    texture = Sad.Value;
                    rect = texture.Frame(1, 2, 0, frameY);

                    Vector2 shake = Vector2.Zero;
                    if (NPC.frame.Y == 0)
                        shake = RedeHelper.Spread(3);
                    origin = rect.Size() / 2 - new Vector2((10 + shake.X) * NPC.spriteDirection, 6 + (shake.Y / 4));
                    break;
                case SIDE_WHIP or SIDE_WHIP_END or SIDE_WHIP_START:
                    texture = SideWhip.Value;
                    rect = texture.Frame(1, 9, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(3 * NPC.spriteDirection, 2);
                    break;
                case WHIP or WHIP_END:
                    texture = Whip.Value;
                    rect = texture.Frame(1, 7, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(3 * NPC.spriteDirection, 2);
                    break;
            }
        }

        float afterimageOpacity;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            Vector2 drawCenter = NPC.Center + new Vector2(0, -6 + NPC.gfxOffY);
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int frameY = NPC.frame.Y;

            Texture2D texture = TextureAssets.Npc[Type].Value;
            Rectangle rect = texture.Frame(1, Main.npcFrameCount[Type], 0, frameY);
            Vector2 origin = NPC.frame.Size() / 2;

            float rot = 0;

            if (!NPC.IsABestiaryIconDummy && afterimageOpacity > 0)
            {
                for (int i = 0; i < oldPos.Length; i++)
                {
                    frameY = oldFrame[i];
                    SetDrawParam(ref texture, ref rect, ref origin, ref frameY);
                    Color color = Color.Red.WithAlpha(0) * ((oldPos.Length - i) / (float)oldPos.Length);
                    spriteBatch.Draw(texture, oldPos[i] - screenPos + new Vector2(0, -6 + NPC.gfxOffY), rect, NPC.GetAlpha(color) * afterimageOpacity, oldrot[i] + rot, origin, NPC.scale, effects, 0);
                }
            }

            frameY = NPC.frame.Y;
            SetDrawParam(ref texture, ref rect, ref origin, ref frameY);

            spriteBatch.Draw(texture, drawCenter - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
            switch (aniType)
            {
                case IDLE:
                    rect = Idle_Arm.Frame(1, 5, 0, NPC.frame.X);
                    origin = rect.Size() / 2 - new Vector2(-3 * NPC.spriteDirection, 21);
                    spriteBatch.Draw(Idle_Arm.Value, drawCenter - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
                    break;
                case GROUND_SLAM:
                    spriteBatch.Draw(GroundSlam_Glow.Value, drawCenter - screenPos, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
                    break;
            }

            if (glintOpacity > 0)
            {
                spriteBatch.Draw(CommonTextures.WhiteFlare.Value, drawCenter + glintOffset - screenPos, null, NPC.GetAlpha(Color.IndianRed.WithAlpha(0)) * glintOpacity, Main.GlobalTimeWrappedHourly, CommonTextures.WhiteFlare.Size() / 2, NPC.scale * .8f * (glintOpacity * 2), 0, 0);
                spriteBatch.Draw(CommonTextures.WhiteFlare.Value, drawCenter + glintOffset - screenPos, null, NPC.GetAlpha(Color.Red.WithAlpha(0)) * glintOpacity, -Main.GlobalTimeWrappedHourly, CommonTextures.WhiteFlare.Size() / 2, NPC.scale * (glintOpacity * 2), 0, 0);
            }
            if (teleGlow > 0)
            {
                Asset<Texture2D> glow = CommonTextures.WhiteGlow;
                Vector2 position = drawCenter + teleGlowOffset - screenPos;
                spriteBatch.Draw(glow.Value, position, null, Color.Red.WithAlpha(0) * (4 - teleGlow), 0, glow.Size() / 2, NPC.scale * teleGlow, 0, 0);
            }
            return false;
        }
    }
}