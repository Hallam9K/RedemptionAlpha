using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Helpers;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Placeable.Furniture.Paintings;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Bazaar;
using Redemption.NPCs.Bastion.Hollowfire;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.NPCs.DHN;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Templar;
using Redemption.Tiles.Tiles;
using Redemption.UI;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Templar.Eymen
{
    [AutoloadBossHead]
    public class Eymen : DynamicNPC
    {
        private static Asset<Texture2D> IntroTex;
        private static Asset<Texture2D> IntroLandTex;
        public static Asset<Texture2D> ArmBackTex;
        public static Asset<Texture2D> ArmFrontTex;
        private static Asset<Texture2D> ArmFrontNoScytheTex;
        private static Asset<Texture2D> ArmFrontScytheTex;
        public static Asset<Texture2D> WingDashTex;
        public static Asset<Texture2D> WingFly1;
        public static Asset<Texture2D> WingFly2;
        public static Asset<Texture2D> WingShield;
        public static Asset<Texture2D> Scales;
        public static Asset<Texture2D> DeathTex;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            IntroTex = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Intro");
            IntroLandTex = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Intro_Land");
            ArmBackTex = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Arm_Back");
            ArmFrontTex = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Arm_Front");
            ArmFrontNoScytheTex = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Arm_Front_NoScythe");
            ArmFrontScytheTex = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Arm_Front_Scythe");
            WingDashTex = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Wing_Dash");
            WingFly1 = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Wing_Fly1");
            WingFly2 = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Wing_Fly2");
            WingShield = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Wing_Shield");
            Scales = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Scales");
            DeathTex = Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Death");
        }
        public override void Unload()
        {
            IntroTex = null;
            IntroLandTex = null;
            ArmBackTex = null;
            ArmFrontTex = null;
            ArmFrontNoScytheTex = null;
            ArmFrontScytheTex = null;
            WingDashTex = null;
            WingFly1 = null;
            WingFly2 = null;
            WingShield = null;
            Scales = null;
            DeathTex = null;
        }

        public enum ActionState
        {
            PlayerKilled = -1,
            Start,
            Idle,
            // Attacks
            Charge,
            Block,
            SplittingBlades,
            GrabSlam,
            HolySpearsSweep,
            JudgementScales,
            HolySpears,
            HolyPhalanx,
            Bible,
            FeatherBurst,
            LightmassCongregation,
            // -------
            Phase2Transition,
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

        public float[] oldRot = new float[6];
        public float[] oldRotArm = new float[6];
        public Vector2[] oldPos = new Vector2[6];

        private bool IsSpirit => NPC.type == NPCType<Eymen_Spirit>();

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 200;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                Direction = 1,
                SpriteDirection = 1,
                Position = new Vector2(0, 24),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            NPCSets.UsesGuardPoints[Type] = true;
            ElementID.NPCHoly[Type] = true;
        }

        public int GuardPointMax;

        protected static IPhysChain robeChain;
        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 74;
            NPC.lifeMax = 370000;
            NPC.damage = 130;
            NPC.defense = 90;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.npcSlots = 10f;
            NPC.SpawnWithHigherTime(30);
            SpawnModBiomes = new int[1] { GetInstance<TemplarCampBiome>().Type };
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;
            NPC.GravityIgnoresSpace = true;

            GuardPointMax = NPC.lifeMax / 10;
            NPC.RedemptionGuard().GuardPoints = GuardPointMax;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Shadow] *= .667f;

            NPC.direction = 1;
            DialogueBoxStyle = EPIDOTRA;

            NPC.BossBar = Main.BigBossProgressBar.NeverValid;
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

            NPC.Redemption().EvEDamageScale = 6;
            NPC.Redemption().BlockFastForwardDialogue = true;

            SetFrameCounts(0, 0, 0, 0);
            SetOrigins(new(0, 12), new(0, 11), new(-9, -8), new(-1, -22), new(6.5f, 0.5f));

            if (NPC.IsABestiaryIconDummy)
            {
                NPC.alpha = 0;
                NPC.direction = 1;
                NPC.spriteDirection = 1;
            }

            robeChain = new EymenRobePhys();
            InitializeTrail();
        }
        readonly DialogueChain chain = new();
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Epidotra.Value : null;
        private static readonly SoundStyle voice = CustomSounds.JoeVoice.WithPitchOffset(-1f);

        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }
        public override void OnKill()
        {
            if (!RedeBossDowned.downedEymen)
            {
                RedeWorld.Alignment -= 3;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.EymenDefeat"), 300, 30, 0, Color.DarkGoldenrod);

                #region Place Grave
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    bool placed = false;
                    int attempts = 0;
                    while (!placed && attempts < 600)
                    {
                        attempts++;
                        int placeX = Main.rand.Next(RedeGen.TemplarPoint.X - 300, RedeGen.TemplarPoint.X + 300);
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;

                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            placeX = RedeGen.TemplarPoint.X + (m * attempts);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            if (!WorldGen.InWorld(placeX, placeY))
                                continue;
                            // We go down until we hit a solid tile or go under the world's surface
                            while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;

                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || TileID.Sets.Conversion.JungleGrass[tile.TileType] || TileID.Sets.Conversion.Stone[tile.TileType];
                            if (!onTile || tile.TileType == TileType<TentTile>())
                                continue;
                            if (!Framing.GetTileSafely(placeX - 1, placeY).HasTile || !Framing.GetTileSafely(placeX - 2, placeY).HasTile)
                                continue;
                            if (!Framing.GetTileSafely(placeX + 1, placeY).HasTile || !Framing.GetTileSafely(placeX + 2, placeY).HasTile)
                                continue;

                            //if (!RedeGen.CheckFlat(placeX - 2, placeY, 6, 2))
                            //    continue;

                            bool whitelist = false;
                            for (int i = placeX - 2; i < placeX + 4; i++)
                            {
                                for (int j = placeY - 4; j < placeY; j++)
                                {
                                    int type = Framing.GetTileSafely(i, j).TileType;
                                    if (!WorldGen.InWorld(i, j) || type == TileType<TentTile>() || type == TileType<CommandTentTile>() || TileLists.BlacklistTiles.Contains(type))
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                    if (Main.tileDungeon[type] || type == 88 || type == 21 || type == 26 || type == 107 || type == 108 || type == 111 || type == 226 || type == 237 || type == 221 || type == 222 || type == 223 || type == 211)
                                        whitelist = true;
                                    if (!TileLoader.CanExplode(i, j))
                                        whitelist = true;
                                }
                            }
                            for (int i = placeX - 2; i < placeX + 4; i++)
                            {
                                for (int j = placeY - 4; j < placeY; j++)
                                {
                                    if (Framing.GetTileSafely(i, j).LiquidAmount >= 255)
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        for (int i = placeX - 2; i < placeX + 4; i++)
                            for (int j = placeY - 4; j < placeY; j++)
                            {
                                WorldGen.KillTile(i, j, noItem: true);
                            }

                        for (int x = placeX - 3; x < placeX + 3; x++)
                        {
                            WorldGen.SlopeTile(x, placeY, (int)SlopeType.Solid);
                            if (!WorldGen.SolidTile(x, placeY))
                            {
                                WorldGen.PlaceTile(x, placeY, TileID.Grass, false, true);
                                for (int i = 0; i < 10; i++)
                                    WorldGen.PlaceTile(x, placeY + 1 + i, TileID.Grass);
                            }
                        }

                        GenUtils.ObjectPlace(placeX, placeY - 1, TileType<EymenGraveTile>());
                        placed = true;
                    }
                    for (int x = 100; x <= Main.maxTilesX - 100; x++)
                    {
                        for (int y = 40; y <= Main.worldSurface; y++)
                        {
                            if (Framing.GetTileSafely(x, y).TileType == TileType<TempHolyPlatformTile>())
                                WorldGen.KillTile(x, y);
                        }
                    }
                });
                #endregion
            }
            PhaseTwoVisuals = false;
            RedeWorld.HikariteSkyActive = false;
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendData(MessageID.WorldData);

            NPC.SetEventFlagCleared(ref RedeBossDowned.downedEymen, -1);
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<EymenRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<DevilsAdvocateSequel>()));

            npcLoot.Add(ItemDropRule.Common(ItemType<EymenTrophy>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<BlindJustice>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<EymenPortrait>()));

        }

        public override bool CheckActive()
        {
            if (AIState == ActionState.Start)
                return false;
            return base.CheckActive();
        }

        public bool Blocking;
        public bool PhaseTwo;
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Blocking);
            writer.Write(PhaseTwo);
            writer.Write(lockedIn);
            writer.WriteVector2(targetVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Blocking = reader.ReadBoolean();
            PhaseTwo = reader.ReadBoolean();
            lockedIn = reader.ReadInt32();
            targetVector = reader.ReadVector2();
        }

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit)
        {
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings);

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = NPC.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 200, 2f, new(120, 150, 250, 255), 12);
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (AIState == ActionState.GrabSlam)
            {
                modifiers.Knockback.Base += 12;
                return;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (AIState == ActionState.GrabSlam)
            {
                return;
            }
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings);

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = NPC.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 200, 2f, new(120, 150, 250, 255), 12);
        }

        float blockSoundPitch = -1;
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (Blocking && !NPC.RedemptionGuard().GuardBroken)
            {
                blockSoundPitch += 0.05f;
                blockSoundPitch = MathHelper.Clamp(blockSoundPitch, -1, 1);
                SoundEngine.PlaySound(CustomSounds.Reflect.WithPitchOffset(blockSoundPitch), NPC.position);
                SoundEngine.PlaySound(CustomSounds.CrystalHit.WithPitchOffset(blockSoundPitch), NPC.position);

                modifiers.DisableCrit();
                modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, SoundID.NPCHit3, 0.25f, true, DustType<Eymen_FeatherDust>(), CustomSounds.Saint5, 60, 1, 5000);
            }

            modifiers.FinalDamage *= .8f;
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (ProjectileID.Sets.CultistIsResistantTo[projectile.type])
                modifiers.FinalDamage *= .75f;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], true);
            CommonEnemyUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<Noza>()], true);
            TownNPCUICollectionInfoProvider provider3 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2, provider3);

            int nameIndex = bestiaryEntry.Info.FindIndex(e => e is NamePlateInfoElement);
            if (nameIndex != -1)
            {
                // Nameplate with "Eymen"
                // Nameplate with "Anglonic High Templar"
                bestiaryEntry.Info[nameIndex] = new NamePlateInfoElement(this.GetLocalizationKey("ShortName"), Type);
                bestiaryEntry.Info.Insert(nameIndex + 1, new NamePlateInfoElement(this.GetLocalizationKey("Title"), Type));
                bestiaryEntry.Icon = new UnlockableNPCEntryIcon(Type, overrideNameKey: this.GetLocalizationKey("DisplayName"));
            }

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.Eymen").Value),
            });
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);
        }
        public override bool BlacklistNPCTargets(NPC target) => target.townNPC || NPCLists.GoodEnemy.Contains(target.type);

        public List<int> AttackList = new() { (int)ActionState.Charge, (int)ActionState.Block, (int)ActionState.SplittingBlades, (int)ActionState.GrabSlam, (int)ActionState.HolySpearsSweep, (int)ActionState.JudgementScales, (int)ActionState.HolySpears, (int)ActionState.HolyPhalanx };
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

                Player player = GetPlayerTarget();
                Entity attacker = Attacker();
                if (AIState == ActionState.GrabSlam && !NPC.HasPlayerTarget)
                    continue;
                else if (AIState == ActionState.JudgementScales && (!PhaseTwo || RedeWorld.Alignment >= 0 || player.HasBuff<DamnationDebuff>() || !CopyList.Contains((int)ActionState.SplittingBlades)))
                    continue;
                else if (AIState == ActionState.Block && NPC.RedemptionGuard().GuardBroken)
                    continue;
                else if (AIState == ActionState.HolySpears && !PhaseTwo)
                    continue;
                else if (AIState == ActionState.HolyPhalanx && !PhaseTwo)
                    continue;
                else if (AIState == ActionState.HolySpearsSweep && PhaseTwo && !MiscHelper.CheckConicalCollision(NPC.Center, 2000, 0, MathHelper.PiOver4, attacker.Hitbox) && !MiscHelper.CheckConicalCollision(NPC.Center, 2000, MathHelper.Pi, MathHelper.PiOver4, attacker.Hitbox))
                    continue;

                attempts++;
            }
        }

        int chosenDemon = -1;
        int nozaID = -1;
        int counter;

        int lockedIn = -1;
        Vector2 targetVector;

        public static bool PhaseTwoVisuals;

        Vector2 CamLock;
        Vector2 OldCamLock;
        private bool CheckBackstepGround()
        {
            return !PhaseTwo || Collision.SolidCollision(NPC.Center + new Vector2(-100 * NPC.spriteDirection, NPC.height / 2), 50, 32, true);
        }
        public override void SafeAI()
        {
            Lighting.AddLight(NPC.Center, 1f * NPC.Opacity, 1f * NPC.Opacity, 1f * NPC.Opacity);

            PhaseTwoVisuals = PhaseTwo;

            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            if (AIState is not ActionState.PlayerKilled and not ActionState.Defeat and not ActionState.Start && (!player.active || player.dead))
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (!player.active || player.dead)
                {
                    NPC.velocity.X = 0;
                    AIState = ActionState.PlayerKilled;
                    AITimer = 0;
                    TimerRand = 0;
                    TimerRand2 = 0;
                    NPC.netUpdate = true;
                }
            }

            if (player.active && !player.dead)
                NPC.DiscourageDespawn(60);

            NPC.spriteDirection = NPC.direction;
            ShowScales = false;

            switch (AIState)
            {
                case ActionState.PlayerKilled:
                    if (PhaseTwo)
                    {
                        for (int x = 100; x <= Main.maxTilesX - 100; x++)
                        {
                            for (int y = 40; y <= Main.worldSurface; y++)
                            {
                                if (Framing.GetTileSafely(x, y).TileType == TileType<TempHolyPlatformTile>())
                                    WorldGen.KillTile(x, y);
                            }
                        }
                    }

                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), false);
                    NPC.active = false;
                    break;

                #region Intro
                case ActionState.Start:
                    #region Spirit Eymen Skip
                    if (IsSpirit)
                    {
                        Vector2 pos = new(attacker.Center.X, BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16);
                        Vector2 newPos = NPC.FindGroundPlayer(25) - new Vector2(0, NPC.height);

                        bool landed = false;
                        int attempts2 = 0;
                        while (!landed && attempts2++ < 100)
                        {
                            newPos = NPCHelper.FindGroundVector(NPC, pos, 25) - new Vector2(0, NPC.height);
                            if (!Collision.CanHitLine(newPos - Vector2.One, 2, 2, attacker.Center - Vector2.One, 2, 2))
                                continue;

                            landed = true;
                        }
                        if (landed)
                        {
                            TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), false, 60);

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                NPC.position = newPos;
                                int attempts = 0;
                                while (attempts++ < 1000 && !Collision.SolidCollision(NPC.position, NPC.width, NPC.height + 2, true))
                                    NPC.position.Y += 2;
                                NPC.netUpdate = true;
                            }

                            TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), true, 60);

                            NPC.velocity.Y *= 0;
                        }

                        FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.EymenEcho.Name", "Mods.Redemption.TitleCard.EymenEcho.Modifier", 90, false, Color.Goldenrod, Color.Goldenrod, Color.Blue, Color.Goldenrod, "Divine Retribution", "MaestroVGM");

                        NPC.dontTakeDamage = false;
                        NPC.alpha = 0;

                        NPC.ShowNameOnHover = true;

                        SwapAnimation(0);

                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        break;
                    }
                    #endregion

                    NPC.ShowNameOnHover = false;
                    NPC.noGravity = true;
                    if (RedeQuest.nozaVar >= 9)
                    {
                        NPC.boss = false;
                        NPC.noGravity = false;
                        int nearestPlayer = NPC.FindClosestPlayer();
                        if (nearestPlayer >= 0 && Main.player[nearestPlayer].active && !Main.player[nearestPlayer].dead && NPC.DistanceSQ(Main.player[nearestPlayer].Center) < 800 * 800)
                        {
                            if (AITimer++ >= 60)
                            {
                                FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Eymen.Name", "Mods.Redemption.TitleCard.Eymen.Modifier", 90, false, Color.Goldenrod, Color.Goldenrod, Color.Blue, Color.Goldenrod, "Divine Retribution", "MaestroVGM");

                                TeleportVisuals();

                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossEymen");
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossEymen")] = 1f;
                                }

                                SwapAnimation(0);

                                NPC.boss = true;
                                NPC.noGravity = false;
                                NPC.alpha = 0;
                                NPC.ShowNameOnHover = true;
                                NPC.BossBar = GetInstance<EymenHealthBar>();
                                NPC.dontTakeDamage = false;

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                        }
                        break;
                    }
                    switch (TimerRand)
                    {
                        default:
                            if (AITimer++ == 60)
                            {
                                if (!FadeEffect.IsFading)
                                    FadeEffect.StartFadeOut(0.016, selfDraw: true);
                            }

                            if (AITimer >= 125 && AITimer < 175)
                                FadeEffect.StartFadeIn(0.02, selfDraw: true);

                            if (AITimer == 175)
                            {
                                FadeEffect.StartFadeIn(.01, true);
                            }
                            if (AITimer >= 135)
                            {
                                player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                                ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);
                            }

                            if (AITimer >= 135)
                            {
                                Point position = new(-69 * 16, 56 * 16);
                                if (RedeGen.bastionLeftSide)
                                    position.X *= -1;

                                Vector2 pos = new(BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y);

                                player.position = pos;
                                player.direction = RedeGen.bastionLeftSide ? 1 : -1;
                                player.velocity *= 0;
                            }

                            if (AITimer == 140)
                            {
                                Point position = new(-100 * 16, 58 * 16);
                                if (RedeGen.bastionLeftSide)
                                    position.X *= -1;

                                Vector2 pos = new(BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y);
                                foreach (NPC npc in Main.ActiveNPCs)
                                {
                                    if (npc.ModNPC is Balvath_DHN balvath && balvath.Hired)
                                    {
                                        npc.position = pos;
                                        npc.ai[0] = (int)Balvath_DHN.ActionState.EymenVictim;
                                        npc.ai[1] = 0;
                                        npc.ai[2] = 0;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is ElderBalvath_DHN elder && (elder.Hired || npc.type == NPCType<ElderBalvath_Gatekeeper>()))
                                    {
                                        npc.position = pos;
                                        npc.ai[0] = (int)ElderBalvath_DHN.ActionState.EymenVictim;
                                        npc.ai[1] = 0;
                                        npc.ai[2] = 0;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is HollowfireDemon hollowfire && hollowfire.Hired)
                                    {
                                        npc.position = pos;
                                        npc.ai[0] = (int)HollowfireDemon.ActionState.EymenVictim;
                                        npc.ai[1] = 0;
                                        npc.ai[2] = 0;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is WarImp imp && imp.Hired)
                                    {
                                        npc.position = pos;
                                        npc.ai[0] = (int)WarImp.ActionState.EymenVictim;
                                        npc.ai[1] = 0;
                                        npc.ai[2] = 0;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is CinderWitness cinderWitness && cinderWitness.Hired)
                                    {
                                        npc.position = pos;
                                        npc.ai[0] = (int)WarImp.ActionState.EymenVictim;
                                        npc.ai[1] = 0;
                                        npc.ai[2] = 0;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is BalvathBouncer && npc.ai[2] == 0)
                                    {
                                        Vector2 pos2 = new(-59 * 16, 59 * 16);
                                        if (RedeGen.bastionLeftSide)
                                            pos2.X *= -1;
                                        npc.position = new Vector2(BastionArea.GetBastionCenter() + pos2.X, (RedeGen.BastionPoint.Y * 16) + pos2.Y - npc.height);
                                        npc.spriteDirection = RedeGen.bastionLeftSide ? 1 : -1;

                                        npc.ai[0] = (int)BalvathBouncer.ActionState.EymenVictim;
                                        npc.ai[1] = 0;
                                        npc.ai[2] = 0;
                                        npc.netUpdate = true;
                                    }
                                }
                            }
                            if (AITimer >= 200)
                            {
                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);

                            foreach (NPC npc in Main.ActiveNPCs)
                            {
                                if (npc.ModNPC is Balvath_DHN balvath && balvath.Hired)
                                {
                                    chosenDemon = npc.whoAmI;
                                    break;
                                }
                                if (npc.ModNPC is ElderBalvath_DHN elder && elder.Hired)
                                {
                                    chosenDemon = npc.whoAmI;
                                    break;
                                }
                                if (npc.ModNPC is HollowfireDemon hollowfire && hollowfire.Hired)
                                {
                                    chosenDemon = npc.whoAmI;
                                    break;
                                }
                                if (npc.ModNPC is WarImp imp && imp.Hired)
                                {
                                    chosenDemon = npc.whoAmI;
                                    break;
                                }
                            }
                            if (chosenDemon <= 0)
                            {
                                foreach (NPC npc in Main.ActiveNPCs)
                                {
                                    if (npc.ModNPC is BalvathBouncer bouncer && npc.ai[2] == 0)
                                    {
                                        chosenDemon = npc.whoAmI;
                                        break;
                                    }
                                }
                            }
                            if (chosenDemon >= 0)
                            {
                                if (Main.npc[chosenDemon].type == NPCType<Balvath_DHN>() || Main.npc[chosenDemon].type == NPCType<ElderBalvath_DHN>())
                                {
                                    string s1 = Mod.GetLocalization("Cutscene.ElderBalvath.Victory").Value;

                                    DialogueChain chain = new();
                                    chain.Add(new(Main.npc[chosenDemon], s1, Color.Orange, Color.DarkRed, ElderBalvath_Gatekeeper.voice, .04f, 2f, 0.5f, true, bubble: ElderBalvath_Gatekeeper.Bubble));

                                    int bouncerID = -1;
                                    foreach (NPC npc in Main.ActiveNPCs)
                                    {
                                        if (npc.ModNPC is BalvathBouncer bouncer && npc.ai[2] == 0)
                                        {
                                            bouncerID = npc.whoAmI;
                                            break;
                                        }
                                    }
                                    if (bouncerID >= 0)
                                    {
                                        chain.Add(new(Main.npc[bouncerID], Mod.GetLocalization("Cutscene.BalvathBouncer.Victory2").Value, Color.Orange, Color.DarkRed, BalvathBouncer.voice, .04f, 2f, 0.5f, true, bubble: ElderBalvath_Gatekeeper.Bubble));
                                    }
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                else if (Main.npc[chosenDemon].type == NPCType<HollowfireDemon>())
                                {
                                    string s1 = Mod.GetLocalization("Cutscene.HollowfireDemon.Victory").Value;

                                    DialogueChain chain = new();
                                    chain.Add(new(Main.npc[chosenDemon], s1, Color.Orange, Color.DarkRed, HollowfireSmith.voice, .04f, 2f, 0.5f, true, bubble: ElderBalvath_Gatekeeper.Bubble));

                                    int bouncerID = -1;
                                    foreach (NPC npc in Main.ActiveNPCs)
                                    {
                                        if (npc.ModNPC is BalvathBouncer bouncer && npc.ai[2] == 0)
                                        {
                                            bouncerID = npc.whoAmI;
                                            break;
                                        }
                                    }
                                    if (bouncerID >= 0)
                                    {
                                        chain.Add(new(Main.npc[bouncerID], Mod.GetLocalization("Cutscene.BalvathBouncer.Victory2").Value, Color.Orange, Color.DarkRed, BalvathBouncer.voice, .04f, 2f, 0.5f, true, bubble: ElderBalvath_Gatekeeper.Bubble));
                                    }
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                else if (Main.npc[chosenDemon].type == NPCType<WarImp>())
                                {
                                    string s1 = Mod.GetLocalization("Cutscene.WarImp.Victory").Value;

                                    DialogueChain chain = new();
                                    chain.Add(new(Main.npc[chosenDemon], s1, Color.Orange, Color.DarkRed, ElderBalvath_Gatekeeper.voice.WithPitchOffset(1), .04f, 2f, 0.5f, true, bubble: ElderBalvath_Gatekeeper.Bubble));

                                    int bouncerID = -1;
                                    foreach (NPC npc in Main.ActiveNPCs)
                                    {
                                        if (npc.ModNPC is BalvathBouncer bouncer && npc.ai[2] == 0)
                                        {
                                            bouncerID = npc.whoAmI;
                                            break;
                                        }
                                    }
                                    if (bouncerID >= 0)
                                    {
                                        chain.Add(new(Main.npc[bouncerID], Mod.GetLocalization("Cutscene.BalvathBouncer.Victory2").Value, Color.Orange, Color.DarkRed, BalvathBouncer.voice, .04f, 2f, 0.5f, true, bubble: ElderBalvath_Gatekeeper.Bubble));
                                    }
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                else if (Main.npc[chosenDemon].type == NPCType<BalvathBouncer>())
                                {
                                    string s1 = Mod.GetLocalization("Cutscene.BalvathBouncer.Victory").Value;
                                    string s2 = Mod.GetLocalization("Cutscene.BalvathBouncer.Victory2").Value;

                                    DialogueChain chain = new();
                                    chain.Add(new(Main.npc[chosenDemon], s1, Color.Orange, Color.DarkRed, BalvathBouncer.voice, .04f, 2f, 0.5f, true, bubble: ElderBalvath_Gatekeeper.Bubble))
                                         .Add(new(Main.npc[chosenDemon], s2, Color.Orange, Color.DarkRed, BalvathBouncer.voice, .04f, 2f, 0.5f, true, bubble: ElderBalvath_Gatekeeper.Bubble));
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                OldCamLock = player.Center;

                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);

                            if (chosenDemon <= -1)
                            {
                                OldCamLock = player.Center;

                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                                break;
                            }

                            AITimer++;
                            if (AITimer == 400)
                            {
                                Vector2 tollPos = NPC.Center + new Vector2(RedeGen.bastionLeftSide ? 1200 : -1200, -100);
                                // Judgement
                                if (!Main.dedServ)
                                {
                                    SoundEngine.PlaySound(CustomSounds.HeavyBell.WithPitchOffset(-1f), tollPos);
                                    SoundEngine.PlaySound(CustomSounds.Rouse.WithPitchOffset(-0.5f), tollPos);
                                    SoundEngine.PlaySound(CustomSounds.SeleneGrace.WithPitchOffset(-0.5f), tollPos);
                                }

                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 50;

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), tollPos, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 120f, 1400f);

                                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = new Color(255, 166, 161);

                                    succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), tollPos, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 200f, 1800f);

                                    succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = new Color(255, 208, 206);
                                }

                                foreach (NPC npc in Main.ActiveNPCs)
                                {
                                    if (npc.ModNPC is Balvath_DHN balvath && balvath.Hired)
                                    {
                                        npc.AddBuff(BuffType<DamnationDebuff>(), 600);
                                        EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(npc), 120);
                                    }
                                    else if (npc.ModNPC is ElderBalvath_DHN elder && elder.Hired)
                                    {
                                        npc.AddBuff(BuffType<DamnationDebuff>(), 600);
                                        EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(npc), 120);
                                    }
                                    else if (npc.ModNPC is HollowfireDemon hollowfire && hollowfire.Hired)
                                    {
                                        npc.AddBuff(BuffType<DamnationDebuff>(), 600);
                                        EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(npc), 120);
                                    }
                                    else if (npc.ModNPC is WarImp imp && imp.Hired)
                                    {
                                        npc.AddBuff(BuffType<DamnationDebuff>(), 600);
                                        EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(npc), 120);
                                    }
                                    else if (npc.ModNPC is CinderWitness cinderWitness && cinderWitness.Hired)
                                    {
                                        npc.AddBuff(BuffType<DamnationDebuff>(), 600);
                                    }
                                    else if (npc.ModNPC is BalvathBouncer && npc.ai[2] == 0)
                                    {
                                        npc.AddBuff(BuffType<DamnationDebuff>(), 600);
                                        EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(npc), 120);
                                    }
                                }
                            }

                            if (AITimer == 500)
                            {
                                // Slash
                                foreach (NPC npc in Main.ActiveNPCs)
                                {
                                    if (npc.ModNPC is Balvath_DHN balvath && balvath.Hired)
                                    {
                                        npc.ai[0] = (int)Balvath_DHN.ActionState.EymenVictim;
                                        npc.ai[1] = Main.rand.Next(-40, 0);
                                        npc.ai[2] = 1;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is ElderBalvath_DHN elder && elder.Hired)
                                    {
                                        npc.ai[0] = (int)ElderBalvath_DHN.ActionState.EymenVictim;
                                        npc.ai[1] = Main.rand.Next(-40, 0);
                                        npc.ai[2] = 1;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is HollowfireDemon hollowfire && hollowfire.Hired)
                                    {
                                        npc.ai[0] = (int)HollowfireDemon.ActionState.EymenVictim;
                                        npc.ai[1] = Main.rand.Next(-40, 0);
                                        npc.ai[2] = 1;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is WarImp imp && imp.Hired)
                                    {
                                        npc.ai[0] = (int)WarImp.ActionState.EymenVictim;
                                        npc.ai[1] = Main.rand.Next(-40, 0);
                                        npc.ai[2] = 1;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is CinderWitness cinderWitness && cinderWitness.Hired)
                                    {
                                        npc.ai[0] = (int)WarImp.ActionState.EymenVictim;
                                        npc.ai[1] = Main.rand.Next(-40, 0);
                                        npc.ai[2] = 1;
                                        npc.netUpdate = true;
                                    }
                                    else if (npc.ModNPC is BalvathBouncer && npc.ai[2] == 0)
                                    {
                                        npc.ai[0] = (int)BalvathBouncer.ActionState.EymenVictim;
                                        npc.ai[1] = -50;
                                        npc.localAI[0] = 1;
                                        npc.netUpdate = true;
                                    }
                                }
                            }
                            if (AITimer >= 600)
                            {
                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossEymen");
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossEymen")] = 1f;
                                }

                                CamLock = NPC.Center;

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(-1f), NPC.position);

                                Vector2 nozaPos = NPC.Center + new Vector2(RedeGen.bastionLeftSide ? 1200 : -1200, -420);
                                nozaID = Shoot(nozaPos, ProjectileType<Eymen_IntroNoza>(), 0, new Vector2(RedeGen.bastionLeftSide ? -14 : 14, 2));

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            AITimer++;
                            if (AITimer >= 10)
                            {
                                if (nozaID >= 0 && Main.projectile[nozaID].type == ProjectileType<Eymen_IntroNoza>())
                                {
                                    if (AITimer <= 120)
                                    {
                                        CamLock.X = MathHelper.Lerp(NPC.Center.X, Main.projectile[nozaID].Center.X, EaseFunction.EaseCubicOut.Ease((AITimer - 10) / 120f));
                                        CamLock.Y = MathHelper.Lerp(NPC.Center.Y, Main.projectile[nozaID].Center.Y, EaseFunction.EaseCubicOut.Ease((AITimer - 10) / 120f));

                                        player.RedemptionScreen().customZoom = MathHelper.Lerp(1f, 2f, EaseFunction.EaseCubicOut.Ease((AITimer - 10) / 120f));
                                    }
                                    else
                                    {
                                        CamLock.X = MathHelper.Lerp(NPC.Center.X, Main.projectile[nozaID].Center.X, EaseFunction.EaseCubicOut.Ease(1));
                                        CamLock.Y = MathHelper.Lerp(NPC.Center.Y, Main.projectile[nozaID].Center.Y, EaseFunction.EaseCubicOut.Ease(1));

                                        player.RedemptionScreen().customZoom = MathHelper.Lerp(1f, 2f, EaseFunction.EaseCubicOut.Ease(1));
                                    }
                                    if (Main.projectile[nozaID].ai[0] == 3)
                                    {
                                        OldCamLock = CamLock;
                                        AITimer = 0;
                                        TimerRand = 4;
                                        NPC.netUpdate = true;
                                    }
                                }
                                else
                                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1f, 2f, EaseFunction.EaseCubicOut.Ease(1));
                            }

                            player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, CamLock, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);

                            if (nozaID == -1 || (nozaID >= 0 && !Main.projectile[nozaID].active))
                            {
                                player.direction = RedeGen.bastionLeftSide ? 1 : -1;

                                OldCamLock = CamLock;
                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 4:
                            player.direction = RedeGen.bastionLeftSide ? -1 : 1;

                            AITimer++;
                            if (AITimer <= 240)
                            {
                                CamLock.X = MathHelper.Lerp(OldCamLock.X, player.Center.X, EaseFunction.EaseQuadInOut.Ease(AITimer / 240f));
                                CamLock.Y = MathHelper.Lerp(OldCamLock.Y, player.Center.Y, EaseFunction.EaseQuadInOut.Ease(AITimer / 240f));

                                player.RedemptionScreen().customZoom = MathHelper.Lerp(2f, 1.8f, EaseFunction.EaseQuadInOut.Ease(AITimer / 240f));
                            }
                            else
                            {
                                CamLock.X = MathHelper.Lerp(OldCamLock.X, player.Center.X, EaseFunction.EaseQuadInOut.Ease(1));
                                CamLock.Y = MathHelper.Lerp(OldCamLock.Y, player.Center.Y, EaseFunction.EaseQuadInOut.Ease(1));

                                player.RedemptionScreen().customZoom = MathHelper.Lerp(2f, 1.8f, EaseFunction.EaseQuadInOut.Ease(1));
                            }

                            player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, CamLock, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);

                            if (nozaID == -1 || (nozaID >= 0 && !Main.projectile[nozaID].active))
                            {
                                player.direction = RedeGen.bastionLeftSide ? 1 : -1;

                                OldCamLock = CamLock;
                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 5:
                            NPC.noGravity = false;

                            NPC.LookAtEntity(player);
                            AITimer++;
                            if (AITimer <= 360)
                            {
                                CamLock.X = MathHelper.Lerp(OldCamLock.X, RedeHelper.CenterPoint(player.Center, NPC.Center).X, EaseFunction.EaseQuadInOut.Ease(AITimer / 360f));
                                CamLock.Y = MathHelper.Lerp(OldCamLock.Y, RedeHelper.CenterPoint(player.Center, NPC.Center).Y, EaseFunction.EaseQuadInOut.Ease(AITimer / 360f));

                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1.8f, 1.2f, EaseFunction.EaseQuadInOut.Ease(AITimer / 360f));
                            }
                            else
                            {
                                if (AITimer >= 2000)
                                {
                                    if (AITimer >= 6000)
                                    {
                                        CamLock.X = MathHelper.Lerp(OldCamLock.X, NPC.Center.X, EaseFunction.EaseQuadInOut.Ease(1));
                                        CamLock.Y = MathHelper.Lerp(OldCamLock.Y, NPC.Center.Y, EaseFunction.EaseQuadInOut.Ease(1));

                                        if (AITimer <= 6030)
                                        {
                                            float ease = EaseFunction.EaseQuadOut.Ease((AITimer - 6000) / 30f);
                                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1.5f, 2f, ease);
                                        }
                                        else
                                        {
                                            if (aniType == INTRO_POSE)
                                                WingOpacity = 1;
                                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1.5f, 2f, EaseFunction.EaseQuadOut.Ease(1));
                                        }
                                    }
                                    else
                                    {
                                        if (AITimer <= 2200)
                                        {
                                            float ease = EaseFunction.EaseQuadInOut.Ease((AITimer - 2000) / 200f);

                                            CamLock.X = MathHelper.Lerp(OldCamLock.X, NPC.Center.X, ease);
                                            CamLock.Y = MathHelper.Lerp(OldCamLock.Y, NPC.Center.Y, ease);

                                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1.2f, 1.5f, ease);
                                        }
                                        else
                                        {
                                            CamLock.X = MathHelper.Lerp(OldCamLock.X, NPC.Center.X, EaseFunction.EaseQuadInOut.Ease(1));
                                            CamLock.Y = MathHelper.Lerp(OldCamLock.Y, NPC.Center.Y, EaseFunction.EaseQuadInOut.Ease(1));

                                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1.2f, 1.5f, EaseFunction.EaseQuadInOut.Ease(1));
                                        }
                                    }
                                }
                                else
                                {
                                    CamLock.X = MathHelper.Lerp(OldCamLock.X, RedeHelper.CenterPoint(player.Center, NPC.Center).X, EaseFunction.EaseQuadInOut.Ease(1));
                                    CamLock.Y = MathHelper.Lerp(OldCamLock.Y, RedeHelper.CenterPoint(player.Center, NPC.Center).Y, EaseFunction.EaseQuadInOut.Ease(1));

                                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1.8f, 1.2f, EaseFunction.EaseQuadInOut.Ease(1));
                                }
                            }

                            player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, CamLock, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);

                            if (AITimer == 1)
                            {
                                if (!Main.dedServ)
                                {
                                    SoundEngine.PlaySound(CustomSounds.SeleneGrace.WithPitchOffset(-0.5f), NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.Rouse, NPC.position);
                                }

                                Vector2 pos = new(BastionArea.GetBastionCenter() + (-120 * (RedeGen.bastionLeftSide ? -1 : 1) * 16), (RedeGen.BastionPoint.Y + 58) * 16);
                                NPC.position = pos;
                            }
                            if (AITimer == 160)
                            {
                                TeleportVisuals();
                            }


                            if (AITimer == 160)
                            {
                                SwapAnimation(INTRO);

                                string s1 = Mod.GetLocalization("Cutscene.Eymen.0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.Eymen.1").Value;
                                string s3 = Mod.GetLocalization("Cutscene.Eymen.2").Value;
                                string s4 = Mod.GetLocalization("Cutscene.Eymen.3").Value;
                                string s5 = Mod.GetLocalization("Cutscene.Eymen.4").Value;
                                string s6 = Mod.GetLocalization("Cutscene.Eymen.5").Value;
                                string s7 = Mod.GetLocalization("Cutscene.Eymen.6").Value;

                                chain.Add(new(NPC, s1, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.White, Color.DarkSlateBlue, voice, .04f, 2.5f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s7, Color.White, Color.DarkSlateBlue, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }

                            if (AITimer >= 160)
                            {
                                NPC.alpha = 0;
                                NPC.ShowNameOnHover = true;
                                NPC.BossBar = GetInstance<EymenHealthBar>();
                            }

                            if (AITimer < 4000 && NPC.frame.Y == 6)
                                NPC.frameCounter = 0;

                            if (AITimer >= 50000)
                            {
                                OldCamLock = CamLock;
                                AITimer = 0;
                                TimerRand = 6;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 6:
                            NPC.ShowNameOnHover = true;

                            AITimer++;
                            if (AITimer <= 60)
                            {
                                CamLock.X = MathHelper.Lerp(OldCamLock.X, player.Center.X, EaseFunction.EaseQuadOut.Ease(AITimer / 60f));
                                CamLock.Y = MathHelper.Lerp(OldCamLock.Y, player.Center.Y, EaseFunction.EaseQuadOut.Ease(AITimer / 60f));

                                player.RedemptionScreen().customZoom = MathHelper.Lerp(2f, 1f, EaseFunction.EaseQuadOut.Ease(AITimer / 60f));
                            }

                            if (AITimer >= 80)
                            {
                                if (RedeQuest.nozaVar < 9)
                                {
                                    RedeQuest.nozaVar = 9;
                                    RedeQuest.SyncData();
                                }

                                NPC.ShowNameOnHover = true;

                                SwapAnimation(0);
                                NPC.dontTakeDamage = false;

                                AITimer = 80;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                #endregion

                case ActionState.Idle:
                    NPC.LookAtEntity(attacker);
                    AfterimageOpacity -= 0.1f;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    NPC.noGravity = false;

                    int idleTime = 80;
                    if (NPC.life <= NPC.lifeMax / 2)
                        idleTime -= 10;
                    if (NPC.life <= NPC.lifeMax / 3)
                        idleTime -= 10;
                    if (NPC.life <= NPC.lifeMax / 4)
                        idleTime -= 10;

                    if (NPC.velocity.Y == 0 && (AITimer == idleTime / 4))
                    {
                        if (Main.rand.NextBool(3) || PhaseTwo || NPC.DistanceSQ(attacker.Center) <= 300 * 300)
                            AITimer += 20;
                        else
                        {
                            float y = BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16;
                            AfterimageOpacity = 1;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(SoundID.Item1, NPC.position);
                            for (int l = 0; l < 20; l++)
                            {
                                int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke);
                                Main.dust[dust].velocity *= 0.2f;
                                Main.dust[dust].noGravity = true;
                            }
                            StompEffect(-6 * NPC.spriteDirection);
                            NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(attacker.Center.X, y), .3f, 10, 60, 20);
                            AITimer += 30;
                        }
                    }

                    if (AITimer++ >= idleTime)
                    {
                        AITimer = 0;
                        TimerRand = 0;

                        if (!PhaseTwo && NPC.life <= (int)(NPC.lifeMax * .66f))
                        {
                            AIState = ActionState.Phase2Transition;
                        }
                        else
                            AttackChoice();

                        NPC.netUpdate = true;
                    }
                    break;

                #region Attacks
                case ActionState.Charge:
                    NPC.Redemption().ignoreNewTargeting = true;

                    float speed = 35;

                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            if (NPC.velocity.Y == 0 && CheckBackstepGround())
                            {
                                StompEffect(5 * NPC.spriteDirection);
                                NPC.velocity -= new Vector2(5 * NPC.spriteDirection, 2);
                            }
                            TimerRand = 1;
                            AfterimageOpacity = .5f;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 120 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Prepare Charge
                        case 2:
                            NPC.LookAtEntity(attacker);
                            NewLegFrame = 7;

                            if (AITimer++ == 0)
                            {
                                SwapWingAnimation(WING_DASH);
                            }
                            if (AITimer > 15)
                            {
                                AfterimageOpacity = 2f;

                                NPC.noGravity = true;
                                NPC.noTileCollide = true;
                                NPC.velocity = NPC.DirectionTo(attacker.Center) * speed;
                                NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Charging
                        case 3:
                            NewArmsRotation[1] = 0.4f * NPC.spriteDirection;

                            RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                            bool pastAttacker = (NPC.Center.X > attacker.Center.X && NPC.spriteDirection == 1) || (NPC.Center.X < attacker.Center.X && NPC.spriteDirection == -1);
                            pastAttacker |= AITimer > 60 && (NPC.Center + (NPC.velocity * 10)).DistanceSQ(attacker.Center) > 1000 * 1000;
                            if (AITimer++ >= 180 || pastAttacker || (NPC.Center + (NPC.velocity * 5)).DistanceSQ(attacker.Center) < 150 * 150)
                            {
                                SoundEngine.PlaySound(CustomSounds.QuickBlade, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item71, NPC.position);

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Slash
                        case 4:
                            NewArmsFrame[1] = 4;
                            float targetAngle = MathHelper.Pi + MathHelper.PiOver4 + .3f;
                            if (AITimer++ <= 30)
                            {
                                if (AITimer < 20)
                                    SlashHitboxID = 1;
                                if (AITimer < 10)
                                    SlashHitboxID = 2;

                                NewArmsRotation[1] = MathHelper.Lerp(0.4f, targetAngle, EaseFunction.EaseCircularOut.Ease(AITimer / 30f)) * -NPC.spriteDirection;
                            }
                            else
                                NewArmsRotation[1] = targetAngle * -NPC.spriteDirection;

                            NPC.velocity *= .96f;

                            if (AITimer >= 30)
                            {
                                NPC.LookAtEntity(attacker);

                                AITimer = 0;

                                int repeatCount = 2;
                                if (TimerRand2++ >= repeatCount)
                                {
                                    // Finish
                                    TimerRand = 10;
                                    NPC.netUpdate = true;
                                    break;
                                }

                                if (NPC.Center.Y < attacker.Center.Y)
                                {
                                    NPC.noGravity = false;

                                    TimerRand = 5;
                                }
                                else
                                {
                                    SwapWingAnimation(WING_FLY);
                                    TimerRand = 6;
                                }
                                NPC.netUpdate = true;
                            }
                            break;
                        // Above player, fall
                        case 5:
                            NPC.LookAtEntity(attacker);
                            AfterimageOpacity -= .05f;
                            NPC.rotation = 0;
                            NPC.velocity.X *= .98f;

                            if (AITimer++ == 40 - 15)
                            {
                                SwapWingAnimation(WING_DASH);
                            }
                            if (AITimer >= 40)
                            {
                                AfterimageOpacity = 2f;

                                NPC.noGravity = true;
                                NPC.noTileCollide = true;
                                NPC.velocity = NPC.DirectionTo(attacker.Center) * speed;
                                NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Below player, wing flap
                        case 6:
                            NPC.LookAtEntity(attacker);
                            AfterimageOpacity -= .05f;
                            NPC.rotation = 0;
                            NPC.velocity.X *= .98f;
                            NPC.noGravity = false;

                            if (AITimer++ == 6 * 5)
                            {
                                NPC.velocity.Y = -17;
                            }

                            if (AITimer == 60 - 15)
                            {
                                SwapWingAnimation(WING_DASH);
                            }
                            if (AITimer >= 60)
                            {
                                AfterimageOpacity = 2f;

                                NPC.noGravity = true;
                                NPC.noTileCollide = true;
                                NPC.velocity = NPC.DirectionTo(attacker.Center) * speed;
                                NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;

                        case 10:
                            NPC.rotation = 0;
                            NPC.noTileCollide = false;
                            NPC.noGravity = false;

                            AfterimageOpacity -= 0.1f;

                            AITimer++;
                            if ((AITimer < 10 && (!NPC.Sight(attacker, -1, false, true, true) || NPC.Center.Y > attacker.Center.Y + (25 * 16))) || AITimer >= 80)
                            {
                                Vector2 pos = new(attacker.Center.X, BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16);
                                Vector2 newPos = NPC.FindGroundPlayer(25) - new Vector2(0, NPC.height);

                                bool landed = false;
                                int attempts2 = 0;
                                while (!landed && attempts2++ < 100)
                                {
                                    newPos = NPCHelper.FindGroundVector(NPC, pos, 25) - new Vector2(0, NPC.height);
                                    if (!Collision.CanHitLine(newPos - Vector2.One, 2, 2, attacker.Center - Vector2.One, 2, 2))
                                        continue;

                                    landed = true;
                                }
                                if (!landed)
                                {
                                    AITimer = 10;
                                }
                                else
                                {
                                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), false, 60);

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        NPC.position = newPos;
                                        int attempts = 0;
                                        while (attempts++ < 1000 && !Collision.SolidCollision(NPC.position, NPC.width, NPC.height + 2, true))
                                            NPC.position.Y += 2;
                                        NPC.netUpdate = true;
                                    }

                                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), true, 60);

                                    SwapAnimation(IDLE);

                                    NPC.velocity.Y *= 0;
                                }
                            }

                            if (NPC.velocity.Y == 0 || AITimer >= 180)
                            {
                                TimerRand2 = 0;
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.Block:
                    switch (TimerRand)
                    {
                        default:
                            NPC.localAI[0] = 0;
                            NPC.LookAtEntity(attacker);
                            if (!Collision.SolidCollision(NPC.position - new Vector2(0, 160), NPC.width, 160))
                            {
                                StompEffect();
                                NPC.velocity -= new Vector2((NPC.DistanceSQ(attacker.Center) > 600 * 600 ? -3 : 3) * NPC.spriteDirection, 13);
                            }
                            TimerRand = 1;
                            AfterimageOpacity = 2f;
                            SwapWingAnimation(WING_SHIELD);
                            blockSoundPitch = -1;
                            Blocking = true;
                            NPC.netUpdate = true;
                            break;
                        // Block
                        case 1:
                            NPC.LookAtEntity(attacker);
                            NewLegFrame = 0;
                            NewArmsFrame[1] = 6;
                            NewArmsRotation[1] = MathHelper.Pi + (float)Math.Sin(AITimer / 20f) / 10f;
                            NewHeadFrame = 0;
                            Blocking = true;
                            ShieldGlowOpacity += 0.2f;

                            AITimer++;

                            if (NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;
                                if (AITimer % 60 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    TeleGlow = true;
                                    TeleGlowTimer = 0;
                                    for (int i = 0; i < Main.rand.Next(4, 7); i++)
                                        Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), SoundID.Item101, 0, 1);
                                }
                            }
                            else
                            {
                                if (NPC.velocity.Y > 5)
                                {
                                    NPC.noGravity = true;
                                }
                                if (NPC.noGravity)
                                {
                                    NPC.velocity.Y *= 0.96f;
                                    NPC.velocity.X *= 0.98f;
                                }
                                if (AITimer % (NPC.noGravity ? 40 : 15) == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    TeleGlow = true;
                                    TeleGlowTimer = 0;

                                    NPC.localAI[0] += MathHelper.PiOver4;
                                    int rand = Main.rand.Next(2, 5);
                                    for (int i = 0; i < rand; i++)
                                    {
                                        Vector2 v = RedeHelper.PolarVector(Main.rand.NextFloat(-9, -5), NPC.localAI[0] + Main.rand.NextFloat(-0.3f, 0.3f));
                                        Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage, v, SoundID.Item101, 0, 1);
                                    }
                                    if (NPC.noGravity)
                                    {
                                        rand = Main.rand.Next(4, 7);
                                        for (int i = 0; i < rand; i++)
                                        {
                                            Vector2 v = RedeHelper.PolarVector(Main.rand.NextFloat(-11, -7), NPC.localAI[0] + Main.rand.NextFloat(-0.3f, 0.3f));
                                            Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage, v, SoundID.Item101, 0, 1);
                                        }
                                    }
                                }
                            }

                            if (AITimer > 300)
                            {
                                NPC.noGravity = false;
                                SwapWingAnimation(WING_SHIELD_END, true);

                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NewLegFrame = 0;
                            NewArmsFrame[1] = 6;
                            NewArmsRotation[1] = MathHelper.Pi + (float)Math.Sin(AITimer / 20f) / 10f;

                            // Feather Storm if damage taken is above:
                            if (TimerRand2 >= 500)
                            {
                                SoundEngine.PlaySound(CustomSounds.MagicReady, NPC.position);

                                Blocking = false;
                                NPC.LookAtEntity(attacker);
                                if (!Collision.SolidCollision(NPC.position - new Vector2(0, 160), NPC.width, 160) && attacker.Top.Y < NPC.Bottom.Y)
                                {
                                    StompEffect();
                                    NPC.velocity -= new Vector2((NPC.DistanceSQ(attacker.Center) > 600 * 600 ? -3 : 3) * NPC.spriteDirection, 13);
                                }
                                AfterimageOpacity = 2f;
                                FlippedWing = true;
                                SwapWingAnimation(WING_FLY);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                                break;
                            }

                            // End
                            if (AITimer++ >= 10)
                            {
                                blockSoundPitch = -1;
                                FlippedWing = false;
                                Blocking = false;

                                TimerRand2 = 0;
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Feather Storm
                        case 3:
                            if (NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;
                            }

                            if (AITimer++ == 30)
                            {
                                NPC.velocity.Y -= 2;
                                NPC.velocity.X -= 5 * NPC.spriteDirection;

                                // Shoot Projectiles
                                for (int i = 0; i < 30; i++)
                                {
                                    Vector2 dustPos = new(0 * NPC.spriteDirection, 20);
                                    Dust.NewDust(NPC.Center - dustPos - new Vector2(48, 27), 96, 54, DustType<Eymen_FeatherDust>(), 25 * NPC.spriteDirection, 0, Scale: Main.rand.NextFloat(0.5f, 1f));
                                }
                                int amt = (int)TimerRand2 / 200;
                                amt = Math.Clamp(amt, 5, 30);
                                for (int i = 0; i < amt; i++)
                                {
                                    Shoot(NPC.Center + new Vector2(80 * NPC.spriteDirection, 0), ProjectileType<Eymen_Feather_Proj>(), NPC.damage, RedeHelper.PolarVector(Main.rand.Next(4, 21) * NPC.spriteDirection, Main.rand.NextFloat(-0.4f, 0.4f)));
                                }

                                WindConeOpacity = 1f;
                            }

                            // End
                            if (AITimer >= 80)
                            {
                                blockSoundPitch = -1;
                                FlippedWing = false;
                                Blocking = false;

                                TimerRand2 = 0;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.SplittingBlades:
                    NPC.Redemption().ignoreNewTargeting = true;

                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            if (NPC.velocity.Y == 0 && CheckBackstepGround())
                            {
                                StompEffect(5 * NPC.spriteDirection);
                                NPC.velocity -= new Vector2(5 * NPC.spriteDirection, 2);
                            }
                            TimerRand = 1;
                            AfterimageOpacity = .5f;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 120 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Prepare Charge
                        case 2:
                            NPC.LookAtEntity(attacker);
                            NewBackHandFront = true;
                            NewLegFrame = 7;
                            NewArmsFrame[1] = 0;
                            NewArmsFrame[0] = 2;
                            NewArmsRotation[1] = 0.4f * NPC.spriteDirection;

                            if (AITimer++ > 30)
                            {
                                StompEffect();
                                AfterimageOpacity = 2f;

                                NPC.noTileCollide = true;
                                NPC.velocity = RedeHelper.GetArcVel(NPC, attacker.Center, 0.3f, 50, null, 20) * 2;
                                NPC.rotation = 0;

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Charging
                        case 3:
                            NewArmsRotation[1] = 0.4f * NPC.spriteDirection;

                            if (NPC.velocity.Length() > 15)
                                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                            bool pastAttacker = (NPC.Center.X > attacker.Center.X && NPC.spriteDirection == 1) || (NPC.Center.X < attacker.Center.X && NPC.spriteDirection == -1);
                            pastAttacker |= AITimer > 60 && (NPC.Center + (NPC.velocity * 10)).DistanceSQ(attacker.Center) > 1000 * 1000;
                            pastAttacker |= NPC.velocity.Y > 2 && NPC.Center.Y > attacker.Center.Y;
                            if (AITimer++ >= 180 || pastAttacker || (NPC.Center + (NPC.velocity * 5)).DistanceSQ(attacker.Center) < 150 * 150)
                            {
                                NPC.noGravity = true;
                                NPC.velocity *= 0.5f;

                                SoundEngine.PlaySound(CustomSounds.Slice5.WithPitchOffset(.4f), NPC.position);
                                SoundEngine.PlaySound(SoundID.Item71, NPC.position);

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Slash
                        case 4:
                            AfterimageOpacity = 2f;
                            NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);
                            NewArmsFrame[1] = 4;
                            float targetAngle = MathHelper.Pi + MathHelper.PiOver4 + .3f;
                            if (TimerRand2 % 2 == 1)
                                targetAngle = MathHelper.Pi - MathHelper.PiOver4 - .3f;

                            if (AITimer++ <= 5)
                            {
                                if (AITimer == 1)
                                {
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 3;

                                    Vector2 randVel = Vector2.One.RotatedByRandom(MathHelper.TwoPi);
                                    Vector2 drawPos = attacker.Center + RedeHelper.PolarVector(200, randVel.ToRotation() + MathHelper.PiOver2);
                                    RedeParticleManager.CreateSlashParticle(drawPos, randVel * 800, 3f, new(120, 150, 250, 255), 8);
                                    RedeDraw.SpawnExplosion(drawPos, new Color(120, 150, 250) * .3f, 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());
                                }

                                if (TimerRand2 % 2 == 1)
                                    NewArmsRotation[1] = MathHelper.Lerp(MathHelper.Pi + MathHelper.PiOver4 + .3f, targetAngle, EaseFunction.EaseCircularOut.Ease(AITimer / 20f)) * -NPC.spriteDirection;
                                else
                                    NewArmsRotation[1] = MathHelper.Lerp(0.4f, targetAngle, EaseFunction.EaseCircularOut.Ease(AITimer / 20f)) * -NPC.spriteDirection;
                            }
                            else
                                NewArmsRotation[1] = targetAngle * -NPC.spriteDirection;

                            NPC.velocity *= .85f;

                            if (AITimer >= 5)
                            {
                                NPC.LookAtEntity(attacker);

                                AITimer = 0;

                                int repeatCount = PhaseTwo ? 6 : 4;
                                if (TimerRand2++ >= repeatCount)
                                {
                                    // Finish
                                    SoundEngine.PlaySound(CustomSounds.Rouse);

                                    NPC.velocity *= 0.2f;
                                    NPC.rotation = 0;
                                    TimerRand = 5;
                                    NPC.netUpdate = true;
                                    break;
                                }

                                RedeDraw.SpawnExplosion(NPC.Center, new Color(120, 150, 250), shakeAmount: 0, noDust: true, scale: 1, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());

                                SoundEngine.PlaySound(CustomSounds.Slice5.WithPitchOffset(.4f), NPC.position);
                                SoundEngine.PlaySound(SoundID.Item71, NPC.position);

                                NPC.velocity = RedeHelper.PolarVector(Main.rand.Next(90, 141), (attacker.Center - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.4f, 0.4f));
                                NPC.netUpdate = true;
                            }
                            break;
                        // Splitting Slashes Happening
                        case 5:
                            NPC.noGravity = true;
                            NPC.dontTakeDamage = true;
                            NPC.velocity *= 0.96f;
                            NPC.alpha += 50;
                            if (NPC.alpha > 255)
                                NPC.alpha = 255;

                            if (AITimer <= 40)
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.2f, EaseFunction.EaseCircularOut.Ease(AITimer / 40f));
                            else
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.2f, EaseFunction.EaseCircularOut.Ease(1f));

                            if (Main.netMode != NetmodeID.Server)
                            {
                                VignettePlayer vignettePlayer = Main.LocalPlayer.GetModPlayer<VignettePlayer>();
                                vignettePlayer.SetVignette(0f, 600, 1f, Color.Black, player.Center);
                            }

                            int repeatCount2 = 5;
                            if (PhaseTwo)
                                repeatCount2 += 2;

                            int slashSpeed = 30;
                            if (NPC.life < NPC.lifeMax / 4)
                                slashSpeed -= 5;
                            if (Main.getGoodWorld)
                                slashSpeed -= 10;
                            if (AITimer++ % slashSpeed == 0 && AITimer <= slashSpeed * repeatCount2)
                            {
                                Shoot(attacker.Center, ProjectileType<Eymen_SplittingSlash_Proj>(), (int)(NPC.damage * 1.25f), Vector2.Zero);
                            }

                            if (AITimer >= (slashSpeed * repeatCount2) + 80)
                            {
                                NPC.dontTakeDamage = false;
                                NPC.rotation = 0;
                                AITimer = 0;
                                TimerRand = 10;
                                NPC.netUpdate = true;
                                break;
                            }
                            break;

                        // Finish
                        case 10:
                            if (AITimer++ <= 10)
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1.2f, 1, EaseFunction.EaseCircularOut.Ease(AITimer / 10f));

                            NPC.rotation = 0;
                            NPC.noTileCollide = false;
                            NPC.noGravity = false;
                            NPC.dontTakeDamage = false;
                            NPC.velocity.X *= 0.9f;

                            AfterimageOpacity -= 0.1f;

                            if (AITimer < 10)
                            {
                                Vector2 pos = new(attacker.Center.X, BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16);
                                Vector2 newPos = NPC.FindGroundPlayer(25) - new Vector2(0, NPC.height);

                                bool landed = false;
                                int attempts2 = 0;
                                while (!landed && attempts2++ < 100)
                                {
                                    newPos = NPCHelper.FindGroundVector(NPC, pos, 25) - new Vector2(0, NPC.height);
                                    if (!Collision.CanHitLine(newPos - Vector2.One, 2, 2, attacker.Center - Vector2.One, 2, 2))
                                        continue;

                                    landed = true;
                                }
                                if (!landed)
                                {
                                    AITimer = 10;
                                }
                                else
                                {
                                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), false, 60);

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        NPC.position = newPos;
                                        int attempts = 0;
                                        while (attempts++ < 1000 && !Collision.SolidCollision(NPC.position, NPC.width, NPC.height + 2, true))
                                            NPC.position.Y += 2;
                                        NPC.netUpdate = true;
                                    }

                                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), true, 60);

                                    SwapAnimation(IDLE);

                                    NPC.velocity.Y *= 0;
                                }
                            }

                            if (NPC.velocity.Y == 0 || AITimer >= 180)
                            {
                                NPC.alpha = 0;
                                TimerRand2 = 0;
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.GrabSlam:
                    NPC.Redemption().ignoreNewTargeting = true;

                    speed = 35;

                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            if (NPC.velocity.Y == 0 && CheckBackstepGround())
                            {
                                StompEffect(5 * NPC.spriteDirection);
                                NPC.velocity -= new Vector2(5 * NPC.spriteDirection, 2);
                            }
                            TimerRand = 1;
                            AfterimageOpacity = .5f;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 120 || NPC.velocity.Y == 0)
                            {
                                SwapWingAnimation(WING_FLY);

                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Wing Flap to Dash
                        case 2:
                            NPC.LookAtEntity(player);
                            if (AITimer < 6 * 5)
                                NewLegFrame = 7;

                            if (AITimer++ == 6 * 5)
                            {
                                NPC.velocity.Y = -17;
                            }

                            if (AITimer == 60 - 15)
                            {
                                SwapWingAnimation(WING_DASH);
                            }
                            if (AITimer >= 60)
                            {
                                AfterimageOpacity = 2f;

                                NPC.noGravity = true;
                                NPC.noTileCollide = true;
                                NPC.velocity = NPC.DirectionTo(player.Center + player.velocity * 15) * speed;
                                NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Charging
                        case 3:
                            NewArmsFrame[0] = 16;
                            NewArmsFrame[1] = 3;
                            NewArmsRotation[0] = 0;
                            NewArmsRotation[1] = 0;

                            RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                            if (NPC.Hitbox.Intersects(player.Hitbox))
                            {
                                lockedIn = player.whoAmI;

                                // Find Nearest Ground
                                List<Vector2> positions = [];

                                Vector2 pos = new(player.Center.X, BaseWorldGen.GetFirstTileFloor((int)player.Center.X / 16, (int)player.Center.Y / 16) * 16);
                                Vector2 newPos = player.Center;
                                int attempts = 0;
                                while (attempts++ < 200)
                                {
                                    newPos = NPCHelper.FindGroundVector(NPC, pos, 20) - new Vector2(0, NPC.height);
                                    positions.Add(newPos);
                                }
                                if (positions.Count > 0)
                                {
                                    float nearestDist = 4815162342f;
                                    Vector2 nearestPos = pos;

                                    foreach (Vector2 checkedPos in positions)
                                    {
                                        if (!(checkedPos.Distance(pos) < nearestDist))
                                            continue;
                                        if (!Collision.CanHitLine(checkedPos - Vector2.One, 2, 2, player.position, player.width, player.height))
                                            continue;

                                        nearestDist = checkedPos.Distance(pos);
                                        nearestPos = checkedPos;
                                    }
                                    targetVector = nearestPos;
                                }
                                else
                                    targetVector = pos;
                                //

                                StompEffect();
                                NPC.velocity.Y = -20;

                                TimerRand2 = NPC.position.X; // Store position.X

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                                break;
                            }

                            bool pastAttacker = (NPC.Center.X > player.Center.X && NPC.spriteDirection == 1) || (NPC.Center.X < player.Center.X && NPC.spriteDirection == -1);
                            pastAttacker |= AITimer > 60 && (NPC.Center + (NPC.velocity * 10)).DistanceSQ(player.Center) > 1000 * 1000;
                            if (AITimer++ >= 180 || pastAttacker)
                            {
                                AIState = ActionState.Charge;
                                TimerRand2 = 3;
                                AITimer = 0;
                                if (NPC.Center.Y < player.Center.Y)
                                {
                                    NPC.noGravity = false;
                                    TimerRand = 5;
                                }
                                else
                                {
                                    NPC.velocity.X *= 0.5f;
                                    SwapWingAnimation(WING_FLY);
                                    TimerRand = 6;
                                }
                                NPC.netUpdate = true;
                            }
                            break;
                        // Grabbed
                        case 4:
                            NewArmsFrame[0] = 16;
                            NewArmsFrame[1] = 3;
                            NewArmsRotation[1] = 0;
                            AfterimageOpacity = 2f;

                            NPC.velocity.X *= .5f;

                            const float RAISE_TIME = 40;
                            const float SLAM_TIME = 10;
                            if (NPC.HasPlayerTarget && NPC.Hitbox.Intersects(player.Hitbox))
                            {
                                lockedIn = player.whoAmI;
                            }
                            if (AITimer++ <= RAISE_TIME)
                            {
                                NPC.velocity.Y *= 0.96f;
                                NPC.velocity.X = TimerRand2 > targetVector.X ? -1 : 1;
                                NPC.position.X = MathHelper.Lerp(TimerRand2, targetVector.X, EaseFunction.EaseCubicInOut.Ease(AITimer / RAISE_TIME));
                                NPC.rotation = MathHelper.Lerp(-0f, -0.1f, EaseFunction.EaseCubicOut.Ease(AITimer / RAISE_TIME)) * NPC.spriteDirection;
                                NewArmsRotation[0] = MathHelper.Lerp(0, -0.4f, EaseFunction.EaseCubicInOut.Ease(AITimer / RAISE_TIME)) * NPC.spriteDirection;

                                if (AITimer == RAISE_TIME - 10)
                                    SwapWingAnimation(WING_DASH);
                            }
                            else
                            {
                                NewLegFrame = 5;
                                NewHeadFrame = 0;
                                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                                NPC.noGravity = true;
                                NPC.velocity.Y = 50;

                                if (AITimer <= RAISE_TIME + SLAM_TIME)
                                {
                                    NewArmsRotation[0] = MathHelper.Lerp(-0.4f, 0f, EaseFunction.EaseCubicOut.Ease((AITimer - RAISE_TIME) / SLAM_TIME)) * NPC.spriteDirection;
                                    NPC.rotation = MathHelper.PiOver2 * NPC.spriteDirection; //MathHelper.Lerp(-0.1f, MathHelper.PiOver2, EaseFunction.EaseCubicOut.Ease((AITimer - RAISE_TIME) / SLAM_TIME)) * NPC.spriteDirection;
                                }
                                else
                                {
                                    NewArmsRotation[0] = -0.4f * NPC.spriteDirection;
                                }
                            }

                            if (lockedIn >= 0)
                            {
                                float dist = AITimer <= RAISE_TIME ? 40 : 70;
                                
                                Main.player[lockedIn].channel = false;
                                Main.player[lockedIn].position = NPC.Center + RedeHelper.PolarVector(dist * NPC.spriteDirection, NPC.rotation + NewArmsRotation[0]) - (Main.player[lockedIn].Size / 2);
                                Main.player[lockedIn].fullRotation = NPC.rotation;
                                Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);
                                ScreenPlayer.CutsceneLock(Main.player[lockedIn], NPC.Center, ScreenPlayer.CutscenePriority.None);
                                if (Main.player[lockedIn].RedemptionScreen().interpolantTimer < 100)
                                    Main.player[lockedIn].RedemptionScreen().interpolantTimer += 2;
                            }

                            if (AITimer >= RAISE_TIME && NPC.Center.Y > targetVector.Y + 16)
                            {
                                Main.player[lockedIn].position.Y = Main.player[lockedIn].oldPosition.Y - 32;
                                Main.player[lockedIn].fullRotation = 0;

                                // VFX
                                if (!Main.dedServ)
                                {
                                    SoundEngine.PlaySound(CustomSounds.Slam1, player.position);
                                    SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.5f), player.position);
                                }
                                player.RedemptionScreen().ScreenShakeIntensity += 40;
                                PunchCameraModifier camPunch = new(player.Center, new Vector2(0f, 1 * RedeConfigClient.Instance.ShakeIntensity), 40f, 6f, 60, 1000f, "Eymen");
                                Main.instance.CameraModifiers.Add(camPunch);

                                Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(player.Hitbox);
                                ParticleOrchestraSettings particleOrchestraSettings = default;
                                particleOrchestraSettings.PositionInWorld = positionInWorld;
                                ParticleOrchestraSettings settings = particleOrchestraSettings;
                                ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings);

                                targetVector.Y += 54;
                                RedeDraw.SpawnExplosion(targetVector, new(120, 150, 250), 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare");

                                for (int i = 0; i < 40; i++)
                                {
                                    RedeParticleManager.CreateAdditiveGlowParticle(targetVector + new Vector2(Main.rand.Next(-400, 401), 0), -NPC.velocity + new Vector2(Main.rand.NextFloat(-8, 8), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), new Color(120, 150, 250), 20, Main.rand.NextFloat(.75f, 0.9f));
                                    RedeParticleManager.CreateAdditiveGlowParticle(targetVector + new Vector2(Main.rand.Next(-400, 401), 0), -NPC.velocity + new Vector2(Main.rand.NextFloat(-8, 8), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.LightYellow, 40, Main.rand.NextFloat(.75f, 0.9f));
                                }

                                if (Main.netMode != NetmodeID.Server)
                                {
                                    for (int g = 0; g < 10; g++)
                                    {
                                        int goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), targetVector, default, Main.rand.Next(61, 64));
                                        Main.gore[goreIndex].scale = 2f;
                                        Main.gore[goreIndex].velocity.X *= 6f;
                                        Main.gore[goreIndex].velocity.Y *= .1f;
                                        goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), targetVector, default, Main.rand.Next(61, 64));
                                        Main.gore[goreIndex].scale = 1.5f;
                                        Main.gore[goreIndex].velocity.X *= 7f;
                                        Main.gore[goreIndex].velocity.Y *= .1f;
                                        goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), targetVector, default, Main.rand.Next(61, 64));
                                        Main.gore[goreIndex].velocity.X *= 8f;
                                        Main.gore[goreIndex].velocity.Y *= .1f;
                                    }
                                }
                                //

                                if (PhaseTwo)
                                    Shoot(NPC.Center, ProjectileType<Eymen_SpearSpawner>(), NPC.damage, Vector2.Zero);

                                BaseAI.DamagePlayer(player, (int)(NPC.damage * 1.25f), 7, NPC);

                                AfterimageOpacity = 2f;

                                AITimer = 0;
                                TimerRand2 = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 5:
                            RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                            NewLegFrame = 5;
                            NewHeadFrame = 0;

                            NPC.velocity.Y = 50;

                            if (AITimer++ >= 60 || NPC.Center.Y > (Main.maxTilesY - 20) * 16)
                            {
                                AITimer = 0;
                                TimerRand = 10;
                                NPC.netUpdate = true;
                            }
                            break;

                        // Finish
                        case 10:

                            NPC.rotation = 0;
                            NPC.noTileCollide = false;
                            NPC.noGravity = false;
                            NPC.dontTakeDamage = false;
                            NPC.velocity.X *= 0.9f;

                            AfterimageOpacity -= 0.1f;

                            if (AITimer < 10)
                            {
                                Vector2 pos = new(attacker.Center.X, BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16);
                                Vector2 newPos = NPC.FindGroundPlayer(25) - new Vector2(0, NPC.height);

                                bool landed = false;
                                int attempts2 = 0;
                                while (!landed && attempts2++ < 100)
                                {
                                    newPos = NPCHelper.FindGroundVector(NPC, pos, 25) - new Vector2(0, NPC.height);
                                    if (!Collision.CanHitLine(newPos - Vector2.One, 2, 2, attacker.Center - Vector2.One, 2, 2))
                                        continue;

                                    landed = true;
                                }
                                if (!landed)
                                {
                                    AITimer = 10;
                                }
                                else
                                {
                                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), false, 60);

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        NPC.position = newPos;
                                        int attempts = 0;
                                        while (attempts++ < 1000 && !Collision.SolidCollision(NPC.position, NPC.width, NPC.height + 2, true))
                                            NPC.position.Y += 2;
                                        NPC.netUpdate = true;
                                    }

                                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), true, 60);

                                    SwapAnimation(IDLE);

                                    NPC.velocity.Y *= 0;
                                }
                            }

                            if (NPC.velocity.Y == 0 || AITimer >= 180)
                            {
                                NPC.alpha = 0;
                                TimerRand2 = 0;
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.HolySpearsSweep:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            AITimer = 0;
                            if (MiscHelper.CheckConicalCollision(NPC.Center, 2000, MathHelper.PiOver2, MathHelper.PiOver4, attacker.Hitbox))
                            {
                                StompEffect(10 * NPC.spriteDirection);
                                NPC.velocity -= new Vector2(15 * NPC.spriteDirection, 3);
                                TimerRand = 1;
                            }
                            else
                                TimerRand = 2;

                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 120 || NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X = 0;
                            NPC.LookAtEntity(attacker);
                            NewBackHandFront = true;
                            NewHeadFrame = 2;
                            NewLegFrame = 0;
                            NewArmsFrame[0] = 4;
                            NewArmsFrame[1] = 0;

                            if (AITimer++ % 5 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Item4.WithPitchOffset(AITimer / 40f).WithVolumeScale(AITimer / 40f), NPC.position);
                                Glint(new Vector2(7, -6), 1, 1 + (AITimer / 20f));
                            }

                            if (AITimer >= 40)
                            {
                                SoundEngine.PlaySound(CustomSounds.Rouse, NPC.position);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:

                            AITimer++;

                            float armRot = MathHelper.Lerp(MathHelper.PiOver4, -MathHelper.PiOver4, AITimer / 40f) * NPC.spriteDirection;

                            NewHeadFrame = 0;
                            NewLegFrame = 1;
                            NewArmsFrame[0] = 16;
                            NewArmsFrame[1] = 0;
                            NewArmsRotation[0] = armRot;

                            if (AITimer % 5 == 0)
                            {
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
                                Vector2 vel = RedeHelper.PolarVector(.1f * NPC.spriteDirection, armRot);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Proj>(), NPC.damage, vel, SoundID.Item125, 900);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Tele>(), 0, vel);
                            }

                            if (AITimer > 40)
                            {
                                AIState = ActionState.Idle;
                                AITimer = 0;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.JudgementScales:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.None, 2400, 2400, 0);

                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X = 0;
                            NPC.LookAtEntity(attacker);
                            NewBackHandFront = true;
                            ShowScales = true;
                            NewHeadFrame = 0;
                            NewLegFrame = 1;
                            NewArmsFrame[0] = 12;
                            NewArmsFrame[1] = 0;
                            NewArmsRotation[0] = -0.3f * NPC.spriteDirection;

                            const float START_DURATION = 40f;
                            const float TIP_DURATION = 60f;
                            if (AITimer++ <= START_DURATION)
                            {
                                ScalesRotation = 0;
                                ScalesGoodLightScale = MathHelper.Lerp(0, 1, AITimer / START_DURATION);
                                ScalesBadLightScale = MathHelper.Lerp(0, 1, AITimer / START_DURATION);
                            }
                            else
                            {
                                float GalignmentScale = MathHelper.Lerp(1f, 2f, RedeWorld.Alignment / 10f);
                                float BalignmentScale = MathHelper.Lerp(1f, 2f, -RedeWorld.Alignment / 10f);
                                GalignmentScale = MathHelper.Clamp(GalignmentScale, .2f, 2);
                                BalignmentScale = MathHelper.Clamp(BalignmentScale, .2f, 2);

                                float tipDir = RedeWorld.Alignment >= 0 ? 0.5f : -0.5f;
                                if (AITimer <= START_DURATION + TIP_DURATION)
                                {
                                    ScalesRotation = MathHelper.Lerp(0, tipDir, EaseFunction.EaseCubicIn.Ease((AITimer - START_DURATION) / TIP_DURATION));
                                    ScalesGoodLightScale = MathHelper.Lerp(1, GalignmentScale, (AITimer - START_DURATION) / TIP_DURATION);
                                    ScalesBadLightScale = MathHelper.Lerp(1, BalignmentScale, (AITimer - START_DURATION) / TIP_DURATION);
                                }
                                else
                                {
                                    ScalesRotation = MathHelper.Lerp(0, tipDir, EaseFunction.EaseCubicIn.Ease(1));
                                    ScalesGoodLightScale = GalignmentScale;
                                    ScalesBadLightScale = BalignmentScale;
                                }
                            }
                            if (AITimer == START_DURATION + TIP_DURATION)
                            {
                                if (!Main.dedServ)
                                {
                                    if (RedeWorld.Alignment >= 0)
                                        SoundEngine.PlaySound(CustomSounds.HeavyBell.WithPitchOffset(-.5f), NPC.position);
                                    else
                                        SoundEngine.PlaySound(CustomSounds.HeavyBell.WithPitchOffset(-1f), NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.Rouse.WithPitchOffset(-0.5f), NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.SeleneGrace.WithPitchOffset(-0.5f), NPC.position);
                                }

                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 50;

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 80f, 1400f);

                                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = RedeWorld.Alignment >= 0 ? new Color(163, 255, 255) : new Color(255, 166, 161);

                                    succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 120f, 1800f);

                                    succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = RedeWorld.Alignment >= 0 ? new Color(206, 255, 255) : new Color(255, 208, 206);
                                }

                                if (RedeWorld.Alignment < 0 && Main.LocalPlayer.DistanceSQ(NPC.Center) < 2400 * 2400)
                                    Main.LocalPlayer.AddBuff(BuffType<DamnationDebuff>(), 600);
                            }
                            if (AITimer >= START_DURATION + TIP_DURATION + 80)
                            {
                                CopyList.Remove((int)ActionState.SplittingBlades);
                                AIState = ActionState.SplittingBlades;
                                TimerRand = 0;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.HolySpears:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            SwapWingAnimation(WING_FLY);
                            NPC.velocity.X = 0;
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        // Wing Flap
                        case 1:
                            NPC.LookAtEntity(player);
                            if (AITimer < 6 * 5)
                                NewLegFrame = 7;

                            if (AITimer++ == 6 * 5)
                            {
                                StompEffect();
                                AfterimageOpacity = 2f;

                                NPC.noTileCollide = true;
                                NPC.velocity = RedeHelper.GetArcVel(NPC, attacker.Center, 0.3f, 50, null, 40, 400);
                                NPC.velocity.X *= 2;
                                NPC.rotation = 0;
                            }

                            if (AITimer >= 60)
                            {
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NewArmsRotation[1] = 0.4f * NPC.spriteDirection;

                            if (NPC.velocity.Length() > 15)
                                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                            bool pastAttacker = (NPC.Center.X > attacker.Center.X && NPC.spriteDirection == 1) || (NPC.Center.X < attacker.Center.X && NPC.spriteDirection == -1);
                            pastAttacker |= AITimer > 60 && (NPC.Center + (NPC.velocity * 10)).DistanceSQ(attacker.Center) > 1000 * 1000;
                            pastAttacker |= NPC.velocity.Y > 1;
                            if (AITimer++ >= 180 || pastAttacker || (NPC.Center + (NPC.velocity * 5)).DistanceSQ(attacker.Center) < 300 * 300)
                            {
                                NPC.noGravity = true;
                                NPC.velocity *= 0.5f;

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            NPC.velocity *= .92f;
                            NewBackHandFront = true;
                            NewHeadFrame = 2;
                            NewLegFrame = 4;
                            NewArmsFrame[0] = 15;
                            NewArmsFrame[1] = 5;

                            if (AITimer++ < 60 && AITimer % 5 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Item4.WithPitchOffset(AITimer / 60f).WithVolumeScale(AITimer / 60f), NPC.position);
                                Glint(new Vector2(7, -6), 1, 1 + (AITimer / 30f));
                            }
                            if (AITimer == 60)
                            {
                                SoundEngine.PlaySound(CustomSounds.Rouse, NPC.position);
                            }
                            /*if (AITimer >= 60 && AITimer < 60 + 40)
                            {
                                if (AITimer % 20 == 0)
                                    SoundEngine.PlaySound(SoundID.Item71, NPC.position);

                                AfterimageOpacity = 2f;
                                NewArmsRotation[1] = Utils.AngleLerp(0.4f, MathHelper.Pi * 6, EaseFunction.EaseCubicOut.Ease((AITimer - 60) / 40f)) * -NPC.spriteDirection;
                            }*/
                            if (AITimer >= 60 && AITimer % 3 == 0 && AITimer <= 60 + 40)
                            {
                                TimerRand2 += (float)Math.PI / 15;
                                if (TimerRand2 > (float)Math.PI)
                                {
                                    TimerRand2 -= (float)Math.PI * 2;
                                }

                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
                                Vector2 vel = new Vector2(0.1f, 0).RotatedBy(TimerRand2 + Math.PI / 2);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Proj>(), NPC.damage, vel, SoundID.Item125, 900);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Tele>(), 0, vel);
                                vel = new Vector2(0.1f, 0).RotatedBy(-TimerRand2 + Math.PI / 2);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Proj>(), NPC.damage, vel, SoundID.Item125, 900);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Tele>(), 0, vel);
                                vel = new Vector2(-0.1f, 0).RotatedBy(TimerRand2 + Math.PI / 2);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Proj>(), NPC.damage, vel, SoundID.Item125, 900);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Tele>(), 0, vel);
                                vel = new Vector2(-0.1f, 0).RotatedBy(-TimerRand2 + Math.PI / 2);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Proj>(), NPC.damage, vel, SoundID.Item125, 900);
                                Shoot(NPC.Center, ProjectileType<Eymen_Spear_Tele>(), 0, vel);
                            }

                            if (AITimer > 60 + 80)
                            {
                                TimerRand2 = 0;
                                NPC.noGravity = false;
                                NPC.noTileCollide = false;

                                AIState = ActionState.Idle;
                                AITimer = 0;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.HolyPhalanx:
                    NPC.Redemption().ignoreNewTargeting = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(attacker);
                            SwapWingAnimation(WING_FLY);
                            NPC.velocity.X = 0;
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        // Wing Flap
                        case 1:
                            NPC.LookAtEntity(player);
                            if (AITimer < 6 * 5)
                                NewLegFrame = 7;

                            if (AITimer++ == 6 * 5)
                            {
                                StompEffect();
                                AfterimageOpacity = 2f;

                                NPC.noTileCollide = true;
                                NPC.velocity = RedeHelper.GetArcVel(NPC, attacker.Center, 0.3f, 50, null, 40, 400);
                                NPC.velocity.X *= 2;
                                NPC.rotation = 0;
                            }

                            if (AITimer >= 60)
                            {
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NewArmsRotation[1] = 0.4f * NPC.spriteDirection;

                            if (NPC.velocity.Length() > 15)
                                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                            bool pastAttacker = (NPC.Center.X > attacker.Center.X && NPC.spriteDirection == 1) || (NPC.Center.X < attacker.Center.X && NPC.spriteDirection == -1);
                            pastAttacker |= AITimer > 60 && (NPC.Center + (NPC.velocity * 10)).DistanceSQ(attacker.Center) > 1000 * 1000;
                            pastAttacker |= NPC.velocity.Y > 1;
                            if (AITimer++ >= 180 || pastAttacker || (NPC.Center + (NPC.velocity * 5)).DistanceSQ(attacker.Center) < 300 * 300)
                            {
                                counter = 0;
                                SoundEngine.PlaySound(CustomSounds.Rouse, NPC.position);

                                NPC.noGravity = true;
                                NPC.velocity *= 0.5f;

                                SwapWingAnimation(WING_SHIELD);
                                blockSoundPitch = -1;
                                Blocking = true;

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            NPC.velocity *= .92f;
                            NewBackHandFront = true;
                            NewHeadFrame = 2;
                            NewLegFrame = 4;
                            NewArmsFrame[0] = 15;
                            NewArmsFrame[1] = 5;
                            ShieldGlowOpacity += 0.1f;
                            Blocking = true;

                            if (AITimer++ % 7 == 0 && AITimer <= 7 * 6)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slice3, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item125, NPC.Center);
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Eymen_Phalanx_Proj>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, counter * 7, counter * 60, NPC.whoAmI);
                                    (Main.projectile[p].ModProjectile as Eymen_Phalanx_Proj).dist2 = 0.05f;
                                    p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Eymen_Phalanx_Proj>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, counter * 7, (counter * 60) + 180, NPC.whoAmI);
                                    (Main.projectile[p].ModProjectile as Eymen_Phalanx_Proj).AIState = 10;
                                    (Main.projectile[p].ModProjectile as Eymen_Phalanx_Proj).dist2 = 0.05f;
                                }
                                counter++;
                            }
                            if (AITimer == 7 * 10)
                                counter = 0;
                            if (AITimer >= 7 * 12 && AITimer % 6 == 0 && AITimer <= (7 * 12) + (6 * 8))
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slice3, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item125, NPC.Center);
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Eymen_Phalanx_Proj>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, counter * 6, counter * 45, NPC.whoAmI);
                                    (Main.projectile[p].ModProjectile as Eymen_Phalanx_Proj).speed = .7f;
                                    (Main.projectile[p].ModProjectile as Eymen_Phalanx_Proj).dist2 = 0.6f;
                                }
                                counter++;
                            }
                            int endTime = 600 - (6 * 8);
                            if (NPC.life <= NPC.lifeMax / 4)
                            {
                                endTime = 600;
                                if (AITimer == (7 * 12) + (6 * 8))
                                    counter = 0;
                                if (AITimer >= (7 * 12) + (6 * 8) && AITimer % 6 == 0 && AITimer <= (7 * 12) + (6 * 8) + (6 * 8))
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.Slice3, NPC.position);
                                    SoundEngine.PlaySound(SoundID.Item125, NPC.Center);
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Eymen_Phalanx_Proj>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, counter * 6, (counter * 45) + 180, NPC.whoAmI);
                                        (Main.projectile[p].ModProjectile as Eymen_Phalanx_Proj).AIState = 10;
                                        (Main.projectile[p].ModProjectile as Eymen_Phalanx_Proj).speed = .5f;
                                        (Main.projectile[p].ModProjectile as Eymen_Phalanx_Proj).dist2 = 0.6f;
                                    }
                                    counter++;
                                }
                            }

                            if (AITimer > endTime)
                            {
                                NPC.noGravity = false;
                                NPC.noTileCollide = false;
                                Blocking = false;
                                counter = 0;
                                AITimer = 0;

                                // Feather Storm if damage taken is above:
                                if (TimerRand2 >= 500)
                                {
                                    SoundEngine.PlaySound(CustomSounds.MagicReady, NPC.position);

                                    NPC.LookAtEntity(attacker);
                                    if (!Collision.SolidCollision(NPC.position - new Vector2(0, 160), NPC.width, 160) && attacker.Top.Y < NPC.Bottom.Y)
                                    {
                                        StompEffect();
                                        NPC.velocity -= new Vector2((NPC.DistanceSQ(attacker.Center) > 600 * 600 ? -3 : 3) * NPC.spriteDirection, 13);
                                    }
                                    AfterimageOpacity = 2f;
                                    FlippedWing = true;
                                    SwapWingAnimation(WING_FLY);

                                    AIState = ActionState.Block;
                                    AITimer = 0;
                                    TimerRand = 3;
                                    NPC.netUpdate = true;
                                    break;
                                }

                                SwapWingAnimation(WING_SHIELD_END, true);

                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                #endregion

                case ActionState.Phase2Transition:
                    speed = 35;

                    switch (TimerRand)
                    {
                        default:
                            NPC.dontTakeDamage = true;

                            NPC.LookAtEntity(attacker);
                            if (NPC.velocity.Y == 0)
                            {
                                StompEffect(5 * NPC.spriteDirection);
                                NPC.velocity -= new Vector2(5 * NPC.spriteDirection, 2);
                            }
                            TimerRand = 1;
                            AfterimageOpacity = .5f;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 120 || NPC.velocity.Y == 0)
                            {
                                SwapWingAnimation(WING_FLY);

                                NPC.velocity.X = 0;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Wing Flap to Dash
                        case 2:
                            NPC.LookAtEntity(player);
                            NewLegFrame = 7;

                            if (AITimer++ == 6 * 5)
                            {
                                NPC.velocity.Y = -17;
                            }

                            if (AITimer == 60 - 15)
                            {
                                SwapWingAnimation(WING_DASH);
                            }
                            if (AITimer >= 60)
                            {
                                AfterimageOpacity = 2f;

                                NPC.noGravity = true;
                                NPC.noTileCollide = true;
                                NPC.velocity = NPC.DirectionTo(player.Center + player.velocity * 15) * speed;
                                NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        // Charging
                        case 3:
                            NewArmsFrame[0] = 16;
                            NewArmsFrame[1] = 3;
                            NewArmsRotation[0] = 0;
                            NewArmsRotation[1] = 0;
                            NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);

                            RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                            AITimer++;
                            NPC.Move(player.Center, speed + (AITimer / 10), 0);
                            if (NPC.Hitbox.Intersects(player.Hitbox))
                            {
                                NPC.rotation = 0;

                                lockedIn = player.whoAmI;

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                                break;
                            }
                            break;
                        case 4:
                            NewLegFrame = 6;
                            NewArmsFrame[0] = 16;
                            NewArmsFrame[1] = 3;
                            NewArmsRotation[0] = 0;
                            NewArmsRotation[1] = 0;
                            AfterimageOpacity = 2f;

                            targetVector = NPC.Center;

                            NPC.velocity *= .94f;

                            if (NPC.Hitbox.Intersects(player.Hitbox))
                            {
                                lockedIn = player.whoAmI;
                            }
                            if (lockedIn >= 0)
                            {
                                float dist = 40;
                                Main.player[lockedIn].position = NPC.Center + RedeHelper.PolarVector(dist * NPC.spriteDirection, NPC.rotation + NewArmsRotation[0]) - (Main.player[lockedIn].Size / 2);
                                Main.player[lockedIn].fullRotation = NPC.rotation;
                                Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);
                                ScreenPlayer.CutsceneLock(Main.player[lockedIn], targetVector, ScreenPlayer.CutscenePriority.Max, 0);
                                if (Main.player[lockedIn].RedemptionScreen().interpolantTimer < 100)
                                    Main.player[lockedIn].RedemptionScreen().interpolantTimer += 2;

                                if (AITimer <= 40)
                                    Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCircularOut.Ease(AITimer / 40f));
                                else
                                    Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCircularOut.Ease(1f));
                            }

                            if (AITimer++ == 5)
                            {
                                if (!player.ZoneUnderworldHeight || IsSpirit)
                                {
                                    AITimer += 570;
                                }
                                else
                                {
                                    string s1 = Mod.GetLocalization("Cutscene.Eymen.PhaseChange0").Value;

                                    chain.Add(new(NPC, s1, Color.White, Color.DarkSlateBlue, voice, .03f, 2f, 0.1f, true, bubble: Bubble, endID: 1));
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                            }
                            if (AITimer >= 600)
                            {
                                SwapWingAnimation(WING_FLY);
                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 5:
                            NewLegFrame = 6;
                            NewArmsFrame[0] = 16;
                            NewArmsFrame[1] = 3;
                            NewArmsRotation[0] = 0;
                            NewArmsRotation[1] = 0;

                            if (NPC.Hitbox.Intersects(player.Hitbox))
                            {
                                lockedIn = player.whoAmI;
                            }
                            if (lockedIn >= 0)
                            {
                                float dist = 40;
                                Main.player[lockedIn].position = NPC.Center + RedeHelper.PolarVector(dist * NPC.spriteDirection, NPC.rotation + NewArmsRotation[0]) - (Main.player[lockedIn].Size / 2);
                                Main.player[lockedIn].fullRotation = 0;
                                Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);
                                ScreenPlayer.CutsceneLock(Main.player[lockedIn], targetVector, ScreenPlayer.CutscenePriority.Max, 0);
                                if (Main.player[lockedIn].RedemptionScreen().interpolantTimer < 100)
                                    Main.player[lockedIn].RedemptionScreen().interpolantTimer += 2;

                                Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCircularOut.Ease(1f));
                            }

                            if (AITimer++ >= 6 * 5)
                            {
                                PhaseTwo = true;
                                PhaseTwoVisuals = true;
                                NPC.velocity *= 0;

                                if (!FadeEffect.IsFading)
                                    FadeEffect.StartFadeOut(0.016, selfDraw: true, false, Color.White);

                                SoundEngine.PlaySound(CustomSounds.SeleneGrace.WithPitchOffset(-0.5f));
                                SoundEngine.PlaySound(CustomSounds.SeleneGrace.WithPitchOffset(1f));

                                TeleportVisuals(MathHelper.PiOver2, false);

                                // Find Nearest Empty Space
                                List<Vector2> positions = [];

                                Vector2 pos = RedeGen.TemplarPoint.ToWorldCoordinates() + new Vector2(50, -200);
                                Vector2 newPos = pos;
                                int attempts = 0;
                                while (attempts++ < 100)
                                {
                                    newPos = pos + new Vector2(Main.rand.Next(-400, 401) * 16, Main.rand.Next(-50, 21) * 16);
                                    if (!WorldGen.InWorld((int)newPos.X / 16, ((int)newPos.Y / 16) - 120) || Collision.SolidCollision(newPos - new Vector2(500, 400), 1000, 405, false))
                                        continue;
                                    positions.Add(newPos);
                                }
                                if (positions.Count > 0 && WorldGen.InWorld((int)newPos.X / 16, (int)newPos.Y / 16, 20))
                                {
                                    float nearestDist = 4815162342f;
                                    Vector2 nearestPos = pos;

                                    foreach (Vector2 checkedPos in positions)
                                    {
                                        if (!(checkedPos.Distance(pos) < nearestDist))
                                            continue;

                                        nearestDist = checkedPos.Distance(pos);
                                        nearestPos = checkedPos;
                                    }
                                    NPC.position = nearestPos;
                                }
                                else
                                    NPC.position = pos;
                                //

                                Point npcPoint = NPC.Bottom.ToTileCoordinates();
                                for (int i = -100; i <= 100; i++)
                                {
                                    WorldGen.PlaceTile(npcPoint.X + i, npcPoint.Y + 2, TileType<TempHolyPlatformTile>(), true);
                                }
                                for (int i = -25; i <= 25; i++)
                                {
                                    WorldGen.PlaceTile(npcPoint.X + i - 55, npcPoint.Y - 22, TileType<TempHolyPlatformTile>(), true);
                                    WorldGen.PlaceTile(npcPoint.X + i + 55, npcPoint.Y - 22, TileType<TempHolyPlatformTile>(), true);
                                    WorldGen.PlaceTile(npcPoint.X + i - 55, npcPoint.Y + 22, TileType<TempHolyPlatformTile>(), true);
                                    WorldGen.PlaceTile(npcPoint.X + i + 55, npcPoint.Y + 22, TileType<TempHolyPlatformTile>(), true);
                                }

                                AITimer = 0;
                                TimerRand = 6;

                                NPC.netUpdate = true;
                            }
                            break;
                        case 6:
                            if (AITimer++ >= 125 - 62 && AITimer < 300 - 62)
                                FadeEffect.StartFadeIn(0.002, selfDraw: true, color: Color.White);

                            if (AITimer == 300 - 62)
                            {
                                FadeEffect.StartFadeIn(.01, true, color: Color.White);
                            }
                            if (AITimer == 250 - 62)
                                Main.player[lockedIn].RedemptionScreen().interpolantTimer = 0;

                            if (lockedIn >= 0)
                            {
                                float dist = 40;
                                Main.player[lockedIn].position = NPC.Center + RedeHelper.PolarVector(dist * NPC.spriteDirection, NPC.rotation + NewArmsRotation[0]) - (Main.player[lockedIn].Size / 2);
                                Main.player[lockedIn].fullRotation = 0;
                                Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);
                                if (AITimer < 125)
                                {
                                    ScreenPlayer.CutsceneLock(Main.player[lockedIn], targetVector - new Vector2(0, AITimer * (AITimer / 2)), ScreenPlayer.CutscenePriority.Max, 0);
                                    if (Main.player[lockedIn].RedemptionScreen().interpolantTimer < 100)
                                        Main.player[lockedIn].RedemptionScreen().interpolantTimer += 2;

                                    Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCircularOut.Ease(1f));
                                }
                            }
                            if (AITimer >= 300 - 62)
                            {
                                FadeEffect.StartFadeIn(0.02, selfDraw: true, color: Color.White);

                                NPC.noGravity = false;
                                NPC.noTileCollide = false;

                                StompEffect(5 * NPC.spriteDirection);
                                NPC.velocity -= new Vector2(9 * NPC.spriteDirection, 4);
                                AfterimageOpacity = .5f;

                                AITimer = 0;
                                TimerRand = 7;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 7:
                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X = 0;

                            if (AITimer++ >= 60)
                            {
                                NPC.noGravity = false;
                                NPC.noTileCollide = false;
                                NPC.dontTakeDamage = false;

                                PhaseTwo = true;

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.JudgementScales;
                                CopyList?.Remove((int)ActionState.JudgementScales);

                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.Defeat:
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 8000);

                    NPC.dontTakeDamage = true;
                    NPC.noTileCollide = false;
                    NPC.noGravity = false;
                    AfterimageOpacity = 0;

                    switch (TimerRand)
                    {
                        default:
                            if (AITimer++ < 10)
                            {
                                Vector2 pos = new(attacker.Center.X, BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16);
                                Vector2 newPos = NPC.FindGroundPlayer(25) - new Vector2(0, NPC.height);

                                bool landed = false;
                                int attempts2 = 0;
                                while (!landed && attempts2++ < 100)
                                {
                                    newPos = NPCHelper.FindGroundVector(NPC, pos, 25) - new Vector2(0, NPC.height);
                                    if (!Collision.CanHitLine(newPos - Vector2.One, 2, 2, attacker.Center - Vector2.One, 2, 2))
                                        continue;

                                    landed = true;
                                }
                                if (!landed)
                                {
                                    AITimer = 10;
                                }
                                else
                                {
                                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), false, 60);

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        NPC.position = newPos;
                                        int attempts = 0;
                                        while (attempts++ < 1000 && !Collision.SolidCollision(NPC.position, NPC.width, NPC.height + 2, true))
                                            NPC.position.Y += 2;
                                        NPC.netUpdate = true;
                                    }

                                    TeleportVisuals(MathHelper.PiOver4 + .5f + Main.rand.NextFloat(1f), true, 60);

                                    SwapAnimation(DEATH);

                                    NPC.velocity.Y *= 0;
                                }
                            }

                            if (NPC.velocity.Y == 0 || AITimer >= 180)
                            {
                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossEymen")] = 0f;
                                }

                                SwapAnimation(DEATH);

                                NPC.alpha = 0;
                                TimerRand2 = 0;
                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (AITimer <= 40)
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(AITimer / 40f));
                            else
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(1f));

                            NewHeadFrame = 0;
                            NewHeadRotation = 0.3f * NPC.spriteDirection;
                            NewLegFrame = 7;
                            NewArmsFrame[1] = 8;
                            BodyRotation = 0.3f * NPC.spriteDirection;
                            WingOpacity -= 0.3f;

                            if (AITimer < 10000)
                                AITimer++;

                            if (AITimer == 160 && !Main.dedServ)
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossEymenEnd");

                            if (AITimer == 240)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Eymen.Defeat0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.Eymen.Defeat1").Value;
                                string s3 = Mod.GetLocalization("Cutscene.Eymen.Defeat2").Value;
                                string s4 = Mod.GetLocalization("Cutscene.Eymen.Defeat3").Value;
                                string s5 = Mod.GetLocalization("Cutscene.Eymen.Defeat4").Value;
                                string s6 = Mod.GetLocalization("Cutscene.Eymen.Defeat5").Value;
                                string s7 = Mod.GetLocalization("Cutscene.Eymen.Defeat6").Value;
                                string s8 = Mod.GetLocalization("Cutscene.Eymen.Defeat7").Value;
                                string s9 = Mod.GetLocalization("Cutscene.Eymen.Defeat8").Value;
                                string s10 = Mod.GetLocalization("Cutscene.Eymen.Defeat9").Value;
                                string s11 = Mod.GetLocalization("Cutscene.Eymen.Defeat10").Value;
                                string s12 = Mod.GetLocalization("Cutscene.Eymen.Defeat11").Value;
                                string s13 = Mod.GetLocalization("Cutscene.Eymen.Defeat12").Value;
                                string s14 = Mod.GetLocalization("Cutscene.Eymen.Defeat13").Value;
                                string s15 = Mod.GetLocalization("Cutscene.Eymen.Defeat14").Value;
                                if (!RedeBossDowned.ErhanSlain)
                                {
                                    s14 = Mod.GetLocalization("Cutscene.Eymen.Defeat13B").Value;
                                    s15 = Mod.GetLocalization("Cutscene.Eymen.Defeat14B").Value;
                                }
                                string s16 = Mod.GetLocalization("Cutscene.Eymen.Defeat15B").Value;

                                chain.Add(new(NPC, s1, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                     .Add(new(NPC, "...", Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.White, Color.DarkSlateBlue, voice, .04f, 2.5f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                     .Add(new(NPC, s7, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s8, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s9, Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s10, Color.White, Color.DarkSlateBlue, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s11, Color.White, Color.DarkSlateBlue, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s12, Color.White, Color.DarkSlateBlue, voice, .03f, 3f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s13, Color.White, Color.DarkSlateBlue, voice, .03f, 3f, 0.5f, true, bubble: Bubble))
                                     .Add(new(NPC, "...", Color.White, Color.DarkSlateBlue, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s14, Color.White, Color.DarkSlateBlue, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s15, Color.White, Color.DarkSlateBlue, voice, .05f, 2f, 0.5f, true, bubble: Bubble, endID: !RedeBossDowned.ErhanSlain ? 0 : 1));
                                if (!RedeBossDowned.ErhanSlain)
                                    chain.Add(new(NPC, s16, Color.White, Color.DarkSlateBlue, voice, .05f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }

                            if (AITimer >= 50000)
                            {
                                SwapAnimation(DEATH_FALL, true);
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(1f));
                            if (AITimer++ > 60)
                            {
                                if (AITimer < 240)
                                {
                                    if (!FadeEffect.IsFading)
                                    {
                                        FadeEffect.ResetFade();
                                        FadeEffect.StartFadeOut(0.016, selfDraw: true);
                                    }
                                    else if (AITimer >= 120)
                                        FadeEffect.StartFadeIn(0.02, selfDraw: true);
                                }
                                if (AITimer == 240)
                                {
                                    if (!FadeEffect.IsFading)
                                    {
                                        FadeEffect.ResetFade();
                                        FadeEffect.StartFadeIn(0.02, selfDraw: true);
                                    }
                                }
                            }

                            if (AITimer >= 240)
                            {
                                NPC.HitSound = null;
                                NPC.DeathSound = null;
                                NPC.dontTakeDamage = false;
                                NPC.netUpdate = true;

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    NPC.StrikeInstantKill();
                            }
                            break;
                    }
                    break;
            }

            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
            {
                oldRot[k] = oldRot[k - 1];
                oldRotArm[k] = oldRotArm[k - 1];
                oldPos[k] = oldPos[k - 1];
            }
            oldRot[0] = NPC.rotation;
            oldRotArm[0] = ArmsRotation[1];
            oldPos[0] = NPC.Center;

            if (TeleGlow)
            {
                TeleGlowTimer += 3;
                if (TeleGlowTimer > 60)
                {
                    TeleGlow = false;
                    TeleGlowTimer = 0;
                }
            }

            glintOpacity -= .1f;
            glintOpacity = MathHelper.Clamp(glintOpacity, 0, 2);
            ShieldGlowOpacity -= 0.05f;
            ShieldGlowOpacity = MathHelper.Clamp(ShieldGlowOpacity, 0, 1);
            WindConeOpacity -= 0.05f;
            WindConeOpacity = MathHelper.Clamp(WindConeOpacity, 0, 1);

            TrailSetUp();

            SlashHitboxes();
            FindFrame();
        }
        protected bool TeleGlow;
        protected int TeleGlowTimer;
        private float ShieldGlowOpacity;

        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    if (AITimer < 2000)
                        AITimer = 2000;

                    OldCamLock = CamLock;
                    NPC.netUpdate = true;
                    break;
                case "b":
                    if (AITimer < 4000)
                        AITimer = 4000;

                    NPC.netUpdate = true;
                    break;
                case "c":
                    if (AITimer < 6000)
                        AITimer = 6000;

                    FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Eymen.Name", "Mods.Redemption.TitleCard.Eymen.Modifier", 90, false, Color.Goldenrod, Color.Goldenrod, Color.Blue, Color.Goldenrod, "Divine Retribution", "MaestroVGM");

                    SwapWingAnimation(WING_DASH);
                    SwapAnimation(INTRO_POSE, true);
                    NPC.netUpdate = true;
                    break;
                case "d":
                    SwapAnimation(INTRO_END, true);
                    break;
                case "e":
                    SwapAnimation(DEATH_CLUTCH, true);
                    break;
                case "f":
                    SwapAnimation(DEATH_RAISE_HEAD, true);
                    break;
                case "g":
                    SwapAnimation(DEATH_RAISE_ARM, true);
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 50000;
            NPC.netUpdate = true;
        }

        private bool parried;
        private int SlashHitboxID;
        public void SlashHitboxes()
        {
            Rectangle newRect = default;
            bool parryActive = false;

            switch (SlashHitboxID)
            {
                default:
                    parried = false;
                    break;
                case 1 or 2:
                    float rot = NPC.spriteDirection == -1 ? (float)Math.PI : 0;

                    Vector2 tip = NPC.Center + RedeHelper.PolarVector(38 * NPC.spriteDirection, NPC.rotation + rot);
                    newRect = new((int)(tip.X - 66), (int)(tip.Y - 66), 66 * 2, 66 * 2);

                    if (SlashHitboxID == 2)
                    {
                        parryActive = true;
                        ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                    }
                    DamageInHitbox(newRect, NPC.damage, 1 + (NPC.velocity.Length() / 3), parried);
                    break;
            }
            NPC.Redemption().CreateParryWindow(newRect, ref parryActive);

            SlashHitboxID = 0;
        }

        void StompEffect(float skewX = 0)
        {
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
            for (int i = 0; i < 20; i++)
            {
                int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustID.Smoke, Scale: 1);
                Main.dust[dustIndex].velocity.Y -= 2f;
                Main.dust[dustIndex].velocity.X += skewX;
                Main.dust[dustIndex].noGravity = false;
            }
            for (int i = 0; i < 8; i++)
            {
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                {
                    PositionInWorld = NPC.BottomLeft + new Vector2(Main.rand.Next(-32, NPC.width + 32), Main.rand.Next(0, 2)),
                    MovementVector = RedeHelper.Spread(8)
                });
            }
        }

        Vector2 glintOffset;
        float glintOpacity;
        float glintScale;
        void Glint(Vector2 offset, float opacity = 1, float scale = 1)
        {
            glintOffset = offset;
            glintOpacity = opacity;
            glintScale = scale;
        }

        protected void TeleportVisuals(float angle = MathHelper.PiOver4 + .5f, bool grounded = true, int duration = 180)
        {
            SoundEngine.PlaySound(SoundID.Item68, NPC.position);

            TeleGlow = true;
            TeleGlowTimer = 0;

            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

            if (grounded && Main.netMode != NetmodeID.Server)
            {
                for (int g = 0; g < 10; g++)
                {
                    int goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, default, Main.rand.Next(61, 64));
                    Main.gore[goreIndex].scale = 2f;
                    Main.gore[goreIndex].velocity.X *= 6f;
                    Main.gore[goreIndex].velocity.Y *= .1f;
                    goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, default, Main.rand.Next(61, 64));
                    Main.gore[goreIndex].scale = 1.5f;
                    Main.gore[goreIndex].velocity.X *= 7f;
                    Main.gore[goreIndex].velocity.Y *= .1f;
                    goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, default, Main.rand.Next(61, 64));
                    Main.gore[goreIndex].velocity.X *= 8f;
                    Main.gore[goreIndex].velocity.Y *= .1f;
                }
            }

            RedeDraw.SpawnExplosion(NPC.Bottom, Color.LightYellow, 0, 0, noDust: true, scale: 5, tex: "Redemption/Textures/BigFlare");

            Vector2 positionInWorld = NPC.Center;
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings);

            for (int i = 0; i < 100; i++)
            {
                RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-1400, 500), angle) + RedeHelper.PolarVector(Main.rand.Next(-100, 101), angle + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle), 1.5f, new(120, 150, 250, 0), .95f, duration, extension: 200);
                RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-1400, 500), angle) + RedeHelper.PolarVector(Main.rand.Next(-100, 101), angle + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle), 1f, Color.LightYellow.WithAlpha(0), .95f, duration, extension: 150);
            }

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.Teleport1.WithPitchOffset(-0.5f), NPC.position);
                SoundEngine.PlaySound(CustomSounds.Teleport2.WithPitchOffset(1f), NPC.position);
                SoundEngine.PlaySound(CustomSounds.Teleport2.WithPitchOffset(-1f), NPC.position);
                SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-1f).WithVolumeScale(0.5f), NPC.position);
            }
        }
        public static void DemonIntroAI(NPC npc)
        {
            switch (npc.ai[2])
            {
                default:
                    float overlapVelocity = 0.1f;
                    foreach (NPC other in Main.ActiveNPCs)
                    {
                        if (other.whoAmI != npc.whoAmI && NPCLists.Demon.Contains(other.type) && Math.Abs(npc.position.X - other.position.X) + Math.Abs(npc.position.Y - other.position.Y) < npc.width + 40)
                        {
                            if (npc.position.X < other.position.X)
                                npc.velocity.X -= overlapVelocity;
                            else
                                npc.velocity.X += overlapVelocity;
                        }
                    }
                    break;
                case 1:
                    if (npc.ai[1]++ >= 10)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(-0.5f), npc.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;

                        Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(npc.Hitbox);
                        ParticleOrchestraSettings particleOrchestraSettings = default;
                        particleOrchestraSettings.PositionInWorld = positionInWorld;
                        ParticleOrchestraSettings settings = particleOrchestraSettings;
                        ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings);

                        Vector2 drawPos = npc.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                        Vector2 randVel = Vector2.One.RotatedByRandom(MathHelper.TwoPi);
                        RedeParticleManager.CreateSlashParticle(drawPos, randVel * 400, 3f, new(120, 150, 250, 255), 12);
                        RedeDraw.SpawnExplosion(npc.Center, new(120, 150, 250), 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());

                        for (int i = 0; i < 15; i++)
                        {
                            RedeParticleManager.CreateSpeedParticle(npc.Center - (Vector2.Normalize(randVel) * 50f) + RedeHelper.Spread(60), RedeHelper.PolarVector(Main.rand.Next(30, 81), randVel.ToRotation()), 1f, new(120, 150, 250, 0), .92f, 40, extension: 150);
                        }

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            npc.StrikeInstantKill();
                    }
                    break;

            }
        }

        public override bool CheckDead()
        {
            if (AIState is ActionState.Defeat)
            {
                if (TimerRand >= 1)
                    return true;
                NPC.life = 1;
                return false;
            }
            else
            {
                NPC.life = 1;
                NPC.rotation = 0;
                AITimer = 0;
                TimerRand = 0;
                TimerRand2 = 0;
                SwapAnimation(IDLE);
                AIState = ActionState.Defeat;
                NPC.netUpdate = true;
                return false;
            }
        }

        public int aniType;
        public int wingType;
        public const short IDLE = 0, INTRO = 1, INTRO_POSE = 2, INTRO_END = 3, ALT_ARM = 4, DEATH = 5, DEATH_CLUTCH = 6, DEATH_RAISE_HEAD = 7, DEATH_RAISE_ARM = 8, DEATH_FALL = 9;
        protected void SwapAnimation(int type = 0, bool noResetFrame = false)
        {
            NPC.frameCounter = 0;
            if (!noResetFrame)
                NPC.frame.Y = 0;

            aniType = type;
        }
        bool FlippedWing;
        int wingCounter;
        public const short WING_DASH = 1, WING_FLY = 2, WING_SHIELD = 3, WING_SHIELD_END = 4;
        protected void SwapWingAnimation(int type = 0, bool noResetFrame = false)
        {
            wingCounter = 0;
            if (!noResetFrame)
                NPC.frame.X = 0;

            wingType = type;
        }

        protected int BodyFrameY;
        protected bool HeadOppositeDir;
        protected sbyte NewHeadFrame = 1;
        protected float NewHeadRotation;
        protected float NewBodyRotation;
        protected sbyte NewLegFrame = 2;
        protected sbyte[] NewArmsFrame = new sbyte[2] { 0, 7 };
        protected float[] NewArmsRotation = new float[2];
        protected bool NewBackHandFront;
        protected bool ShowScales;
        protected float ScalesRotation;
        protected float ScalesGoodLightScale = 1;
        protected float ScalesBadLightScale = 1;
        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                if (++NPC.frameCounter % 5 == 0)
                {
                    NPC.frameCounter = 0;
                    if (++BodyFrameY >= 4)
                        BodyFrameY = 0;
                }
                aniType = ALT_ARM;
                backHandFront = true;
                NPC.spriteDirection = 1;
                HeadOppositeDir = true;
                BodyFrame = 1;
                LegsFrame = 2;
                HeadFrame = 1;
                ArmsFrame[0] = 15;
                ArmsFrame[1] = 1;
                ArmsRotation[0] = 0;
                ArmsRotation[1] = 0;
            }
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = robeChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = RedeHelper.OffsetWithRotation(NPC.rotation, 0, 12 + BobOffset());
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;
        }
        protected void FindFrame()
        {
            switch (wingType)
            {
                default:
                    WingOpacity -= 0.1f;
                    break;
                case WING_DASH:
                    if (++wingCounter % 5 == 0)
                    {
                        NPC.frame.X++;
                        if (NPC.frame.X == 1)
                        {
                            SoundEngine.PlaySound(CustomSounds.Saint5, NPC.position);
                        }
                        if (NPC.frame.X == 3)
                        {
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;
                            for (int i = 0; i < 20; i++)
                            {
                                Vector2 dustPos = new(82 * NPC.spriteDirection, 20);
                                Dust.NewDust(NPC.Center - dustPos - new Vector2(48, 27), 96, 54, DustType<Eymen_FeatherDust>(), -25 * NPC.spriteDirection, 0, Scale: Main.rand.NextFloat(0.5f, 1f));
                            }
                            RedeDraw.SpawnExplosion(NPC.Center - RedeHelper.OffsetWithRotation(NPC, 82, 20), Color.LightYellow, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");
                        }

                        if (NPC.frame.X >= 6)
                            NPC.frame.X = 5;
                    }
                    if (NPC.frame.X >= 5)
                        WingOpacity -= 0.05f;
                    else
                        WingOpacity += 0.25f;
                    break;
                case WING_FLY:
                    if (++wingCounter % 5 == 0)
                    {
                        NPC.frame.X++;
                        if (NPC.frame.X == 5)
                        {
                            SoundEngine.PlaySound(CustomSounds.Saint5.WithPitchVariance(.4f), NPC.position);
                        }
                        if (NPC.frame.X == 6)
                        {
                            int x = 82;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;
                            if (!FlippedWing)
                            {
                                for (int i = 0; i < 20; i++)
                                {
                                    Vector2 dustPos = new(x * NPC.spriteDirection, 20);
                                    Dust.NewDust(NPC.Center - dustPos - new Vector2(FlippedWing ? -48 : 48, 27), 96, 54, DustType<Eymen_FeatherDust>(), 0, 25, Scale: Main.rand.NextFloat(0.5f, 1f));
                                }
                            }
                            RedeDraw.SpawnExplosion(NPC.Center - RedeHelper.OffsetWithRotation(NPC, x, 20), Color.LightYellow, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");
                        }

                        if (NPC.frame.X >= 10)
                            NPC.frame.X = 9;
                    }
                    if (NPC.frame.X >= 9)
                        WingOpacity -= 0.05f;
                    else
                        WingOpacity += 0.25f;
                    break;
                case WING_SHIELD:
                    if (++wingCounter % 5 == 0)
                    {
                        NPC.frame.X++;
                        if (NPC.frame.X == 2)
                        {
                            int x = FlippedWing ? -82 : 82;

                            SoundEngine.PlaySound(SoundID.Item105, NPC.position);
                            SoundEngine.PlaySound(CustomSounds.Magic2, NPC.position);

                            RedeDraw.SpawnExplosion(NPC.Center - RedeHelper.OffsetWithRotation(NPC, x, 20), Color.LightYellow, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");
                        }

                        if (NPC.frame.X >= 5)
                            NPC.frame.X = 4;
                    }
                    WingOpacity += 0.25f;
                    break;
                case WING_SHIELD_END:
                    if (++wingCounter % 5 == 0)
                    {
                        NPC.frame.X++;

                        if (NPC.frame.X >= 8)
                            NPC.frame.X = 7;
                    }
                    WingOpacity -= 0.03f;
                    break;
            }
            WingOpacity = MathHelper.Clamp(WingOpacity, 0, 1);

            switch (aniType)
            {
                default:
                    break;
                case INTRO:
                    if (++NPC.frameCounter % 10 == 0)
                    {
                        if (++NPC.frame.Y >= 7 + 6)
                            NPC.frame.Y = 6 + 6;
                    }
                    return;
                case INTRO_POSE:
                    if (++NPC.frameCounter % 10 == 0)
                    {
                        if (NPC.frame.Y == 7 + 6)
                        {
                            for (int i = 0; i < 15; i++)
                            {
                                float angle = -MathHelper.PiOver2;
                                RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-100, 101), angle) + RedeHelper.PolarVector(Main.rand.Next(-100, 101), angle + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(20, 60), angle), .7f, new(120, 150, 250, 0), .92f, 50, extension: 100);
                            }
                        }
                        if (++NPC.frame.Y >= 11 + 6)
                            NPC.frame.Y = 10 + 6;
                    }
                    return;
                case INTRO_END:
                    if (++NPC.frameCounter % 10 == 0)
                    {
                        if (++NPC.frame.Y >= 14 + 6)
                            NPC.frame.Y = 13 + 6;
                    }
                    return;
                case DEATH:
                    if (++NPC.frameCounter % 10 == 0)
                    {
                        if (++NPC.frame.Y > 5)
                            NPC.frame.Y = 5;
                    }
                    return;
                case DEATH_CLUTCH:
                    if (++NPC.frameCounter % 10 == 0)
                    {
                        if (++NPC.frame.Y > 9)
                            NPC.frame.Y = 9;
                    }
                    return;
                case DEATH_RAISE_HEAD:
                    if (++NPC.frameCounter % 10 == 0)
                    {
                        if (++NPC.frame.Y > 12)
                            NPC.frame.Y = 12;
                    }
                    return;
                case DEATH_RAISE_ARM:
                    if (++NPC.frameCounter % 10 == 0)
                    {
                        if (++NPC.frame.Y > 16)
                            NPC.frame.Y = 16;
                    }
                    return;
                case DEATH_FALL:
                    if (++NPC.frameCounter % 10 == 0)
                    {
                        if (++NPC.frame.Y > 25)
                            NPC.frame.Y = 25;
                    }
                    return;
            }

            if (++NPC.frameCounter % 5 == 0)
            {
                NPC.frameCounter = 0;
                if (++BodyFrameY >= 4)
                    BodyFrameY = 0;
            }

            LegsFrame = NewLegFrame;
            HeadFrame = NewHeadFrame;
            HeadRotation = NewHeadRotation;
            ArmsFrame[0] = NewArmsFrame[0];
            ArmsFrame[1] = NewArmsFrame[1];
            ArmsRotation[0] = NewArmsRotation[0];
            ArmsRotation[1] = NewArmsRotation[1];
            BodyRotation = NewBodyRotation;
            backHandFront = NewBackHandFront;

            if (NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    NPC.rotation = 0;
                }
            }
            if ((NPC.spriteDirection == -1 && NPC.velocity.X > 0) || (NPC.spriteDirection == 1 && NPC.velocity.X < 0))
            {
                backHandFront = true;
                float bodyRot = NPC.velocity.X * 0.05f;
                bodyRot = MathHelper.Clamp(bodyRot, -0.8f, 0.8f);
                BodyRotation = bodyRot;
                ArmsFrame[0] = (sbyte)(NewArmsFrame[0] == 0 ? 1 : NewArmsFrame[0]);
                ArmsFrame[1] = (sbyte)(NewArmsFrame[1] == 7 ? 3 : NewArmsFrame[1]);
                HeadFrame = (sbyte)(NewHeadFrame == 1 ? 2 : NewHeadFrame);
                LegsFrame = 6;
            }
            else if ((NPC.spriteDirection == 1 && NPC.velocity.X > 0) || (NPC.spriteDirection == -1 && NPC.velocity.X < 0) || NPC.velocity.Y != 0)
            {
                backHandFront = true;
                float bodyRot = NPC.velocity.X * 0.05f;
                bodyRot = MathHelper.Clamp(bodyRot, -0.8f, 0.8f);
                BodyRotation = bodyRot;
                ArmsFrame[0] = (sbyte)(NewArmsFrame[0] == 0 ? 1 : NewArmsFrame[0]);
                ArmsFrame[1] = (sbyte)(NewArmsFrame[1] == 7 ? 3 : NewArmsFrame[1]);
                HeadFrame = (sbyte)(NewHeadFrame == 1 ? 0 : NewHeadFrame);
                LegsFrame = 5;
            }

            if (HeadFrame == 0)
                BodyFrame = 0;
            else if (HeadFrame >= 2)
                BodyFrame = 2;
            else
                BodyFrame = 1;

            NewHeadFrame = 1;
            NewHeadRotation = 0;
            NewBodyRotation = 0;
            NewLegFrame = 2;
            NewArmsFrame[0] = 0;
            NewArmsFrame[1] = 7;
            NewArmsRotation[0] = 0;
            NewArmsRotation[1] = 0;
            NewBackHandFront = false;
        }
        int BobOffset()
        {
            return LegsFrame switch
            {
                3 or 6 => 2,
                4 => 4,
                7 => 6,
                _ => 0,
            };
        }

        float WingOpacity;
        float WindConeOpacity;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Asset<Texture2D> teleportGlow = CommonTextures.HolyGlow3;
            Vector2 originGlow = teleportGlow.Size() / 2;
            Vector2 positionGlow = NPC.Center - screenPos;
            Color colourGlow = Color.Lerp(Color.White, Color.White, 1f / TeleGlowTimer * 10f) * (1f / TeleGlowTimer * 10f);

            if (WindConeOpacity > 0)
                DrawWindCone();

            switch (aniType)
            {
                case INTRO or INTRO_POSE or INTRO_END:
                    if (WingOpacity > 0)
                    {
                        Rectangle rectWing = WingDashTex.Frame(6, 1, NPC.frame.X, 0);
                        Vector2 originWing = rectWing.Size() / 2 - new Vector2(-94 * NPC.spriteDirection, 6);
                        spriteBatch.Draw(WingDashTex.Value, pos + RedeHelper.OffsetWithRotation(NPC, -6, -9), rectWing, NPC.GetAlpha(Color.White).WithAlpha(0f) * WingOpacity * .5f, NPC.rotation, originWing, NPC.scale + 0.2f, effects, 0f);
                        spriteBatch.Draw(WingDashTex.Value, pos + RedeHelper.OffsetWithRotation(NPC, -6, -9), rectWing, NPC.GetAlpha(Color.White).WithAlpha(.5f) * WingOpacity * .75f, NPC.rotation, originWing, NPC.scale + 0.1f, effects, 0f);
                        spriteBatch.Draw(WingDashTex.Value, pos + RedeHelper.OffsetWithRotation(NPC, -6, -9), rectWing, NPC.GetAlpha(Color.White) * WingOpacity, NPC.rotation, originWing, NPC.scale, effects, 0f);
                    }

                    if (NPC.frame.Y < 6)
                    {
                        Rectangle rect = IntroLandTex.Frame(1, 6, 0, NPC.frame.Y);
                        Vector2 origin = rect.Size() / 2 + new Vector2(18 * NPC.spriteDirection, -2);

                        spriteBatch.Draw(IntroLandTex.Value, pos + new Vector2(0, 18), rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    else
                    {
                        Rectangle rect = IntroTex.Frame(1, 14, 0, NPC.frame.Y - 6);
                        Vector2 origin = rect.Size() / 2 + new Vector2(15 * NPC.spriteDirection, -13);

                        spriteBatch.Draw(IntroTex.Value, pos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }

                    spriteBatch.End();
                    spriteBatch.BeginAdditive();
                    if (TeleGlow)
                    {
                        spriteBatch.Draw(teleportGlow.Value, positionGlow, null, colourGlow, NPC.rotation, originGlow, 2f, 0, 0);
                        spriteBatch.Draw(teleportGlow.Value, positionGlow, null, colourGlow * 0.4f, NPC.rotation, originGlow, 2f, 0, 0);
                    }
                    spriteBatch.End();
                    spriteBatch.BeginDefault();
                    return false;
                case DEATH or DEATH_CLUTCH or DEATH_RAISE_HEAD or DEATH_RAISE_ARM or DEATH_FALL:
                    Rectangle rect2 = DeathTex.Frame(1, 26, 0, NPC.frame.Y);
                    Vector2 origin2 = rect2.Size() / 2 + new Vector2(-3 * NPC.spriteDirection, -8);

                    spriteBatch.Draw(DeathTex.Value, pos, rect2, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin2, NPC.scale * 2, effects, 0f);
                    return false;
            }

            if (WingOpacity > 0)
            {
                var effects2 = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                if (FlippedWing)
                    effects2 = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

                Rectangle rectWing;
                Vector2 originWing;
                switch (wingType)
                {
                    case WING_DASH:
                        rectWing = WingDashTex.Frame(6, 1, NPC.frame.X, 0);
                        originWing = rectWing.Size() / 2 + new Vector2(94 * NPC.spriteDirection, -6);
                        int x = FlippedWing ? 6 : -6;
                        for (int i = 2; i >= 0; i--)
                        {
                            float opacity = 1f / i;
                            spriteBatch.Draw(WingDashTex.Value, pos + RedeHelper.OffsetWithRotation(NPC, x, -9), rectWing, NPC.GetAlpha(Color.White).WithAlpha(0f) * WingOpacity * opacity, NPC.rotation, originWing, NPC.scale + (i * 0.1f), effects2, 0f);
                        }
                        break;
                    case WING_FLY:
                        if (NPC.frame.X <= 4)
                        {
                            rectWing = WingFly1.Frame(5, 1, NPC.frame.X, 0);
                            originWing = rectWing.Size() / 2 + new Vector2(84 * NPC.spriteDirection * (FlippedWing ? -1 : 1), 91);
                            x = FlippedWing ? 6 : -6;
                            for (int i = 2; i >= 0; i--)
                            {
                                float opacity = 1f / i;
                                spriteBatch.Draw(WingFly1.Value, pos + RedeHelper.OffsetWithRotation(NPC, x, -9), rectWing, NPC.GetAlpha(Color.White).WithAlpha(0f) * WingOpacity * opacity, NPC.rotation, originWing, NPC.scale + (i * 0.1f), effects2, 0f);
                            }
                        }
                        else
                        {
                            rectWing = WingFly2.Frame(5, 1, NPC.frame.X - 4, 0);
                            originWing = rectWing.Size() / 2 + new Vector2(93 * NPC.spriteDirection * (FlippedWing ? -1 : 1), -46);
                            x = FlippedWing ? 6 : -6;
                            for (int i = 2; i >= 0; i--)
                            {
                                float opacity = 1f / i;
                                spriteBatch.Draw(WingFly2.Value, pos + RedeHelper.OffsetWithRotation(NPC, x, -9), rectWing, NPC.GetAlpha(Color.White).WithAlpha(0f) * WingOpacity * opacity, NPC.rotation, originWing, NPC.scale + (i * 0.1f), effects2, 0f);
                            }
                        }
                        break;
                }
            }

            SetTiltedBodyOffset();
            SetHeldOffset();
            SetHeldRotationOffset();
            SetBodyParams(new Vector2(1, 8 + BobOffset()), new Rectangle(BodyFrame * 30, BodyFrameY * 28, 30, 28));
            SetHeadParams(new Vector2(2, -23), new Rectangle(0, (HeadFrame * 36) + 112, 46, 36));
            SetLegsParams(new Rectangle(90, LegsFrame * 34, 46, 34));
            if (aniType == ALT_ARM)
            {
                _armsOriginFront = new Vector2(11, -13);
                SetArmsParams(
                    new Vector2(11, -19), ArmBackTex.Frame(1, 17, 0, ArmsFrame[0]),
                    new Vector2(-5, -19), ArmFrontNoScytheTex.Frame(1, 2, 0, ArmsFrame[1]));
            }
            else
            {
                _armsOriginFront = new Vector2(6.5f, 0.5f);
                SetArmsParams(
                    new Vector2(11, -19), ArmBackTex.Frame(1, 17, 0, ArmsFrame[0]),
                    new Vector2(-11, -21), ArmFrontTex.Frame(1, 12, 0, ArmsFrame[1]));
            }

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawEymen(spriteBatch, screenPos, NPC.GetAlpha(Color.LightBlue.WithAlpha(0)) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i], oldRot[i] + oldRotArm[i]);
                }
            }
            DrawEymen(spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation, NPC.rotation + ArmsRotation[1]);

            if (WingOpacity > 0)
            {
                var effects2 = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                if (FlippedWing)
                    effects2 = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

                Rectangle rectWing;
                Vector2 originWing;
                switch (wingType)
                {
                    case WING_SHIELD or WING_SHIELD_END:
                        rectWing = WingShield.Frame(8, 1, NPC.frame.X, 0);
                        originWing = rectWing.Size() / 2 + new Vector2(-2 * NPC.spriteDirection, -6);
                        int x = FlippedWing ? 6 : -6;
                        for (int i = 2; i >= 0; i--)
                        {
                            float opacity = 1f / i;
                            spriteBatch.Draw(WingShield.Value, pos + RedeHelper.OffsetWithRotation(NPC, x, -9), rectWing, NPC.GetAlpha(Color.White).WithAlpha(0f) * WingOpacity * opacity, NPC.rotation, originWing, NPC.scale + (i * 0.1f), effects2, 0f);
                        }
                        break;
                }
            }

            spriteBatch.End();
            spriteBatch.BeginAdditive();
            if (glintOpacity > 0)
            {
                spriteBatch.Draw(CommonTextures.WhiteFlare.Value, pos + glintOffset, null, NPC.GetAlpha(new Color(255, 166, 161)) * glintOpacity, Main.GlobalTimeWrappedHourly, CommonTextures.WhiteFlare.Size() / 2, NPC.scale * .8f * (glintOpacity * 2) * glintScale, 0, 0);
                spriteBatch.Draw(CommonTextures.WhiteFlare.Value, pos + glintOffset, null, NPC.GetAlpha(new Color(255, 208, 206)) * glintOpacity, -Main.GlobalTimeWrappedHourly, CommonTextures.WhiteFlare.Size() / 2, NPC.scale * (glintOpacity * 2) * glintScale, 0, 0);
            }
            if (TeleGlow)
            {
                spriteBatch.Draw(teleportGlow.Value, positionGlow, null, colourGlow, NPC.rotation, originGlow, 2f, 0, 0);
                spriteBatch.Draw(teleportGlow.Value, positionGlow, null, colourGlow * 0.4f, NPC.rotation, originGlow, 2f, 0, 0);
            }
            if (ShieldGlowOpacity > 0)
            {
                Asset<Texture2D> shieldGlow = CommonTextures.HolyGlow2;
                originGlow = shieldGlow.Size() / 2;
                float scale = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 2f) / 2f);

                spriteBatch.Draw(shieldGlow.Value, NPC.Center - screenPos, null, Color.White * 0.6f * ShieldGlowOpacity, NPC.rotation + Main.GlobalTimeWrappedHourly, originGlow, 2f + scale, 0, 0);
                spriteBatch.Draw(shieldGlow.Value, NPC.Center - screenPos, null, Color.White * 0.6f * ShieldGlowOpacity, NPC.rotation - Main.GlobalTimeWrappedHourly, originGlow, 2f - scale, 0, 0);
                spriteBatch.Draw(shieldGlow.Value, NPC.Center - screenPos, null, Color.White * 0.3f * ShieldGlowOpacity, NPC.rotation + Main.GlobalTimeWrappedHourly, originGlow, 3f + scale, 0, 0);
                spriteBatch.Draw(shieldGlow.Value, NPC.Center - screenPos, null, Color.White * 0.3f * ShieldGlowOpacity, NPC.rotation - Main.GlobalTimeWrappedHourly, originGlow, 3f - scale, 0, 0);

                Asset<Texture2D> shieldGlow2 = CommonTextures.magic_01;
                originGlow = shieldGlow2.Size() / 2;

                spriteBatch.Draw(shieldGlow2.Value, NPC.Center - screenPos, null, new Color(255, 166, 161) * .7f * ShieldGlowOpacity, NPC.rotation + scale, originGlow, .3f - (scale / 20f), 0, 0);
                spriteBatch.Draw(shieldGlow2.Value, NPC.Center - screenPos, null, new Color(255, 208, 206) * .7f * ShieldGlowOpacity, NPC.rotation - scale, originGlow, .3f + (scale / 20f), 0, 0);
            }
            spriteBatch.End();
            spriteBatch.BeginDefault();

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, new Vector2(Weapon[1].Left(), Weapon[1].Top()) - Main.screenPosition, new Rectangle((int)Weapon[1].Left(), (int)Weapon[1].Top(), Weapon[1].Hitbox.X, Weapon[1].Hitbox.Y), Color.Red * .5f);
            return false;
        }
        bool backHandFront;
        void DrawEymen(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, Vector2 pos, float rotation, float frontArmRotation)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (!backHandFront && (ArmsFrame[1] < 7 || ArmsFrame[1] > 10))
            {
                DrawDynamicNPCPart(ARM, ArmBackTex, spriteBatch, screenPos, drawColor, pos, rotation, NPC.scale);
            }

            if (NPC.IsABestiaryIconDummy)
            {
                Asset<Texture2D> scythe = TextureAssets.Item[ItemType<BlindJustice>()];

                Vector2 handPos = new(-20, 9);
                Vector2 handOrigin = scythe.Size() / 2;

                spriteBatch.Draw(scythe.Value, pos + handPos, null, drawColor, rotation - MathHelper.PiOver2 + ArmsRotation[1], handOrigin, NPC.scale, effects, 0);
            }

            DrawDynamicNPCPart(LEGS, texture, spriteBatch, screenPos, drawColor, pos, rotation, NPC.scale);
            DrawDynamicNPCPart(BODY, texture, spriteBatch, screenPos, drawColor, pos, rotation, NPC.scale);

            // Robe
            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            if (backHandFront && (ArmsFrame[1] < 7 || ArmsFrame[1] > 10))
            {
                DrawDynamicNPCPart(ARM, ArmBackTex, spriteBatch, screenPos, drawColor, pos, rotation, NPC.scale);
            }

            DrawDynamicNPCPart(HEAD, texture, spriteBatch, screenPos, drawColor, pos, rotation, NPC.scale, 0, HeadOppositeDir);

            if (aniType == ALT_ARM)
            {
                DrawDynamicNPCPart(ARM, ArmFrontNoScytheTex, spriteBatch, screenPos, drawColor, pos, rotation, NPC.scale, 1);
                if (!NPC.IsABestiaryIconDummy)
                {
                    Vector2 handOffset = new(-1, 12);
                    Vector2 handPos = ArmsPos[1] + RedeHelper.OffsetWithRotation(NPC.rotation + ArmsRotation[1], (handOffset.X + _tiltedBodyOffset) * NPC.spriteDirection, handOffset.Y);
                    Vector2 handOrigin = ArmFrontScytheTex.Size() / 2 + new Vector2(2 * NPC.spriteDirection, -4);

                    spriteBatch.Draw(ArmFrontScytheTex.Value, pos + handPos, null, drawColor, rotation + ArmsRotation[1], handOrigin, NPC.scale, effects, 0);
                }
            }
            else
                spriteBatch.Draw(ArmFrontTex.Value, pos + ArmsPos[1], ArmsRect[1], drawColor, frontArmRotation, ArmsOrigin[1], NPC.scale * 2, effects, 0);

            if (ShowScales)
            {
                DrawJudgementScales(spriteBatch, drawColor, pos, rotation);
            }
        }
        void DrawJudgementScales(SpriteBatch spriteBatch, Color drawColor, Vector2 pos, float rotation)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            // Handle
            Vector2 handOffset = new(-1, 12);
            Vector2 handPos = ArmsPos[0] + RedeHelper.OffsetWithRotation(NPC.rotation + ArmsRotation[0], (handOffset.X + _tiltedBodyOffset) * NPC.spriteDirection, handOffset.Y);
            handPos += RedeHelper.OffsetWithRotation(NPC, 18, -20);
            Rectangle handRect = new(0, 0, Scales.Width(), 40);
            Vector2 handOrigin = handRect.Size() / 2;

            spriteBatch.Draw(Scales.Value, pos + handPos, handRect, drawColor, rotation, handOrigin, NPC.scale, effects, 0);

            // Middle Piece Variables
            Vector2 midPos = handPos + new Vector2(0, 12);
            Rectangle midRect = new(0, 40, Scales.Width(), 20);
            Vector2 midOrigin = midRect.Size() / 2;

            // Cup Variables
            Vector2 cupPos = midPos + RedeHelper.OffsetWithRotation(ScalesRotation, 23, 10);
            Rectangle cupRect = new(0, 62, Scales.Width(), 34);
            Vector2 cupOrigin = cupRect.Size() / 2 + new Vector2(1 * NPC.spriteDirection, -15);

            // Drawing Cups
            spriteBatch.Draw(Scales.Value, pos + cupPos, cupRect, drawColor, rotation, cupOrigin, NPC.scale, effects, 0);

            // Good Light
            Asset<Texture2D> flareTex = CommonTextures.WhiteFlare;

            float rand = Main.rand.NextFloat(.9f, 1.1f);
            Vector2 lightPos = pos + cupPos + new Vector2(0, 20);
            spriteBatch.Draw(flareTex.Value, lightPos, null, new Color(163, 255, 255, 0) * rand * NPC.Opacity, 0, flareTex.Size() / 2, .7f * ScalesGoodLightScale, 0, 0);
            spriteBatch.Draw(flareTex.Value, lightPos, null, new Color(206, 255, 255, 0) * rand * NPC.Opacity, 0, flareTex.Size() / 2, .3f * ScalesGoodLightScale, 0, 0);
            spriteBatch.Draw(flareTex.Value, lightPos, null, new Color(255, 255, 255, 0) * rand * NPC.Opacity, 0, flareTex.Size() / 2, .1f * ScalesGoodLightScale, 0, 0);
            //
            cupPos -= RedeHelper.OffsetWithRotation(ScalesRotation, 46, 0);
            spriteBatch.Draw(Scales.Value, pos + cupPos, cupRect, drawColor, rotation, cupOrigin, NPC.scale, effects, 0);

            // Bad Light
            rand = Main.rand.NextFloat(.9f, 1.1f);
            lightPos = pos + cupPos + new Vector2(0, 20);
            spriteBatch.Draw(flareTex.Value, lightPos, null, new Color(255, 168, 163, 0) * rand * NPC.Opacity, 0, flareTex.Size() / 2, .7f * ScalesBadLightScale, 0, 0);
            spriteBatch.Draw(flareTex.Value, lightPos, null, new Color(255, 208, 206, 0) * rand * NPC.Opacity, 0, flareTex.Size() / 2, .3f * ScalesBadLightScale, 0, 0);
            spriteBatch.Draw(flareTex.Value, lightPos, null, new Color(255, 255, 255, 0) * rand * NPC.Opacity, 0, flareTex.Size() / 2, .1f * ScalesBadLightScale, 0, 0);
            //

            // Drawing Middle Piece
            spriteBatch.Draw(Scales.Value, pos + midPos, midRect, drawColor, rotation + ScalesRotation, midOrigin, NPC.scale, effects, 0);
        }
        /*private void SixSevenHahaSixSeven()
        {
            // Drawing Cups
            spriteBatch.Draw(Scales.Value, pos + cupPos, cupRect, drawColor, rotation, cupOrigin, NPC.scale, effects, 0);

            // Good Light
            int textLength = (int)FontAssets.MouseText.Value.MeasureString("7").X;
            int textHeight = (int)FontAssets.MouseText.Value.MeasureString("7").Y;
            Vector2 textpos = new(pos.X + cupPos.X - (textLength / 2f), pos.Y + cupPos.Y - (textHeight / 2f));

            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "7", textpos + new Vector2(0, 20), Color.White, 0, Vector2.Zero, Vector2.One);
            //
            cupPos -= RedeHelper.OffsetWithRotation(ScalesRotation, 46, 0);
            spriteBatch.Draw(Scales.Value, pos + cupPos, cupRect, drawColor, rotation, cupOrigin, NPC.scale, effects, 0);

            // Bad Light
            textLength = (int)FontAssets.MouseText.Value.MeasureString("6").X;
            textHeight = (int)FontAssets.MouseText.Value.MeasureString("6").Y;
            textpos = new((pos.X + cupPos.X) - (textLength / 2f), (pos.Y + cupPos.Y) - (textHeight / 2f));

            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "6", textpos + new Vector2(0, 20), Color.White, 0, Vector2.Zero, Vector2.One);
            //
        }*/
        #region Draw Wind Cone
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int numPoints = 400;
        public void TrailSetUp()
        {
            if (numPoints > 0)
                ManageCache();
            if (cache.Count > 3)
                ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 Center = NPC.Center - NPC.velocity * 2;

            cache = new List<Vector2>();

            for (float i = 0; i < numPoints; i++)
            {
                float progress = i / numPoints;
                Vector2 wave = Vector2.UnitY * progress * MathF.Sin(progress * 9f + Main.GameUpdateCount * .2f) * 10;
                Vector2 result = (Vector2.UnitX * 10 + wave + Vector2.UnitX * i * 600 / 200 * 1.1f) * NPC.spriteDirection;
                cache.Add(Center + result);
            }
        }

        public void InitializeTrail()
        {
            if (NPC.IsABestiaryIconDummy)
                return;
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float x = factor;
                float t = x;
                float width = BaseUtility.MultiLerp(t, 0, 1) * MathF.Pow(numPoints / 200f, 2f);
                float wave = MathF.Sin(x * MathHelper.Pi * 4 + Main.GameUpdateCount * .5f);
                float thickness = width * 120 + wave * 0;
                return thickness;
            },
            factor =>
            {
                Color color1 = new(255, 244, 183, 0);
                Color color2 = new(255, 244, 183, 0);
                Color c = BaseUtility.MultiLerpColor(factor.X, color1, color2);
                return c * WindConeOpacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), NPC.Center + NPC.velocity);
        }
        public void DrawWindCone()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            Effect effect = Request<Effect>("Redemption/Effects/UrnWind").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //c Trail_3 Trail_2
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_2").Value;
            Texture2D tex1 = Request<Texture2D>("Redemption/Textures/Trails/VerticalTrail_1").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTexture1"]?.SetValue(tex1);
            effect.Parameters["uTime"]?.SetValue((Main.GameUpdateCount * 0.01f) * -1);
            effect.Parameters["repeats"]?.SetValue(2);
            effect.Parameters["intensity"]?.SetValue(0.15f * WindConeOpacity);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    internal class EymenRobePhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Templar/Eymen/Eymen_Robe").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 14;
        public int MaxFrames => 1;
        public int FrameCounterMax => 0;
        public bool Glow => false;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return baseColour;
        }

        public Vector2 AnchorOffset => new(-5, 4);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                _ => new Vector2(0, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                0 => 6,
                _ => 2,
            };
        }

        public Rectangle GetSourceRect(Texture2D texture, int index)
        {
            return texture.Frame(NumberOfSegments, 1, NumberOfSegments - 1 - index, 0);
        }

        public Vector2 Force(Player player, int index, int dir, float gravDir, float time, NPC npc = null, Projectile proj = null)
        {
            Vector2 force = new(
                -dir * 0.5f,
                Player.defaultGravity * (0.5f + NumberOfSegments * NumberOfSegments * 0.5f / (1 + index)) // Apply scaling gravity that weakens at the tip of the chain
                );

            if (!Main.gameMenu)
            {
                float windPower = 2f * (Main.WindForVisuals * 2);

                if (npc != null)
                {
                    float bodyRot = 0;
                    if (npc.ModNPC is Eymen)
                        bodyRot = (npc.ModNPC as Eymen).BodyRotation;
                    Vector2 force2 = RedeHelper.OffsetWithRotation(npc.rotation + bodyRot, windPower, MathF.Sin(time * 2f * windPower - index * MathF.Sign(force.X)) * 0.25f * windPower * gravDir);
                    // Wave in the wind
                    force.X = force2.X;
                    force -= npc.velocity / 3;
                    force.Y += force2.Y;
                }
            }
            return force;
        }
    }
}