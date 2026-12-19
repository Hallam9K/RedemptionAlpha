using System;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    private void DoRocketFist()
    {
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        armRotBack = DefaultWackyRot;
        armRotFront = DefaultWackyRot;

        if (armFAniType == ARM_PISTOL || armFAniType == ARM_PISTOL_SHOOT)
            SwapFrontArmAnimation(ARM_PISTOL_END, true);

        ShootPos = new Vector2(300 * NPC.RightOfDir(attacker), -60);
        AITimer++;
        if (AITimer < 100)
        {
            if (NPC.Distance(attacker.Center + ShootPos) < 160 || AITimer > 40)
            {
                AITimer = 100;
                NPC.netUpdate = true;
            }
            else
            {
                NPC.Move(attacker.Center + ShootPos, NPC.Distance(attacker.Center) < 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 20f : 17f, 14f);
            }
        }
        else
        {
            NPC.velocity *= 0.96f;
            if (AITimer is 105 or 125 or 145) SwapBackArmAnimation(ARM_ROCKET_FIST);

            if (AITimer is 120 or 140 or 160)
            {
                Shoot(new Vector2(NPC.Center.X + 15 * NPC.spriteDirection, NPC.Center.Y - 11), ProjectileType<OS_RocketFist>(), NPC.damage, new Vector2(15 * NPC.spriteDirection, 0), CustomSounds.MissileFire1);
                NPC.velocity.X = -2 * NPC.spriteDirection;
            }

            if (AITimer > 200)
            {
                TimerRand = 0;
                chance -= Main.rand.NextFloat(0.03f, 0.1f);
                AITimer = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
    }

    private void DoRocketFistWithPistol()
    {
        armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 30f);
        SnapGunToFiringArea();

        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        armRotBack = DefaultWackyRot;

        if (armFAniType < ARM_PISTOL || armFAniType > ARM_PISTOL_END)
            SwapFrontArmAnimation(ARM_PISTOL);

        ShootPos = new Vector2(300 * NPC.RightOfDir(attacker), -60);
        AITimer++;
        if (AITimer < 100)
        {
            if (NPC.Distance(attacker.Center + ShootPos) < 160 || AITimer > 40)
            {
                TargetPos = Main.rand.NextBool() ? new Vector2(Main.rand.Next(-600, -450), Main.rand.Next(-200, 50)) : new Vector2(Main.rand.Next(450, 600), Main.rand.Next(-200, 50));

                AITimer = 100;
                NPC.netUpdate = true;
            }
            else
            {
                NPC.Move(attacker.Center + ShootPos, NPC.Distance(attacker.Center) < 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 20f : 17f, 14f);
            }
        }
        else
        {
            if (TimerRand < 2)
            {
                TelePredictVector = attacker.Center + TargetPos;
                TelePredictOpacity += .15f;
            }

            NPC.velocity *= 0.96f;
            if (TimerRand % 2 == 0)
            {
                if (AITimer == 105)
                    SwapBackArmAnimation(ARM_ROCKET_FIST);

                if (AITimer == 120)
                {
                    Shoot(PistolPos, ProjectileType<OS_RocketFist>(), NPC.damage, new Vector2(15 * NPC.spriteDirection, 0), CustomSounds.MissileFire1);
                    NPC.velocity.X = -2 * NPC.spriteDirection;
                }
            }
            else
            {
                NPC.Move(attacker.Center + ShootPos, NPC.Distance(attacker.Center) < 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 16f : 6f, 14f);

                if (AITimer % 10 == 0 && ArmsFrame[1] >= 6 && AITimer <= 160)
                {
                    Shoot(PistolPosFront, ProjectileType<OS_PistolBoolet>(), (int)(NPC.damage * .8f), RedeHelper.PolarVector(20 + DmgIncrease, armRotFront + Main.rand.NextFloat(-0.2f, 0.2f)), CustomSounds.NormalShot);
                    SwapFrontArmAnimation(ARM_PISTOL_SHOOT, true);
                }
            }

            if (AITimer > 160)
            {
                if (TimerRand < 2)
                {
                    TelePredictOpacity = 0;
                    Teleport(true, attacker.Center + TargetPos);
                    TimerRand++;
                    AITimer = 0;
                    NPC.netUpdate = true;
                    return;
                }

                TimerRand = 0;
                chance -= Main.rand.NextFloat(0.06f, 0.1f);
                AITimer = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
    }

    private void DoDualPistols()
    {
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 30f);
        SnapGunToFiringArea();
        armRotBack.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 30f);
        SnapGunToFiringArea();

        if (AITimer++ % 20 == 0)
            ShootPos = new Vector2(Main.rand.Next(300, 600) * NPC.RightOfDir(attacker), Main.rand.Next(-120, 120));

        NPC.Move(attacker.Center + ShootPos, NPC.Distance(attacker.Center) < 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 44f : 24f, 30f);

        if (armFAniType < ARM_PISTOL || armFAniType > ARM_PISTOL_END)
            SwapFrontArmAnimation(ARM_PISTOL);
        if (armBAniType < ARM_PISTOL || armBAniType > ARM_PISTOL_END)
            SwapBackArmAnimation(ARM_PISTOL);

        var bonusSpeed = TimerRand;
        if (AITimer % 5 == 0)
        {
            if (TimerRand % 2 == 0)
            {
                if (ArmsFrame[1] >= 6)
                {
                    Shoot(PistolPosFront, ProjectileType<OS_PistolBoolet>(), (int)(NPC.damage * .8f), RedeHelper.PolarVector(10 + DmgIncrease + bonusSpeed, armRotFront + Main.rand.NextFloat(-0.1f, 0.1f)), CustomSounds.NormalShot);
                    SwapFrontArmAnimation(ARM_PISTOL_SHOOT, true);
                }
            }
            else
            {
                if (ArmsFrame[0] >= 6)
                {
                    Shoot(PistolPos, ProjectileType<OS_PistolBoolet>(), (int)(NPC.damage * .8f), RedeHelper.PolarVector(10 + DmgIncrease + bonusSpeed, armRotBack + Main.rand.NextFloat(-0.1f, 0.1f)), CustomSounds.NormalShot.WithPitchOffset(0.1f));
                    SwapBackArmAnimation(ARM_PISTOL_SHOOT, true);
                }
            }

            TimerRand++;
        }

        if (AITimer >= 120)
        {
            TimerRand = 0;
            chance -= Main.rand.NextFloat(0.02f, 0.2f);
            AITimer = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private void DoPistolAndDeflector(int MAX_SPECIAL_ATTACKS)
    {
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        if (AITimer >= 260 && TimerRand <= 500)
        {
            chance -= Main.rand.NextFloat(0.2f, 1f);
            TimerRand = 0;
            AITimer = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }

        switch (TimerRand)
        {
            case 0:
                armRotBack = DefaultWackyRot;
                armRotFront = DefaultWackyRot;

                if (phase < 2 && !RedeHelper.AnyProjectiles(ProjectileType<OS_Shield>()) && Main.rand.NextBool(4) && (player.HeldItem.DamageType == DamageClass.Magic || player.HeldItem.DamageType == DamageClass.Ranged || player.HeldItem.DamageType == DamageClass.Melee || (player.HeldItem.DamageType == GetInstance<RitualistClass>() && player.HeldItem.DamageType != GetInstance<RitualistDaggerClass>())))
                {
                    TimerRand = 1;
                }
                else
                {
                    TimerRand = 0;
                    AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                    AITimer = 0;
                }

                NPC.netUpdate = true;
                break;

            default:
                AITimer++;
                if (AITimer > 260)
                {
                    NPC.velocity *= 0.94f;

                    armRotFront = NPC.DirectionTo(attacker.Center).ToRotation();
                    SnapGunToFiringArea();
                    armRotBack = NPC.DirectionTo(attacker.Center).ToRotation();
                    SnapGunToFiringArea();

                    if (armBAniType < ARM_PISTOL || armBAniType > ARM_PISTOL_END)
                        SwapBackArmAnimation(ARM_PISTOL);
                    if (armFAniType < ARM_PISTOL || armFAniType > ARM_PISTOL_END)
                        SwapFrontArmAnimation(ARM_PISTOL);

                    if (AITimer % (TimerRand >= 1200 ? 3 : 5) == 0)
                    {
                        headFlareOpacity = 1;
                        if (TimerRand % 2 == 0)
                        {
                            if (ArmsFrame[1] >= 6)
                            {
                                Shoot(PistolPosFront, ProjectileType<OS_PistolBoolet>(), (int)(NPC.damage * .8f), RedeHelper.PolarVector(20 + DmgIncrease, armRotFront + Main.rand.NextFloat(-0.5f, 0.5f)), CustomSounds.NormalShot);
                                SwapFrontArmAnimation(ARM_PISTOL_SHOOT, true);
                                TimerRand -= (int)(NPC.damage * .8f) / 4;
                            }
                        }
                        else
                        {
                            if (ArmsFrame[0] >= 6)
                            {
                                Shoot(PistolPos, ProjectileType<OS_PistolBoolet>(), (int)(NPC.damage * .8f), RedeHelper.PolarVector(20 + DmgIncrease, armRotBack + Main.rand.NextFloat(-0.5f, 0.5f)), CustomSounds.NormalShot.WithPitchOffset(0.1f));
                                SwapBackArmAnimation(ARM_PISTOL_SHOOT, true);
                                TimerRand -= (int)(NPC.damage * .8f) / 4;
                            }
                        }
                    }

                    if (ArmsFrame[1] >= 6 && AITimer % (TimerRand >= 1200 ? 3 : 5) == 0) Teleport(true, attacker.Center + (Main.rand.NextBool() ? new Vector2(Main.rand.Next(-900, -750), Main.rand.Next(-400, 401)) : new Vector2(Main.rand.Next(750, 900), Main.rand.Next(-400, 401))));
                }
                else
                {
                    armRotBack = DefaultWackyRot;
                    armRotFront = DefaultWackyRot;

                    if (AITimer % 20 == 0)
                        ShootPos = new Vector2(Main.rand.Next(300, 500) * NPC.RightOfDir(player), Main.rand.Next(-100, 101));

                    NPC.Move(attacker.Center + ShootPos, NPC.Distance(player.Center) < 100 ? 4f : NPC.DistanceSQ(player.Center) > 800 * 800 ? 28f : 18f, 14f);
                    if (AITimer == 16)
                        Shoot(new Vector2(NPC.Center.X + 48 * NPC.spriteDirection, NPC.Center.Y - 12), ProjectileType<OS_Reflect>(), 0, Vector2.Zero);

                    if (TimerRand >= 600) headFlareOpacity += .09f;

                    if (AITimer > 230)
                    {
                        if (armFAniType == ARM_SHIELD)
                            SwapFrontArmAnimation(ARM_SHIELD_END);
                    }
                    else
                    {
                        if (armFAniType != ARM_SHIELD)
                            SwapFrontArmAnimation(ARM_SHIELD);
                    }

                    if (AITimer == 260 && TimerRand <= 600)
                    {
                        TimerRand = 500;
                        NPC.netUpdate = true;
                    }
                }

                break;
        }
    }

    private void DoShrugItOff(int MAX_SPECIAL_ATTACKS)
    {
        if (AITimer == 0)
        {
            if (NPC.NPCHasAnyBuff())
            {
                SwapFrontArmAnimation(ARM_SHRUG);
                AITimer = 1;
            }
            else
            {
                AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                AITimer = 0;
            }

            NPC.netUpdate = true;
        }
        else
        {
            HeadRotation = DefaultWackyRot;

            AITimer++;
            NPC.velocity *= 0.98f;
            if (AITimer == 40)
            {
                for (var k = 0; k < NPC.buffImmune.Length; k++)
                {
                    if (BuffID.Sets.IsATagBuff[k])
                        continue;
                    NPC.BecomeImmuneTo(k);
                }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.ClearImmuneToBuffs(out _);
                NPC.netUpdate = true;
            }

            if (AITimer > 75)
            {
                TimerRand = 0;
                AITimer = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
    }

    private void DoMissileDrones(int MAX_SPECIAL_ATTACKS)
    {
        if (AITimer == 0)
        {
            if (phase < 2 && !NPC.AnyNPCs(NPCType<OS_MissileDrone>()) && Main.rand.NextBool(3))
            {
                Teleport(false, Vector2.Zero);
                AITimer = 1;
            }
            else
            {
                AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                AITimer = 0;
            }

            NPC.netUpdate = true;
        }
        else
        {
            armRotFront = DefaultWackyRot;
            armRotBack = DefaultWackyRot;

            AITimer++;
            NPC.velocity *= 0.98f;
            if (AITimer == 16)
            {
                SwapFrontArmAnimation(ARM_CROSSARMS);
                Shoot(NPC.Center, ProjectileType<KS3_Call>(), 0, Vector2.Zero, CustomSounds.Alarm2);
                if (!NPC.AnyNPCs(NPCType<OS_MissileDrone>()))
                {
                    float rand = Main.rand.Next(4, 6);
                    for (var i = 0; i < rand; i++) RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + Main.rand.Next(-80, 80), (int)NPC.Center.Y - Main.rand.Next(750, 800), NPCType<OS_MissileDrone>(), NPC.whoAmI);
                }
            }

            if (AITimer >= 300 || TimerRand >= 4 || (AITimer >= 60 && !NPC.AnyNPCs(NPCType<OS_MissileDrone>())))
            {
                chance -= Main.rand.NextFloat(0.2f, 1f);
                SwapFrontArmAnimation(ARM_IDLE);
                AITimer = 0;
                TimerRand = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
    }

    private void DoEnergyMagnet(int MAX_SPECIAL_ATTACKS)
    {
        NPC.Redemption().ignoreNewTargeting = true;
        if (AITimer == 0)
        {
            if (phase < 2 && !NPC.AnyNPCs(NPCType<OS_Magnet>()) && Main.rand.NextBool(3))
            {
                Teleport(false, Vector2.Zero);
                AITimer = 1;
            }
            else
            {
                AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                AITimer = 0;
            }

            NPC.netUpdate = true;
        }
        else
        {
            armRotFront = DefaultWackyRot;
            armRotBack = DefaultWackyRot;

            AITimer++;
            NPC.velocity *= 0.98f;
            if (AITimer == 16)
            {
                SwapFrontArmAnimation(ARM_CROSSARMS);
                Shoot(NPC.Center, ProjectileType<KS3_Call>(), 0, Vector2.Zero, CustomSounds.Alarm2);
                if (!NPC.AnyNPCs(NPCType<OS_Magnet>()))
                    for (var i = 0; i < 3; i++)
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + Main.rand.Next(-80, 80), (int)NPC.Center.Y - Main.rand.Next(750, 800), NPCType<OS_Magnet>(), NPC.whoAmI);
            }

            if (AITimer >= 200 || TimerRand >= 4 || (AITimer >= 60 && !NPC.AnyNPCs(NPCType<OS_Magnet>())))
            {
                chance -= Main.rand.NextFloat(0.7f, 1f);
                SwapFrontArmAnimation(ARM_IDLE);
                AITimer = 0;
                TimerRand = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
    }

    private void DoMissileBarrage(int MAX_SPECIAL_ATTACKS)
    {
        if (AITimer == 0)
        {
            if (phase < 2 && !RedeHelper.AnyProjectiles(ProjectileType<OS_SoSCrosshair>()) && Main.rand.NextBool(3))
            {
                Teleport(false, Vector2.Zero);
                AITimer = 1;
            }
            else
            {
                AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                AITimer = 0;
            }

            NPC.netUpdate = true;
        }
        else
        {
            armRotFront = DefaultWackyRot;
            armRotBack = DefaultWackyRot;

            AITimer++;
            NPC.velocity *= 0.98f;
            if (AITimer == 16)
            {
                SwapFrontArmAnimation(ARM_CROSSARMS);
                Shoot(NPC.Center, ProjectileType<KS3_Call>(), 0, Vector2.Zero, CustomSounds.Alarm2);
                if (!RedeHelper.AnyProjectiles(ProjectileType<OS_SoSCrosshair>()))
                    Shoot(player.Center, ProjectileType<OS_SoSCrosshair>(), (int)(NPC.damage * 1.2f), Vector2.Zero);
            }

            if (AITimer >= 120)
            {
                TimerRand = 0;
                chance -= Main.rand.NextFloat(0.7f, 1f);
                SwapFrontArmAnimation(ARM_IDLE);
                AITimer = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
    }

    private void DoBeamCell(int MAX_SPECIAL_ATTACKS)
    {
        HeadRotation = DefaultWackyRot;
        armRotFront = DefaultWackyRot;
        armRotBack = DefaultWackyRot;

        if (AITimer == 0)
        {
            if (Main.rand.NextBool(2))
            {
                SwapBackArmAnimation(ARM_IDLE);
                SwapFrontArmAnimation(ARM_CHARGING);
                Teleport(true, attacker.Center + new Vector2(320 * NPC.RightOfDir(attacker), 0));
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.Magic2.WithVolumeScale(2f), NPC.position);
                    SoundEngine.PlaySound(CustomSounds.StaticFlare, NPC.position);
                }

                AITimer = 1;
            }
            else
            {
                AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                AITimer = 0;
            }

            NPC.netUpdate = true;
        }
        else
        {
            AITimer++;
            ShootPos = new Vector2(320 * NPC.RightOfDir(attacker), 0);

            if (AITimer > 30 && AITimer <= 60)
            {
                NPC.position += RedeHelper.Spread(3);

                if (AITimer % 5 == 0 && !Main.rand.NextBool(3)) Shoot(new Vector2(NPC.Center.X + 2 * NPC.spriteDirection, NPC.Center.Y - 16), ProjectileType<KS3_Lightning>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, Main.rand.Next(500, 1201));
            }

            if (AITimer < 100)
            {
                if (AITimer > 60)
                {
                    AITimer = 100;
                    NPC.netUpdate = true;
                }
                else
                {
                    for (var k = 0; k < 3; k++)
                    {
                        Vector2 vector;
                        var angle = Main.rand.NextDouble() * 2d * Math.PI;
                        vector.X = (float)(Math.Sin(angle) * 100);
                        vector.Y = (float)(Math.Cos(angle) * 100);
                        var dust2 = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustID.Firework_Red, 0f, 0f, 100, default, 1f)];
                        dust2.noGravity = true;
                        dust2.velocity = -NPC.DirectionTo(dust2.position) * 5f;

                        Vector2 vector2;
                        var angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                        vector2.X = (float)(Math.Sin(angle3) * 200);
                        vector2.Y = (float)(Math.Cos(angle3) * 200);
                        var dust = Main.dust[Dust.NewDust(NPC.Center + vector2, 2, 2, DustType<DustSpark2>(), newColor: new Color(223, 62, 55, 0), Scale: 1f)];
                        dust.noGravity = true;
                        dust.velocity = dust.position.DirectionTo(NPC.Center) * 6f;
                    }

                    NPC.Move(attacker.Center + ShootPos, NPC.Distance(attacker.Center) < 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 40f : 20f, 14f);
                }
            }
            else
            {
                NPC.Redemption().ignoreNewTargeting = true;

                NPC.Move(attacker.Center + ShootPos, 6f, 14f);

                if (AITimer == 121)
                {
                    SwapFrontArmAnimation(ARM_CHARGING2, true);

                    if (!Main.dedServ)
                    {
                        SoundEngine.PlaySound(CustomSounds.BallFire.WithPitchOffset(-0.3f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.ChargeBeam, NPC.position);
                    }

                    Shoot(new Vector2(NPC.Center.X + 2 * NPC.spriteDirection, NPC.Center.Y - 16), ProjectileType<OS_BeamCell>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(10, (attacker.Center - NPC.Center).ToRotation() - MathHelper.ToRadians(90 * NPC.spriteDirection)), SoundID.Item103);
                }

                if (AITimer > 240)
                {
                    SwapFrontArmAnimation(ARM_CHARGING_END, true);

                    TimerRand = 0;
                    chance -= Main.rand.NextFloat(0.5f, 1f);
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }
            }
        }
    }

    private void DoMissileFlyby(int MAX_SPECIAL_ATTACKS)
    {
        if (TimerRand != 0)
        {
            NPC.Redemption().ignoreNewTargeting = true;

            disableTeleporting = true;
            HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
            SnapHeadToRotArea();
            armRotFront = DefaultWackyRot;
            armRotBack = DefaultWackyRot;
        }

        switch (TimerRand)
        {
            default:
                if (phase > 0)
                {
                    if (Main.rand.NextBool(4))
                    {
                        AttackChoice = 11;
                        TimerRand = 0;
                        AITimer = 0;
                        break;
                    }

                    SwapBackArmAnimation(ARM_IDLE);
                    SwapFrontArmAnimation(ARM_IDLE);
                    TimerRand = 1;
                }
                else
                {
                    AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                    AITimer = 0;
                }

                NPC.netUpdate = true;
                break;
            case 1:
                AITimer++;
                ShootPos = new Vector2(1600 * NPC.RightOfDir(attacker), -400);

                if (AITimer >= 120 || NPC.DistanceSQ(attacker.Center + ShootPos) < 200 * 200)
                {
                    AITimer = 0;
                    TimerRand = 2;
                    NPC.netUpdate = true;
                }
                else
                {
                    NPC.Move(attacker.Center + ShootPos, 30f, 14f);
                }

                break;
            case 2:
                NPC.velocity *= .9f;

                if (AITimer % 3 == 0)
                    Shoot(new Vector2(attacker.Center.X + Main.rand.Next(-600, 600), attacker.Center.Y + Main.rand.Next(-600, 600)) + attacker.velocity * 30, ProjectileType<OS_Crosshair>(), (int)(NPC.damage * .9f), Vector2.Zero, CustomSounds.Alarm2);

                if (AITimer++ >= 60)
                {
                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);

                    NPC.velocity.Y = 0;
                    NPC.velocity.X = 40 * NPC.spriteDirection;
                    AITimer = 0;
                    TimerRand = 3;
                    NPC.netUpdate = true;
                }

                break;
            case 3:
                if (AITimer++ < 60)
                {
                    if (AITimer < 10)
                    {
                        headFlareOpacity += .3f;
                        NPC.velocity *= 1.05f;
                    }

                    RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.Red.WithAlpha(0), .96f, extension: 150);
                    RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.IndianRed.WithAlpha(0), .96f, extension: 150);
                    break;
                }

                NPC.LookAtEntity(attacker);

                AITimer++;
                ShootPos = new Vector2(1600 * NPC.RightOfDir(attacker), 300);

                if (AITimer >= 180 || NPC.DistanceSQ(attacker.Center + ShootPos) < 200 * 200)
                {
                    AITimer = 0;
                    TimerRand = 4;
                    NPC.netUpdate = true;
                }
                else
                {
                    NPC.Move(attacker.Center + ShootPos, 40f, 14f);
                }

                break;
            case 4:
                NPC.velocity *= .9f;

                if (AITimer % 3 == 0)
                    Shoot(new Vector2(attacker.Center.X + Main.rand.Next(-600, 600), attacker.Center.Y + Main.rand.Next(-600, 600)) + attacker.velocity * 30, ProjectileType<OS_Crosshair>(), (int)(NPC.damage * .9f), Vector2.Zero, CustomSounds.Alarm2);

                if (AITimer++ >= 60)
                {
                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);

                    NPC.velocity.Y = 0;
                    NPC.velocity.X = 40 * NPC.spriteDirection;
                    AITimer = 0;
                    TimerRand = 5;
                    NPC.netUpdate = true;
                }

                break;
            case 5:
                if (AITimer < 10)
                {
                    headFlareOpacity += .3f;
                    NPC.velocity *= 1.05f;
                }

                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.Red.WithAlpha(0), .96f, extension: 150);
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.IndianRed.WithAlpha(0), .96f, extension: 150);

                if (AITimer++ > 60)
                {
                    NPC.velocity *= 0;
                    Teleport(false, Vector2.Zero);
                    chance -= Main.rand.NextFloat(0.1f, 0.2f);
                    AITimer = 0;
                    TimerRand = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;
        }
    }

    private void DoXBombs(int MAX_SPECIAL_ATTACKS)
    {
        if (phase <= 0)
        {
            AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        NPC.Redemption().ignoreNewTargeting = true;
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        NPC.velocity *= 0.96f;

        switch (TimerRand)
        {
            default:
                armRotFront = DefaultGunRot;
                if (armFAniType < ARM_GRENADE || armFAniType > ARM_GRENADE_END) SwapFrontArmAnimation(ARM_GRENADE);
                if (AITimer++ == 0)
                {
                    Teleport(false, Vector2.Zero);
                    NPC.velocity *= 0.5f;
                }

                if (AITimer >= 60)
                {
                    AITimer = 0;
                    TimerRand = 1;
                    NPC.localAI[1] = 0;
                    NPC.localAI[0] = RedeHelper.RandomRotation();
                    NPC.netUpdate = true;
                }

                break;
            case 1:
                if (AITimer++ == 0)
                    Teleport(true, attacker.Center + RedeHelper.PolarVector(Main.rand.Next(400, 700), RedeHelper.RandomRotation()));

                armRotFront = NPC.localAI[0] + DefaultWackyRot;

                if (AITimer == 3)
                {
                    var bombType = Main.rand.Next(2);
                    NPC.velocity.X = -5 * NPC.spriteDirection;
                    Shoot(GrenadePos, ProjectileType<OSXBomb>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(Main.rand.Next(8, 50), armRotFront), SoundID.Item61, ai1: bombType);

                    SwapFrontArmAnimation(ARM_GRENADE_SHOOT, true);
                }

                if (AITimer > 3)
                {
                    if (NPC.localAI[1] < 8)
                    {
                        NPC.localAI[0] = RedeHelper.RandomRotation();
                        NPC.localAI[1]++;
                        AITimer = 0;
                        NPC.netUpdate = true;
                        break;
                    }

                    SwapFrontArmAnimation(ARM_GRENADE_END, true);

                    NPC.localAI[0] = 0;
                    NPC.localAI[1] = 0;
                    TimerRand = 2;
                    AITimer = 0;
                    NPC.netUpdate = true;
                }

                break;
            case 2:
                armRotFront = DefaultWackyRot;
                armRotBack = DefaultWackyRot;
                if (AITimer++ == 60) SwapFrontArmAnimation(ARM_CROSSARMS);
                if (AITimer >= 200)
                {
                    SwapFrontArmAnimation(ARM_IDLE);

                    chance -= Main.rand.NextFloat(0.1f, 0.3f);
                    AITimer = 0;
                    TimerRand = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;
        }

        SnapGunToFiringArea();
    }

    bool doneEsplodes;
    private void DoEsplodes(int MAX_SPECIAL_ATTACKS)
    {
        if (phase < 2)
        {
            AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        doneEsplodes = true;

        HeadRotation = DefaultWackyRot;
        armRotFront = DefaultWackyRot;
        armRotBack = DefaultWackyRot;

        if (AITimer == 0)
        {
            SwapBackArmAnimation(ARM_IDLE);
            SwapFrontArmAnimation(ARM_CHARGING);
            Teleport(true, attacker.Center + new Vector2(320 * NPC.RightOfDir(attacker), 0));
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.Magic2.WithVolumeScale(2f), NPC.position);
                SoundEngine.PlaySound(CustomSounds.StaticFlare, NPC.position);
            }
        }

        ShootPos = new Vector2(320 * NPC.RightOfDir(attacker), 0);

        if (AITimer > 30 && AITimer <= 60)
        {
            NPC.position += RedeHelper.Spread(3);
        }

        if (AITimer++ < 100)
        {
            if (AITimer > 60)
            {
                AITimer = 100;
                NPC.netUpdate = true;
            }
            else
            {
                NPC.Move(attacker.Center + ShootPos, NPC.Distance(attacker.Center) < 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 40f : 20f, 14f);
            }
        }
        else
        {
            NPC.Move(attacker.Center + ShootPos, 6f, 14f);

            if (AITimer == 121)
                SwapFrontArmAnimation(ARM_CHARGING2, true);

            int cooldown = 5 + (int)(Utils.GetLerpValue(360, 100, AITimer, true) * 25);
            if (AITimer % cooldown == 0 && AITimer < 480)
            {
                Shoot(new Vector2(NPC.Center.X + 2 * NPC.spriteDirection, NPC.Center.Y - 16), ProjectileType<OS_Esplodes>(), NPC.damage, Vector2.UnitX.RotateRandom(6.28f));
            }
            if (AITimer > 560)
            {
                SwapFrontArmAnimation(ARM_CHARGING_END, true);

                TimerRand = 0;
                chance -= Main.rand.NextFloat(0.5f, 1f);
                AITimer = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
    }
}