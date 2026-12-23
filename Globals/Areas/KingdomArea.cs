using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Helpers;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Critters;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Kingdom.Alrok;
using Redemption.NPCs.Kingdom.AncientAutomaton;
using Redemption.NPCs.Kingdom.ChurchAutomaton;
using Redemption.NPCs.Kingdom.KeepGuardian;
using Redemption.NPCs.Soulless;
using Redemption.Projectiles.Misc;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.Tiles.Furniture.Shade;
using Redemption.Tiles.Tiles;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Redemption.Globals.RedeNet;

namespace Redemption.Globals
{
    public class KingdomArea : ModSystem
    {
        public static bool smelteryLit;
        public static int smelteryFuel;
        public static bool automatonStart;
        public static bool timeBroken;
        public static bool timeshifterFriendly;
        public static int silentKingdom;
        public static int forgeCogsTimer;
        public static bool foolRematchReady;
        public static bool foolP2RematchReady;

        /// <summary>
        /// (1) - Met Joe
        /// <br/>(2) - Dylith Talk Finished
        /// <br/>(3) - Steel Sword Cutscene Finished
        /// <br/>(4) - Dylith Talk & Steel Sword Cutscene Finished
        /// </summary>
        public static byte joeRep;

        /// <summary>
        /// (1) - Intro Dialogue Finished
        /// <br/>(2) - "Looking for someone" Dialogue
        /// <br/>(3) - "I don't know" Dialogue
        /// <br/>(4) - Starting Dialogue Finished
        /// </summary>
        public static byte spiritAutomatonRep;

        /// <summary>
        /// (1) - Met Gareth
        /// <br/>(2) - "Speak with Dylith" Said
        /// <br/>(3) - "Message for Gareth" Said
        /// <br/>(4) - Message Received
        /// </summary>
        public static byte garethRep;

        public static bool murotanQuest;
        public static int updateCounter;

        // Gauntlet
        public static int gauntletID;
        public static int gauntletWave;
        public static int gauntletTimer;
        public static int gauntletEnemyCountMax;
        public static bool[] gauntletVictory = new bool[3];

        public readonly static Rectangle[] gauntletZones = [
            new((262 + SoullessArea.Offset.X) * 16, (438 + SoullessArea.Offset.Y) * 16, 170 * 16, 64 * 16),
            new((235 + SoullessArea.Offset.X) * 16, (384 + SoullessArea.Offset.Y) * 16, 198 * 16, 52 * 16),
            new((233 + SoullessArea.Offset.X) * 16, (199 + SoullessArea.Offset.Y) * 16, 202 * 16, 87 * 16),
            ];
        public readonly static Rectangle[] gauntletActivationZones = [
            new((287 + SoullessArea.Offset.X) * 16, (447 + SoullessArea.Offset.Y) * 16, 91 * 16, 54 * 16),
            new((287 + SoullessArea.Offset.X) * 16, (393 + SoullessArea.Offset.Y) * 16, 136 * 16, 37 * 16),
            new((311 + SoullessArea.Offset.X) * 16, (252 + SoullessArea.Offset.Y) * 16, 50 * 16, 33 * 16),
            ];
        //

        public readonly static Rectangle keepArea1 = new((65 + SoullessArea.Offset.X) * 16, (44 + SoullessArea.Offset.Y) * 16, 416 * 16, 603 * 16);
        public readonly static Rectangle keepArea2 = new((65 + SoullessArea.Offset.X) * 16, (44 + SoullessArea.Offset.Y) * 16, 646 * 16, 210 * 16);
        public readonly static Rectangle keepAreaBarracks = new((472 + SoullessArea.Offset.X) * 16, (324 + SoullessArea.Offset.Y) * 16, 172 * 16, 188 * 16);
        public readonly static Rectangle keepAreaBarracks1 = new((637 + SoullessArea.Offset.X) * 16, (342 + SoullessArea.Offset.Y) * 16, 30 * 16, 170 * 16);
        public readonly static Rectangle keepAreaBarracks2 = new((660 + SoullessArea.Offset.X) * 16, (420 + SoullessArea.Offset.Y) * 16, 46 * 16, 39 * 16);
        public readonly static Rectangle minesArea = new((1130 + SoullessArea.Offset.X) * 16, (319 + SoullessArea.Offset.Y) * 16, 670 * 16, 568 * 16);
        public readonly static Rectangle minesAreaStart = new((1130 + SoullessArea.Offset.X) * 16, (319 + SoullessArea.Offset.Y) * 16, 563 * 16, 172 * 16);
        public readonly static Rectangle minesForgeArea = new((1195 + SoullessArea.Offset.X) * 16, (577 + SoullessArea.Offset.Y) * 16, 195 * 16, 111 * 16);
        public readonly static Rectangle AutomatonArena = new((1515 + SoullessArea.Offset.X) * 16, (271 + SoullessArea.Offset.Y) * 16, 195 * 16, 140 * 16);
        public readonly static Rectangle screamArea = new((1709 + SoullessArea.Offset.X) * 16, (375 + SoullessArea.Offset.Y) * 16, 91 * 16, 20 * 16);
        public readonly static Rectangle alrokArena = new((1460 + SoullessArea.Offset.X) * 16, (820 + SoullessArea.Offset.Y) * 16, 280 * 16, 67 * 16);
        public readonly static Rectangle chapelArea = new((234 + SoullessArea.Offset.X) * 16, (251 + SoullessArea.Offset.Y) * 16, 197 * 16, 33 * 16);
        public readonly static Rectangle townArea = new((967 + SoullessArea.Offset.X) * 16, (238 + SoullessArea.Offset.Y) * 16, 124 * 16, 86 * 16);
        public readonly static Rectangle angelMineArea = new((1541 + SoullessArea.Offset.X) * 16, (754 + SoullessArea.Offset.Y) * 16, 109 * 16, 38 * 16);
        public readonly static Rectangle FoolArena = new((SoullessArea.Offset.X + 476) * 16, (SoullessArea.Offset.Y + 197) * 16, 178 * 16, 50 * 16);
        public readonly static Rectangle FoolArena2 = new((SoullessArea.Offset.X + 657) * 16, (SoullessArea.Offset.Y + 170) * 16, 145 * 16, 100 * 16);
        public readonly static Rectangle keepPrisonArea = new((SoullessArea.Offset.X + 108) * 16, (SoullessArea.Offset.Y + 566) * 16, 322 * 16, 76 * 16);
        public readonly static Rectangle keepVaultArea = new((SoullessArea.Offset.X + 134) * 16, (SoullessArea.Offset.Y + 444) * 16, 60 * 16, 52 * 16);

