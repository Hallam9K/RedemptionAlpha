using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public partial class FoolBoss_P2
    {
        // Remake entirely, 3 slabs that all get kicked at once and shoot out in set pattern
        int slabID = -1;
        private void FinalEmeraldSlab()
        {
            Vector2 pos = ArenaSystem.ArenaOriginWorld;
            clockTimer++;
            switch (TimerRand)
            {
                default:
                    if (AITimer == 0)
                    {
                        SwapAnimation(UP_SPELL);

                        for (int i = -5; i < 6; i += 2)
                        {
                            SoundEngine.PlaySound(CustomSounds.TemporalGears.WithVolumeScale(0.4f) with { MaxInstances = 6 }, pos + new Vector2(150 * i + Main.rand.Next(100, 201), 0));
                            Shoot(ArenaSystem.ArenaBoundsWorld.Center() + new Vector2(150 * i + Main.rand.Next(100, 201), 0), ProjectileType<FoolBoss_P2_TimeBubble>(), NPC.damage, Vector2.Zero);
                        }
                    }
                    if (AITimer is 0 + 20 or 0 + 40 or 0 + 60)
                    {
                        float x = ArenaSystem.ArenaOriginWorld.X + AITimer * 10 - 400;
                        float y = ArenaSystem.ArenaOriginWorld.Y;
                        Vector2 pos2 = new(x, y);

                        SoundEngine.PlaySound(CustomSounds.CrumblingQuake.WithVolumeScale(2f).WithPitchOffset(.3f), pos2);
                        SoundEngine.PlaySound(CustomSounds.RockImpact.WithPitchOffset(-1f), pos2);
                        SoundEngine.PlaySound(CustomSounds.GravelSnap.WithPitchOffset(-0.1f), pos2);

                        float speed = -46f + 12f * MathF.Abs(AITimer - 45) / 20f;
                        Shoot(pos2, ProjectileType<FoolBoss_P2_Emerald_SlabF>(), NPC.damage, Vector2.UnitY * speed, AITimer / 20f - 1);
                    }
                    if (AITimer++ > 0 + 120)
                    {
                        TimerRand = 1;
                        AITimer = -80;
                        clockOpacity = 1;
                        clockTimer = Main.rand.Next(0, 1800);
                    }
                    break;
                case 1:
                    if (AITimer == 0)
                    {
                        NPC.LookAtEntity(attacker);
                    }
                    if (AITimer < 10)
                    {
                        SwapAnimation(DOWN_SPELL);
                        NPC.frame.Y = 8;
                        NPC.frameCounter = 0;
                    }
                    if (AITimer == 9)
                    {
                        NPC.noTileCollide = true;
                    }
                    if (AITimer++ == 10)
                    {
                        SwapAnimation(IDLE);
                        SoundEngine.PlaySound(CustomSounds.BrickHit with { Volume = .4f, Pitch = -0.6f }, NPC.position);

                        NPC.Move(ArenaSystem.ArenaOriginWorld - new Vector2(300, 600), 20, 0);
                        StompEffect();
                        ResetVars(2);
                    }
                    break;
                case 2 or 3 or 4:
                    if (AITimer++ < 90)
                    {
                        NPC.noTileCollide = true;
                        NPC.noGravity = true;
                        targetOffset.Y += 5;

                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.type != ProjectileType<FoolBoss_P2_Emerald_SlabF>())
                                continue;

                            if (aniType == MIDAIR_KICK)
                                NPC.rotation = (proj.Center - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? -MathHelper.PiOver2 : MathHelper.Pi + MathHelper.PiOver2);

                            if (NPC.Center.Distance(proj.Center) < 400 && proj.ai[0] == TimerRand - 2)
                            {
                                if (proj.ai[1]++ == 0)
                                {
                                    SwapAnimation(MIDAIR_KICK);

                                    RedeParticleManager.CreatePulseParticle(NPC.Center, NPC.velocity * -0.2f, NPC.velocity.ToRotation(), new Vector2(.25f, 1), Color.LightGreen, 5, 1, 10);

                                    proj.velocity = Vector2.UnitX.RotatedBy(proj.ai[0] * 6.28f / 3f + 2.4f) * 36;
                                    NPC.LookAtEntity(proj);
                                    startPos = NPC.Center;

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int tele = Projectile.NewProjectile(null, proj.Center, proj.velocity, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, attacker.whoAmI, ai2: NPC.whoAmI);
                                        FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[tele].ModProjectile;
                                        telegraph.hostToFollow = proj;
                                        telegraph.TeleMaxTime = 40;
                                        telegraph.TeleColor = Color.LightGreen;
                                        telegraph.TeleLength = 30;
                                        telegraph.TeleWidth = 2f;
                                    }
                                }
                                if (proj.localAI[0] == 0)
                                {
                                    NPC.Center = Vector2.Lerp(startPos, proj.Center - proj.velocity, EaseFunction.EaseQuarticOut.Ease(proj.ai[1] / 40f));
                                }
                                else
                                {
                                    SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);

                                    AITimer = 90;
                                    NPC.velocity = -proj.velocity / 3;
                                    NPC.netUpdate = true;
                                }
                                break;
                            }
                        }
                    }
                    else
                    {
                        NPC.noGravity = true;
                        NPC.noTileCollide = false;

                        if (NPC.velocity.X == 0)
                            NPC.rotation.SlowRotation(0, MathHelper.Pi / 30);
                        else
                            NPC.rotation += NPC.velocity.X / 120;

                        NPC.velocity.X *= 0.9f;
                        NPC.velocity.Y += 0.5f;
                    }
                    if (AITimer > 105)
                    {
                        if (TimerRand < 4)
                        {
                            StompEffect();
                            NPC.Move(ArenaSystem.ArenaOriginWorld - new Vector2((TimerRand - 2) * 300, 600), 20, 0);
                        }
                        ResetVars(TimerRand + 1);
                    }
                    break;
                case 5:
                    NPC.noGravity = true;
                    NPC.noTileCollide = false;

                    if (NPC.velocity.X == 0)
                        NPC.rotation.SlowRotation(0, MathHelper.Pi / 30);
                    else
                        NPC.rotation += NPC.velocity.X / 120;

                    NPC.velocity.X *= 0.9f;
                    NPC.velocity.Y += 0.5f;

                    if (Landing(false))
                    {
                        SwapAnimation(DOWN_SPELL);
                        AIState = ActionState.Desperation_GiantEmeraldPillar;
                        ResetVars();
                        AITimer = -120;
                    }
                    break;
            }
        }
        private void FinalGiantEmeraldPillar()
        {
            Vector2 pos = ArenaSystem.ArenaOriginWorld;
            clockTimer += 2;
            if (NPC.frame.Y >= 8)
            {
                NPC.frame.Y = 8;
                NPC.frameCounter = 0;
            }
            switch (TimerRand)
            {
                default:
                    NPC.velocity *= 0.94f;
                    if (AITimer == 0)
                    {
                        SwapAnimation(DOWN_SPELL);
                    }
                    if (AITimer++ > 30)
                    {
                        NPC.velocity *= 0;
                        ResetVars(1);
                    }
                    break;
                case 1:
                    if (AITimer is 0 or 40 or 80 or 120 or 160)
                    {
                        if (Main.rand.NextBool())
                            SpawnVerticalPillar(attacker.Center.X - pos.X);
                        else
                            SpawnHorizontalPillar(attacker.Center.Y - pos.Y);
                    }
                    if (AITimer++ > 260)
                    {
                        AITimer = 0;
                        TimerRand = 2;
                    }
                    break;
                case 2:
                    if (AITimer is 0)
                    {
                        SpawnVerticalPillar(-800, 90);
                        SpawnVerticalPillar(MathHelper.Clamp(attacker.Center.X - pos.X, -500, 500), 90);
                        SpawnVerticalPillar(800, 90);
                    }
                    if (AITimer is 40)
                    {
                        SpawnHorizontalPillar(-200, 90);
                        SpawnHorizontalPillar(MathHelper.Clamp(attacker.Center.Y - pos.Y, -1000, -500), 90);
                        SpawnHorizontalPillar(-1300, 90);
                    }
                    if (AITimer is 80)
                    {
                        SpawnVerticalPillar(-400, 90);
                        SpawnVerticalPillar(400, 90);
                        SpawnVerticalPillar(0, 90);
                    }
                    if (AITimer is 120)
                    {
                        SpawnHorizontalPillar(-200, 90);
                        SpawnHorizontalPillar(-800, 90);
                        SpawnHorizontalPillar(-1400, 90);
                    }
                    if (AITimer++ > 250)
                    {
                        AIState = ActionState.Desperation_EmeraldGreatblade;
                        SoundEngine.PlaySound(CustomSounds.EpochWard);
                        ResetVars();
                    }
                    break;
            }
        }
        int swingCount;
        private void FinalEmeraldGreatBlade()
        {
            NPC.MaxFallSpeedMultiplier *= 2;
            NPC.gravity *= 2;
            clockTimer += 3;
            switch (TimerRand)
            {
                default:
                    Vector2 pos = ArenaSystem.ArenaOriginWorld;
                    if (AITimer == 0)
                    {
                        SwapAnimation(UP_SPELL);

                        for (int i = -1; i < 2; i += 2)
                        {
                            int dir = Main.rand.NextBool() ? 1 : -1;
                            Vector2 offset = dir == 1 ? new Vector2(750 * i + 50, -400) : new Vector2(750 * i + 50, -1200);
                            Shoot(pos + offset, ProjectileType<FoolBoss_P2_GiantCrystalPillar_Desperation>(), (int)(NPC.damage * 1.4f), Vector2.UnitY * 200 * dir, i, 60);
                        }
                    }
                    if (AITimer++ > 60)
                    {
                        ResetVars(2);
                    }
                    break;
                case 2:
                    if (AITimer == 0)
                    {
                        SwapAnimation(CONJURE_BLADE);
                        NPC.velocity *= 0;
                    }
                    if (AITimer == 25)
                    {
                        Shoot(NPC.Center + new Vector2(NPC.direction * 27, -50), ProjectileType<FoolBoss_P2_EmeraldGreatblade>(), NPC.damage, Vector2.Zero);
                    }
                    if (AITimer++ > 50 + 25)
                    {
                        SwapAnimation(STOMP);
                        ResetVars(3);
                    }
                    break;
                case 3:
                    NPC.noGravity = false;
                    wallClinged = false;

                    bool pillarCollide = false;
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.type == ProjectileType<FoolBoss_P2_GiantCrystalPillar_Desperation>() && proj.Hitbox.Intersects(NPC.Hitbox))
                            pillarCollide = true;
                    }
                    if (Landing(false) || pillarCollide || AITimer++ == 0)
                    {
                        if (pillarCollide)
                            wallClinged = true;

                        ResetVars(4);
                        AITimer = 0;
                        break;
                    }
                    break;
                case 4:
                    int timerMax = 80;
                    if (AITimer++ == 0)
                    {
                        targetOffset = Vector2.UnitY * -200;

                        SwapAnimation(IDLE);

                        NPC.LookAtEntity(attacker);
                        JumpToWall(-NPC.direction);

                        if (NPC.Center.Y - attacker.Center.Y < -100)
                            NPC.velocity.Y *= -1.2f;
                        else
                            NPC.velocity.Y *= 1.2f;

                        RedeParticleManager.CreatePulseParticle(NPC.Center, NPC.velocity * -0.2f, NPC.velocity.ToRotation(), new Vector2(.25f, 1), Color.LightGreen, 5, 1, 10);
                        attackDelay = 40;
                    }
                    if (AITimer < timerMax)
                    {
                        magicOpacity = 2;

                        if (swingCount >= 5)
                        {
                            ResetVars(5);
                            AITimer = -5;
                            break;
                        }

                        if (--attackDelay > 0)
                        {
                            NPC.LookAtEntity(attacker);
                            if (attackDelay < 8)
                                NPC.velocity *= 0.85f;
                            return;
                        }

                        targetPos.Y += 5;
                        NPC.Move(attacker.Center + targetOffset, 25, 0);
                        NPC.LookByVelocity();

                        if (aniType != MIDAIR_THROW)
                        {
                            NPC.noGravity = true;
                            EyeGlint(Vector2.Zero);
                            SwapAnimation(MIDAIR_THROW);
                            RedeParticleManager.CreatePulseParticle(NPC.Center, NPC.velocity * -0.2f, NPC.velocity.ToRotation(), new Vector2(.25f, 1), Color.LightGreen, 5, 1, 10);
                        }

                        if (NPC.DistanceSQ(attacker.Center) < 500 * 500)
                        {
                            foreach (Projectile proj in Main.ActiveProjectiles)
                            {
                                if (!proj.active || proj.type != ProjectileType<FoolBoss_P2_EmeraldGreatblade>())
                                    continue;

                                proj.localAI[0] = 1;
                                proj.localAI[1] = MathHelper.Clamp(MathF.Sqrt(NPC.DistanceSQ(attacker.Center)) * 0.06f, 20, 30);
                                AITimer = timerMax;

                                targetPos = attacker.Center + attacker.velocity - Vector2.UnitY * 100;
                                NPC.Move(targetPos, 25, 0);

                                RedeParticleManager.CreatePulseParticle(NPC.Center, NPC.velocity * -0.2f, NPC.velocity.ToRotation(), new Vector2(.25f, 1), Color.LightGreen, 5, 1, 10);
                            }
                        }
                    }
                    if (AITimer >= timerMax)
                    {
                        swingCount++;
                        ResetVars(3);
                        AITimer = -30;
                    }
                    break;
                case 5:
                    if (AITimer++ == 0)
                    {
                        AIState = ActionState.Desperation_ChronoArmada;
                        SoundEngine.PlaySound(CustomSounds.EpochWard);
                        ResetVars();
                    }
                    break;
            }
        }
        private void ChronoArmada()
        {
            clockTimer += 4;
            switch (TimerRand)
            {
                default:
                    afterimageOpacity = 2f;
                    if (AITimer == 30)
                    {
                        SwapAnimation(MIDAIR_THROW);
                        NPC.position = ArenaSystem.ArenaOriginWorld;
                        NPC.noGravity = false;
                        NPC.noTileCollide = true;
                    }
                    if (AITimer is 30 or 40 or 50 or 58 or 66 or 72 or 78 or 84 or 90 or 94 or 98 or 102 or 106 or 110 or 114 or 117 or 120)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 1;
                        SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(.4f), NPC.position);
                        SoundEngine.PlaySound(SoundID.Item71, NPC.position);

                        Vector2 npcPos = Vector2.Zero;
                        for (int i = 0; i < 3; i++)
                        {
                            int extra = i == 0 ? 2 : 1;
                            for (int j = 0; j < extra; j++)
                            {
                                Vector2 vel = Vector2.UnitX.RotatedBy(i + 0.1f).RotateRandom(6.28f);
                                float p = Utils.GetLerpValue(30, 120, AITimer, true);
                                float q = EaseFunction.EaseCubicOut.Ease(p);
                                Vector2 pos = ArenaSystem.ArenaBoundsWorld.Center.ToVector2() + RedeHelper.Spread(q * 650, q * 650 + 50);

                                RedeParticleManager.CreateSlashParticle(pos, vel * 800, 3f, new(120, 150, 250, 255), 8);
                                RedeDraw.SpawnExplosion(pos, new Color(232, 177, 18) * .3f, 0, 0, noDust: true, scale: 4, tex: "Redemption/Textures/BigFlare", rot: vel.ToRotation());

                                Shoot(pos, ProjectileType<FoolBoss_P2_SplittingSlash_Proj4>(), NPC.damage, vel, 160 + i * 50 - AITimer, i);
                                npcPos = pos;
                            }
                        }

                        NPC.position = npcPos;
                        NPC.velocity = NPC.Center.DirectionTo(ArenaSystem.ArenaBoundsWorld.Center()) * 240;
                    }
                    if (AITimer++ >= 120)
                    {
                        NPC.noTileCollide = false;
                        NPC.position = Vector2.Lerp(attacker.Center, ArenaSystem.ArenaBoundsWorld.Center(), 0.5f);
                        NPC.LookAtEntity(attacker);
                        JumpToWall(NPC.direction);
                        ResetVars(1);
                    }
                    break;
                case 1:
                    if (AITimer == 0)
                    {
                        SwapAnimation(IDLE);
                        NPC.LookAtEntity(attacker);
                    }
                    if (AITimer == 150)
                    {
                        SoundEngine.PlaySound(CustomSounds.HeavyMagic1.WithPitchOffset(.2f), ArenaSystem.ArenaBoundsWorld.Center());
                        SoundEngine.PlaySound(CustomSounds.ClockRing.WithVolumeScale(2f), ArenaSystem.ArenaBoundsWorld.Center());
                        SoundEngine.PlaySound(CustomSounds.SlowMo.WithVolumeScale(2f), ArenaSystem.ArenaBoundsWorld.Center());
                        Dust d = Dust.NewDustPerfect(ArenaSystem.ArenaBoundsWorld.Center(), DustType<TimeDistortionDust>(), Scale: 80);
                        d.fadeIn = 3;
                    }
                    if (AITimer++ < 350)
                    {
                        wallClinged = false;
                        Landing(false);
                    }
                    else
                    {
                        NPC.noGravity = false;
                        ResetVars(2);
                    }
                    break;
                case 2:
                    if (AITimer == 0)
                    {
                        SwapAnimation(MIDAIR_THROW);
                        EyeGlint(Vector2.Zero);
                        NPC.LookAtEntity(attacker);
                        NPC.velocity = new Vector2(NPC.direction * 8, -12);
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int proj = Projectile.NewProjectile(null, NPC.Center, Vector2.Zero, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, 1, ai2: NPC.whoAmI);
                            FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                            telegraph.hostToFollow = NPC;
                            telegraph.TeleMaxTime = 40;
                            telegraph.TeleColor = Color.LightGreen;
                            telegraph.TeleColorIntensity = 2;
                            telegraph.TeleLength = 50;
                            telegraph.TeleWidth = 1;
                        }
                    }
                    if (AITimer == 40)
                    {
                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.type == ProjectileType<FoolBoss_P2_EmeraldGreatblade>())
                            {
                                proj.ai[1] = 3;
                                proj.velocity = proj.Center.DirectionTo(attacker.Center) * 24;
                            }
                        }
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);
                        SwapAnimation(IDLE);
                        swingCount = 0;
                    }
                    if (AITimer > 40)
                    {
                        NPC.noGravity = true;

                        if (NPC.velocity.X == 0)
                            NPC.rotation.SlowRotation(0, MathHelper.Pi / 30);
                        else
                            NPC.rotation += NPC.velocity.X / 120;

                        NPC.velocity.Y += 0.5f;
                    }
                    if (AITimer++ > 60)
                    {
                        AIState = ActionState.Desperation_EmeraldGleam;
                        ResetVars();
                    }
                    break;
            }
        }
        private void FinalEmeraldGleam()
        {
            clockTimer += 5;
            switch (TimerRand)
            {
                default:
                    NPC.MaxFallSpeedMultiplier *= 5;
                    if (AITimer++ == 0)
                    {
                        SwapAnimation(MIDAIR_SPELL);
                        JumpTo();

                        Vector2 pos = ArenaSystem.ArenaBoundsWorld.Center.ToVector2();
                        for (int i = -5; i < 6; i += 2)
                        {
                            SoundEngine.PlaySound(CustomSounds.TemporalGears.WithVolumeScale(0.4f) with { MaxInstances = 6 }, pos + new Vector2(150 * i + Main.rand.Next(100, 201), 0));
                            Shoot(pos + new Vector2(150 * i + Main.rand.Next(100, 201), 0), ProjectileType<FoolBoss_P2_TimeBubble>(), NPC.damage, Vector2.Zero);
                        }
                    }
                    if (Landing(false))
                    {
                        ResetVars(3);
                        NPC.velocity.X = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    if (AITimer == 0)
                    {
                        magicOpacity = 2;

                        SwapAnimation(DOWN_SPELL);
                        NPC.velocity *= 0;
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge.WithPitchOffset(1f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.MagicReady.WithPitchOffset(-1f), NPC.position);
                    }
                    if (AITimer < 90)
                    {
                        if (NPC.frame.Y == 7)
                        {
                            NPC.frameCounter = 0;
                            if (AITimer < 80)
                                RedeParticleManager.CreateChargeParticle(NPC.Center + RedeHelper.Spread(80, 120), NPC.Center, 3, Color.LightSeaGreen, 12, NPC);
                        }
                    }
                    if (AITimer == 50)
                    {
                        magicOpacity = 2;
                        Shoot(NPC.Center, ProjectileType<FoolBoss_P2_GleamCharge>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, 1);
                        Shoot(NPC.Center, ProjectileType<FoolBoss_P2_GleamCharge>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, -1);
                        Shoot(NPC.Center, ProjectileType<FoolBoss_P2_GleamCharge>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, 1);
                        Shoot(NPC.Center, ProjectileType<FoolBoss_P2_GleamCharge>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, -1);
                    }
                    if (AITimer == 90)
                    {
                        magicOpacity = 2;

                        SoundEngine.PlaySound(CustomSounds.JudgmentCross.WithPitchOffset(0f), NPC.position);

                        SwapAnimation(MIDAIR_THROW);
                        afterimageOpacity = 1;
                        NPC.velocity = Vector2.UnitY * -50;

                        StompEffect();
                    }
                    if (AITimer > 90)
                    {
                        NPC.noGravity = true;
                        NPC.velocity *= 0.94f;
                    }
                    if (AITimer++ >= 120)
                    {
                        SoundEngine.PlaySound(CustomSounds.Saint2, NPC.position);

                        NPC.noGravity = false;
                        NPC.velocity = NPC.Center.DirectionTo(attacker.Center) * -8;
                        NPC.velocity.Y -= 5;

                        SwapAnimation(MIDAIR_THROW);
                        AIState = ActionState.Desperation_RapidDrillRush;
                        ResetVars();
                        AITimer = -120;
                    }
                    break;
            }
        }
        private void FinalDrillRush()
        {
            int charge = 60;
            clockTimer += 6;
            switch (TimerRand)
            {
                default:
                    if (AITimer == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-0.5f), NPC.position);
                        SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(-0.5f).WithVolumeScale(2f), NPC.position);

                        NPC.LookAtEntity(attacker);
                    }
                    if (AITimer is 30 or 45 or 52 or 55 or 57 or 59 or 60)
                    {
                        SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-0.5f + AITimer / 60f), NPC.position);
                        SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(-0.5f + AITimer / 60f).WithVolumeScale(2f), NPC.position);
                    }
                    if (AITimer++ < charge)
                    {
                        for (int i = 0; i < 30; i++)
                        {
                            float distance = Main.rand.Next(25) * 4;
                            Vector2 dustRotation = new Vector2(distance, 0f).RotatedBy(MathHelper.ToRadians(i * 12));
                            Vector2 dustPosition = NPC.Center + dustRotation;
                            Vector2 nextDustPosition = NPC.Center + dustRotation.RotatedBy(MathHelper.ToRadians(-4));
                            Vector2 dustVelocity = dustPosition - nextDustPosition + NPC.velocity;
                            if (Main.rand.NextBool(2))
                            {
                                Dust dust = Dust.NewDustPerfect(dustPosition, DustType<DustSpark>(), dustVelocity, 0, Scale: 1.5f);
                                dust.color = !noBlade ? new Color(232, 177, 18) : new Color(18, 255, 150);
                                dust.noGravity = true;
                                dust.alpha += 10;
                                dust.rotation = dustRotation.ToRotation();
                            }
                        }

                        if (aniType == MIDAIR_THROW)
                        {
                            NPC.LookAtEntity(attacker);
                            if (NPC.velocity.Y == 0)
                                NPC.rotation = 0;
                            else
                                NPC.rotation = (attacker.Center - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? 0 : MathHelper.Pi);
                        }

                        NPC.velocity.X *= 0.94f;
                        NPC.GravityMultiplier *= 0.5f;
                    }
                    else
                    {
                        AITimer = 20;
                        TimerRand = 1;
                    }
                    break;
                case <= 8:
                    NPC.noTileCollide = true;
                    charge = 20;
                    if (AITimer < 0)
                    {
                        NPC.velocity *= 0.91f;
                    }
                    if (AITimer == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-0.5f), NPC.position);
                        SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(-0.5f).WithVolumeScale(2f), NPC.position);

                        NPC.LookAtEntity(attacker);
                        SwapAnimation(MIDAIR_THROW);
                    }
                    if (AITimer < charge)
                    {
                        for (int i = 0; i < 30; i++)
                        {
                            float distance = Main.rand.Next(25) * 4;
                            Vector2 dustRotation = new Vector2(distance, 0f).RotatedBy(MathHelper.ToRadians(i * 12));
                            Vector2 dustPosition = NPC.Center + dustRotation;
                            Vector2 nextDustPosition = NPC.Center + dustRotation.RotatedBy(MathHelper.ToRadians(-4));
                            Vector2 dustVelocity = dustPosition - nextDustPosition + NPC.velocity;
                            if (Main.rand.NextBool(2))
                            {
                                Dust dust = Dust.NewDustPerfect(dustPosition, DustType<DustSpark>(), dustVelocity, 0, Scale: 1.5f);
                                dust.color = !noBlade ? new Color(232, 177, 18) : new Color(18, 255, 150);
                                dust.noGravity = true;
                                dust.alpha += 10;
                                dust.rotation = dustRotation.ToRotation();
                            }
                        }

                        if (aniType == MIDAIR_THROW)
                        {
                            NPC.LookAtEntity(attacker);
                            if (NPC.velocity.Y == 0)
                                NPC.rotation = 0;
                            else
                                NPC.rotation = (attacker.Center - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? 0 : MathHelper.Pi);
                        }
                        NPC.velocity.X *= 0.9f;
                        NPC.GravityMultiplier *= 0.5f;
                    }
                    if (AITimer == charge)
                    {
                        SwapAnimation(DRILLRUSH);
                        SoundEngine.PlaySound(CustomSounds.Swoosh1, NPC.position);

                        NPC.Move(attacker.Center, 30, 0);
                        NPC.rotation = NPC.velocity.ToRotation() + 1.57f;

                        afterimageOpacity = 1;
                        for (int k = oldPos.Length - 1; k >= 0; k--)
                            oldRot[k] = NPC.rotation;
                    }
                    if (AITimer > charge)
                    {
                        afterimageOpacity *= 0.95f;

                        if (NPC.Center.DistanceSQ(attacker.Center) < 500 * 500)
                        {
                            float origRotation = NPC.velocity.ToRotation();
                            float targetRotation = NPC.Center.DirectionTo(attacker.Center).ToRotation();
                            origRotation.SlowRotation(targetRotation, .02f);
                            NPC.velocity = origRotation.ToRotationVector2() * 30;
                        }
                        NPC.rotation = NPC.velocity.ToRotation() + 1.57f;
                        NPC.noGravity = true;
                    }
                    if (AITimer++ > charge + 30)
                    {
                        SwapAnimation(IDLE);
                        AITimer = -10;
                        TimerRand++;
                        if (TimerRand > 6)
                        {
                            NPC.noTileCollide = false;
                            SwapAnimation(IDLE);
                            AIState = ActionState.Desperation_TimeBubble;
                            ResetVars();
                        }
                    }
                    break;
            }
        }
        int musicTimer;
        private void FinalTimeBubble()
        {
            clockTimer += 10;
            switch (TimerRand)
            {
                case 0:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }

                    if (AITimer++ == 0)
                    {
                        NPC.noGravity = false;
                        NPC.velocity *= 0;
                        targetPos = NPC.Center;
                        RedeParticleManager.CreatePulseParticle(NPC.Center + RedeHelper.OffsetWithRotation(NPC, 0, 30), RedeHelper.PolarVector(2, NPC.rotation + MathHelper.PiOver2), NPC.rotation, new Vector2(1.5f, .3f), Color.LightGreen, 5, 1, 16);
                        RedeParticleManager.CreatePulseParticle(NPC.Center + RedeHelper.OffsetWithRotation(NPC, 0, 30), RedeHelper.PolarVector(4, NPC.rotation + MathHelper.PiOver2), NPC.rotation, new Vector2(.7f, .2f), Color.LightGreen, 5, 1, 16);
                    }
                    if (AITimer > 0)
                    {
                        NPC.Center = Vector2.Lerp(targetPos, ArenaSystem.ArenaBoundsWorld.Center.ToVector2(), EaseFunction.EaseCubicOut.Ease(AITimer / 60f));
                    }
                    if (AITimer >= 60)
                    {
                        NPC.noGravity = true;
                        SwapAnimation(MIDAIR_KICK);

                        SoundEngine.PlaySound(CustomSounds.TemporalGears, NPC.position);
                        Shoot(ArenaSystem.ArenaBoundsWorld.Center.ToVector2() + new Vector2(0, 400), ProjectileType<FoolBoss_P2_FinalTimeBubble>(), 0, Vector2.Zero);

                        TimerRand = 1;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        ResetVars();
                        break;
                    }

                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, RedeHelper.CenterPoint(NPC.Center, Main.LocalPlayer.Center), ScreenPlayer.CutscenePriority.None, 3000, 3000, 0);
                    Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.5f, EaseFunction.EaseCubicIn.Ease(AITimer / 1450f));

                    NPC.velocity *= 0.9f;

                    GrabPlayer grabPlayer = player.GetModPlayer<GrabPlayer>();
                    grabPlayer.BeingGrabbed(NPC.whoAmI, CustomSounds.CrystalHit, false);

                    Vector2 playerPos = ArenaSystem.ArenaBoundsWorld.Center.ToVector2() + new Vector2(0, 400) - (player.Size / 2);
                    player.position = Vector2.Lerp(player.position, playerPos, 0.1f) + RedeHelper.Spread(grabPlayer.StruggleCounter / 20f);
                    player.bodyFrame.Y = 5 * player.bodyFrame.Height;
                    player.legFrame.Y = 5 * player.legFrame.Height;

                    if (AITimer == 60)
                    {
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge with { MaxInstances = 0 }, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(-1f) with { MaxInstances = 0 }, NPC.position);
                        Shoot(NPC.Center, ProjectileType<FoolBoss_P2_FinalGleamCharge>(), 0, Vector2.Zero);
                    }
                    if (AITimer % 200 == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(-1f) with { MaxInstances = 0 }, NPC.position);
                    }

                    if (musicTimer >= 5240 || AITimer++ >= 2000)
                    {
                        grabPlayer.Grabbed = false;
                        if (grabPlayer.StruggleCounter >= 50)
                            TimerRand = 3;
                        else
                        {
                            SoundEngine.PlaySound(CustomSounds.HeavyMagic1.WithPitchOffset(-0.6f), NPC.position);
                            SoundEngine.PlaySound(SoundID.Zombie104 with { Pitch = .4f }, NPC.position);
                            TimerRand = 2;
                        }

                        grabPlayer.StruggleCounter = 0;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                // Fail
                case 2:
                    grabPlayer = player.GetModPlayer<GrabPlayer>();
                    grabPlayer.BeingGrabbed(NPC.whoAmI, CustomSounds.CrystalHit, false);

                    player.position = player.oldPosition;
                    player.bodyFrame.Y = 5 * player.bodyFrame.Height;
                    player.legFrame.Y = 5 * player.legFrame.Height;

                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = Math.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 10);

                    gleamFlare = true;

                    if (AITimer % 5 == 0 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Teleport1 with { Pitch = 0.4f }, NPC.position);

                    NPC.velocity.Y = -1;
                    int p = Shoot(NPC.Center + new Vector2(Main.rand.Next(-150, 151), Main.rand.Next(-20, 21)), ProjectileType<FoolBoss_P2_CrystalShard>(), (int)(NPC.damage * 4f), new Vector2(Main.rand.NextFloat(-.1f, .1f), 16));
                    Main.projectile[p].hostile = true;
                    if (AITimer % 2 == 0)
                    {
                        p = Shoot(NPC.Center + new Vector2(Main.rand.Next(-100, 101), Main.rand.Next(-20, 21)), ProjectileType<FoolBoss_P2_CrystalShard>(), (int)(NPC.damage * 4f), new Vector2(Main.rand.NextFloat(-.1f, .1f), 16));
                        Main.projectile[p].hostile = true;
                    }

                    playerDied = true;
                    if (ArenaSystem.ArenaActive)
                        ArenaSystem.DeactivateArena();
                    if (AITimer++ >= 800 || (player.dead && AITimer >= 400))
                    {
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
                        NPC.active = false;
                    }
                    break;
                // Success
                case 3:
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.ModProjectile is FoolBoss_P2_FinalTimeBubble or FoolBoss_P2_FinalGleamCharge)
                            proj.Kill();
                    }

                    if (AITimer++ == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.ClockBreak, player.position);

                        for (int i = 0; i < 60; i++)
                            Dust.NewDust(player.position, player.width, player.height, DustID.Sandnado);
                        for (int i = 0; i < 200; i++)
                        {
                            RedeParticleManager.CreateQuadParticle(player.Center, RedeHelper.PolarVector(20, RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.5f, 1.5f)), new Color(241, 215, 108).WithAlpha(0f), new Color(201, 96, 28).WithAlpha(0f) * 0, 120, .97f);
                            RedeParticleManager.CreateQuadParticle(player.Center, RedeHelper.PolarVector(10, RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.5f, 1.5f)), new Color(241, 215, 108, 0), new Color(201, 96, 28, 0), 300, .97f, 1, Main.rand.NextFloat(.5f, 1.5f));
                        }
                    }
                    ResetVars();
                    pillarOpacity = 0;
                    gleamFlare = false;
                    wackyRotation = false;
                    NPC.rotation = 0;
                    NPC.life = 1;
                    TimerRand = 0;
                    phase = 3;
                    AIState = ActionState.Defeat;
                    NPC.netUpdate = true;
                    break;
            }
        }
    }
}