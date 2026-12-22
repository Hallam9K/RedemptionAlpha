using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public partial class FoolBoss_P2
    {
        private void DoEmeraldStream()
        {
            NPC.velocity *= 0;
            NPC.noGravity = true;
            wallClinged = true;

            if (AITimer == 0)
            {
                magicOpacity = 2;

                SwapAnimation(WALL_CAST_END);
                SoundEngine.PlaySound(CustomSounds.RapturousAdvent.WithPitchOffset(1), NPC.position);
                SoundEngine.PlaySound(CustomSounds.MagicReady, NPC.position);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int proj = Projectile.NewProjectile(null, NPC.Center, NPC.Center.DirectionTo(attacker.Center), ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, attacker.whoAmI, 1, ai2: NPC.whoAmI);
                    FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                    telegraph.TeleMaxTime = 30;
                    telegraph.TeleColor = Color.LightGreen;
                    telegraph.TeleLength = 30;
                    telegraph.TeleWidth = 0.75f;
                }
            }
            if (AITimer == 30)
                shootDirection = NPC.Center.DirectionTo(attacker.Center);

            if (AITimer > 30 && AITimer < 80 && AITimer % 2 == 0)
            {
                Vector2 pos = NPC.Center + shootDirection.RotatedBy(1.57f) * Main.rand.NextFloat(-30, 10);
                Vector2 vel = shootDirection;
                SoundEngine.PlaySound(CustomSounds.Teleport1 with { Pitch = 0.4f }, NPC.position);
                Shoot(pos, ProjectileType<FoolBoss_P2_CrystalShard>(), (int)(NPC.damage * .8f), vel * 15);
                pos += shootDirection * Main.rand.NextFloat(30, 50);
                vel *= Main.rand.NextFloat(5, 10);
                RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(2, 1), Color.LightGreen, 24);
                RedeParticleManager.CreateImpactParticle(pos, vel, .15f, Color.LightGreen, 6);
            }
            if (AITimer++ > 90 && aniType is IDLE or WALL_IDLE)
            {
                if (phase <= 0)
                {
                    AIState = Main.rand.NextBool() ? ActionState.ChargeSlash : ActionState.ForwardSpike;
                    ResetVars(1, 1);
                }
                else
                {
                    AIState = ActionState.EmeraldGrab;
                    ResetVars();
                }
            }
        }
        private void DoPsyChicSlash()
        {
            NPC.velocity *= 0;
            NPC.noGravity = true;
            wallClinged = true;

            if (AITimer == 0)
            {
                magicOpacity = 2;

                SwapAnimation(WALL_CAST_END);
                SoundEngine.PlaySound(CustomSounds.RapturousAdvent.WithPitchOffset(1), NPC.position);
                SoundEngine.PlaySound(CustomSounds.MagicReady, NPC.position);
            }
            if (AITimer is 30 or 40 or 50 or 58 or 66 or 72)
            {
                int num = 1;// Main.rand.Next(1, 3);
                for (int i = 0; i < num; i++)
                {
                    Vector2 offset = RedeHelper.Spread(300);
                    Vector2 pos = attacker.Center + attacker.velocity + offset;
                    Vector2 vel = Vector2.UnitX.RotateRandom(6.28f);
                    Shoot(pos, ProjectileType<FoolBoss_P2_SplittingSlash_Proj2>(), NPC.damage, vel, 40);
                }
            }
            if (phase != 0)
            {
                if (AITimer is 78 or 84 or 90 or 94 or 98 or 102)
                {
                    int num = 1;// Main.rand.Next(1, 3);
                    for (int i = 0; i < num; i++)
                    {
                        Vector2 offset = RedeHelper.Spread(300);
                        Vector2 pos = attacker.Center + attacker.velocity + offset;
                        Vector2 vel = Vector2.UnitX.RotateRandom(6.28f);
                        Shoot(pos, ProjectileType<FoolBoss_P2_SplittingSlash_Proj2>(), NPC.damage, vel, 40);
                    }
                }
            }
            if (AITimer++ > 120 && aniType is IDLE or WALL_IDLE)
            {
                if (phase <= 0)
                {
                    AIState = Main.rand.NextBool() ? ActionState.ChargeSlash : ActionState.ForwardSpike;
                    ResetVars(1, 1);
                }
                else
                {
                    AIState = ActionState.EmeraldGrab;
                    ResetVars();
                }
            }
        }
        private void CastBarrier()
        {
            NPC.velocity *= 0;
            NPC.noGravity = true;
            wallClinged = true;

            if (AITimer == 0)
            {
                magicOpacity = 2;
                SwapAnimation(WALL_CAST_END);
            }
            if (AITimer == 40)
            {
                SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, NPC.position);
                SoundEngine.PlaySound(CustomSounds.EmpyreanAegis, NPC.position);
                SoundEngine.PlaySound(CustomSounds.StoneAura, NPC.position);
                DustHelper.DrawCircle(NPC.Center, DustType<SlateDust>(), 10, 1, 1, 1, 1, nogravity: true);
                NPC.RedemptionGuard().GuardPoints = GuardPointMax;
                NPC.RedemptionGuard().GuardBroken = false;
            }
            if (AITimer++ > 80 && aniType is IDLE or WALL_IDLE)
            {
                AIState = ActionState.Wall_Idle;
                ResetVars();
            }
        }
        Vector2 startPos;
        private void DoEmeraldSlab()
        {
            NPC.maxFallSpeed += 15;
            switch (TimerRand)
            {
                default:
                    if (inAir && !wallClinged)
                    {
                        NPC.velocity.X *= 0.98f;
                        if (Landing(false))
                        {
                            NPC.velocity *= 0;
                            if (aniType == MIDAIR_SPELL)
                                SwapAnimation(UP_SPELL, true);
                        }
                    }
                    if (AITimer == 0)
                    {
                        if (AttackVariant == 0)
                        {
                            SoundEngine.PlaySound(CustomSounds.CrumblingQuake.WithVolumeScale(2f).WithPitchOffset(.3f));
                            if (NPC.velocity.Y == 0)
                                NPC.velocity *= 0;

                            SwapAnimation(NPC.velocity.Y == 0 ? UP_SPELL : MIDAIR_SPELL);
                        }
                        else
                        {
                            NPC.velocity *= 0;
                            NPC.noGravity = true;
                            wallClinged = true;
                            SwapAnimation(WALL_CAST_END);
                        }
                    }
                    if (AITimer == 25)
                    {
                        // create a pile of dirt based on the coordinate of boss
                        float x = ArenaSystem.ArenaOriginWorld.X + Main.rand.Next(601) * (NPC.position.X > ArenaSystem.ArenaOriginWorld.X ? 1 : -1);
                        float y = ArenaSystem.ArenaOriginWorld.Y + (attacker.position.Y > ArenaSystem.ArenaBoundsWorld.Center.Y ? 0 : -ArenaSystem.ArenaBoundsWorld.Height);
                        Vector2 pos = new(x, y);
                        StompEffect();

                        SoundEngine.PlaySound(CustomSounds.RockImpact.WithPitchOffset(-1f), pos);
                        SoundEngine.PlaySound(CustomSounds.GravelSnap.WithPitchOffset(-0.1f), pos);

                        float speed = attacker.position.Y > ArenaSystem.ArenaBoundsWorld.Center.Y ? -30 : 30;
                        Shoot(pos, ProjectileType<FoolBoss_P2_Emerald_Slab>(), NPC.damage, Vector2.UnitY * speed * Main.rand.NextFloat(1, 1.5f));
                    }
                    if (AITimer++ > 45)
                    {
                        SwapAnimation(AttackVariant == 0 ? IDLE : WALL_IDLE);
                        TimerRand = 1;
                        AITimer = -80;
                        clockOpacity = 1;
                        clockTimer = Main.rand.Next(0, 1800);
                    }
                    break;
                case 1: // Jump to emerald slab
                    if (AITimer == 0)
                    {
                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.type != ProjectileType<FoolBoss_P2_Emerald_Slab>())
                                continue;

                            NPC.LookAtEntity(proj);
                            if (NPC.Center.Distance(proj.Center) > 500)
                                JumpToWall(NPC.direction);
                            break;
                        }
                    }
                    if (AITimer < 10)
                    {
                        NPC.rotation = 0;
                        if (inAir && !wallClinged)
                        {
                            Landing(false);
                        }
                        if (!inAir && !wallClinged)
                        {
                            NPC.velocity.X *= 0.94f;
                            SwapAnimation(DOWN_SPELL);
                            NPC.frame.Y = 8;
                            NPC.frameCounter = 0;
                        }
                    }
                    if (AITimer == 9)
                    {
                        NPC.noTileCollide = true;
                    }
                    if (AITimer++ == 10)
                    {
                        SwapAnimation(IDLE);
                        SoundEngine.PlaySound(CustomSounds.BrickHit with { Volume = .4f, Pitch = -0.6f }, NPC.position);

                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.type != ProjectileType<FoolBoss_P2_Emerald_Slab>())
                                continue;

                            NPC.LookAtEntity(proj);
                            targetPos = proj.Center;
                            targetOffset = Vector2.UnitY * -200;
                            break;
                        }
                        float speed = MathHelper.Clamp(NPC.Center.Distance(targetPos + targetOffset) / 30f, 10, 30);
                        NPC.Move(targetPos, speed, 0);
                        StompEffect();
                        ResetVars(2);
                    }
                    break;
                case 2:
                    if (AITimer++ < 90)
                    {
                        NPC.noTileCollide = true;
                        NPC.noGravity = true;
                        targetOffset.Y += 5;

                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.type != ProjectileType<FoolBoss_P2_Emerald_Slab>())
                                continue;

                            if (aniType == MIDAIR_KICK)
                                NPC.rotation = (proj.Center - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? -MathHelper.PiOver2 : MathHelper.Pi + MathHelper.PiOver2);

                            if (NPC.Center.Distance(proj.Center) < 400)
                            {
                                if (proj.ai[1]++ == 0)
                                {
                                    SwapAnimation(MIDAIR_KICK);

                                    RedeParticleManager.CreatePulseParticle(NPC.Center, NPC.velocity * -0.2f, NPC.velocity.ToRotation(), new Vector2(.25f, 1), Color.LightGreen, 5, 1, 10);

                                    proj.velocity = proj.Center.DirectionTo(attacker.Center) * 36;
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
                                if (proj.ai[1] < 30)
                                {
                                    NPC.Center = Vector2.Lerp(startPos, proj.Center - proj.velocity, EaseFunction.EaseQuarticOut.Ease(proj.ai[1] / 40f));
                                }
                                else
                                {
                                    AITimer = 90;
                                    NPC.velocity = -proj.velocity / 3;
                                    NPC.netUpdate = true;
                                }
                                break;
                            }
                            else if (AITimer == 40)
                            {
                                NPC.Move(targetPos, 20, 0);
                                StompEffect();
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

                        if (AITimer % 90 == 0 && !Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);

                        NPC.velocity.Y += 0.5f;
                        wallClinged = false;
                        if (Landing())
                        {
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, NPC.position);
                            ResetVars();
                            AITimer = -30;
                        }
                        if (AITimer >= 100)
                        {
                            AIState = ActionState.MidairMove;
                            ResetVars(2);
                        }
                    }
                    break;
            }
        }
        private void DoEmeraldGleam()
        {
            switch (TimerRand)
            {
                default:
                    if (ArenaSystem.ArenaActive)
                    {
                        afterimageOpacity = 1;
                        if (wallJumped || MathF.Abs(NPC.Center.X - ArenaSystem.ArenaOriginWorld.X) > 600 || MathF.Abs(NPC.Center.Y - ArenaSystem.ArenaOriginWorld.Y) > 300)
                        {
                            JumpTo();
                            NPC.velocity.Y *= 1.2f;
                        }
                    }
                    NPC.LookAtEntity(attacker);

                    TimerRand = 1;
                    NPC.netUpdate = true;
                    break;
                case 1:
                    NPC.MaxFallSpeedMultiplier *= 5;
                    NPC.gravity *= 2;
                    if (Landing(false))
                    {
                        AIState = ActionState.EmeraldGleam;
                        ResetVars(2);
                        NPC.velocity.X = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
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
                        if (phase == 0)
                        {
                            Shoot(NPC.Center, ProjectileType<FoolBoss_P2_GleamCharge>(), (int)(NPC.damage * .8f), Vector2.Zero);
                        }
                        else
                        {
                            Shoot(NPC.Center, ProjectileType<FoolBoss_P2_GleamCharge>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, 1);
                            Shoot(NPC.Center, ProjectileType<FoolBoss_P2_GleamCharge>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, -1);
                        }
                    }
                    if (AITimer == 90)
                    {
                        magicOpacity = 2;

                        SoundEngine.PlaySound(CustomSounds.JudgmentCross.WithPitchOffset(0f), NPC.position);

                        SwapAnimation(MIDAIR_THROW);
                        afterimageOpacity = 1;
                        // jump to specific spot of the arena
                        NPC.velocity = Vector2.UnitY * -50; //test

                        StompEffect();
                    }
                    if (AITimer > 90)
                    {
                        NPC.noGravity = true;
                        NPC.velocity *= 0.94f;
                        afterimageOpacity *= 0.95f;
                    }
                    if (AITimer++ == 120)
                    {
                        if (phase == 1 && NPC.life < NPC.lifeMax / 10)
                        {
                            ResetVars();
                            pillarOpacity = 0;
                            gleamFlare = false;
                            wackyRotation = false;
                            NPC.rotation = 0;
                            NPC.life = 10;
                            TimerRand = 0;
                            NPC.frame.X = 0;
                            SwapAnimation(DEFEAT);
                            AIState = ActionState.Phase3Transition;
                            NPC.netUpdate = true;
                            break;
                        }

                        SoundEngine.PlaySound(CustomSounds.Saint2, NPC.position);

                        NPC.noGravity = false;
                        NPC.velocity = NPC.Center.DirectionTo(attacker.Center) * -14;
                        NPC.velocity.Y -= 5;

                        SwapAnimation(IDLE);
                        AIState = ActionState.MidairMove;
                        ResetVars(2);
                    }
                    break;
            }
        }
        private void CastWardTrap()
        {
            switch (TimerRand)
            {
                default:
                    if (inAir && !wallClinged)
                    {
                        NPC.velocity.X *= 0.98f;
                        if (Landing(false))
                        {
                            NPC.velocity *= 0;
                            if (aniType == MIDAIR_SPELL)
                                SwapAnimation(UP_SPELL, true);
                        }
                    }
                    if (AITimer == 0)
                    {
                        if (AttackVariant == 0)
                        {
                            if (NPC.velocity.Y == 0)
                                NPC.velocity *= 0;

                            SwapAnimation(NPC.velocity.Y == 0 ? UP_SPELL : MIDAIR_SPELL);
                        }
                        else
                        {
                            NPC.velocity *= 0;
                            NPC.noGravity = true;
                            wallClinged = true;
                            SwapAnimation(WALL_CAST_END);
                        }
                    }
                    if (AITimer is 20)
                    {
                        SoundEngine.PlaySound(CustomSounds.SeleneGrace.WithPitchOffset(0.5f));

                        Vector2 pos = ArenaSystem.ArenaBoundsWorld.Center.ToVector2();
                        int pattern = Main.rand.Next(3);
                        switch (pattern)
                        {
                            default:
                                for (int i = 0; i < 4; i++)
                                {
                                    Vector2 offset = RedeHelper.PolarVector(500, i / 4f * MathF.Tau);
                                    Vector2 spawnPos = pos + offset;
                                    Shoot(spawnPos, ProjectileType<FoolBoss_P2_WardTrap>(), NPC.damage, offset.RotatedBy(MathF.PI / 4f));
                                }
                                break;
                            case 1:
                                for (int i = 0; i < 4; i++)
                                {
                                    Vector2 offset = RedeHelper.PolarVector(500, MathF.PI / 4f + i / 4f * MathF.Tau);
                                    Vector2 spawnPos = pos + offset;
                                    Shoot(spawnPos, ProjectileType<FoolBoss_P2_WardTrap>(), NPC.damage, offset.RotatedBy(MathF.PI / 4f));
                                }
                                break;
                            case 2:
                                float angle = Main.rand.NextFloat(6.28f);
                                for (int i = 0; i < 4; i++)
                                {
                                    Vector2 offset = RedeHelper.PolarVector(-600 + 400 * i, angle);
                                    Vector2 spawnPos = pos + offset;
                                    Shoot(spawnPos, ProjectileType<FoolBoss_P2_WardTrap>(), NPC.damage, offset.RotatedBy(MathF.PI / 2f));
                                }
                                break;
                        }
                    }
                    if (AITimer is 40 && phase != 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.SeleneGrace.WithPitchOffset(0.5f));

                        Vector2 pos = ArenaSystem.ArenaBoundsWorld.Center.ToVector2();
                        int pattern = Main.rand.Next(4);
                        switch (pattern)
                        {
                            default:
                                for (int i = -1; i < 2; i += 2)
                                {
                                    Vector2 spawnPos = pos;
                                    Shoot(spawnPos, ProjectileType<FoolBoss_P2_WardTrap>(), NPC.damage, Vector2.UnitX.RotatedBy(MathF.PI / 4f * i));
                                }
                                break;
                            case 1:
                                for (int i = 0; i < 2; i++)
                                {
                                    Vector2 spawnPos = pos;
                                    Shoot(spawnPos, ProjectileType<FoolBoss_P2_WardTrap>(), NPC.damage, Vector2.UnitX.RotatedBy(MathF.PI / 2f * i));
                                }
                                break;
                            case 2:
                                for (int i = 0; i < 4; i++)
                                {
                                    Vector2 offset = RedeHelper.PolarVector(500, i / 4f * MathF.Tau);
                                    Vector2 spawnPos = pos + offset;
                                    Shoot(spawnPos, ProjectileType<FoolBoss_P2_WardTrap>(), NPC.damage, offset.RotatedBy(MathF.PI / 2f));
                                }
                                break;
                            case 3:
                                for (int i = 0; i < 4; i++)
                                {
                                    Vector2 offset = RedeHelper.PolarVector(500, MathF.PI / 4f + i / 4f * MathF.Tau);
                                    Vector2 spawnPos = pos + offset;
                                    Shoot(spawnPos, ProjectileType<FoolBoss_P2_WardTrap>(), NPC.damage, offset.RotatedBy(MathF.PI / 2f));
                                }
                                break;
                        }
                    }
                    if (AITimer++ > 60)
                    {
                        if (AttackVariant == 1 || wallClinged)
                        {
                            AIState = ActionState.EmeraldStream;
                            ResetVars(1);
                            break;
                        }
                        else
                        {
                            wallJumped = false;
                            JumpToWall(CalculateDirection(true));
                            NPC.velocity.Y *= 1.2f;

                            AIState = ActionState.MidairMove;
                            AITimer = -20;
                            ResetVars(2);
                            break;
                        }
                    }
                    break;
            }
        }
        private void CastTimeBubble()
        {
            if (inAir && !wallClinged)
            {
                NPC.velocity.X *= 0.98f;
                if (Landing(false))
                {
                    NPC.velocity *= 0;
                    if (aniType == MIDAIR_SPELL)
                        SwapAnimation(UP_SPELL, true);
                }
            }
            if (AITimer == 0)
            {
                if (AttackVariant == 0)
                {
                    if (NPC.velocity.Y == 0)
                        NPC.velocity *= 0;

                    SwapAnimation(NPC.velocity.Y == 0 ? UP_SPELL : MIDAIR_SPELL);
                }
                else
                {
                    NPC.velocity *= 0;
                    NPC.noGravity = true;
                    wallClinged = true;
                    SwapAnimation(WALL_CAST_END);
                }
            }
            if (AITimer == 25)
            {
                // spread bunch of time bubbles on specific spot of arena
                Vector2 pos = ArenaSystem.ArenaBoundsWorld.Center.ToVector2();
                for (int i = -5; i < 6; i += 2)
                {
                    SoundEngine.PlaySound(CustomSounds.TemporalGears.WithVolumeScale(0.4f) with { MaxInstances = 6 }, pos + new Vector2(150 * i + Main.rand.Next(100, 201), 0));
                    Shoot(pos + new Vector2(150 * i + Main.rand.Next(100, 201), 0), ProjectileType<FoolBoss_P2_TimeBubble>(), NPC.damage, Vector2.Zero);
                }
            }
            if (AITimer++ > 60)
            {
                SwapAnimation(IDLE);
                AIState = ActionState.EmeraldGleam;
                ResetVars();

                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type == ProjectileType<FoolBoss_P2_Emerald_Slab>() && proj.velocity.Length() < 4f && proj.ai[0] <= 2)
                    {
                        if (proj.Distance(NPC.Center) < 500f)
                        {
                            AIState = ActionState.EmeraldSlab;
                            JumpTo();
                            ResetVars(1);
                            break;
                        }
                    }
                }
            }
        }
        private void ThrowBasalts()
        {
            if (AITimer == 0)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int tele = Projectile.NewProjectile(null, NPC.Center, NPC.velocity, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, attacker.whoAmI, 1, ai2: NPC.whoAmI);
                    FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[tele].ModProjectile;
                    telegraph.hostToFollow = NPC;
                    telegraph.TeleMaxTime = 20;
                    telegraph.TeleColor = Color.Orange;
                    telegraph.TeleLength = 10;
                    telegraph.TeleWidth = 3f;
                }
            }
            int timerMax = 40;
            switch (AttackVariant)
            {
                default: //start on floor
                    if (AITimer == 0)
                    {
                        SwapAnimation(MIDAIR_THROW);
                        NPC.LookAtEntity(attacker);
                        JumpToWall(NPC.direction);
                        NPC.LookAtEntity(attacker);
                        NPC.velocity.X *= 0.5f;
                        StompEffect();
                    }
                    if (AITimer < timerMax)
                    {
                        if (AITimer > timerMax - 10)
                        {
                            if (MathF.Abs(NPC.Center.X - attacker.Center.X) < 350 || AITimer == timerMax - 1)
                            {
                                foreach (Projectile proj in Main.ActiveProjectiles)
                                {
                                    if (proj.type == ProjectileType<FoolBoss_P2_Basalt>() && proj.localAI[0] == 2)
                                        proj.localAI[0] = 3;
                                }
                                NPC.velocity = NPC.Center.DirectionTo(attacker.Center) * -16;
                                AITimer = timerMax;
                            }
                        }
                    }
                    break;
                case 1: //start at wall
                    if (AITimer == 0)
                    {
                        SwapAnimation(MIDAIR_THROW);
                        if (!Collision.CanHit(NPC, attacker) || (NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1))
                        {
                            JumpTo();
                            NPC.velocity.X *= 2;
                            attackDelay = 20;
                            break;
                        }
                        NPC.LookAtEntity(attacker);
                        JumpToWall(NPC.direction);
                    }
                    if (AITimer < timerMax)
                    {
                        NPC.LookAtEntity(attacker);
                        if (--attackDelay > 0)
                            return;

                        if (AITimer > timerMax - 20)
                        {
                            if (MathF.Abs(NPC.Center.X - attacker.Center.X) < 250 || AITimer == timerMax - 1)
                            {
                                foreach (Projectile proj in Main.ActiveProjectiles)
                                {
                                    if (proj.type == ProjectileType<FoolBoss_P2_Basalt>() && proj.localAI[0] == 2)
                                        proj.localAI[0] = 3;
                                }
                                NPC.velocity = NPC.Center.DirectionTo(attacker.Center) * -16;
                                AITimer = timerMax;
                            }
                        }
                    }
                    break;
            }
            if (AITimer++ >= timerMax)
            {
                NPC.velocity.X *= 0.94f;

                SwapAnimation(IDLE);
                AIState = ActionState.MidairMove;
                ResetVars(2);
            }
        }
        private void GiantEmeraldPillar()
        {
            //spawn giant emerald pillar at the specific spots of the arena
            Vector2 pos = ArenaSystem.ArenaOriginWorld;
            switch (TimerRand)
            {
                default:
                    if (inAir && !wallClinged)
                    {
                        NPC.velocity.X *= 0.98f;
                        if (Landing(false))
                        {
                            NPC.velocity *= 0;
                            if (aniType == MIDAIR_SPELL)
                                SwapAnimation(UP_SPELL, true);
                        }
                    }
                    if (AITimer == 0)
                    {
                        if (AttackVariant == 0)
                        {
                            if (NPC.velocity.Y == 0)
                                NPC.velocity *= 0;

                            SwapAnimation(NPC.velocity.Y == 0 ? UP_SPELL : MIDAIR_SPELL);
                        }
                        else
                        {
                            NPC.velocity *= 0;
                            NPC.noGravity = true;
                            wallClinged = true;
                            SwapAnimation(WALL_CAST_END);
                        }
                        SpawnVerticalPillar(-800, 90);
                        SpawnVerticalPillar(MathHelper.Clamp(attacker.Center.X - pos.X, -500, 500), 90);
                        SpawnVerticalPillar(800, 90);
                    }
                    if (AITimer == 45)
                    {
                        SpawnHorizontalPillar(-200, 90);
                        SpawnHorizontalPillar(MathHelper.Clamp(attacker.Center.Y - pos.Y, -1000, -500), 90);
                        SpawnHorizontalPillar(-1300, 90);
                    }
                    if (AITimer++ > 120 && aniType is IDLE or WALL_IDLE)
                    {
                        AIState = ActionState.Idle;
                        if (AttackVariant == 1)
                            AIState = ActionState.Wall_Idle;
                        ResetVars();
                    }
                    break;
                case 1:
                    if (inAir && !wallClinged)
                    {
                        NPC.velocity.X *= 0.98f;
                        if (Landing(false))
                        {
                            NPC.velocity *= 0;
                            if (aniType == MIDAIR_SPELL)
                                SwapAnimation(UP_SPELL, true);
                        }
                    }
                    if (AITimer == 0)
                    {
                        if (AttackVariant == 0)
                        {
                            if (NPC.velocity.Y == 0)
                                NPC.velocity *= 0;

                            SwapAnimation(NPC.velocity.Y == 0 ? UP_SPELL : MIDAIR_SPELL);
                        }
                        else
                        {
                            NPC.velocity *= 0;
                            NPC.noGravity = true;
                            wallClinged = true;
                            SwapAnimation(WALL_CAST_END);
                        }

                        SpawnHorizontalPillar(-200, 90);
                        SpawnHorizontalPillar(MathHelper.Clamp(attacker.Center.Y - pos.Y, -1000, -500), 90);
                        SpawnHorizontalPillar(-1300, 90);
                    }
                    if (AITimer == 45)
                    {
                        SpawnVerticalPillar(-800, 90);
                        SpawnVerticalPillar(MathHelper.Clamp(attacker.Center.X - pos.X, -500, 500), 90);
                        SpawnVerticalPillar(800, 90);
                    }
                    if (AITimer++ > 120 && aniType is IDLE or WALL_IDLE)
                    {
                        AIState = ActionState.Idle;
                        if (AttackVariant == 1)
                            AIState = ActionState.Wall_Idle;
                        ResetVars();
                    }
                    break;
            }
        }
        private void SpawnVerticalPillar(float x, int telegraphDuration = 60)
        {
            Vector2 pos = ArenaSystem.ArenaOriginWorld;
            int dir = Main.rand.NextBool() ? 1 : -1;
            Vector2 offset = dir == 1 ? new Vector2(x, -400) : new Vector2(x, -1200);
            Shoot(pos + offset, ProjectileType<FoolBoss_P2_GiantCrystalPillar>(), NPC.damage, Vector2.UnitY * 200 * dir, 0, telegraphDuration);
        }
        private void SpawnHorizontalPillar(float y, int telegraphDuration = 60)
        {
            Vector2 pos = ArenaSystem.ArenaOriginWorld;
            int dir = -1;
            Vector2 offset = dir == 1 ? new Vector2(250, y) : new Vector2(-100, y);
            Shoot(pos + offset, ProjectileType<FoolBoss_P2_GiantCrystalPillar_Horizontal>(), NPC.damage, Vector2.UnitX * 200 * dir, 0, telegraphDuration);
        }
        private void DoEmeraldSkewer()
        {
            switch (TimerRand)
            {
                default:
                    if (inAir && !wallClinged)
                    {
                        NPC.velocity.X *= 0.98f;
                        if (Landing(false))
                        {
                            NPC.velocity *= 0;
                            if (aniType == MIDAIR_SPELL)
                                SwapAnimation(UP_SPELL, true);
                        }
                    }
                    if (AITimer == 0)
                    {
                        if (AttackVariant == 0)
                        {
                            if (NPC.velocity.Y == 0)
                                NPC.velocity *= 0;

                            SwapAnimation(NPC.velocity.Y == 0 ? UP_SPELL : MIDAIR_SPELL);
                        }
                        else
                        {
                            NPC.velocity *= 0;
                            NPC.noGravity = true;
                            wallClinged = true;
                            SwapAnimation(WALL_CAST_END);
                        }
                    }
                    if (AITimer == 25)
                    {
                        SoundEngine.PlaySound(CustomSounds.CrumblingQuake.WithVolumeScale(2f).WithPitchOffset(.3f));
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 18;
                        for (int i = 0; i < 100; i++)
                        {
                            Vector2 pos = Main.screenPosition + Vector2.UnitY * -200 + Vector2.UnitX * MathHelper.Lerp(0, Main.screenWidth, Main.rand.NextFloat());
                            int dustIndex = Dust.NewDust(pos, 2, 2, DustID.GemEmerald, 0, 5 + 10 * Main.rand.NextFloat(), Scale: 1);
                            Main.dust[dustIndex].noGravity = false;
                            dustIndex = Dust.NewDust(pos, 2, 2, DustType<SlateRubbleDust>(), 0, 5 + 10 * Main.rand.NextFloat(), Scale: 1);
                            Main.dust[dustIndex].noGravity = false;
                            int d = Dust.NewDust(pos, 2, 2, DustType<SlateRubbleDust>(), 0, 5 + 10 * Main.rand.NextFloat(), Scale: 1);
                            Main.dust[d].fadeIn = 300;
                        }
                    }
                    if (AITimer++ > 25)
                    {
                        if (!wallClinged)
                            NPC.LookAtEntity(attacker);

                        TimerRand = 1;
                        AITimer = 0;
                    }
                    break;
                case 1:
                    if (inAir && !wallClinged)
                    {
                        Landing(false);
                    }
                    if (!inAir && !wallClinged)
                    {
                        NPC.velocity.X *= 0.9f;
                        if (aniType == IDLE)
                            SwapAnimation(GROUNDED);
                    }
                    if (AITimer > 25)
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            Vector2 vel = Vector2.UnitX.RotateRandom(6.28f);
                            Vector2 pos = NPC.Center + vel * 75;
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(0.25f, 1), Color.LightGreen, 12);
                        }
                        foreach (Player player in Main.ActivePlayers)
                        {
                            if (player.Distance(NPC.Center) <= 75)
                                player.velocity = NPC.Center.DirectionTo(player.Center) * 4;
                        }
                    }
                    if (AITimer % 5 == 0 && AITimer < 180)
                    {
                        Vector2 pos = Vector2.Lerp(ArenaSystem.ArenaBoundsWorld.Left(), ArenaSystem.ArenaBoundsWorld.Right(), Main.rand.NextFloat(0.125f, 0.925f));
                        Shoot(pos, ProjectileType<FoolBoss_P2_SlateSpike>(), NPC.damage, Vector2.UnitY);
                    }
                    if (AITimer++ > 240)
                    {
                        ResetVars(2);
                    }
                    break;
                case 2:
                    bool slateExist = false;
                    int num = 0;
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.type == ProjectileType<FoolBoss_P2_SlateSpike>() && proj.ai[0] == 1)
                        {
                            proj.ai[0] = 2;
                            proj.localAI[0] = num;
                            num++;
                            slateExist = true;
                        }
                    }
                    if (slateExist)
                    {
                        ResetVars(3, wallClinged ? 1 : 0);
                    }
                    else
                    {
                        SwapAnimation(IDLE);
                        AIState = ActionState.MidairMove;
                        ResetVars(1);
                    }
                    break;
                case 3:
                    int timerMax = 60;
                    switch (AttackVariant)
                    {
                        default: //start on floor
                            if (AITimer == 0)
                            {
                                SwapAnimation(MIDAIR_THROW);
                                NPC.LookAtEntity(attacker, MathF.Abs(NPC.Center.X - attacker.Center.X) < 350);
                                JumpToWall(NPC.direction);
                                NPC.LookAtEntity(attacker);
                                NPC.velocity.X *= 0.5f;
                                StompEffect();
                            }
                            if (AITimer < timerMax)
                            {
                                if (AITimer > timerMax - 10)
                                {
                                    if (MathF.Abs(NPC.Center.X - attacker.Center.X) < 350 || AITimer == timerMax - 1)
                                    {
                                        foreach (Projectile proj in Main.ActiveProjectiles)
                                        {
                                            if (proj.type == ProjectileType<FoolBoss_P2_SlateSpike>() && proj.ai[0] == 2)
                                                proj.ai[0] = 3;
                                        }
                                        NPC.velocity = NPC.Center.DirectionTo(attacker.Center) * -24;
                                        AITimer = timerMax;

                                    }
                                }
                            }
                            break;
                        case 1: //start at wall
                            if (AITimer == 0)
                            {
                                SwapAnimation(MIDAIR_THROW);
                                if (!Collision.CanHit(NPC, attacker) || (NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1))
                                {
                                    JumpTo();
                                    attackDelay = 30;
                                    break;
                                }
                                NPC.LookAtEntity(attacker);
                                JumpToWall(NPC.direction);
                            }
                            if (AITimer < timerMax)
                            {
                                NPC.LookAtEntity(attacker);
                                if (--attackDelay > 0)
                                    break;

                                if (AITimer > timerMax - 10)
                                {
                                    if (MathF.Abs(NPC.Center.X - attacker.Center.X) < 250 || AITimer == timerMax - 1)
                                    {
                                        foreach (Projectile proj in Main.ActiveProjectiles)
                                        {
                                            if (proj.type == ProjectileType<FoolBoss_P2_SlateSpike>() && proj.ai[0] == 2)
                                                proj.ai[0] = 3;
                                        }
                                        NPC.velocity = NPC.Center.DirectionTo(attacker.Center) * -24;
                                        AITimer = timerMax;
                                    }
                                }
                            }
                            break;
                    }
                    if (AITimer++ >= timerMax)
                    {
                        NPC.maxFallSpeed += 25;
                        if (NPC.velocity.X == 0)
                            NPC.rotation.SlowRotation(0, MathHelper.Pi / 30);
                        else
                            NPC.rotation += NPC.velocity.X / 120;

                        if (AITimer % 120 == 0 && !Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);

                        NPC.velocity.Y += 0.5f;
                        if (Landing())
                        {
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, NPC.position);
                            ResetVars();
                            AITimer = -30;
                        }
                    }
                    break;
            }
        }
        private void DoChronoBlitz()
        {
            switch (TimerRand)
            {
                default:
                    NPC.noGravity = false;
                    float bottom = BaseWorldGen.GetFirstTileFloor((int)ArenaSystem.ArenaBoundsWorld.Center.X / 16, (int)ArenaSystem.ArenaBoundsWorld.Center.Y / 16) * 16;
                    Vector2 center = new(ArenaSystem.ArenaOriginWorld.X, bottom);
                    if (AITimer++ == 0)
                    {
                        SwapAnimation(IDLE);
                        NPC.velocity = NPC.GetArcVel(center, 0.4f, 10, 20);
                    }
                    else
                    {
                        if (BaseAI.HitTileOnSide(NPC, 3, true, false))
                        {
                            if (NPC.Center.DistanceSQ(center) > 150 * 150)
                            {
                                NPC.velocity -= Vector2.UnitY * 8;
                                AITimer = 0;
                                break;
                            }
                            else
                            {
                                NPC.velocity *= 0;

                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    break;
                case 1:
                    if (AITimer == 0)
                    {
                        SwapAnimation(GROUNDED);
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            Vector2 arenaCenter = ArenaSystem.ArenaBoundsWorld.Center();
                            int num = 9;
                            for (int i = -num; i <= num; i++)
                            {
                                float x = arenaCenter.X + i * 96;
                                float y = BaseWorldGen.GetFirstTileFloor((int)x / 16, (int)arenaCenter.Y / 16) * 16;
                                Vector2 spawnPos = new(x, y);
                                int proj = Projectile.NewProjectile(null, spawnPos, Vector2.UnitY * -1, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, attacker.whoAmI, ai2: NPC.whoAmI);
                                FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                                telegraph.TeleMaxTime = 60;
                                telegraph.TeleColor = Color.LightGreen;
                                telegraph.TeleColorIntensity = 3;
                                telegraph.TeleLength = 3;
                                telegraph.TeleWidth = 1;
                            }
                        }
                    }
                    if (AITimer == 60)
                    {
                        Vector2 spawn = NPC.Bottom;
                        for (int i = -1; i <= 1; i += 2)
                        {
                            int p = Shoot(spawn + Vector2.UnitX * 40 * i, ProjectileType<FoolBoss_P2_EmeraldWave>(), NPC.damage, new Vector2(1.5f * i, 0), 0, 16);
                            Main.projectile[p].timeLeft = 2400;
                            (Main.projectile[p].ModProjectile as FoolBoss_EmeraldWave).maxTimeLeft = 2400;
                        }
                    }
                    if (AITimer++ >= 120)
                    {
                        NPC.velocity *= 0;
                        SwapAnimation(UP_SPELL);
                        ResetVars(2);
                        clockOpacity = 1;
                        SoundEngine.PlaySound(CustomSounds.EpochWard);
                    }
                    break;
                case 2:
                    ScreenPlayer.CutsceneLock(player, ArenaSystem.ArenaBoundsWorld.Center.ToVector2() + new Vector2(0, 100), ScreenPlayer.CutscenePriority.None, 8000, 8000, 0);

                    if (AITimer++ == 20)
                    {
                        Shoot(ArenaSystem.ArenaBoundsWorld.Center.ToVector2() + new Vector2(0, 300), ProjectileType<FoolBoss_P2_Clock>(), 0, new Vector2(0, -10));
                    }
                    if (AITimer >= 120)
                    {
                        SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(.4f), NPC.position);

                        SwapAnimation(CHARGE_SLASH);
                        NPC.frame.Y = 3;

                        TimerRand = 3;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    ScreenPlayer.CutsceneLock(player, ArenaSystem.ArenaBoundsWorld.Center.ToVector2() + new Vector2(0, 100), ScreenPlayer.CutscenePriority.None, 8000, 8000, 0);

                    afterimageOpacity = 2f;
                    NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);

                    if (AITimer++ <= 6)
                    {
                        if (AITimer == 1)
                        {
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 3;

                            for (int i = 0; i < 5; i++)
                            {
                                Vector2 offset = RedeHelper.Spread(0, 800);
                                Vector2 pos = ArenaSystem.ArenaBoundsWorld.Center.ToVector2() + offset;
                                Vector2 vel = Vector2.UnitX.RotateRandom(6.28f);
                                Shoot(pos, ProjectileType<FoolBoss_P2_SplittingSlash_Proj3>(), NPC.damage, vel, 300);

                                Vector2 randVel = Vector2.One.RotatedByRandom(MathHelper.TwoPi);
                                Vector2 drawPos = attacker.Center + RedeHelper.PolarVector(200, randVel.ToRotation() + MathHelper.PiOver2);
                                RedeParticleManager.CreateSlashParticle(pos, vel * 800, 3f, new(120, 150, 250, 255), 8);
                                RedeDraw.SpawnExplosion(pos, new Color(232, 177, 18) * .3f, 0, 0, noDust: true, scale: 4, tex: "Redemption/Textures/BigFlare", rot: vel.ToRotation());
                            }
                        }

                    }

                    NPC.velocity *= .85f;

                    if (AITimer >= 6)
                    {
                        NPC.LookAtEntity(attacker);

                        AITimer = 0;

                        int repeatCount = 10;
                        if (NPC.localAI[0]++ >= repeatCount)
                        {
                            // Finish
                            SoundEngine.PlaySound(CustomSounds.Rouse);

                            SwapAnimation(IDLE);

                            RedeDraw.SpawnExplosion(NPC.Center, Color.LightGreen, noDust: true, scale: 1f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());

                            SoundEngine.PlaySound(CustomSounds.GuardBreak.WithPitchOffset(.2f), NPC.position);
                            SoundEngine.PlaySound(CustomSounds.Slam1.WithPitchOffset(-.5f), NPC.position);

                            if (Main.netMode != NetmodeID.Server)
                            {
                                for (int i = 0; i < 10; i++)
                                    Gore.NewGore(NPC.GetSource_FromThis(), RedeHelper.RandAreaInEntity(NPC), RedeHelper.Spread(6), Find<ModGore>("Redemption/FoolBoss_SwordShardsGore").Type);
                            }

                            phase = 1;

                            NPC.localAI[0] = 0;
                            NPC.velocity *= 0.2f;
                            NPC.rotation = 0;
                            TimerRand = 4;
                            NPC.netUpdate = true;
                            break;
                        }

                        SwapAnimation(CHARGE_SLASH);
                        NPC.frame.Y = 3;

                        RedeDraw.SpawnExplosion(NPC.Center, new Color(232, 177, 18), shakeAmount: 0, noDust: true, scale: 1, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());

                        SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(.4f), NPC.position);
                        SoundEngine.PlaySound(SoundID.Item71, NPC.position);

                        NPC.velocity = RedeHelper.PolarVector(Main.rand.Next(160, 241), (ArenaSystem.ArenaBoundsWorld.Center.ToVector2() - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.8f, 0.8f));
                        NPC.netUpdate = true;
                    }
                    break;
                case 4:
                    NPC.maxFallSpeed += 15;
                    NPC.rotation = 0;

                    if (Landing(false))
                    {
                        SwapAnimation(GROUNDED);
                        if (wallClinged)
                            SwapAnimation(WALL_IDLE);

                        NPC.velocity.X = 0;
                    }

                    if (AITimer++ >= 135)
                    {
                        NPC.dontTakeDamage = true;

                        AITimer = 0;
                        TimerRand = 5;
                        magicOpacity = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 5:
                    NPC.alpha += 5;

                    NPC.maxFallSpeed += 15;
                    NPC.rotation = 0;

                    if (AITimer++ >= 300)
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

                        NPC.dontTakeDamage = false;

                        NPC.alpha = 0;

                        if (wallClinged)
                            IsStuck();

                        AIState = ActionState.Phase2Transition;
                        SwapAnimation(IDLE);
                        ResetVars();
                    }
                    break;
            }

        }
        private void DoChronoBlitzLite()
        {
            NPC.MaxFallSpeedMultiplier *= 5;
            switch (TimerRand)
            {
                default:
                    if (AttackVariant == 0)
                    {
                        if (AITimer++ == 0)
                        {
                            SwapAnimation(IDLE);
                            JumpTo();
                        }
                        else
                        {
                            if (Landing(false))
                            {
                                NPC.velocity *= 0;
                                SwapAnimation(UP_SPELL);
                                ResetVars(1);
                                clockOpacity = 1;
                                SoundEngine.PlaySound(CustomSounds.TemporalGears, NPC.position);
                            }
                        }
                    }
                    else
                    {
                        NPC.velocity *= 0;
                        NPC.noGravity = true;
                        wallClinged = true;
                        SwapAnimation(WALL_CAST_END);
                        ResetVars(1);
                        clockOpacity = 1;
                        SoundEngine.PlaySound(CustomSounds.TemporalGears, NPC.position);
                    }
                    break;
                case 1:
                    if (AITimer == 20)
                    {
                        Shoot(ArenaSystem.ArenaBoundsWorld.Center.ToVector2(), ProjectileType<FoolBoss_P2_ChronoBlitz>(), 0, Vector2.Zero);
                    }
                    if (AITimer++ == 80)
                    {
                        NPC.Opacity = 0;
                        NPC.dontTakeDamage = true;
                        AITimer = -20;
                        ResetVars(2);
                    }
                    break;
                case 2:
                    int speed = 4;
                    if (++AITimer % speed == 0 && AITimer <= speed * 8 && AITimer >= 0)
                    {
                        int num = Main.rand.Next(1, 3);
                        for (int i = 0; i < num; i++)
                        {
                            Vector2 offset = RedeHelper.Spread(200, 400);
                            if (AITimer == speed * 8)
                                offset = Vector2.Zero;
                            Vector2 pos = attacker.Center + offset;
                            Vector2 vel = Vector2.UnitX.RotateRandom(6.28f);
                            Shoot(pos, ProjectileType<FoolBoss_P2_SplittingSlash_Proj2>(), NPC.damage, vel, 130, AITimer == speed * 8 ? -1 : 0);
                        }
                    }
                    break;
                case 3:
                    NPC.maxFallSpeed += 15;
                    NPC.dontTakeDamage = false;
                    AIState = ActionState.MidairMove;
                    SwapAnimation(IDLE);
                    ResetVars(2);
                    break;
            }

        }
    }
}