        public static bool PlayerInKeep(Player player) => player.Hitbox.Intersects(keepArea1) || player.Hitbox.Intersects(keepArea2) || player.Hitbox.Intersects(FoolArena2);
        public static bool PlayerInKeepBarracks(Player player) => player.Hitbox.Intersects(keepAreaBarracks) || player.Hitbox.Intersects(keepAreaBarracks1) || player.Hitbox.Intersects(keepAreaBarracks2);
        public static bool PlayerInMines(Player player) => player.Hitbox.Intersects(minesArea) && !player.Hitbox.Intersects(AutomatonArena);

        public static void ResetUpdateCounter() => updateCounter = 0;
        public static void Update()
        {
            if (!Main.dedServ && Main.rand.NextBool(1000) && (Main.LocalPlayer.Hitbox.Intersects(screamArea) || (silentKingdom > 0 && silentKingdom <= 50)))
            {
                if (!Main.LocalPlayer.Hitbox.Intersects(screamArea))
                {
                    SoundEngine.PlaySound(CustomSounds.ScarletScream with { Volume = .1f, PitchVariance = 2f, MaxInstances = 3 });
                }
                else
                {
                    SoundEngine.PlaySound(CustomSounds.ScarletScream with { Volume = 1.5f, PitchVariance = 2f, MaxInstances = 3 }, new Vector2(1800 + SoullessArea.Offset.X, 379 + SoullessArea.Offset.Y) * 16);
                }
                Main.LocalPlayer.RedemptionScreen().Rumble(500, 1);
            }

            if (forgeCogsTimer > 0)
            {
                if (forgeCogsTimer >= 10 && forgeCogsTimer % (forgeCogsTimer <= 90 ? 10 : 30) == 0)
                    SoundEngine.PlaySound(SoundID.Mech.WithPitchOffset(-0.3f));
                forgeCogsTimer--;
            }

            bool active = Main.LocalPlayer.InModBiome<RuinedKingdomBiome>();
            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                foreach (Player player in Main.ActivePlayers)
                {
                    if (player.InModBiome<RuinedKingdomBiome>())
                        active = true;
                }
            }
            if (!active || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            foreach (Player player in Main.ActivePlayers)
            {
                if (player.dead)
                    continue;

                if (Main.rand.NextBool(10))
                {
                    Projectile.NewProjectile(new EntitySource_WorldEvent(), player.position.X + Main.rand.Next(-1500, 1500), player.position.Y + Main.rand.Next(-1500, 1500), Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f), ProjectileType<DancingLights>(), 0, 0, Main.myPlayer);
                }
            }

            if (!(updateCounter++ % 60 == 0))
                return;

            silentKingdom--;

            GauntletHandler();

