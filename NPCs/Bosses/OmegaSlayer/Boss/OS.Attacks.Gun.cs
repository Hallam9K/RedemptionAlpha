using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Cleaver;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    private void DoBarrageShot()
    {
        armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 60f);
        SnapGunToFiringArea();
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        if (phase > 0 && AITimer == 10 && (Main.rand.NextBool(2) || phase >= 2))
        {
            TimerRand = 1;
            NPC.netUpdate = true;
        }

        if (TimerRand >= 1)
        {
            if (AITimer == 20)
                for (var i = 0; i < 6; i++)
                    Shoot(NPC.Center, ProjectileType<OS_PlasmaBall>(), (int)(NPC.damage * .75f), new Vector2(12, 0).RotatedBy(i + Math.PI / 2), CustomSounds.BallCreate, i * 60);

            if (AITimer == 40)
                for (var i = 0; i < 8; i++)
                {
                    var proj = Shoot(NPC.Center, ProjectileType<OS_PlasmaBall>(), (int)(NPC.damage * .75f), new Vector2(12, 0).RotatedBy(i + Math.PI / 2), CustomSounds.BallCreate, i * 45);
                    if (Main.projectile[proj].ModProjectile is OS_PlasmaBall plasmaBall)
                    {
                        plasmaBall.MaxDistance = 100;
                        plasmaBall.SpinDir = true;
                    }
                }

            if (AITimer == 60 && phase >= 2)
                for (var i = 0; i < 10; i++)
                {
                    var proj = Shoot(NPC.Center, ProjectileType<OS_PlasmaBall>(), (int)(NPC.damage * .75f), new Vector2(12, 0).RotatedBy(i + Math.PI / 2), CustomSounds.BallCreate, i * 36);
                    if (Main.projectile[proj].ModProjectile is OS_PlasmaBall plasmaBall)
                    {
                        plasmaBall.MaxDistance = 140;
                    }
                }
        }

        if (AITimer++ % 20 == 0)
            ShootPos = new Vector2(Main.rand.Next(300, 400) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) < 100 * 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 20f : 12f, 14f);

        if (armFAniType < ARM_RIFLE || armFAniType > ARM_RIFLE_END) SwapFrontArmAnimation(ARM_RIFLE);

        if (AITimer % 25 == 0 && ArmsFrame[1] >= 6)
        {
            if (phase >= 2)
            {
                Shoot(RiflePos, ProjectileType<OS_Bullet>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(20 + DmgIncrease, armRotFront + Main.rand.NextFloat(-0.2f, 0.2f)), CustomSounds.Gun1KS);
            }
            else
            {
                Shoot(RiflePos, ProjectileType<OS_Bullet>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(22 + DmgIncrease, armRotFront), CustomSounds.Gun1KS);
            }
            SwapFrontArmAnimation(ARM_RIFLE_SHOOT, true);
        }

        if (AITimer % 100 == 0 && ArmsFrame[1] >= 6)
        {
            if (phase >= 2)
            {
                for (var i = 0; i < 5; i++)
                {
                    var rot = 20 * i;
                    Shoot(RiflePos, ProjectileType<OS_RifleBolt>(), (int)(NPC.damage * .7f), RedeHelper.PolarVector(16 + DmgIncrease, armRotFront + MathHelper.ToRadians(rot - 40) + Main.rand.NextFloat(-0.5f, 0.5f)), CustomSounds.Gun3KS);
                }
            }
            else
            {
                for (var i = 0; i < 3; i++)
                {
                    var rot = 25 * i;
                    Shoot(RiflePos, ProjectileType<OS_RifleBolt>(), (int)(NPC.damage * .7f), RedeHelper.PolarVector(18 + DmgIncrease, armRotFront + MathHelper.ToRadians(rot - 25)), CustomSounds.Gun3KS);
                }
            }
            SwapFrontArmAnimation(ARM_RIFLE_SHOOT, true);
        }

        if (AITimer >= 295)
        {
            chance -= Main.rand.NextFloat(0.1f, 0.5f);
            AITimer = 0;
            TimerRand = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private void DoBulletSpray()
    {
        NPC.Redemption().ignoreNewTargeting = true;
        if (AITimer < 245 || phase >= 2)
        {
            HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
            SnapHeadToRotArea();

            armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center + attacker.velocity * 20f).ToRotation(), (float)Math.PI / 60f);
        }

        SnapGunToFiringArea();

        ShootPos = new Vector2(300 * NPC.RightOfDir(attacker), 10);

        if (armFAniType < ARM_RIFLE || armFAniType > ARM_RIFLE_END) SwapFrontArmAnimation(ARM_RIFLE);

        if (AITimer++ < 200)
        {
            if (NPC.DistanceSQ(attacker.Center + ShootPos) < 100 * 100 || AITimer > 30)
            {
                AITimer = 200;
                NPC.netUpdate = true;
            }
            else
            {
                NPC.Move(attacker.Center + ShootPos, NPC.Distance(attacker.Center) < 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 26f : 16f, 14f);
            }
        }
        else
        {
            if (AITimer < 240)
                for (var k = 0; k < 3; k++)
                {
                    var angle = Main.rand.NextDouble() * 2d * Math.PI;
                    Vector2 vector;
                    vector.X = (float)(Math.Sin(angle) * 40);
                    vector.Y = (float)(Math.Cos(angle) * 40);
                    var dust2 = Main.dust[Dust.NewDust(RiflePos + vector, 2, 2, DustID.Firework_Red, 0f, 0f, 100, default, 1f)];
                    dust2.noGravity = true;
                    dust2.velocity = -NPC.DirectionTo(dust2.position) * 5f;
                }

            NPC.velocity *= 0.96f;
            if (phase >= 2)
            {
                if (AITimer is 240 or 260 or 280)
                {
                    NPC.velocity.X = -11 * NPC.spriteDirection;
                    for (var i = 0; i < Main.rand.Next(5, 8); i++) Shoot(RiflePos, ProjectileType<OS_Bullet>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(Main.rand.Next(11, 18) + DmgIncrease, armRotFront + Main.rand.NextFloat(-0.14f, 0.14f)), CustomSounds.ShotgunBlastKS);
                    SwapFrontArmAnimation(ARM_RIFLE_SHOOT, true);
                }
                if (AITimer > 320)
                {
                    TimerRand = 0;
                    chance -= Main.rand.NextFloat(0.05f, 0.1f);
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }
            }
            else
            {
                if (AITimer == 240)
                {
                    NPC.velocity.X = -11 * NPC.spriteDirection;
                    for (var i = 0; i < Main.rand.Next(5, 8); i++) Shoot(RiflePos, ProjectileType<OS_Bullet>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(Main.rand.Next(17, 21) + DmgIncrease, armRotFront + Main.rand.NextFloat(-0.14f, 0.14f)), CustomSounds.ShotgunBlastKS);
                    SwapFrontArmAnimation(ARM_RIFLE_SHOOT, true);
                }
                if (AITimer > 280)
                {
                    TimerRand = 0;
                    chance -= Main.rand.NextFloat(0.05f, 0.3f);
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }
            }
        }
    }

    private void DoRapidfireRebound(int MAX_GUN_ATTACKS)
    {
        if (phase >= 2)
        {
            AttackChoice = Main.rand.Next(1, MAX_GUN_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        if (armFAniType < ARM_RIFLE || armFAniType > ARM_RIFLE_END) SwapFrontArmAnimation(ARM_RIFLE);

        AITimer++;
        if (AITimer == 1)
        {
            TimerRand = Main.rand.Next(2);
            NPC.netUpdate = true;
        }

        if (AITimer < 60)
        {
            armRotFront.SlowRotation(DefaultGunRot, (float)Math.PI / 60f);
            SnapGunToFiringArea();
            NPC.velocity *= 0.98f;

            TelePredictVector = TimerRand == 0 ? new Vector2(attacker.Center.X - 300, attacker.Center.Y + 200) : new Vector2(attacker.Center.X + 300, attacker.Center.Y - 200);
            TelePredictOpacity += .2f;
        }
        else
        {
            armRotFront = DefaultGunRot;
            SnapGunToFiringArea();
        }

        if (AITimer == 60)
        {
            Teleport(true, attacker.Center + (TimerRand == 0 ? new Vector2(-300, 200) : new Vector2(300, -200)));
            NPC.velocity.Y = TimerRand == 0 ? -15 : 15;
            NPC.velocity.X = 0;
        }

        if (AITimer > 60 && AITimer < 90 && AITimer % 5 == 0)
        {
            NPC.Shoot(RiflePos, ProjectileType<OS_ReboundShot>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(15 + DmgIncrease, armRotFront), CustomSounds.Gun2KS);
            SwapFrontArmAnimation(ARM_RIFLE_SHOOT, true);
        }

        if (AITimer > 90)
        {
            TimerRand = 0;
            armRotFront = DefaultGunRot;
            chance -= Main.rand.NextFloat(0.05f, 0.1f);
            AITimer = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private void DoBarrageShotII(int MAX_GUN_ATTACKS)
    {
        if (phase >= 2)
        {
            AttackChoice = Main.rand.Next(1, MAX_GUN_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 60f);
        SnapGunToFiringArea();

        if (AITimer++ % 20 == 0)
            ShootPos = new Vector2(Main.rand.Next(300, 400) * NPC.RightOfDir(attacker), Main.rand.Next(-60, 60));

        NPC.Move(attacker.Center + ShootPos, NPC.Distance(attacker.Center) < 100 ? 4f : NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 24f : 12f, 14f);

        if (armFAniType < ARM_RIFLE || armFAniType > ARM_RIFLE_END) SwapFrontArmAnimation(ARM_RIFLE);

        if (AITimer % 5 == 0 && ArmsFrame[1] >= 6)
        {
            Shoot(RiflePos, ProjectileType<OS_Bullet>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(26 + DmgIncrease, armRotFront), CustomSounds.Gun1KS);
            SwapFrontArmAnimation(ARM_RIFLE_SHOOT, true);
        }

        if (AITimer >= 15)
        {
            TimerRand = 0;
            chance -= Main.rand.NextFloat(0.02f, 0.2f);
            AITimer = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private void DoTeleportSpam()
    {
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        armRotFront.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), (float)Math.PI / 60f);
        SnapGunToFiringArea();

        if (AITimer++ % 4 == 0 && AITimer <= 50)
        {
            if (phase >= 2)
                SoundEngine.PlaySound(CustomSounds.CriticalBug, NPC.position);

            Teleport(true, attacker.Center + RedeHelper.PolarVector(Main.rand.Next(400, 600), RedeHelper.RandomRotation()));
        }

        if (phase >= 2)
        {
            if (AITimer >= 50)
            {
                AfterimageOpacity = 1;
                float weaken = 1f + ((AITimer - 50) / 15f);
                armRotFront = (Main.rand.NextFloat(-0.3f, 0.3f) / weaken) + DefaultWackyRot;
                armRotBack = (Main.rand.NextFloat(-0.3f, 0.3f) / weaken) + DefaultWackyRot;
                HeadRotation = (Main.rand.NextFloat(-0.3f, 0.3f) / weaken) + DefaultWackyRot;
                NewBodyRotation = Main.rand.NextFloat(-0.3f, 0.3f) / weaken;
                NPC.position += RedeHelper.Spread(20 / weaken);

                if (AITimer < 70 && AITimer % 3 == 0 && !Main.rand.NextBool(3)) Shoot(new Vector2(NPC.Center.X + 2 * NPC.spriteDirection, NPC.Center.Y - 16), ProjectileType<KS3_Lightning>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, Main.rand.Next(500, 1201));
            }
            if (AITimer >= 120)
            {
                TimerRand = 0;
                AITimer = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
        else
        {
            if (AITimer >= 30)
            {
                TimerRand = 0;
                chance -= Main.rand.NextFloat(0.02f, 0.2f);
                AITimer = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
            }
        }
    }

    private void DoBlinkDash()
    {
        HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
        SnapHeadToRotArea();

        const int CHARGE_UP = 60;

        if (armFAniType < ARM_RIFLE || armFAniType > ARM_RIFLE_END) SwapFrontArmAnimation(ARM_RIFLE);

        AfterimageOpacity += 0.2f;

        if (AITimer++ == 1)
        {
            if (phase >= 2)
            {
                TimerRand = Main.rand.Next(4);
                NPC.netUpdate = true;
            }

            Teleport(false, Vector2.Zero);

            SwapBodyAnimation(TILT_BACKWARD);

            SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-0.5f), NPC.position);
            NPC.velocity = -NPC.DirectionTo(attacker.Center) * 40;
            DashTeleOpacity = .2f;
        }

        bool succeedBlink = TimerRand == 0 || phase < 2;

        if (AITimer < CHARGE_UP)
        {
            if (phase >= 2 && Main.rand.NextBool(30))
            {
                NPC.velocity += RedeHelper.Spread(3);
                SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                RedeDraw.SpawnExplosion(new Vector2(NPC.position.X + Main.rand.Next(NPC.width), NPC.position.Y + Main.rand.Next(NPC.height)), Color.OrangeRed, scale: .8f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
                player.ApplyDamageToNPC(NPC, 100, 0, 1);
            }

            if (AITimer == 20)
            {
                SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-0.25f), NPC.position);
                DashTeleOpacity = .4f;
            }

            if (AITimer == 40)
            {
                SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);
                DashTeleOpacity = .6f;
            }

            if (AITimer == CHARGE_UP - 5)
            {
                SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(1), NPC.position);
                DashTeleOpacity = 1f;
            }

            NPC.position += RedeHelper.Spread(AITimer / 15f);

            NPC.LookAtEntity(attacker);
            NPC.rotation.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation() + DefaultWackyRot, (float)Math.PI / 30f);
            armRotFront = NPC.rotation + DefaultGunRot;
            NPC.velocity *= 0.92f;

            for (var k = 0; k < 3; k++)
            {
                Vector2 vector2;
                var angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                vector2.X = (float)(Math.Sin(angle3) * (450 - AITimer));
                vector2.Y = (float)(Math.Cos(angle3) * (450 - AITimer));
                var dust = Main.dust[Dust.NewDust(NPC.Center + vector2, 2, 2, DustType<DustSpark2>(), newColor: new Color(1, 242, 170, 0), Scale: 1f)];
                dust.noGravity = true;
                dust.velocity = dust.position.DirectionTo(NPC.Center) * 15f;
            }
        }
        else
        {
            NPC.LookByVelocity();
            armRotFront = NPC.spriteDirection == 1 ? NPC.rotation : NPC.rotation + (float)Math.PI;
            if (NPC.velocity.Length() > 1)
                NPC.rotation = NPC.spriteDirection == 1 ? NPC.velocity.ToRotation() : NPC.velocity.ToRotation() + (float)Math.PI;
            else
            {
                SwapBodyAnimation(IDLE);
                NPC.rotation = 0;
            }
        }

        if (AITimer == CHARGE_UP - 20 && succeedBlink) NPC.Shoot(NPC.Center, ProjectileType<ShockwaveBoom>(), 0, Vector2.Zero);
        if (AITimer <= CHARGE_UP - 5)
        {
            TargetPos = attacker.Center;

            headFlareOpacity = MathHelper.Lerp(0, 1, AITimer / (float)(CHARGE_UP - 5));

            DashTeleRotation = (TargetPos - NPC.Center).ToRotation();
        }

        if (AITimer == CHARGE_UP)
        {
            if (!succeedBlink)
            {
                DashTeleOpacity = 1f;
                player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 20;

                SoundEngine.PlaySound(CustomSounds.GigaLaserCoolDown.WithPitchOffset(-0.4f), NPC.position);
                SoundEngine.PlaySound(CustomSounds.Gas1, NPC.position);
                SoundEngine.PlaySound(CustomSounds.CriticalBug.WithPitchOffset(-1), NPC.position);
                NPC.Dash(2, true, SoundID.Item74.WithVolume(0), TargetPos);

                NPC.velocity += RedeHelper.Spread(3);
                SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                RedeDraw.SpawnExplosion(new Vector2(NPC.position.X + Main.rand.Next(NPC.width), NPC.position.Y + Main.rand.Next(NPC.height)), Color.OrangeRed, scale: .8f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
                player.ApplyDamageToNPC(NPC, 100, 0, 1);
            }
            else
            {
                HeadFlare(Vector2.Zero);
                SoundEngine.PlaySound(CustomSounds.SparkBlast.WithPitchOffset(0.3f), attacker.Center);
                SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(0.5f), attacker.Center);
                SoundEngine.PlaySound(CustomSounds.NukeExplosionFar.WithPitchOffset(0.5f));
                var speed = (int)NPC.Distance(attacker.Center) / 6;
                speed = (int)MathHelper.Max(speed, 100);
                NPC.Dash(speed, true, SoundID.Item74, TargetPos);

                var angle2 = NPC.velocity.ToRotation();
                for (var i = 0; i < 100; i++)
                {
                    RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-400, 1800), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), 1.5f, Color.Cyan.WithAlpha(0), .95f, 120, extension: 200);
                    RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-400, 1800), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), 1f, Color.LightCyan.WithAlpha(0), .95f, 120, extension: 150);
                    RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-400, 1800), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), new Vector2(2.5f, .5f), Color.Cyan, 120);
                    RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-400, 1800), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), new Vector2(2f, .5f), Color.LightCyan, 120);
                }

                for (var i = 0; i < 200; i++)
                {
                    RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-400, 401), 0), new Vector2(Main.rand.NextFloat(-80, 80), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Cyan, 60, Main.rand.NextFloat(.9f, 0.95f));
                    RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-100, 100), Main.rand.NextFloat(-200, 200)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Cyan, 120, Main.rand.NextFloat(.9f, 0.95f));
                }

                RedeDraw.SpawnExplosion(NPC.Center, Color.Cyan, 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare");
                RedeDraw.SpawnExplosion(NPC.Center, Color.White, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");

                player.GetModPlayer<ScreenPlayer>().Rumble(30, 15);
                player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 100;
            }
        }

        if (AITimer > CHARGE_UP && AITimer < CHARGE_UP + 12 && succeedBlink)
        {
            headFlareOpacity = 1;
            TeleVector = NPC.Center;
            TeleGlow = true;
            NPC.Shoot(NPC.Center, ProjectileType<OmegaBlast>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(3, NPC.rotation + MathHelper.PiOver2));
            NPC.Shoot(NPC.Center, ProjectileType<OmegaBlast>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(3, NPC.rotation - MathHelper.PiOver2));

            var FurtherCenter = NPC.Center + RedeHelper.PolarVector(NPC.width * 2, NPC.velocity.ToRotation());
            Rectangle Hitbox = new((int)FurtherCenter.X - NPC.width / 2, (int)FurtherCenter.Y - NPC.height / 2, NPC.height, NPC.width);
            DamageInHitbox(Hitbox, NPC.damage, 4.5f);
            FurtherCenter = NPC.Center + RedeHelper.PolarVector(NPC.width * 4, NPC.velocity.ToRotation());
            Hitbox = new Rectangle((int)FurtherCenter.X - NPC.width / 2, (int)FurtherCenter.Y - NPC.height / 2, NPC.height, NPC.width);
            DamageInHitbox(Hitbox, NPC.damage, 4.5f);
        }
        if (!succeedBlink && AITimer >= CHARGE_UP && AITimer < CHARGE_UP + 60)
        {
            AfterimageOpacity = 1;
            float weaken = 1f + ((AITimer - CHARGE_UP) / 10f);
            armRotFront = (Main.rand.NextFloat(-0.3f, 0.3f) / weaken) + DefaultWackyRot;
            armRotBack = (Main.rand.NextFloat(-0.3f, 0.3f) / weaken) + DefaultWackyRot;
            HeadRotation = (Main.rand.NextFloat(-0.3f, 0.3f) / weaken) + DefaultWackyRot;
            NewBodyRotation = Main.rand.NextFloat(-0.3f, 0.3f) / weaken;
            NPC.position += RedeHelper.Spread(20 / weaken);

            if (AITimer < CHARGE_UP + 40 && !Main.rand.NextBool(3)) Shoot(new Vector2(NPC.Center.X + 2 * NPC.spriteDirection, NPC.Center.Y - 16), ProjectileType<KS3_Lightning>(), (int)(NPC.damage * .8f), Vector2.Zero, 0, Main.rand.Next(500, 1201));
        }

        int endTime = !succeedBlink ? 90 : 40;
        if (AITimer > CHARGE_UP + 12) NPC.velocity *= 0.7f;
        if (AITimer > CHARGE_UP + endTime && NPC.velocity.Length() < 6)
        {
            SwapBodyAnimation(IDLE);

            Teleport(false, Vector2.Zero);
            NPC.velocity *= 0f;
            NPC.rotation = 0;
            armRotFront = DefaultGunRot;

            TimerRand = 0;
            chance -= Main.rand.NextFloat(0.02f, 0.08f);
            AITimer = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }
}