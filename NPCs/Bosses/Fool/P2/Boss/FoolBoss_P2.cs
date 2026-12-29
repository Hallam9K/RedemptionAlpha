using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Keeper;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Tiles.Tiles;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    [AutoloadBossHead]
    public partial class FoolBoss_P2 : ModRedeNPC
    {
        private Player player;
        private Entity attacker;
        bool playerDied;

        public override bool PreAI()
        {
            if (drillHitStun > 0)
            {
                NPC.frameCounter = 0;
                NPC.position -= NPC.velocity * 0.8f;
                drillHitStun--;
            }
            return base.PreAI();
        }
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, .7f, .6f, .5f);
            TargetPlayerByDefault();
            SetPlayerTarget();
            player = GetPlayerTarget();
            attacker = player;

            if (AIState < ActionState.Defeat && (!player.active || player.dead))
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (!player.active || player.dead)
                {
                    if (ArenaSystem.ArenaActive)
                        ArenaSystem.DeactivateArena();
                    playerDied = true;
                }
            }

            posShake2 = 0;
            float minMagicOpacity = 1;
            switch (AIState)
            {
                case ActionState.PlayerKilled:
                    if (ArenaSystem.ArenaActive)
                        ArenaSystem.DeactivateArena();

                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, NPC.position);
                    for (int i = 0; i < 20; i++)
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                        {
                            PositionInWorld = RedeHelper.RandAreaInEntity(NPC),
                            MovementVector = Vector2.Zero
                        });
                    }
                    for (int i = 0; i < 40; i++)
                    {
                        int dustIndex = Dust.NewDust(NPC.Center - new Vector2(30, -(NPC.width / 2) + 14), 60, 2, DustID.Firework_Green, Scale: 1);
                        Main.dust[dustIndex].velocity.Y -= Main.rand.Next(2, 11);
                        Main.dust[dustIndex].noGravity = false;
                    }

                    for (int x = 669 + SoullessArea.Offset.X; x < 673 + SoullessArea.Offset.X; x++)
                    {
                        for (int y = 210 + SoullessArea.Offset.Y; y < 250 + SoullessArea.Offset.Y; y++)
                        {
                            if (Framing.GetTileSafely(x, y).TileType == TileType<GoldBarrierTile>())
                            {
                                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                                {
                                    PositionInWorld = new Vector2(x + 0.5f, y + 0.5f) * 16,
                                    MovementVector = Vector2.Zero
                                });

                                WorldGen.KillTile(x, y);
                            }
                        }
                    }

                    NPC.active = false;
                    break;
                default:
                    if (skipMusic)
                    {
                        if (!Main.dedServ)
                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool2");
                    }

                    if (SubworldSystem.IsActive<SoullessSub>())
                    {
                        ArenaSystem.DeactivateArena();
                        ArenaSystem.ActivateArena(ArenaBoss.Fool_P2, KingdomArea.FoolArena2.BottomLeft().ToTileCoordinates() + new Point(KingdomArea.FoolArena2.Width
                            / 2 / 16, 0));

                        for (int x = 669 + SoullessArea.Offset.X; x < 673 + SoullessArea.Offset.X; x++)
                        {
                            for (int y = 210 + SoullessArea.Offset.Y; y < 250 + SoullessArea.Offset.Y; y++)
                            {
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
                        }
                    }
                    AIState = ActionState.Idle;
                    break;
                case ActionState.Idle:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }
                    if (AITimer <= 0)
                    {
                        SwapAnimation(DOWN_SPELL);
                        NPC.frame.Y = 8;
                        NPC.frameCounter = 0;
                        if (NPC.velocity.X != 0)
                        {
                            SlideEffect();
                            SwapAnimation(DOWN_SPELL);
                            NPC.frame.Y = 8;
                            NPC.frameCounter = 0;
                            NPC.velocity.X *= 0.9f;
                        }
                        else
                            CoordinateAdjustment();
                    }
                    if (AITimer == 0)
                    {
                        if ((ArenaSystem.ArenaActive && !NPC.Hitbox.Intersects(ArenaSystem.ArenaBoundsWorld)) || Collision.SolidCollision(NPC.Center - Vector2.One * 0.5f, 1, 1))
                            IsStuck();
                    }
                    NPC.LookAtEntity(attacker);
                    NPC.noGravity = false;
                    NPC.gravity *= 2;
                    wallClinged = false;

                    if (AITimer >= 0)
                    {
                        bool far = attacker.DistanceSQ(NPC.Center) > 800 * 800;
                        int chance = far ? 2 : 5;

                        if (Main.rand.NextBool(chance) && NPC.DistanceSQ(attacker.Center) > 600 * 600)
                        {
                            AttackVariant = 1;
                            JumpTo();
                            AITimer += 30;
                            break;
                        }
                        if (phase <= 0 && !noBlade)
                        {
                            if (aniType != IDLE)
                                SwapAnimation(IDLE);

                            NPCHelper.HorizontallyMove(NPC, attacker.Center, .4f, 8f, 12, 4, false, attacker);
                        }
                        else
                        {
                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X = 0;
                        }
                    }
                    if (AITimer++ > (phase == 0 ? 20 : 10))
                    {
                        AttackChoice();
                        break;
                    }
                    break;
                case ActionState.Wall_Idle:
                    if (!player.active || player.dead)
                    {
                        NPC.TargetClosest(false);
                        player = Main.player[NPC.target];
                        if (!player.active || player.dead)
                        {
                            NPC.velocity.X = 0;
                            AIState = ActionState.PlayerKilled;
                            ResetVars();
                            break;
                        }
                    }

                    ClingToWall();

                    Vector2 v = default;
                    bool nothingToGrabL = NPC.spriteDirection == 1 && (!BaseAI.HitTileOnSide(NPC.TopLeft, 2, NPC.height / 3, 0, ref v));
                    bool nothingToGrabR = NPC.spriteDirection == -1 && (!BaseAI.HitTileOnSide(NPC.TopRight - new Vector2(2, 0), 2, NPC.height / 3, 1, ref v));
                    if (nothingToGrabL || nothingToGrabR)
                    {
                        AIState = ActionState.Idle;
                        wallClinged = false;
                        ResetVars();
                        break;
                    }
                    if (AITimer++ > (phase == 0 ? 20 : 10))
                    {
                        AttackChoice();
                    }
                    break;
                case ActionState.MidairMove:
                    switch (TimerRand)
                    {
                        case 0:
                            JumpTo();
                            SwapAnimation(IDLE);
                            AIState = ActionState.MidairMove;
                            ResetVars(2);
                            AITimer = -60;
                            break;
                        case 1:
                            JumpToWall((int)AttackVariant);
                            SwapAnimation(IDLE);
                            AIState = ActionState.MidairMove;
                            ResetVars(2);
                            break;
                        case 2: //landing
                            NPC.MaxFallSpeedMultiplier *= 2;
                            NPC.gravity *= 2;
                            NPC.noGravity = false;
                            wallClinged = false;
                            if (Landing())
                            {
                                ResetVars();
                                break;
                            }
                            else if (AITimer++ > 45)
                            {
                                AIState = ActionState.MidairMove;
                                StompEffect();
                                ResetVars(1, CalculateDirection(true));
                                break;
                            }
                            if (NPC.velocity.X > 17f)
                                NPC.velocity.X *= 0.98f;
                            if ((ArenaSystem.ArenaActive && !NPC.Hitbox.Intersects(ArenaSystem.ArenaBoundsWorld)) || Collision.SolidCollision(NPC.Center - Vector2.One * 0.5f, 1, 1))
                                IsStuck();
                            break;
                    }
                    break;

                case ActionState.RapidStabs:
                    DoRapidStab();
                    break;
                case ActionState.ChargeSlash:
                    DoChargeSlash();
                    break;
                case ActionState.DrillRush:
                    DoDrillRush();
                    break;
                case ActionState.EmeraldGreatblade:
                    DoEmeraldGreatBlade();
                    break;
                case ActionState.ForwardSpike:
                    DoForwardSpike();
                    break;
                case ActionState.DownwardThrust:
                    DoDownwardThrust();
                    break;
                case ActionState.EmeraldGrab:
                    DoEmeraldGrab();
                    break;
                case ActionState.RapidDrillRush:
                    DoRapidDrillRush();
                    break;

                case ActionState.EmeraldStream:
                    DoEmeraldStream();
                    break;
                case ActionState.PsychicSlash:
                    DoPsyChicSlash();
                    break;
                case ActionState.CastBarrier:
                    CastBarrier();
                    break;
                case ActionState.EmeraldSlab:
                    DoEmeraldSlab();
                    break;
                case ActionState.EmeraldGleam:
                    DoEmeraldGleam();
                    break;
                case ActionState.EmeraldWardTrap:
                    CastWardTrap();
                    break;
                case ActionState.TimeBubble:
                    CastTimeBubble();
                    break;
                case ActionState.ThrowBasalts:
                    ThrowBasalts();
                    break;
                case ActionState.GiantEmeraldPillar:
                    GiantEmeraldPillar();
                    break;
                case ActionState.EmeraldSkewer:
                    DoEmeraldSkewer();
                    break;
                case ActionState.ChronoBlitz:
                    DoChronoBlitz();
                    break;
                case ActionState.ChronoBlitzLite:
                    DoChronoBlitzLite();
                    break;

                case ActionState.Phase2Transition:
                    if (AITimer++ >= 120)
                    {
                        phase = 1;
                        AIState = ActionState.Idle;
                        SwapAnimation(IDLE);
                        ResetVars(0);
                    }
                    break;
                case ActionState.Phase3Transition:
                    switch (TimerRand)
                    {
                        default:
                            foreach (Projectile proj in Main.ActiveProjectiles)
                            {
                                if (proj.ModProjectile is FoolBoss_P2_CrystalShard or FoolBoss_P2_CrystalSpike or FoolBoss_P2_Emerald_Slab or FoolBoss_P2_GiantCrystalPillar or FoolBoss_P2_SlateSpike or FoolBoss_P2_SplittingSlash_Proj or FoolBoss_P2_TimeBubble or FoolBoss_P2_WardTrap or FoolBoss_P2_GleamCharge or FoolBoss_P2_LineTelegraph)
                                {
                                    proj.Kill();
                                }
                            }

                            NPC.dontTakeDamage = true;
                            NPC.velocity *= 0;

                            NPC.noTileCollide = true;
                            NPC.noGravity = true;
                            NPC.LookAtEntity(player);

                            if (!Main.dedServ)
                            {
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                                Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool2B")] = 0f;
                                Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool2")] = 0f;
                                Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence")] = 1f;
                            }

                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 100;
                            FadeEffect.StartFadeIn(0.01, true, false, Color.LightGreen * .3f);

                            magicOpacity = 2;
                            if (!Main.dedServ)
                            {
                                SoundEngine.PlaySound(CustomSounds.NebMeteor);
                                SoundEngine.PlaySound(CustomSounds.HeavyMagic1);
                            }

                            string path = "Redemption/Textures/BigFlare";
                            Vector2 pos = NPC.Center;
                            RedeDraw.SpawnExplosion(pos, Color.LightGreen, scale: 1, tex: path, noDust: true, shakeAmount: 0);
                            RedeDraw.SpawnExplosion(pos, Color.LightGreen * .7f, scale: 2, tex: path, noDust: true, shakeAmount: 0);
                            RedeDraw.SpawnExplosion(pos, Color.LightGreen * .5f, scale: 4, tex: path, noDust: true, shakeAmount: 0);
                            RedeDraw.SpawnExplosion(pos, Color.LightGreen * .2f, scale: 6, tex: path, noDust: true, shakeAmount: 0);

                            for (int i = 0; i < 6; i++)
                            {
                                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                                {
                                    PositionInWorld = pos + RedeHelper.Spread(4),
                                    MovementVector = Vector2.Zero
                                });
                            }

                            for (int i = 0; i < 40; i++)
                            {
                                int dustIndex = Dust.NewDust(NPC.Center, NPC.width, NPC.height, DustID.Firework_Green, Scale: 1);
                                Main.dust[dustIndex].velocity *= Main.rand.Next(2, 5);
                                Main.dust[dustIndex].noGravity = false;
                            }
                            for (int i = 0; i < 100; i++)
                            {
                                int dust = Dust.NewDust(NPC.Center - new Vector2(800), 1600, 1600, DustID.GemEmerald, Scale: Main.rand.NextFloat(.8f, 1.8f));
                                Main.dust[dust].noGravity = true;
                                Main.dust[dust].velocity.X = 0;
                                Main.dust[dust].velocity.Y = -Main.rand.NextFloat(1, 3);

                                RedeParticleManager.CreateQuadParticle2(NPC.Center, RedeHelper.PolarVector(Main.rand.NextFloat(10, 100), RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.8f, 1.8f)), new Color(167, 255, 255, 0), Color.LightGreen.WithAlpha(0), Main.rand.Next(60, 180), .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                            }

                            AITimer = 0;
                            TimerRand = 1;

                            NPC.velocity *= 0;
                            SwapAnimation(DEFEAT);
                            NPC.frame.Y = 0;

                            NPC.netUpdate = true;
                            break;
                        case 1:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 8000);
                            if (AITimer <= 40)
                                Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(AITimer / 40f));
                            else
                                Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(1f));

                            if (Main.LocalPlayer.RedemptionScreen().interpolantTimer < 100)
                                Main.LocalPlayer.RedemptionScreen().interpolantTimer += 4;

                            if (AITimer < 30)
                            {
                                if (AITimer % 2 == 0 && Main.rand.NextBool(3))
                                {
                                    SpawnGreenLightning();
                                }
                                posShake2 = 4;
                            }
                            else
                            {
                                NPC.frame.Y = 1;
                                posShake2 = 1;
                            }

                            if (AITimer++ >= 120)
                            {
                                posShake2 = 1;

                                NPC.frame.Y = 2;
                                NPC.noTileCollide = false;
                                NPC.noGravity = false;
                                NPC.rotation += 0.005f * NPC.spriteDirection;
                            }

                            if (AITimer % 5 == 0 && Main.rand.NextBool(3))
                            {
                                SpawnGreenLightning();
                            }

                            if (AITimer > 130 && (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3)))
                            {
                                SwapAnimation(GROUNDED);

                                NPC.rotation = 0;
                                NPC.velocity *= 0;
                                StompEffect();

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 8000);
                            Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(1f));
                            NPC.Redemption().BlockFastForwardDialogue = true;

                            if (AITimer < 120)
                            {
                                if (AITimer % 10 == 0 && Main.rand.NextBool(10))
                                {
                                    SpawnGreenLightning();
                                }
                            }

                            if (AITimer++ == 120)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Fool.P3.0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.Fool.P3.1").Value;
                                string s3 = Mod.GetLocalization("Cutscene.Fool.P3.2").Value;
                                string s4 = Mod.GetLocalization("Cutscene.Fool.P3.3").Value;
                                string s5 = Mod.GetLocalization("Cutscene.Fool.P3.4").Value;
                                string s6 = Mod.GetLocalization("Cutscene.Fool.P3.5").Value;
                                string s7 = Mod.GetLocalization("Cutscene.Fool.P3.6").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.Gray, voice, .05f, 2f, 0f, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, "[@b]...", Color.White, Color.Gray, voice, .1f, 1f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.White, Color.Gray, voice, .04f, 2f, 0f, false, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.White, Color.Gray, voice, .04f, 2f, 0f, false, bubble: Bubble))
                                     .Add(new(NPC, s7, Color.White, Color.Gray, voice, .04f, 2f, 2f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 300)
                            {
                                if (AITimer < 600)
                                    minMagicOpacity = MathHelper.Lerp(1, 0, (AITimer - 300) / 300f);
                                else
                                    minMagicOpacity = 0;
                            }
                            if (AITimer >= 10000)
                            {
                                if (!Main.dedServ)
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool3");

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3 or 4 or 5:
                            musicTimer++;

                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 8000);
                            Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(1f));

                            AITimer++;
                            if (AITimer < 300)
                                minMagicOpacity = MathHelper.Lerp(0, 1, AITimer / 300f);

                            if (AITimer % 10 == 0 && Main.rand.NextBool(10))
                            {
                                SpawnGreenLightning();
                            }

                            if (AITimer == 120)
                            {
                                SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(-2f));
                                SwapAnimation(DESP_RAISE);
                            }
                            if (AITimer >= 120)
                            {
                                if (AITimer % 5 == 0 && Main.rand.NextBool(6))
                                {
                                    SpawnGreenLightning();
                                }

                                RedeParticleManager.CreateAdditiveGlowParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.UnitY * -1, new Vector2(1, 0.1f), Color.LightGreen * NPC.Opacity, 16, entity: NPC);

                                NPC.noGravity = true;
                                if (AITimer < 400)
                                {
                                    clockOpacity = MathHelper.Lerp(0, 1, AITimer / 400f);
                                    magicOpacity = MathHelper.Lerp(0, 2, AITimer / 400f);
                                    NPC.velocity.Y -= 0.005f;
                                }
                                else
                                {
                                    clockOpacity = 1f;
                                    magicOpacity = 2f;
                                    NPC.velocity.Y *= 0.98f;
                                }

                                NPC.velocity.Y = MathHelper.Max(NPC.velocity.Y, -1);
                            }
                            if (AITimer == 400 && TimerRand < 4)
                            {
                                SwapAnimation(DESP_RAISE2);
                            }
                            if (TimerRand == 4)
                            {
                                SwapAnimation(DESP_SHOUT);
                                NPC.frame.Y = 1;

                                for (int i = 0; i < 10; i++)
                                {
                                    SpawnGreenLightning();
                                }
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 100;
                                FadeEffect.StartFadeIn(0.01, true, false, Color.LightGreen * .3f);

                                magicOpacity = 2;
                                if (!Main.dedServ)
                                {
                                    SoundEngine.PlaySound(CustomSounds.NebMeteor);
                                    SoundEngine.PlaySound(CustomSounds.HeavyMagic1);
                                }

                                path = "Redemption/Textures/BigFlare";
                                pos = NPC.Center;
                                RedeDraw.SpawnExplosion(pos, Color.LightGreen, scale: 1, tex: path, noDust: true, shakeAmount: 0);
                                RedeDraw.SpawnExplosion(pos, Color.LightGreen * .7f, scale: 2, tex: path, noDust: true, shakeAmount: 0);
                                RedeDraw.SpawnExplosion(pos, Color.LightGreen * .5f, scale: 4, tex: path, noDust: true, shakeAmount: 0);
                                RedeDraw.SpawnExplosion(pos, Color.LightGreen * .2f, scale: 6, tex: path, noDust: true, shakeAmount: 0);

                                for (int i = 0; i < 6; i++)
                                {
                                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                                    {
                                        PositionInWorld = pos + RedeHelper.Spread(4),
                                        MovementVector = Vector2.Zero
                                    });
                                }

                                for (int i = 0; i < 40; i++)
                                {
                                    int dustIndex = Dust.NewDust(NPC.Center, NPC.width, NPC.height, DustID.Firework_Green, Scale: 1);
                                    Main.dust[dustIndex].velocity *= Main.rand.Next(2, 5);
                                    Main.dust[dustIndex].noGravity = false;
                                }
                                for (int i = 0; i < 100; i++)
                                {
                                    int dust = Dust.NewDust(NPC.Center - new Vector2(800), 1600, 1600, DustID.GemEmerald, Scale: Main.rand.NextFloat(.8f, 1.8f));
                                    Main.dust[dust].noGravity = true;
                                    Main.dust[dust].velocity.X = 0;
                                    Main.dust[dust].velocity.Y = -Main.rand.NextFloat(1, 3);

                                    RedeParticleManager.CreateQuadParticle2(NPC.Center, RedeHelper.PolarVector(Main.rand.NextFloat(10, 100), RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.8f, 1.8f)), new Color(167, 255, 255, 0), Color.LightGreen.WithAlpha(0), Main.rand.Next(60, 180), .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                                }
                                SoundEngine.PlaySound(CustomSounds.EpochWard);
                                RedeDraw.SpawnRing(NPC.Center, Color.LightGreen);

                                phase = 2;
                                magicOpacity = 2;
                                afterimageOpacity = 1;
                                guardPointOpacity = 0.25f;
                                clockOpacity = 1;
                                clockTimer = Main.rand.Next(0, 1800);
                                NPC.life = NPC.lifeMax / 4;

                                TimerRand = 5;
                            }
                            if (TimerRand == 5)
                            {
                                if (AITimer % 10 == 0 && Main.rand.NextBool(10))
                                {
                                    SpawnGreenLightning();
                                }
                            }
                            if (AITimer >= 10000)
                            {
                                SwapAnimation(IDLE);
                                IsStuck();
                                NPC.noGravity = false;

                                NPC.life = NPC.lifeMax / 4;

                                AITimer = 0;
                                TimerRand = 6;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 6:
                            musicTimer++;
                            if (AITimer <= 60)
                                Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1.5f, 1f, EaseFunction.EaseCircularOut.Ease(AITimer / 60f));
                            else
                                Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1.5f, 1f, EaseFunction.EaseCircularOut.Ease(1f));

                            if (Main.LocalPlayer.RedemptionScreen().interpolantTimer > 0)
                                Main.LocalPlayer.RedemptionScreen().interpolantTimer -= 4;

                            if (AITimer++ >= 60)
                            {
                                ResetVars();
                                AIState = ActionState.Desperation_EmeraldSlab;
                                NPC.life = NPC.lifeMax / 4;
                            }
                            break;
                    }
                    break;

                case ActionState.Desperation_EmeraldSlab:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }
                    musicTimer++;
                    FinalEmeraldSlab();
                    break;
                case ActionState.Desperation_GiantEmeraldPillar:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }
                    musicTimer++;
                    FinalGiantEmeraldPillar();
                    break;
                case ActionState.Desperation_EmeraldGreatblade:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }
                    musicTimer++;
                    FinalEmeraldGreatBlade();
                    break;
                case ActionState.Desperation_ChronoArmada:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }
                    musicTimer++;
                    ChronoArmada();
                    break;
                case ActionState.Desperation_EmeraldGleam:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }
                    musicTimer++;
                    FinalEmeraldGleam();
                    break;
                case ActionState.Desperation_RapidDrillRush:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }
                    musicTimer++;
                    FinalDrillRush();
                    break;
                case ActionState.Desperation_TimeBubble:
                    musicTimer++;
                    FinalTimeBubble();
                    break;

                case ActionState.Defeat:
                    switch (TimerRand)
                    {
                        default:
                            foreach (Projectile proj in Main.ActiveProjectiles)
                            {
                                if (proj.ModProjectile is FoolBoss_P2_CrystalShard or FoolBoss_P2_CrystalSpike or FoolBoss_P2_Emerald_Slab or FoolBoss_P2_GiantCrystalPillar or FoolBoss_P2_SlateSpike or FoolBoss_P2_SplittingSlash_Proj or FoolBoss_P2_TimeBubble or FoolBoss_P2_WardTrap)
                                {
                                    proj.Kill();
                                }
                            }

                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 100;
                            FadeEffect.StartFadeIn(0.01, true, false, Color.LightGreen * .3f);

                            magicOpacity = 2;
                            SoundEngine.PlaySound(CustomSounds.SmashCriticalHit.WithPitchOffset(-.5f));
                            SoundEngine.PlaySound(CustomSounds.NebMeteor);
                            SoundEngine.PlaySound(CustomSounds.HeavyMagic1);

                            string path = "Redemption/Textures/BigFlare";
                            Vector2 pos = NPC.Center;
                            RedeDraw.SpawnExplosion(pos, Color.LightGreen, scale: 1, tex: path, noDust: true, shakeAmount: 0);
                            RedeDraw.SpawnExplosion(pos, Color.LightGreen * .7f, scale: 2, tex: path, noDust: true, shakeAmount: 0);
                            RedeDraw.SpawnExplosion(pos, Color.LightGreen * .5f, scale: 4, tex: path, noDust: true, shakeAmount: 0);
                            RedeDraw.SpawnExplosion(pos, Color.LightGreen * .2f, scale: 6, tex: path, noDust: true, shakeAmount: 0);

                            for (int i = 0; i < 6; i++)
                            {
                                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                                {
                                    PositionInWorld = pos + RedeHelper.Spread(4),
                                    MovementVector = Vector2.Zero
                                });
                            }

                            for (int i = 0; i < 40; i++)
                            {
                                int dustIndex = Dust.NewDust(NPC.Center, NPC.width, NPC.height, DustID.Firework_Green, Scale: 1);
                                Main.dust[dustIndex].velocity *= Main.rand.Next(2, 5);
                                Main.dust[dustIndex].noGravity = false;
                            }
                            for (int i = 0; i < 100; i++)
                            {
                                int dust = Dust.NewDust(NPC.Center - new Vector2(800), 1600, 1600, DustID.GemEmerald, Scale: Main.rand.NextFloat(.8f, 1.8f));
                                Main.dust[dust].noGravity = true;
                                Main.dust[dust].velocity.X = 0;
                                Main.dust[dust].velocity.Y = -Main.rand.NextFloat(1, 3);

                                RedeParticleManager.CreateQuadParticle2(NPC.Center, RedeHelper.PolarVector(Main.rand.NextFloat(10, 100), RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.8f, 1.8f)), new Color(167, 255, 255, 0), Color.LightGreen.WithAlpha(0), Main.rand.Next(60, 180), .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                            }

                            AITimer = 0;
                            TimerRand = 1;

                            NPC.velocity *= 0;
                            SwapAnimation(DEFEAT);
                            NPC.frame.Y = 0;

                            NPC.dontTakeDamage = true;
                            AITimer = 0;
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 8000);
                            if (AITimer <= 40)
                                Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(AITimer / 40f));
                            else
                                Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCircularOut.Ease(1f));

                            if (Main.LocalPlayer.RedemptionScreen().interpolantTimer < 100)
                                Main.LocalPlayer.RedemptionScreen().interpolantTimer += 4;

                            if (AITimer < 60)
                            {
                                if (AITimer % 2 == 0 && Main.rand.NextBool(3))
                                {
                                    SpawnGreenLightning();
                                }
                                posShake2 = 4;
                            }
                            else
                            {
                                NPC.frame.Y = 1;
                                posShake2 = 1;
                            }

                            if (AITimer++ >= 120)
                            {
                                posShake2 = 1;

                                NPC.frame.Y = 2;
                                NPC.noTileCollide = false;
                                NPC.noGravity = false;
                                NPC.rotation += 0.005f * NPC.spriteDirection;
                            }

                            if (AITimer % 5 == 0 && Main.rand.NextBool(3))
                            {
                                SpawnGreenLightning();
                            }

                            if (AITimer > 130 && (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3)))
                            {
                                SwapAnimation(GROUNDED);

                                NPC.rotation = 0;
                                NPC.velocity *= 0;
                                StompEffect();
                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact.WithPitchOffset(-1f));

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 2400, 4800, 0);
                            if (!Main.dedServ && player.TryGetModPlayer(out VignettePlayer vignettePlayer))
                                vignettePlayer.SetVignette(0f, 500, 1, Color.Black, NPC.Center);
                            player.RedemptionScreen().customZoom = 2f;

                            NPC.Redemption().BlockFastForwardDialogue = true;

                            NPC.dontTakeDamage = true;

                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X = 0;
                            else
                                NPC.velocity.X *= .98f;

                            Color color = Color.Black;

                            if (AITimer < 180)
                            {
                                FadeEffect.StartFadeIn(0.003, true, false, color);
                            }
                            if (IsEcho)
                            {
                                if (AITimer++ == 600)
                                {
                                    AITimer = 0;
                                    TimerRand = 3;
                                    NPC.netUpdate = true;
                                }
                                break;
                            }
                            if (AITimer == 300)
                            {
                                if (!Main.dedServ)
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFoolEnd");
                            }
                            if (AITimer++ == 600)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.Fool.Defeat.B1").Value;
                                string s2 = Mod.GetLocalization("Cutscene.Fool.Defeat.B2").Value;
                                string s3 = Mod.GetLocalization("Cutscene.Fool.Defeat.B3").Value;
                                string s4 = Mod.GetLocalization("Cutscene.Fool.Defeat.B4").Value;
                                string s5 = Mod.GetLocalization("Cutscene.Fool.Defeat.B5").Value;
                                string s6 = Mod.GetLocalization("Cutscene.Fool.Defeat.B6").Value;
                                string s7 = Mod.GetLocalization("Cutscene.Fool.Defeat.B7").Value;
                                string s8 = Mod.GetLocalization("Cutscene.Fool.Defeat.B8").Value;
                                string s9 = Mod.GetLocalization("Cutscene.Fool.Defeat.B9").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .05f, 3f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, "...", Color.White, Color.Gray, voice, .1f, 1f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s7, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s8, Color.White, Color.Gray, voice, .05f, 2f, 1f, true, bubble: Bubble))
                                     .Add(new(NPC, s9, Color.White, Color.Gray, voice, .05f, 2f, 2f, true, bubble: Bubble));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 10000)
                            {
                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 2400, 4800, 0);
                            if (!Main.dedServ && player.TryGetModPlayer(out VignettePlayer vignettePlayer2))
                                vignettePlayer2.SetVignette(0f, 500, 1, Color.Black, NPC.Center);

                            player.RedemptionScreen().customZoom = 2f;

                            if (AITimer == 120)
                            {
                                SoundEngine.PlaySound(CustomSounds.Transformation.WithPitchOffset(-0.6f), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.RapturousAdvent.WithPitchOffset(-1f));
                            }
                            float light = Utils.GetLerpValue(180, 480, AITimer, true);
                            if (AITimer++ >= 120)
                            {
                                MoonlordDeathDrama.RequestLight(light, NPC.Center);
                                crumblingTimer++;
                            }
                            if (AITimer >= 480)
                            {
                                for (int i = 0; i < 300; i++)
                                {
                                    int dust = Dust.NewDust(NPC.Center - new Vector2(800), 1600, 1600, DustID.GemEmerald, Scale: Main.rand.NextFloat(.8f, 1.8f));
                                    Main.dust[dust].noGravity = true;
                                    Main.dust[dust].velocity.X = 0;
                                    Main.dust[dust].velocity.Y = -Main.rand.NextFloat(1, 3);

                                    RedeParticleManager.CreateQuadParticle2(NPC.Center + RedeHelper.Spread(1800), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(.8f, 1.8f)), new Color(167, 255, 255, 0), Color.LightGreen.WithAlpha(0), 3000, .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                                }

                                SoundEngine.PlaySound(CustomSounds.EmpyreanAegis.WithPitchOffset(-1f));

                                NPC nPC = new();
                                nPC.SetDefaults(NPCType<FoolBoss>());
                                Main.BestiaryTracker.Kills.RegisterKill(nPC);

                                NPC.dontTakeDamage = false;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    NPC.StrikeInstantKill();
                            }
                            break;
                    }
                    break;
            }
            magicOpacity -= 0.04f;
            afterimageOpacity -= 0.02f;
            afterimageOpacity = MathHelper.Clamp(afterimageOpacity, 0.5f, 1);
            guardPointOpacity = NPC.RedemptionGuard().GuardPoints > 0 ? .25f : 0;
            clockOpacity *= 0.94f;
            clockOpacity = MathHelper.Clamp(clockOpacity, 0, 1);
            handRot = MathHelper.Lerp(0, MathHelper.PiOver2, clockTimer++ / 1800);

            magicOpacity = MathHelper.Clamp(magicOpacity, minMagicOpacity, 2);
            eyeFlareOpacity -= .1f;
            eyeFlareOpacity = MathHelper.Clamp(eyeFlareOpacity, 0, 1);

            if (AIState == ActionState.Defeat)
            {
                magicOpacity = 0;
                afterimageOpacity = 0;
                guardPointOpacity = 0;
            }
        }
        public override void PostAI()
        {
            Lighting.AddLight(NPC.Center, .5f, .5f, .5f);
            if (drillHitStun > 0)
                return;

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = NPC.Center;
            oldRot[0] = NPC.rotation;

            for (int k = oldPillarPos.Length - 1; k > 0; k--)
            {
                oldPillarPos[k] = oldPillarPos[k - 1];
                oldPillarRot[k] = oldPillarRot[k - 1];
            }
            oldPillarPos[0] = pillarPos;
            oldPillarRot[0] = pillarRotation;
            if (pillarOpacity == 0)
                Array.Clear(oldPillarPos);

            suspension--;
            SlashHitboxes();
            AnimationFrames();

            if (phase == 2)
            {
                clockOpacity = 1 * NPC.Opacity;
                magicOpacity = 2 * NPC.Opacity;
                afterimageOpacity = 1 * NPC.Opacity;
                guardPointOpacity = 0.25f * NPC.Opacity;
                RedeParticleManager.CreateAdditiveGlowParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.UnitY * -1, new Vector2(1, 0.1f), Color.LightGreen * NPC.Opacity, 16, entity: NPC);

                NPC.life -= NPC.lifeMax / 20000;
                if (NPC.life <= 0)
                    NPC.life = 1;
            }
        }
    }
}