            if (!SoullessArea.angelUnlock[0] && Main.LocalPlayer.ZoneOverworldHeight)
            {
                RedeQuest.adviceSeen[(int)RedeQuest.Advice.FoolLeft] = true;
                RedeQuest.SyncData();

                SoullessArea.angelUnlock[0] = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
            if (!SoullessArea.angelUnlock[6] && gauntletVictory[2] && Main.LocalPlayer.Hitbox.Intersects(chapelArea))
            {
                SoullessArea.angelUnlock[6] = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
            if (!SoullessArea.angelUnlock[2] && Main.LocalPlayer.Hitbox.Intersects(townArea))
            {
                SoullessArea.angelUnlock[2] = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
            if (!SoullessArea.angelUnlock[4] && Main.LocalPlayer.Hitbox.Intersects(angelMineArea))
            {
                SoullessArea.angelUnlock[4] = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }

            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;

            if (!NPC.AnyNPCs(NPCType<SlateLift2>()))
            {
                Point LiftPos = new((offsetX + 806) * 16, ((offsetY + 493) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos.X, LiftPos.Y, NPCType<SlateLift2>(), 0, 0, 0, 492 + offsetY, 454 + offsetY);
                Point LiftPos2 = new((offsetX + 731) * 16, ((offsetY + 455) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos2.X, LiftPos2.Y, NPCType<SlateLift2>(), 0, 0, 1, 454 + offsetY, 398 + offsetY);
                Point LiftPos3 = new(((offsetX + 230) * 16) - 8, ((offsetY + 434) * 16) + 12);
                //a bit lower destination to prevent weird collision after activation
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos3.X, LiftPos3.Y, NPCType<SlateLift2>(), 0, 0, 2, 523 + offsetY, 433 + offsetY);
                Point LiftPos4 = new(((offsetX + 218) * 16) - 8, ((offsetY + 278) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos4.X, LiftPos4.Y, NPCType<SlateLift2>(), 0, 0, 0, 277 + offsetY, 158.5f + offsetY);
                Point LiftPos5 = new(((offsetX + 453) * 16) - 8, ((offsetY + 154) * 16) + 12);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos5.X, LiftPos5.Y, NPCType<SlateLift2>(), 0, 0, 0, 221 + offsetY, 153.5f + offsetY);
            }

            // Don't spawn Automaton if player is at the height of its arena (so it doesn't respawn after player mines right and goes back again)
            bool canSpawn = true;
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.dead)
                    continue;

                if (player.Center.Y >= (SoullessArea.Offset.Y + 360) * 16 && player.Center.Y <= (SoullessArea.Offset.Y + 395) * 16)
                {
                    canSpawn = false;
                    break;
                }
            }
            if (canSpawn)
            {
                int automaton = NPCType<StrangeRubble>();
                if (automatonStart)
                    automaton = NPCType<AncientAutomaton_Start>();

                if (!NPC.AnyNPCs(automaton) && !NPC.AnyNPCs(NPCType<AncientAutomaton>()))
                {
                    Point pos = new((SoullessArea.Offset.X + 1641) * 16, (SoullessArea.Offset.Y + 375) * 16);
                    if (automatonStart)
                        pos.Y += 10 * 16;

                    if (!MiscHelper.OnScreen(pos.ToVector2() - Main.screenPosition, Vector2.One))
                    {
                        NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, automaton);
                    }
                }
            }

            if (!NPC.AnyNPCs(NPCType<KeepForge>()))
            {
                Point pos = new((SoullessArea.Offset.X + 150) * 16 + 18, (SoullessArea.Offset.Y + 484) * 16 + 96);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<KeepForge>());
            }
            if (!NPC.AnyNPCs(NPCType<RK_BackObjects>()))
            {
                NPC.NewNPC(new EntitySource_SpawnNPC(), 50 * 16, 50 * 16, NPCType<RK_BackObjects>());
            }

            if (spiritAutomatonRep == 0 && !NPC.AnyNPCs(NPCType<SpiritAutomaton>()))
            {
                Point pos = new((SoullessArea.Offset.X + 1648) * 16, (SoullessArea.Offset.Y + 317) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<SpiritAutomaton>(), 0, 1);
            }

            if (!NPC.AnyNPCs(NPCType<EmeraldKnight_Corpse>()) && !NPC.AnyNPCs(NPCType<EmeraldKnight>()) && !NPC.AnyNPCs(NPCType<EmeraldKnight_Spirit>()))
            {
                Point pos = new((SoullessArea.Offset.X + 1563) * 16, (SoullessArea.Offset.Y + 879) * 16 + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<EmeraldKnight_Corpse>());
                if (!NPC.AnyNPCs(NPCType<AlrokBridge>()))
                {
                    pos = new((SoullessArea.Offset.X + 1541) * 16, (SoullessArea.Offset.Y + 881) * 16 + 2);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<AlrokBridge>());
                }
            }

