using System;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    private void DoLaserSpreadfire(int MAX_BIG_GUN_ATTACKS)
    {
        if (AITimer == 0)
        {
            if (phase >= 2 && Main.rand.NextBool())
            {
                AttackChoice = Main.rand.Next(1, MAX_BIG_GUN_ATTACKS);
                AITimer = 0;
                NPC.netUpdate = true;
                return;
            }
        }

        if (AITimer < 90)
            armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 90f);
        else
            disableTeleporting = true;

        SnapGunToFiringArea();
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        if (AITimer++ % 60 == 0)
            ShootPos = new Vector2(Main.rand.Next(600, 700) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        var speed = AITimer >= 90 ? 3f : 16f;
        NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 20f : speed, 24f);

        if (armFAniType != ARM_RAILGUN_SHOOT && ArmsFrame[1] >= 9) SwapFrontArmAnimation(ARM_RAILGUN_SHOOT, armFAniType == ARM_RAILGUN);

        if (AITimer >= 90 && AITimer % 3 == 0 && ArmsFrame[1] >= 12)
        {
            SoundEngine.PlaySound(CustomSounds.EnergyBeam.WithVolumeScale(.6f), NPC.position);

            TimerRand += 0.02f;
            var spread = MathHelper.PiOver4 - TimerRand + Main.rand.NextFloat(-0.1f, 0.1f);
            Shoot(BigGunPos, ProjectileType<OS_LaserBolt>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(16 + DmgIncrease, armRotFront + spread), 0);
            Shoot(BigGunPos, ProjectileType<OS_LaserBolt>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(16 + DmgIncrease, armRotFront - spread), 1);

            NPC.velocity -= RedeHelper.PolarVector(1, armRotFront + Main.rand.NextFloat(-0.1f, 0.1f));
            bigGunFlareOpacity += .17f;
        }

        if (AITimer >= 90)
            bigGunFlareOpacity = MathHelper.Max(bigGunFlareOpacity, .5f);

        if (TimerRand >= MathHelper.PiOver4 - 0.18f)
        {
            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END, true);

            chance -= Main.rand.NextFloat(0.1f, 0.3f);
            AITimer = 30;
            TimerRand = 0;
            AttackChoice = 2;
            NPC.netUpdate = true;
        }
    }

    private void DoRailShot()
    {
        if (AITimer < 65)
        {
            armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 60f);
            bigGunFlareOpacity += 0.055f;

            for (var k = 0; k < 3; k++)
            {
                Vector2 vector2;
                var angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                vector2.X = (float)(Math.Sin(angle3) * 140);
                vector2.Y = (float)(Math.Cos(angle3) * 140);
                RedeParticleManager.CreateAdditiveGlowParticle(BigGunPos + vector2, (BigGunPos + vector2).DirectionTo(BigGunPos) * 7, new Vector2(1f, .1f), Color.IndianRed, 20, .98f);
            }
        }
        else
        {
            disableTeleporting = true;
        }

        SnapGunToFiringArea();
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        if (AITimer++ % 60 == 0)
            ShootPos = new Vector2(Main.rand.Next(600, 700) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        if (AITimer < 70)
            NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 20f : 4f, 24f);
        else
            NPC.velocity *= 0.94f;

        if (armFAniType != ARM_RAILGUN_SHOOT && ArmsFrame[1] >= 9) SwapFrontArmAnimation(ARM_RAILGUN_SHOOT, armFAniType == ARM_RAILGUN);

        if (AITimer == 70 - 20) NPC.Shoot(NPC.Center, ProjectileType<ShockwaveBoom>(), 0, Vector2.Zero);
        if (AITimer == 70)
        {
            SoundEngine.PlaySound(CustomSounds.DecimatingBeam, NPC.position);
            SoundEngine.PlaySound(CustomSounds.SparkBlast.WithVolumeScale(2), NPC.position);
            SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch, NPC.position);

            Shoot(BigGunPos, ProjectileType<OS_RailBlast>(), NPC.damage, RedeHelper.PolarVector(3, armRotFront), 20);

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                var succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), BigGunPos, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 30f, 2400f);

                var succModProj = (Scream)Main.projectile[succ].ModProjectile;
                succModProj.effectColor = Color.IndianRed;
                succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), BigGunPos, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 30f, 1200f);

                succModProj = (Scream)Main.projectile[succ].ModProjectile;
                succModProj.effectColor = Color.Red;
            }

            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 80;

            bigGunFlareOpacity = 2;
        }

        if (AITimer >= 70 && AITimer < 75) NPC.velocity *= 0;
        if (AITimer == 75) NPC.velocity = RedeHelper.PolarVector(-20, armRotFront);

        if (AITimer >= 120)
        {
            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END, true);

            chance -= Main.rand.NextFloat(0.02f, 0.1f);
            AITimer = 0;
            TimerRand = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private void DoDecimationBeam(int MAX_BIG_GUN_ATTACKS)
    {
        if (TimerRand == 0 && AITimer == 0)
        {
            if (phase >= 2 && Main.rand.NextBool())
            {
                AttackChoice = Main.rand.Next(1, MAX_BIG_GUN_ATTACKS);
                AITimer = 0;
                NPC.netUpdate = true;
                return;
            }
        }

        disableTeleporting = true;

        if (AITimer == 0)
        {
            Teleport(false, Vector2.Zero);

            NPC.localAI[0] = 0;
            NPC.localAI[1] = 0;
            TimerRand = 0;
        }

        if (NPC.localAI[0] == 0)
        {
            if (NPC.localAI[1] != 0)
            {
                NPC.localAI[0] = NPC.localAI[1] == -1 ? -MathHelper.PiOver2 : MathHelper.PiOver2;
                if (TimerRand % 2 == 0)
                    NPC.localAI[0] *= -1;
            }
            else
            {
                NPC.localAI[0] = Main.rand.NextBool() ? -MathHelper.PiOver2 : MathHelper.PiOver2;
            }

            NPC.localAI[1] = Main.rand.NextBool() ? -1 : 1;
            TargetPos.X = TimerRand % 2 == 0 ? Main.rand.Next(-400, -350) : Main.rand.Next(350, 400);
            TargetPos.Y = NPC.localAI[1] == -1 ? Main.rand.Next(-150, -100) : Main.rand.Next(100, 150);
        }

        if (AITimer <= 90)
        {
            for (var k = 0; k < 2; k++)
            {
                Vector2 vector2;
                var angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                vector2.X = (float)(Math.Sin(angle3) * 80);
                vector2.Y = (float)(Math.Cos(angle3) * 80);
                RedeParticleManager.CreateAdditiveGlowParticle(BigGunPos + vector2, (BigGunPos + vector2).DirectionTo(BigGunPos) * 7, new Vector2(1f, .1f), new Color(255, 200, 184), 20, .98f);
                angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                vector2.X = (float)(Math.Sin(angle3) * 80);
                vector2.Y = (float)(Math.Cos(angle3) * 80);
                RedeParticleManager.CreateAdditiveGlowParticle(BigGunPos + vector2, (BigGunPos + vector2).DirectionTo(BigGunPos) * 7, new Vector2(1f, .1f), new Color(193, 255, 219), 20, .98f);
            }

            armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation() + NPC.localAI[0], (float)Math.PI / 30f);
        }
        else
        {
            armRotFront -= NPC.localAI[0] / MathHelper.Lerp(160f, 15f, (AITimer - 90) / 50f); // 70f
        }

        SnapGunToFiringArea();
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        ShootPos = new Vector2(Main.rand.Next(500, 700) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        if (TimerRand == 0)
        {
            var speed = AITimer >= 90 ? 3f : 16f;
            NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 20f : speed, 24f);
        }
        else
        {
            NPC.velocity *= 0.97f;
        }

        if (AITimer >= 30 && TimerRand < 3)
        {
            TelePredictVector = attacker.Center + TargetPos;
            TelePredictOpacity += .15f;
        }

        if (armFAniType != ARM_RAILGUN_SHOOT && ArmsFrame[1] >= 9) SwapFrontArmAnimation(ARM_RAILGUN_SHOOT, armFAniType == ARM_RAILGUN);
        if (AITimer++ == 90)
        {
            SoundEngine.PlaySound(CustomSounds.DecimatingBeam, NPC.position);
            SoundEngine.PlaySound(CustomSounds.SparkBlast, NPC.position);

            Shoot(BigGunPos, ProjectileType<OS_BigGun_Beam>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(10, armRotFront));

            NPC.velocity -= RedeHelper.PolarVector(5, armRotFront);
            bigGunFlareOpacity += 2f;
        }

        if (AITimer >= 140)
        {
            NPC.localAI[0] = 0;
            if (TimerRand < 3)
            {
                TelePredictOpacity = 0;
                Teleport(true, attacker.Center + TargetPos);
                TimerRand++;
                AITimer = 60;
                NPC.netUpdate = true;
                return;
            }

            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END, true);

            NPC.localAI[1] = 0;
            NPC.rotation = 0;
            TimerRand = 0;
            chance -= Main.rand.NextFloat(0.1f, 0.3f);
            AITimer = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private void DoChainCurrents(int MAX_BIG_GUN_ATTACKS)
    {
        if (TimerRand == 0 && AITimer == 0)
        {
            if (phase >= 2 && Main.rand.NextBool())
            {
                AttackChoice = Main.rand.Next(1, MAX_BIG_GUN_ATTACKS);
                AITimer = 0;
                NPC.netUpdate = true;
                return;
            }
        }

        if (AITimer < 20)
        {
            armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 60f);

            for (var k = 0; k < 3; k++)
            {
                Vector2 vector2;
                var angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                vector2.X = (float)(Math.Sin(angle3) * 140);
                vector2.Y = (float)(Math.Cos(angle3) * 140);
                RedeParticleManager.CreateAdditiveGlowParticle(BigGunPos + vector2, (BigGunPos + vector2).DirectionTo(BigGunPos) * 7, new Vector2(1f, .1f), Color.IndianRed, 20, .98f);
            }
        }
        else
        {
            disableTeleporting = true;
        }

        SnapGunToFiringArea();
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        ShootPos = new Vector2(Main.rand.Next(600, 700) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        if (AITimer < 20)
            NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 20f : 4f, 24f);
        else
            NPC.velocity *= 0.94f;

        if (armFAniType != ARM_RAILGUN_SHOOT && ArmsFrame[1] >= 9) SwapFrontArmAnimation(ARM_RAILGUN_SHOOT, armFAniType == ARM_RAILGUN);
        if (AITimer == 20)
        {
            var pattern = Main.rand.Next(3);
            for (var i = -1; i < 2; i++)
            {
                var pos = BigGunPos + RedeHelper.PolarVector(40, armRotFront);
                var p = Shoot(pos, ProjectileType<OS_ChainCurrents>(), NPC.damage, RedeHelper.PolarVector(2000, armRotFront + i), i);
                Main.projectile[p].localAI[0] = pattern;
            }
        }

        if (AITimer < 70)
            if (Main.rand.NextBool(5))
            {
                var pos = BigGunPos + RedeHelper.PolarVector(Main.rand.NextFloat(5, 45), armRotFront);
                var vel = RedeHelper.PolarVector(20, armRotFront + 1.57f);
                ParticleSystem.NewParticle(pos - vel / 2, vel, new ElectricParticle(8, 20, 1f), new Color(255, 100, 100, 0), 1);
            }

        if (AITimer == 50)
        {
            SoundEngine.PlaySound(CustomSounds.SparkBlast, NPC.position);
            SoundEngine.PlaySound(CustomSounds.ChainCurrents.WithVolumeScale(2), NPC.position);
            NPC.velocity -= RedeHelper.PolarVector(4, armRotFront);
        }

        if (AITimer++ >= 100)
        {
            if (TimerRand < 2)
            {
                TimerRand++;
                AITimer = 0;
                NPC.netUpdate = true;
                return;
            }

            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END, true);
            chance -= Main.rand.NextFloat(0.02f, 0.1f);
            AITimer = 0;
            TimerRand = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private void DoBallLightning(int MAX_BIG_GUN_ATTACKS)
    {
        if (TimerRand == 0 && AITimer == 0)
        {
            if (phase >= 2 && Main.rand.NextBool())
            {
                AttackChoice = Main.rand.Next(1, MAX_BIG_GUN_ATTACKS);
                AITimer = 0;
                NPC.netUpdate = true;
                return;
            }
        }
        if (AITimer < 60)
        {
            armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 60f);
            disableTeleporting = true;
        }

        SnapGunToFiringArea();
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        ShootPos = new Vector2(Main.rand.Next(600, 700) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        if (AITimer < 60)
            NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 20f : 4f, 24f);
        else
            NPC.velocity *= 0.94f;

        if (armFAniType != ARM_RAILGUN_SHOOT && ArmsFrame[1] >= 9) SwapFrontArmAnimation(ARM_RAILGUN_SHOOT, armFAniType == ARM_RAILGUN);
        if (AITimer == 0)
        {
            NPC.LookAtEntity(attacker);
            SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(1.5f), NPC.position);
            Shoot(BigGunPos, ProjectileType<OS_BallLightning>(), NPC.damage, RedeHelper.PolarVector(40, armRotFront));
        }

        if (AITimer > 0)
            if (Main.rand.NextBool(5))
            {
                var pos = BigGunPos + RedeHelper.PolarVector(Main.rand.NextFloat(5, 45), armRotFront);
                var vel = RedeHelper.PolarVector(20, armRotFront + 1.57f);
                ParticleSystem.NewParticle(pos - vel / 2, vel, new ElectricParticle(8, 20, 1f), new Color(255, 100, 100, 0), 1);
            }

        if (AITimer == 60)
        {
            SoundEngine.PlaySound(CustomSounds.ElectricNoise, NPC.position);
            NPC.velocity -= RedeHelper.PolarVector(8, armRotFront);
        }

        if (AITimer++ >= 120)
        {
            if (TimerRand < 2)
            {
                TimerRand++;
                AITimer = 0;
                NPC.netUpdate = true;
                return;
            }

            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END, true);
            chance -= Main.rand.NextFloat(0.2f, 0.3f);
            AITimer = 0;
            TimerRand = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private bool doneSustainedBeam;
    private void DoSustainedBeam(int MAX_BIG_GUN_ATTACKS)
    {
        if (phase <= 1)
        {
            AttackChoice = Main.rand.Next(1, MAX_BIG_GUN_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        doneSustainedBeam = true;

        NPC.Redemption().ignoreNewTargeting = true;
        disableTeleporting = true;

        SnapGunToFiringArea();
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        armRotFront = NPC.rotation + DefaultWackyRot;

        ShootPos = new Vector2(Main.rand.Next(500, 700) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        if (TimerRand < 2)
            ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.None, 4000, 4000, 0, true);

        switch (TimerRand)
        {
            default:
                NPC.LookAtEntity(attacker);

                if (AITimer++ == 0)
                    Teleport(false, Vector2.Zero);

                if (AITimer >= 72 && AITimer <= 120)
                {
                    for (var k = 0; k < 2; k++)
                    {
                        Vector2 vector2;
                        var angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                        vector2.X = (float)(Math.Sin(angle3) * 80);
                        vector2.Y = (float)(Math.Cos(angle3) * 80);
                        RedeParticleManager.CreateAdditiveGlowParticle(BigGunPos + vector2, (BigGunPos + vector2).DirectionTo(BigGunPos) * 7, new Vector2(1f, .1f), new Color(255, 200, 184), 20, .98f);
                        angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                        vector2.X = (float)(Math.Sin(angle3) * 80);
                        vector2.Y = (float)(Math.Cos(angle3) * 80);
                        RedeParticleManager.CreateAdditiveGlowParticle(BigGunPos + vector2, (BigGunPos + vector2).DirectionTo(BigGunPos) * 7, new Vector2(1f, .1f), new Color(193, 255, 219), 20, .98f);
                    }
                    for (int k = 0; k < 3; k++)
                    {
                        Vector2 vector;
                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                        vector.X = (float)(Math.Sin(angle) * 200);
                        vector.Y = (float)(Math.Cos(angle) * 200);
                        Dust dust2 = Main.dust[Dust.NewDust(BigGunPos + vector, 2, 2, DustType<GlowDust>())];
                        dust2.noGravity = true;
                        Color dustColor = new(Color.Red.R, Color.Red.G, Color.Red.B) { A = 0 };
                        dust2.color = dustColor;
                        dust2.velocity = dust2.position.DirectionTo(BigGunPos) * 10f;
                    }
                }

                var speed = 10f;
                NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 20f : speed, 24f);

                if (armFAniType != ARM_RAILGUN_SHOOT && ArmsFrame[1] >= 9) SwapFrontArmAnimation(ARM_RAILGUN_SHOOT, armFAniType == ARM_RAILGUN);

                if (AITimer == 72)
                {
                    SoundEngine.PlaySound(CustomSounds.GigaLaserCharge, NPC.position);
                }
                if (AITimer >= 120)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, 0f), Vector2.Zero, ProjectileType<GravityZone>(), 0, 0f, Main.myPlayer, 60f, 2000f);

                        GravityZone succModProj = (GravityZone)Main.projectile[succ].ModProjectile;
                        succModProj.effectColor = new Color(255, 100, 100);

                        succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, 0f), Vector2.Zero, ProjectileType<GravityZone>(), 0, 0f, Main.myPlayer, 80f, 4000f);
                        Main.projectile[succ].extraUpdates = 1;

                        succModProj = (GravityZone)Main.projectile[succ].ModProjectile;
                        succModProj.effectColor = new Color(255, 0, 0);
                        succModProj.strengthLeast = -30f;
                        succModProj.strengthMost = -40f;
                    }

                    SwapBodyAnimation(TILT_BACKWARD);

                    SoundEngine.PlaySound(CustomSounds.MegaLaser, NPC.position);

                    Shoot(BigGunPos, ProjectileType<OS_OblitBeam>(), NPC.damage * 2, RedeHelper.PolarVector(10, armRotFront));

                    NPC.velocity -= RedeHelper.PolarVector(5, armRotFront);
                    bigGunFlareOpacity += 2f;

                    TimerRand = 1;
                    AITimer = 0;
                    NPC.netUpdate = true;
                }
                break;
            case 1:
                if (AITimer++ <= 48)
                {
                    speed = 4f;
                    NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 20f : speed, 24f);

                    for (var k = 0; k < 2; k++)
                    {
                        Vector2 vector2;
                        var angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                        vector2.X = (float)(Math.Sin(angle3) * 80);
                        vector2.Y = (float)(Math.Cos(angle3) * 80);
                        RedeParticleManager.CreateAdditiveGlowParticle(BigGunPos + vector2, (BigGunPos + vector2).DirectionTo(BigGunPos) * 7, new Vector2(1f, .1f), new Color(255, 200, 184), 20, .98f);
                        angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                        vector2.X = (float)(Math.Sin(angle3) * 80);
                        vector2.Y = (float)(Math.Cos(angle3) * 80);
                        RedeParticleManager.CreateAdditiveGlowParticle(BigGunPos + vector2, (BigGunPos + vector2).DirectionTo(BigGunPos) * 7, new Vector2(1f, .1f), new Color(193, 255, 219), 20, .98f);
                    }
                    for (int k = 0; k < 3; k++)
                    {
                        Vector2 vector;
                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                        vector.X = (float)(Math.Sin(angle) * 100);
                        vector.Y = (float)(Math.Cos(angle) * 100);
                        Dust dust2 = Main.dust[Dust.NewDust(BigGunPos + vector, 2, 2, DustType<GlowDust>())];
                        dust2.noGravity = true;
                        Color dustColor = new(Color.Red.R, Color.Red.G, Color.Red.B) { A = 0 };
                        dust2.color = dustColor;
                        dust2.velocity = dust2.position.DirectionTo(BigGunPos) * 10f;
                    }
                }
                else
                {
                    AfterimageOpacity = 1;
                    backFlareOpacity = 2;
                    headFlareOpacity = 1;
                    bigGunFlareOpacity = 2;

                    NPC.position += RedeHelper.Spread(5);

                    if (Main.getGoodWorld && AITimer <= 390 && AITimer % 20 == 0 && !Main.rand.NextBool(3)) Shoot(new Vector2(NPC.Center.X + 2 * NPC.spriteDirection, NPC.Center.Y - 16), ProjectileType<KS3_Lightning>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, Main.rand.Next(1000, 1601));

                    float angleSpeed = (120f + (NPC.Distance(attacker.Center) / 4f)) - ((AITimer - 48) / 6f);
                    NPC.rotation.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation() + DefaultWackyRot, (float)Math.PI / angleSpeed);
                    NPC.velocity *= 0.9f;

                    NPC.velocity -= RedeHelper.PolarVector(.2f, armRotFront);
                }

                if (AITimer == 48)
                {
                    SoundEngine.PlaySound(CustomSounds.GigaLaserFire.WithPitchOffset(-0.3f), NPC.position);
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 40;
                }

                if (AITimer >= 480)
                {
                    SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END, true);
                    SwapBodyAnimation(IDLE);

                    TimerRand = 2;
                    AITimer = 0;
                    NPC.netUpdate = true;
                }
                break;
            case 2:
                NPC.velocity *= 0.95f;
                NPC.rotation = 0;
                if (AITimer++ >= 80)
                {
                    TimerRand = 0;
                    chance -= Main.rand.NextFloat(0.3f, 0.6f);
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }
                break;
        }
    }

    private bool doneBallLightningBomb;
    private void DoBallLightningBomb(int MAX_BIG_GUN_ATTACKS)
    {
        if (phase < 2)
        {
            AttackChoice = Main.rand.Next(1, MAX_BIG_GUN_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        doneBallLightningBomb = true;

        if (AITimer < 180)
        {
            armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 60f);
            disableTeleporting = true;
        }

        SnapGunToFiringArea();
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        ShootPos = new Vector2(Main.rand.Next(600, 700) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        if (AITimer < 180)
            NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 20f : 4f, 24f);
        else
            NPC.velocity *= 0.94f;

        if (armFAniType != ARM_RAILGUN_SHOOT && ArmsFrame[1] >= 9) SwapFrontArmAnimation(ARM_RAILGUN_SHOOT, armFAniType == ARM_RAILGUN);
        if (AITimer == 0)
        {
            SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(.2f), NPC.position);
            Shoot(BigGunPos, ProjectileType<OS_BallLightning2>(), NPC.damage, RedeHelper.PolarVector(40, armRotFront));
        }

        if (AITimer > 0)
            if (Main.rand.NextBool(5))
            {
                var pos = BigGunPos + RedeHelper.PolarVector(Main.rand.NextFloat(5, 45), armRotFront);
                var vel = RedeHelper.PolarVector(20, armRotFront + 1.57f);
                ParticleSystem.NewParticle(pos - vel / 2, vel, new ElectricParticle(8, 20, 1f), new Color(255, 100, 100, 0), 1);
            }

        if (AITimer >= 60 && AITimer <= 180)
        {
            AfterimageOpacity = 1;
            float strength = 1f + ((AITimer - 60) / 30f);
            NPC.position += RedeHelper.Spread(2 * strength);
        }
        if (AITimer == 180)
        {
            SoundEngine.PlaySound(CustomSounds.ElectricNoise, NPC.position);
            SoundEngine.PlaySound(CustomSounds.GaussRifleShot.WithPitchOffset(-0.5f), NPC.position);
            NPC.velocity -= RedeHelper.PolarVector(16, armRotFront);
        }

        if (AITimer++ >= 240)
        {
            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END, true);
            chance -= Main.rand.NextFloat(0.2f, 0.3f);
            AITimer = 0;
            TimerRand = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }
}