            if (RedeWorld.newbGone && RedeBossDowned.downedNebuleus && !timeBroken && RedeBossDowned.foolDeath < 7 && !NPC.AnyNPCs(NPCType<RyoganTimeshifter>()))
            {
                Point pos = new((353 + SoullessArea.Offset.X) * 16, (130 + SoullessArea.Offset.Y) * 16);

                int state = -1;
                if (timeshifterFriendly)
                    state = (int)RyoganTimeshifter.ActionState.Following;

                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<RyoganTimeshifter>(), 0, state);
            }
            if (timeBroken && RedeBossDowned.foolDeath < 7 && !NPC.AnyNPCs(NPCType<RyoganTimeshifter_Sitting>()) && !NPC.AnyNPCs(NPCType<RyoganTimeshifter>()))
            {
                Point pos = new((SoullessArea.Offset.X + 301) * 16 + 0, (SoullessArea.Offset.Y + 148) * 16 + 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<RyoganTimeshifter_Sitting>());
            }

            if (RedeWorld.newbGone && RedeBossDowned.downedNebuleus && (!RedeBossDowned.downedFool || foolRematchReady) && !NPC.AnyNPCs(NPCType<FoolBoss_Intro>()) && !NPC.AnyNPCs(NPCType<FoolBoss>()) && !NPC.AnyNPCs(NPCType<FoolBoss_P2>()))
            {
                if ((RedeBossDowned.foolDeath >= 5 && !foolRematchReady) || foolP2RematchReady)
                {
                    Point pos = new((SoullessArea.Offset.X + 725) * 16, (SoullessArea.Offset.Y + 266) * 16);
                    int n = NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<FoolBoss_Intro>());
                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos.ToVector2());
                    for (int i = 0; i < 20; i++)
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                        {
                            PositionInWorld = RedeHelper.RandAreaInEntity(Main.npc[n]),
                            MovementVector = Vector2.Zero
                        });
                    }
                    for (int i = 0; i < 40; i++)
                    {
                        int dustIndex = Dust.NewDust(Main.npc[n].Center - new Vector2(30, -(Main.npc[n].width / 2) + 14), 60, 2, DustID.Firework_Green, Scale: 1);
                        Main.dust[dustIndex].velocity.Y -= Main.rand.Next(2, 11);
                        Main.dust[dustIndex].noGravity = false;
                    }
                }
                else
                {
                    Point pos = new((SoullessArea.Offset.X + 623) * 16, (SoullessArea.Offset.Y + 240) * 16);
                    int n = NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<FoolBoss_Intro>());
                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos.ToVector2());
                    for (int i = 0; i < 20; i++)
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                        {
                            PositionInWorld = RedeHelper.RandAreaInEntity(Main.npc[n]),
                            MovementVector = Vector2.Zero
                        });
                    }
                    for (int i = 0; i < 40; i++)
                    {
                        int dustIndex = Dust.NewDust(Main.npc[n].Center - new Vector2(30, -(Main.npc[n].width / 2) + 14), 60, 2, DustID.Firework_Green, Scale: 1);
                        Main.dust[dustIndex].velocity.Y -= Main.rand.Next(2, 11);
                        Main.dust[dustIndex].noGravity = false;
                    }
                }
            }
            if (RedeBossDowned.downedFool && RedeBossDowned.foolDeath == 4 && !NPC.AnyNPCs(NPCType<FoolBoss_NPC>()) && !NPC.AnyNPCs(NPCType<FoolBoss>()))
            {
                Point pos;
                // Chapel
                pos = new((SoullessArea.Offset.X + 350) * 16, (SoullessArea.Offset.Y + 284) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<FoolBoss_NPC>(), 0, 0, 0, -1);

                // Vault
                pos = new((SoullessArea.Offset.X + 156) * 16, (SoullessArea.Offset.Y + 514) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<FoolBoss_NPC>(), 0, 1, 0, 1);

                // Joe
                pos = new((SoullessArea.Offset.X + 216) * 16, (SoullessArea.Offset.Y + 635) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<FoolBoss_NPC>(), 0, 2, 0, 1);

                // Portal
                pos = new((SoullessArea.Offset.X + 592) * 16, (SoullessArea.Offset.Y + 309) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<FoolBoss_NPC>(), 0, 3, 0, 1);

                // Forest
                pos = new((SoullessArea.Offset.X + 1397) * 16, (SoullessArea.Offset.Y + 259) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<FoolBoss_NPC>(), 0, 4, 0, -1);

                // Lift
                pos = new((SoullessArea.Offset.X + 946) * 16, (SoullessArea.Offset.Y + 549) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<FoolBoss_NPC>(), 0, 5, 0, 1);
            }
        }

        static void GauntletHandler()
        {
            Player player = Main.LocalPlayer;
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;
            switch (gauntletID)
            {
                default:
                    gauntletID = 0;
                    gauntletWave = 0;
                    gauntletTimer = 0;

                    if (!player.active || player.dead)
                        break;

                    for (int i = 0; i < gauntletActivationZones.Length; i++)
                    {
                        if (!gauntletVictory[i] && player.Hitbox.Intersects(gauntletActivationZones[i]))
                        {
                            gauntletID = i + 1;
                            gauntletWave = 0;
                        }
                    }
                    break;
                case 1:
                    bool playerInZone = false;
                    foreach (Player player2 in Main.ActivePlayers)
                    {
                        if (player2.dead || !player2.Hitbox.Intersects(gauntletZones[0]))
                            continue;

                        playerInZone = true;
                        break;
                    }
                    if (!playerInZone)
                    {
                        ResetGauntlet(0);
                        break;
                    }

                    switch (gauntletWave)
                    {
                        case 0:
                            PlaceBarrier(262, 438, 264, 486);
                            PlaceBarrier(431, 449, 433, 461);

                            SpawnPicket(0);
                            SpawnPicket(0);
                            SpawnBloodSkeleton(0);

                            gauntletEnemyCountMax = 3;
                            gauntletWave = 1;
                            gauntletTimer = 0;
                            break;
                        case 1:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(0))
                            {
                                for (int i = 0; i < 10; i++)
                                    SpawnBloodSkeleton(0);

                                gauntletEnemyCountMax = 10;
                                gauntletWave = 2;
                                gauntletTimer = 0;
                            }
                            break;
                        case 2:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(0))
                            {
                                SpawnBloodSkeleton(0);
                                SpawnBloodSkeleton(0);
                                SpawnBloodSkeleton(0);
                                SpawnBloodSkeleton(0);
                                TriggerGuardian(280, 442);

                                gauntletEnemyCountMax = 5;
                                gauntletWave = 3;
                                gauntletTimer = 0;
                            }
                            break;
                        case 3:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(0))
                            {
                                gauntletVictory[0] = true;
                                SyncData();

                                ResetGauntlet(0, false);
                            }
                            break;
                    }
                    break;
                case 2:
                    playerInZone = false;
                    foreach (Player player2 in Main.ActivePlayers)
                    {
                        if (player2.dead || !player2.Hitbox.Intersects(gauntletZones[1]))
                            continue;

                        playerInZone = true;
                        break;
                    }
                    if (!playerInZone)
                    {
                        ResetGauntlet(1);
                        break;
                    }
                    switch (gauntletWave)
                    {
                        case 0:
                            PlaceBarrier(237, 414, 239, 430);
                            PlaceBarrier(430, 423, 433, 430);
                            PlaceBarrier(239, 387, 429, 390);

                            SpawnPicket(1, 1200);
                            SpawnBloodSkeleton(1, 1200);
                            SpawnBloodSkeleton(1, 1200);
                            SpawnBloodSkeleton(1, 1200);
                            SpawnBloodSkeleton(1, 1200);
                            SpawnBloodSkeleton(1, 1200);
                            SpawnBloodSkeleton(1, 1200);
                            SpawnBloodSkeleton(1, 1200);

                            gauntletEnemyCountMax = 8;
                            gauntletWave = 1;
                            gauntletTimer = 0;
                            break;
                        case 1:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(1))
                            {
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                TriggerGuardian(262, 400);

                                gauntletEnemyCountMax = 8;
                                gauntletWave = 2;
                                gauntletTimer = 0;
                            }
                            break;
                        case 2:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(1))
                            {
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                SpawnBloodSkeleton(1, 1200);
                                TriggerGuardian(302, 426);
                                TriggerGuardian(360, 426);

                                gauntletEnemyCountMax = 8;
                                gauntletWave = 3;
                                gauntletTimer = 0;
                            }
                            break;
                        case 3:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(1))
                            {
                                gauntletVictory[1] = true;
                                SyncData();

                                ResetGauntlet(1, false);
                            }
                            break;
                    }
                    break;
                case 3:
                    playerInZone = false;
                    foreach (Player player2 in Main.ActivePlayers)
                    {
                        if (player2.dead || !player2.Hitbox.Intersects(gauntletZones[2]))
                            continue;

                        playerInZone = true;
                        break;
                    }
                    if (!playerInZone)
                    {
                        ResetGauntlet(2);
                        break;
                    }
                    switch (gauntletWave)
                    {
                        case 0:
                            PlaceBarrier(238, 272, 240, 284);
                            PlaceBarrier(241, 248, 243, 252);
                            PlaceBarrier(431, 277, 433, 284);

                            TriggerGuardian(316, 250);
                            TriggerGuardian(355, 250);

                            gauntletEnemyCountMax = 2;
                            gauntletWave = 1;
                            gauntletTimer = 0;
                            break;
                        case 1:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(2))
                            {
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);
                                SpawnBloodSkeleton(2, 1200);

                                gauntletEnemyCountMax = 10;
                                gauntletWave = 2;
                                gauntletTimer = 0;
                            }
                            break;
                        /*case 2:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(2))
                            {
                                SpawnPicket(2, 1200);
                                SpawnPicket(2, 1200);
                                TriggerGuardian(355, 218);

                                gauntletEnemyCountMax = 3;
                                gauntletWave = 3;
                                gauntletTimer = 0;
                            }
                            break;*/
                        case 2:
                            if (gauntletTimer++ < 5)
                                break;
                            if (CheckGauntletCleared(2))
                            {
                                Point spawnPos = new(335 + offsetX, 227 + offsetY);
                                NPC.NewNPC(new EntitySource_SpawnNPC(), spawnPos.X * 16, spawnPos.Y * 16, NPCType<ChurchAutomaton>());

                                gauntletEnemyCountMax = 1;
                                gauntletWave = 3;
                                gauntletTimer = 0;
                            }
                            break;
                        case 3:
                            if (gauntletTimer++ < 5)
                                break;

                            if (gauntletTimer % 5 == 0 && Main.rand.NextBool(3) && NPC.AnyNPCs(NPCType<ChurchAutomaton>()))
                            {
                                SpawnBloodSkeleton(2, 1200);
                                gauntletEnemyCountMax++;
                            }

                            if (CheckGauntletCleared(3))
                            {
                                gauntletVictory[2] = true;
                                SyncData();

                                ResetGauntlet(2, false);
                            }
                            break;
                    }
                    break;
            }
        }
        static void ResetGauntlet(int id, bool resetNPCs = true)
        {
            if (resetNPCs)
            {
                Main.BlackFadeIn = 255;

                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if ((npc.ModNPC is KeepPicket) && npc.ai[3] != 0)
                        npc.active = false;

                    if ((npc.ModNPC is KeepPicket or KeepGuardian or ChurchAutomaton or BloodSkeleton) && npc.Hitbox.Intersects(gauntletZones[id]))
                    {
                        npc.active = false;
                    }
                }
            }
            int zoneX = gauntletZones[id].X / 16;
            int zoneWidth = gauntletZones[id].Width / 16;
            int zoneY = gauntletZones[id].Y / 16;
            int zoneHeight = gauntletZones[id].Height / 16;
            for (int i = zoneX; i <= zoneX + zoneWidth; i++)
            {
                for (int j = zoneY; j <= zoneY + zoneHeight; j++)
                {
                    Tile tile = Framing.GetTileSafely(i, j);
                    if (tile.TileType == TileType<GoldBarrierTile>())
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                        {
                            PositionInWorld = new Vector2(i + 0.5f, j + 0.5f) * 16,
                            MovementVector = Vector2.Zero
                        });
                        WorldGen.KillTile(i, j);
                    }
                    if (resetNPCs && tile.TileType == TileType<KeepGuardianStatueTile>())
                    {
                        if (Framing.GetTileSafely(i, j).TileFrameY >= 128)
                            Framing.GetTileSafely(i, j).TileFrameY -= 128;
                        if (Main.netMode != NetmodeID.SinglePlayer)
                            NetMessage.SendTileSquare(-1, i, j, 1, 1);
                    }
                }
            }

            gauntletID = 0;
            gauntletWave = 0;
            gauntletTimer = 0;
        }
        static void PlaceBarrier(int startX, int startY, int endX, int endY)
        {
            for (int x = startX + SoullessArea.Offset.X; x < endX + SoullessArea.Offset.X; x++)
                for (int y = startY + SoullessArea.Offset.Y; y < endY + SoullessArea.Offset.Y; y++)
                    if (!WorldGen.SolidTile(x, y))
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                        {
                            PositionInWorld = new Vector2(x + 0.5f, y + 0.5f) * 16,
                            MovementVector = Vector2.Zero
                        });
                        WorldGen.PlaceTile(x, y, TileType<GoldBarrierTile>(), true, true);
                    }
        }
        static void SpawnPicket(int id, int rangeX = 800)
        {
            Point spawnPos = new(gauntletZones[id].Center.X - Main.rand.Next(-rangeX, rangeX + 1), gauntletZones[id].Bottom);
            NPC.NewNPC(new EntitySource_SpawnNPC(), spawnPos.X, spawnPos.Y + Main.rand.Next(600, 1000), NPCType<KeepPicket>(), 0, -3, 0, 0, id + 1);
        }
        static void SpawnBloodSkeleton(int id, int rangeX = 800)
        {
            Point spawnPos = new(gauntletZones[id].Center.X - Main.rand.Next(-rangeX, rangeX + 1), gauntletZones[id].Bottom + Main.rand.Next(600, 1000));

            switch (Main.rand.Next(2))
            {
                default:
                    SoundEngine.PlaySound(CustomSounds.SkeletonAmbient with { Pitch = -.1f }, spawnPos.ToVector2());
                    break;
                case 1:
                    SoundEngine.PlaySound(SoundID.Zombie3 with { Pitch = -.2f }, spawnPos.ToVector2());
                    break;
            }

            int n = NPC.NewNPC(new EntitySource_SpawnNPC(), spawnPos.X, spawnPos.Y, NPCType<BloodSkeleton>(), 0, -2);
            Main.npc[n].localAI[0] = id + 1;
        }
        static void TriggerGuardian(int i, int j)
        {
            Wiring.HitWireSingle(i + SoullessArea.Offset.X, j + SoullessArea.Offset.Y);
        }
        static bool CheckGauntletCleared(int id)
        {
            bool cleared = true;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (id == 3)
                {
                    if ((npc.ModNPC is ChurchAutomaton) && npc.Hitbox.Intersects(gauntletZones[2]))
                    {
                        cleared = false;
                        break;
                    }
                    continue;
                }
                if ((npc.ModNPC is KeepPicket or KeepGuardian or ChurchAutomaton or BloodSkeleton) && npc.Hitbox.Intersects(gauntletZones[id]))
                {
                    cleared = false;
                    break;
                }
            }
            return cleared;
        }

        public override void PostDrawTiles()
        {
            if (!SubworldSystem.IsActive<SoullessSub>())
                return;
            HideTreeArena();
            HidePrisonSegment();
            HideVaultSegment();
        }

        private float blurOpacityTreeArena = 1;
        private void HideTreeArena()
        {
            // Hides RK boss's phase 2 arena in black
            if (RedeBossDowned.foolDeath >= 5)
            {
                if (blurOpacityTreeArena <= 0)
                {
                    blurOpacityTreeArena = 0;
                    return;
                }
                blurOpacityTreeArena -= .01f;
            }
            else
                blurOpacityTreeArena = 1;

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.ZoomMatrix);
            SpriteBatch spriteBatch = Main.spriteBatch;

            for (int i = 0; i < 20; ++i)
            {
                Vector2 fakeGaussianBlurEffect = new Vector2(20, 0).RotatedBy(MathHelper.TwoPi / 20f * i);
                Vector2 actualdrawposition = new Vector2((int)(((657 + SoullessArea.Offset.X) * 16) - Main.screenPosition.X), (int)(((151 + SoullessArea.Offset.Y) * 16) - Main.screenPosition.Y)) + fakeGaussianBlurEffect;
                Rectangle rect = new((int)actualdrawposition.X, (int)actualdrawposition.Y, 170 * 16, 143 * 16);

                spriteBatch.Draw(TextureAssets.BlackTile.Value, rect, TextureAssets.BlackTile.Value.Bounds, new Color(0, 0, 0) * (blurOpacityTreeArena * 0.18f));
            }

            Main.spriteBatch.End();
        }

        private float blurOpacity = 1;
        private void HidePrisonSegment()
        {
            // Hides Keep's prison segment in black
            if (Main.LocalPlayer.RedemptionSubworld().revealPrisonSegment)
            {
                if (blurOpacity <= 0)
                {
                    blurOpacity = 0;
                    return;
                }
                blurOpacity -= .05f;
            }
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.ZoomMatrix);
            SpriteBatch spriteBatch = Main.spriteBatch;

            for (int i = 0; i < 20; ++i)
            {
                Vector2 fakeGaussianBlurEffect = new Vector2(20, 0).RotatedBy(MathHelper.TwoPi / 20f * i);
                Vector2 actualdrawposition = new Vector2(keepPrisonArea.X - Main.screenPosition.X, keepPrisonArea.Y - Main.screenPosition.Y) + fakeGaussianBlurEffect;
                Rectangle rect = new((int)actualdrawposition.X, (int)actualdrawposition.Y, keepPrisonArea.Width, keepPrisonArea.Height);

                spriteBatch.Draw(TextureAssets.BlackTile.Value, rect, TextureAssets.BlackTile.Value.Bounds, new Color(0, 0, 0) * (blurOpacity * 0.14f));
            }

            Main.spriteBatch.End();
        }
        private float blurOpacity2 = 1;
        private void HideVaultSegment()
        {
            // Hides Keep's prison segment in black
            if (Main.LocalPlayer.RedemptionSubworld().revealVaultSegment)
            {
                if (blurOpacity2 <= 0)
                {
                    blurOpacity2 = 0;
                    return;
                }
                blurOpacity2 -= .05f;
            }
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.ZoomMatrix);
            SpriteBatch spriteBatch = Main.spriteBatch;

            for (int i = 0; i < 20; ++i)
            {
                Vector2 fakeGaussianBlurEffect = new Vector2(20, 0).RotatedBy(MathHelper.TwoPi / 20f * i);
                Vector2 actualdrawposition = new Vector2(keepVaultArea.X - Main.screenPosition.X, keepVaultArea.Y - Main.screenPosition.Y) + fakeGaussianBlurEffect;
                Rectangle rect = new((int)actualdrawposition.X, (int)actualdrawposition.Y, keepVaultArea.Width, keepVaultArea.Height);

                spriteBatch.Draw(TextureAssets.BlackTile.Value, rect, TextureAssets.BlackTile.Value.Bounds, new Color(0, 0, 0) * (blurOpacity2 * 0.14f));
            }

            Main.spriteBatch.End();
        }

        public static void NPCSpawnPool(ref IDictionary<int, float> pool, ref NPCSpawnInfo spawnInfo)
        {
            if (!spawnInfo.Player.InModBiome<RuinedKingdomBiome>())
                return;

            spawnInfo.Sky = false;
            pool.Clear();
            Rectangle spawnPos = new(spawnInfo.SpawnTileX * 16, spawnInfo.SpawnTileY * 16, 16, 16);
            Rectangle alrokSafe = alrokArena;
            alrokSafe.Inflate(29 * 16, 55 * 16);
            if (Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1).LiquidType != LiquidID.Lava)
            {
                if (!spawnInfo.Water)
                {
                    bool inQuestSubworld = SubworldSystem.IsActive<SoullessSub_AutomatonQuest>();
                    if (inQuestSubworld || (PlayerInMines(spawnInfo.Player) && !spawnPos.Intersects(AutomatonArena) && !spawnPos.Intersects(screamArea) && !spawnPos.Intersects(alrokSafe)))
                    {
                        if (!inQuestSubworld)
                            pool.Add(NPCType<SlateBug>(), .02f);

                        pool.Add(NPCType<BloodSkeleton>(), .1f);
                        pool.Add(NPCType<SpineTentacle_Small>(), .08f);
                        pool.Add(NPCType<SpineTentacle_Large>(), .02f);
                        if (!spawnInfo.Player.Hitbox.Intersects(minesAreaStart))
                            pool.Add(NPCType<BloodAmalgam>(), .01f);
                        pool.Add(NPCType<BloodBludgeon>(), .04f);
                    }
                    else
                    {
                        if (spawnInfo.Player.Hitbox.Intersects(FoolArena2))
                            return;
                        if (spawnInfo.SpawnTileType == TileType<AncientLushGrassTile>() || spawnInfo.SpawnTileType == TileType<AncientGoldGrassTile>() || spawnInfo.SpawnTileType == TileType<AncientGoldGrassTile2>())
                            pool.Add(NPCType<RKCritterSpawner>(), .02f);
                        if (spawnInfo.SpawnTileType == TileType<OvergrownAncientSlateBeamTile>() || spawnInfo.SpawnTileType == TileType<OvergrownAncientSlateBrickTile>() || spawnInfo.SpawnTileType == TileType<OvergrownAncientSlateBeamTile2>() || spawnInfo.SpawnTileType == TileType<OvergrownAncientSlateBrickTile2>() || spawnInfo.SpawnTileType == TileType<OvergrownAncientSlateBeamTile3>() || spawnInfo.SpawnTileType == TileType<OvergrownAncientSlateBrickTile3>())
                            pool.Add(NPCType<RKCritterSpawner>(), .01f);
                    }
                }
                else
                {
                    pool.Add(NPCType<RKWaterCritterSpawner>(), .01f);
                }
            }
        }

        public override void ClearWorld()
        {
            smelteryLit = false;
            automatonStart = false;
            timeBroken = false;
            timeshifterFriendly = false;
            smelteryFuel = 0;
            joeRep = 0;
            garethRep = 0;
            spiritAutomatonRep = 0;
            murotanQuest = false;
            foolRematchReady = false;
            foolP2RematchReady = false;
            gauntletVictory[0] = false;
            gauntletVictory[1] = false;
            gauntletVictory[2] = false;
        }
        public override void SaveWorldData(TagCompound tag)
        {
            var lists = new List<string>();

            if (smelteryLit)
                lists.Add("smelteryLit");
            if (automatonStart)
                lists.Add("automatonStart");
            if (timeBroken)
                lists.Add("timeBroken");
            if (murotanQuest)
                lists.Add("murotanQuest");
            if (timeshifterFriendly)
                lists.Add("timeshifterFriendly");
            if (gauntletVictory[0])
                lists.Add("gauntletVictory0");
            if (gauntletVictory[1])
                lists.Add("gauntletVictory1");
            if (gauntletVictory[2])
                lists.Add("gauntletVictory2");

            tag["lists"] = lists;
            tag["smelteryFuel"] = smelteryFuel;
            tag["joeRep"] = joeRep;
            tag["garethRep"] = garethRep;
            tag["spiritAutomatonRep"] = spiritAutomatonRep;
        }
        public override void LoadWorldData(TagCompound tag)
        {
            var lists = tag.GetList<string>("lists");
            smelteryLit = lists.Contains("smelteryLit");
            automatonStart = lists.Contains("automatonStart");
            timeBroken = lists.Contains("timeBroken");
            smelteryFuel = tag.GetInt("smelteryFuel");
            joeRep = tag.GetByte("joeRep");
            garethRep = tag.GetByte("garethRep");
            spiritAutomatonRep = tag.GetByte("spiritAutomatonRep");
            murotanQuest = lists.Contains("murotanQuest");
            timeshifterFriendly = lists.Contains("timeshifterFriendly");
            gauntletVictory[0] = lists.Contains("gauntletVictory0");
            gauntletVictory[1] = lists.Contains("gauntletVictory1");
            gauntletVictory[2] = lists.Contains("gauntletVictory2");
        }

        /// <summary>
        /// Syncs KingdomArea data. Can be called on clients or server, you must make sure only one of them calls it.
        /// </summary>
        public static void SyncData()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = Redemption.Instance.GetPacket();
                packet.Write((byte)ModMessageType.SyncKingdomAreaFromClient);
                GetInstance<KingdomArea>().NetSend(packet);
                packet.Send();
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        public static void ReceiveSyncDataFromClient(BinaryReader reader, int sender)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            GetInstance<KingdomArea>().NetReceive(reader);
            NetMessage.SendData(MessageID.WorldData, ignoreClient: sender);
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = smelteryLit;
            flags[1] = automatonStart;
            flags[2] = timeBroken;
            flags[3] = murotanQuest;
            flags[4] = timeshifterFriendly;
            flags[5] = gauntletVictory[0];
            flags[6] = gauntletVictory[1];
            flags[7] = gauntletVictory[2];
            writer.Write(flags);
            var flags2 = new BitsByte();
            flags2[0] = foolRematchReady;
            flags2[1] = foolP2RematchReady;
            writer.Write(flags2);

            writer.Write(smelteryFuel);
            writer.Write(joeRep);
            writer.Write(garethRep);
            writer.Write(spiritAutomatonRep);
            writer.Write(forgeCogsTimer);
        }
        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            smelteryLit = flags[0];
            automatonStart = flags[1];
            timeBroken = flags[2];
            murotanQuest = flags[3];
            timeshifterFriendly = flags[4];
            gauntletVictory[0] = flags[5];
            gauntletVictory[1] = flags[6];
            gauntletVictory[2] = flags[7];
            BitsByte flags2 = reader.ReadByte();
            foolRematchReady = flags2[0];
            foolP2RematchReady = flags2[1];

            smelteryFuel = reader.ReadInt32();
            joeRep = reader.ReadByte();
            garethRep = reader.ReadByte();
            spiritAutomatonRep = reader.ReadByte();
            forgeCogsTimer = reader.ReadInt32();
        }
    }
    public class KingdomAreaTile : GlobalTile
    {
        public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
        {
            if (!SubworldSystem.IsActive<SoullessSub>())
                return base.CanKillTile(i, j, type, ref blockDamaged);

            if (Main.LocalPlayer.RedemptionSubworld().inShadowForest && SoullessArea.soullessInts[3] < 5 && Framing.GetTileSafely(i, j).HasTile)
                return (type == TileType<LastLightTile>() || type == TileType<SpectralOilTile>() || type == TileType<SpectralOilTile2>() || type == TileType<WeightOfRegretsTile>()) && base.CanKillTile(i, j, type, ref blockDamaged);

            if (!KingdomArea.PlayerInKeep(Main.LocalPlayer))
                return base.CanKillTile(i, j, type, ref blockDamaged);

            Tile t = Framing.GetTileSafely(i, j);
            if (Framing.GetTileSafely(i, j).HasTile && TileLists.KeepUnbreakableTiles.Contains(type))
                return false;

            return base.CanKillTile(i, j, type, ref blockDamaged);
        }
        public override bool CanExplode(int i, int j, int type)
        {
            if (!SubworldSystem.IsActive<SoullessSub>())
                return base.CanExplode(i, j, type);

            if (Main.LocalPlayer.RedemptionSubworld().inShadowForest && SoullessArea.soullessInts[3] < 5 && Framing.GetTileSafely(i, j).HasTile)
                return false;

            if (!KingdomArea.PlayerInKeep(Main.LocalPlayer))
                return base.CanExplode(i, j, type);

            if (Framing.GetTileSafely(i, j).HasTile && TileLists.KeepUnbreakableTiles.Contains(type))
                return false;

            return base.CanExplode(i, j, type);
        }
    }
}