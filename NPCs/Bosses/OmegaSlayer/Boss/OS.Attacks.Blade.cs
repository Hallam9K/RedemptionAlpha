using System;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    private void DoSlashDash()
    {
        disableTeleporting = true;

        HeadRotation = DefaultWackyRot;

        switch (TimerRand)
        {
            default:
                ShootPos = new Vector2(900 * NPC.RightOfDir(attacker), -400);

                NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 30f : 20, 14f);

                if (armFAniType != ARM_BLADE) SwapFrontArmAnimation(ARM_BLADE, false);

                if (AITimer++ >= 120 || NPC.DistanceSQ(attacker.Center + ShootPos) < 200 * 200)
                {
                    TargetPos = attacker.Center;
                    AITimer = 0;
                    TimerRand = 1;
                    NPC.netUpdate = true;
                }

                break;

            case 1:
                NPC.velocity *= 0.92f;

                NPC.rotation.SlowRotation(NPC.DirectionTo(attacker.Center + attacker.velocity * 10).ToRotation() + DefaultWackyRot, (float)Math.PI / 30f);
                armRotFront = NPC.rotation + DefaultWackyRot;
                armRotBack = NPC.rotation + DefaultWackyRot;

                if (AITimer++ >= 30 || (phase >= 2 && NPC.localAI[0] > 0 && AITimer >= 5))
                {
                    SwapFrontArmAnimation(ARM_BLADE_SLASH);
                    SwapBackArmAnimation(ARM_BLADE_SLASH);

                    SwapBodyAnimation(TILT_FORWARD);

                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);

                    TargetPos = attacker.Center + attacker.velocity * 10;
                    NPC.velocity = NPC.DirectionTo(TargetPos) * 20;

                    NPC.rotation = NPC.velocity.ToRotation() + DefaultWackyRot;

                    AITimer = 0;
                    TimerRand = 2;
                    NPC.netUpdate = true;
                }

                break;

            case 2:
                if (AITimer++ < 10)
                {
                    headFlareOpacity += .3f;
                    NPC.velocity *= 1.13f;
                }

                var armRot = NPC.spriteDirection == 1 ? 0.4f : (float)Math.PI - 0.4f;
                armRotFront = NPC.rotation + armRot;
                armRotBack = NPC.rotation + armRot;

                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.Red.WithAlpha(0), .96f, extension: 150);
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.IndianRed.WithAlpha(0), .96f, extension: 150);

                var pastAttacker = (NPC.Center.X > attacker.Center.X && NPC.spriteDirection == 1) || (NPC.Center.X < attacker.Center.X && NPC.spriteDirection == -1);
                pastAttacker |= AITimer > 60 && (NPC.Center + NPC.velocity * 10).DistanceSQ(attacker.Center) > 1000 * 1000;
                if (AITimer >= 180 || pastAttacker || (NPC.Center + NPC.velocity * 5).DistanceSQ(attacker.Center) < 150 * 150)
                {
                    headFlareOpacity = 1;

                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                    var drawPos = NPC.Center + NPC.velocity + RedeHelper.PolarVector(300, NPC.velocity.ToRotation()) + RedeHelper.PolarVector(20, NPC.velocity.ToRotation() + MathHelper.PiOver2);
                    RedeParticleManager.CreateSlashParticle(drawPos, NPC.velocity * 20, 4f, new Color(193, 255, 219, 0), 18);
                    RedeDraw.SpawnExplosion(drawPos, new Color(193, 255, 219), 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare", rot: NPC.velocity.ToRotation());

                    drawPos = NPC.Center + NPC.velocity + RedeHelper.PolarVector(300, NPC.velocity.ToRotation()) + RedeHelper.PolarVector(-20, NPC.velocity.ToRotation() + MathHelper.PiOver2);
                    RedeParticleManager.CreateSlashParticle(drawPos, NPC.velocity * 20, 4f, new Color(255, 209, 184, 0), 18);
                    RedeDraw.SpawnExplosion(drawPos, new Color(255, 209, 184), 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare", rot: NPC.velocity.ToRotation());

                    SwapFrontArmAnimation(ARM_BLADE_SLASH);
                    SwapBackArmAnimation(ARM_BLADE_SLASH);
                    SoundEngine.PlaySound(CustomSounds.SparkSlash, NPC.position);
                    SoundEngine.PlaySound(CustomSounds.SparkSlash.WithPitchOffset(.2f), NPC.position);
                    SoundEngine.PlaySound(SoundID.Item15, NPC.position);

                    AITimer = 0;
                    TimerRand = 3;
                    NPC.netUpdate = true;
                }

                break;
            case 3:
                var targetAngle = MathHelper.Pi + MathHelper.PiOver4 + .4f;
                if (AITimer++ <= 30)
                {
                    if (AITimer < 20)
                        SlashHitboxID = 1;
                    if (AITimer < 10)
                        SlashHitboxID = 2;
                    // GRAAAAAAAAAAAAAAH
                    armRotFront = NPC.rotation + MathHelper.Lerp(0.4f * NPC.spriteDirection, targetAngle, EaseFunction.EaseCircularOut.Ease(AITimer / 30f)) * -NPC.spriteDirection;
                    armRotBack = NPC.rotation + MathHelper.Lerp(0.4f * NPC.spriteDirection, targetAngle, EaseFunction.EaseCircularOut.Ease(AITimer / 30f)) * NPC.spriteDirection;
                }
                else
                {
                    armRotFront = NPC.rotation + targetAngle * -NPC.spriteDirection;
                    armRotBack = NPC.rotation + targetAngle * NPC.spriteDirection;
                }

                NPC.velocity *= .96f;

                if (AITimer >= 30)
                {
                    SwapBodyAnimation(IDLE);

                    NPC.LookAtEntity(attacker);

                    AITimer = 0;

                    var repeatCount = 2;
                    if (NPC.localAI[0]++ >= repeatCount)
                    {
                        // Finish
                        NPC.rotation = 0;
                        NPC.localAI[0] = 0;
                        TimerRand = 4;
                        NPC.netUpdate = true;
                        break;
                    }

                    TimerRand = 1;
                    NPC.netUpdate = true;
                }

                break;
            case 4:
                armRotFront = NPC.rotation + DefaultWackyRot;
                armRotBack = NPC.rotation + DefaultWackyRot;

                SwapFrontArmAnimation(ARM_BLADE, true);
                SwapBackArmAnimation(ARM_BLADE, true);

                NPC.rotation = 0;

                chance -= Main.rand.NextFloat(0.02f, .3f);
                AITimer = 0;
                TimerRand = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
                break;
        }
    }

    private void DoBuzzsaw(int MAX_BLADE_ATTACKS)
    {
        if (phase >= 2)
        {
            AttackChoice = Main.rand.Next(1, MAX_BLADE_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        disableTeleporting = true;

        HeadRotation = NPC.rotation + DefaultWackyRot;

        switch (TimerRand)
        {
            default:
                armRotFront = NPC.rotation + DefaultWackyRot;
                armRotBack = NPC.rotation + DefaultWackyRot;

                ShootPos = new Vector2(400 * NPC.RightOfDir(attacker), -200);

                NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 30f : 20, 14f);

                if (armFAniType != ARM_BLADE)
                    SwapFrontArmAnimation(ARM_BLADE, false);
                if (armBAniType != ARM_BLADE)
                    SwapBackArmAnimation(ARM_BLADE, false);

                if (AITimer++ >= 120 || NPC.DistanceSQ(attacker.Center + ShootPos) < 200 * 200)
                {
                    SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);

                    SwapFrontArmAnimation(ARM_BLADE_SLASH);
                    SwapBackArmAnimation(ARM_BLADE_SLASH);

                    TargetPos = attacker.Center;
                    AITimer = 0;
                    TimerRand = 1;
                    NPC.netUpdate = true;
                }

                break;

            case 1:
                NPC.velocity *= 0.92f;

                if (AITimer <= 30)
                {
                    headFlareOpacity += 0.18f;
                    var lerpValue = EaseFunction.EaseCircularOut.Ease(AITimer / 30f);
                    armRotFront = MathHelper.Lerp(0, -MathHelper.Pi, lerpValue) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    armRotBack = MathHelper.Lerp(0, -MathHelper.Pi, lerpValue) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    NewBodyRotation = MathHelper.Lerp(0, -0.4f, lerpValue) * NPC.spriteDirection;
                }
                else if (AITimer >= 40)
                {
                    var startTime = AITimer - 40;
                    armRotFront = MathHelper.Lerp(-MathHelper.Pi, .6f, startTime / 5f) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    armRotBack = MathHelper.Lerp(-MathHelper.Pi, .6f, startTime / 5f) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    NewBodyRotation = MathHelper.Lerp(-0.4f, MathHelper.PiOver2, startTime / 5f) * NPC.spriteDirection;
                }
                else
                {
                    armRotFront = -MathHelper.Pi * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    armRotBack = -MathHelper.Pi * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                }

                if (AITimer++ >= 45)
                {
                    armRotFront = 0;
                    armRotBack = 0;
                    NewBodyRotation = 0;
                    SwapBodyAnimation(SPIN);
                    NPC.velocity.X += 30 * NPC.spriteDirection;

                    SoundEngine.PlaySound(CustomSounds.SparkPierce, NPC.position);
                    RedeDraw.SpawnExplosion(NPC.Center, Color.Red, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");

                    player.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                    player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 10;

                    AITimer = 0;
                    TimerRand = 2;
                    NPC.netUpdate = true;
                }

                break;

            case 2:

                for (var i = 0; i < 10; i++)
                {
                    var randRot = RedeHelper.RandomRotation();
                    Dust.NewDustPerfect(NPC.Center + NPC.velocity + RedeHelper.PolarVector(80, randRot), DustType<DustSpark2>(), RedeHelper.PolarVector(4, randRot + MathHelper.PiOver2), 0, new Color(193, 255, 219) * 0.8f, 1.6f);
                    Dust.NewDustPerfect(NPC.Center + NPC.velocity + RedeHelper.PolarVector(-80, randRot), DustType<DustSpark>(), RedeHelper.PolarVector(-4, randRot + MathHelper.PiOver2), 0, new Color(255, 159, 124) * 0.8f, 1.6f);
                }

                NPC.spriteDirection = 1;
                AfterimageOpacity = .8f;
                NPC.Move(player.Center, 60, 65);

                NPC.rotation += 2f * NPC.spriteDirection;

                if (AITimer++ >= 300)
                {
                    NPC.rotation = 0;
                    SwapBodyAnimation(IDLE);

                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);

                    AITimer = 0;
                    TimerRand = 4;
                    NPC.netUpdate = true;
                }

                break;
            case 4:
                armRotFront = NPC.rotation + DefaultWackyRot;
                armRotBack = NPC.rotation + DefaultWackyRot;

                SwapFrontArmAnimation(ARM_BLADE, true);
                SwapBackArmAnimation(ARM_BLADE, true);

                chance -= Main.rand.NextFloat(0.02f, 1f);
                AITimer = 0;
                TimerRand = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
                break;
        }
    }

    private void DoBuzzsawBlinkDash(int MAX_BLADE_ATTACKS)
    {
        if (phase >= 2)
        {
            AttackChoice = Main.rand.Next(1, MAX_BLADE_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        disableTeleporting = true;

        HeadRotation = NPC.rotation + DefaultWackyRot;

        const int CHARGE_UP = 60 + 30;

        switch (TimerRand)
        {
            default:
                armRotFront = NPC.rotation + DefaultWackyRot;
                armRotBack = NPC.rotation + DefaultWackyRot;

                ShootPos = new Vector2(400 * NPC.RightOfDir(attacker), -200);

                NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 1600 * 1600 ? 30f : 20, 14f);

                if (armFAniType != ARM_BLADE)
                    SwapFrontArmAnimation(ARM_BLADE, false);
                if (armBAniType != ARM_BLADE)
                    SwapBackArmAnimation(ARM_BLADE, false);

                if (AITimer++ >= 120 || NPC.DistanceSQ(attacker.Center + ShootPos) < 200 * 200)
                {
                    SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);

                    SwapFrontArmAnimation(ARM_BLADE_SLASH);
                    SwapBackArmAnimation(ARM_BLADE_SLASH);

                    TargetPos = attacker.Center;
                    AITimer = 0;
                    TimerRand = 1;
                    NPC.netUpdate = true;
                }

                break;

            case 1:
                NPC.velocity *= 0.92f;

                if (AITimer <= 30)
                {
                    headFlareOpacity += 0.18f;
                    var lerpValue = EaseFunction.EaseCircularOut.Ease(AITimer / 30f);
                    armRotFront = MathHelper.Lerp(0, -MathHelper.Pi, lerpValue) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    armRotBack = MathHelper.Lerp(0, -MathHelper.Pi, lerpValue) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    NewBodyRotation = MathHelper.Lerp(0, -0.4f, lerpValue) * NPC.spriteDirection;
                }
                else if (AITimer >= 40)
                {
                    var startTime = AITimer - 40;
                    armRotFront = MathHelper.Lerp(-MathHelper.Pi, .6f, startTime / 5f) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    armRotBack = MathHelper.Lerp(-MathHelper.Pi, .6f, startTime / 5f) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    NewBodyRotation = MathHelper.Lerp(-0.4f, MathHelper.PiOver2, startTime / 5f) * NPC.spriteDirection;
                }
                else
                {
                    armRotFront = -MathHelper.Pi * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                    armRotBack = -MathHelper.Pi * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                }

                if (AITimer++ >= 45)
                {
                    armRotFront = 0;
                    armRotBack = 0;
                    NewBodyRotation = 0;
                    SwapBodyAnimation(SPIN);
                    NPC.velocity.X += 30 * NPC.spriteDirection;

                    SoundEngine.PlaySound(CustomSounds.SparkPierce, NPC.position);
                    RedeDraw.SpawnExplosion(NPC.Center, Color.Red, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");

                    player.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                    player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 10;

                    AITimer = 0;
                    TimerRand = 2;
                    NPC.netUpdate = true;
                }

                break;

            case 2:

                for (var i = 0; i < 10; i++)
                {
                    var randRot = RedeHelper.RandomRotation();
                    Dust.NewDustPerfect(NPC.Center + NPC.velocity + RedeHelper.PolarVector(80, randRot), DustType<DustSpark2>(), RedeHelper.PolarVector(4, randRot + MathHelper.PiOver2), 0, new Color(193, 255, 219) * 0.8f, 1.6f);
                    Dust.NewDustPerfect(NPC.Center + NPC.velocity + RedeHelper.PolarVector(-80, randRot), DustType<DustSpark>(), RedeHelper.PolarVector(-4, randRot + MathHelper.PiOver2), 0, new Color(255, 159, 124) * 0.8f, 1.6f);
                }

                NPC.spriteDirection = 1;
                AfterimageOpacity = .8f;

                if (AITimer < CHARGE_UP)
                {
                    if (NPC.DistanceSQ(attacker.Center) <= 600 * 600)
                    {
                        NPC.Move(attacker.Center, 60, 65, false, true);
                    }
                    else
                    {
                        if (NPC.DistanceSQ(attacker.Center) >= 1400 * 1400)
                            NPC.Move(attacker.Center, 100, 30);
                        else
                            NPC.Move(attacker.Center, 60, 65);
                    }
                }

                NPC.rotation += 2f * NPC.spriteDirection;

                if (AITimer++ == 30)
                {
                    SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-0.5f), NPC.position);
                    DashTeleOpacity = .4f;
                }

                if (AITimer > 30 && AITimer < CHARGE_UP)
                {
                    if (AITimer == 20 + 30)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-0.25f), NPC.position);
                        DashTeleOpacity = .8f;
                    }

                    if (AITimer == 40 + 30)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);
                        DashTeleOpacity = 1.2f;
                    }

                    if (AITimer == CHARGE_UP - 5)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(1), NPC.position);
                        DashTeleOpacity = 1.6f;
                    }

                    NPC.position += RedeHelper.Spread(AITimer / 15f);

                    NPC.velocity *= 0.99f;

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

                if (AITimer == CHARGE_UP - 20) NPC.Shoot(NPC.Center, ProjectileType<ShockwaveBoom>(), 0, Vector2.Zero);
                if (AITimer > 30 && AITimer <= CHARGE_UP - 5)
                {
                    if (NPC.localAI[0] >= 3 && !Main.getGoodWorld)
                        TargetPos = attacker.Center + RedeHelper.PolarVector(300, (attacker.Center - NPC.Center).ToRotation() + (Main.rand.NextBool() ? -MathHelper.PiOver2 : MathHelper.PiOver2));
                    else
                        TargetPos = attacker.Center + attacker.velocity * 40;

                    headFlareOpacity = MathHelper.Lerp(0, 1, (AITimer - 30) / (float)(CHARGE_UP - 5));

                    DashTeleRotation = (TargetPos - NPC.Center).ToRotation();
                }

                if (AITimer == CHARGE_UP)
                {
                    HeadFlare(Vector2.Zero);
                    SoundEngine.PlaySound(CustomSounds.SparkBlast.WithPitchOffset(0.3f), attacker.Center);
                    SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(0.8f), attacker.Center);
                    SoundEngine.PlaySound(CustomSounds.NukeExplosionFar.WithPitchOffset(0.5f));
                    var speed = (int)NPC.Distance(attacker.Center) / 6;
                    speed = (int)MathHelper.Max(speed, 100);
                    NPC.Dash(speed, true, SoundID.Item74, TargetPos);

                    var angle2 = NPC.velocity.ToRotation();
                    for (var i = 0; i < 60; i++)
                    {
                        RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-400, 1800), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), 1.5f, Color.Cyan.WithAlpha(0), .95f, 120, extension: 200);
                        RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-400, 1800), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), 1f, Color.LightCyan.WithAlpha(0), .95f, 120, extension: 150);
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-400, 1800), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), new Vector2(2.5f, .5f), Color.Cyan, 120);
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-400, 1800), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), new Vector2(2f, .5f), Color.LightCyan, 120);
                    }

                    for (var i = 0; i < 120; i++)
                    {
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-400, 401), 0), new Vector2(Main.rand.NextFloat(-80, 80), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Cyan, 60, Main.rand.NextFloat(.9f, 0.95f));
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-100, 100), Main.rand.NextFloat(-200, 200)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Cyan, 120, Main.rand.NextFloat(.9f, 0.95f));
                    }

                    RedeDraw.SpawnExplosion(NPC.Center, Color.Cyan, 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare");
                    RedeDraw.SpawnExplosion(NPC.Center, Color.White, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");

                    player.GetModPlayer<ScreenPlayer>().Rumble(30, 15);
                    player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 50;
                }

                if (AITimer > CHARGE_UP && AITimer < CHARGE_UP + 12)
                {
                    headFlareOpacity = 1;
                    TeleVector = NPC.Center;
                    TeleGlow = true;

                    var FurtherCenter = NPC.Center + RedeHelper.PolarVector(NPC.width * 2, NPC.velocity.ToRotation());
                    Rectangle Hitbox = new((int)FurtherCenter.X - NPC.width / 2, (int)FurtherCenter.Y - NPC.height / 2, NPC.height, NPC.width);
                    DamageInHitbox(Hitbox, NPC.damage, 4.5f);
                    FurtherCenter = NPC.Center + RedeHelper.PolarVector(NPC.width * 4, NPC.velocity.ToRotation());
                    Hitbox = new Rectangle((int)FurtherCenter.X - NPC.width / 2, (int)FurtherCenter.Y - NPC.height / 2, NPC.height, NPC.width);
                    DamageInHitbox(Hitbox, NPC.damage, 4.5f);
                }

                if (AITimer > CHARGE_UP + 12) NPC.velocity *= 0.8f;
                if (AITimer > CHARGE_UP + 20 && NPC.velocity.Length() < 6)
                {
                    if (NPC.localAI[0]++ < 3)
                    {
                        AITimer = 30 + 20 * (NPC.localAI[0] - 1);
                        break;
                    }

                    NPC.localAI[0] = 0;
                    SwapBodyAnimation(IDLE);

                    Teleport(false, Vector2.Zero);
                    NPC.velocity *= 0f;
                    NPC.rotation = 0;

                    armRotFront = NPC.rotation + DefaultWackyRot;
                    armRotBack = NPC.rotation + DefaultWackyRot;

                    SwapFrontArmAnimation(ARM_BLADE, true);
                    SwapBackArmAnimation(ARM_BLADE, true);

                    TimerRand = 0;
                    chance -= Main.rand.NextFloat(0.1f, 0.4f);
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;
        }
    }

    private void DoHyperCleaver(int MAX_BLADE_ATTACKS)
    {
        disableTeleporting = true;

        HeadRotation = DefaultWackyRot;
        NPC.rotation = NPC.velocity.X * 0.02f;

        switch (TimerRand)
        {
            default:
                armRotFront = NPC.rotation + DefaultWackyRot;

                if (AITimer++ == 0)
                {
                    Teleport(false, Vector2.Zero);
                    NPC.LookAtEntity(attacker);
                }

                NPC.velocity *= 0.8f;

                if (armFAniType != ARM_CLEAVER_START && armFAniType != ARM_CLEAVER)
                    SwapFrontArmAnimation(ARM_CLEAVER_START);

                if (armFAniType == ARM_CLEAVER)
                {
                    SoundEngine.PlaySound(CustomSounds.PlungingJavelin.WithPitchOffset(-0.4f), NPC.position);
                    SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(-1f), NPC.position);

                    armRotFront = (-MathHelper.Pi - MathHelper.PiOver4) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;

                    AITimer = 0;
                    TimerRand = 1;
                    NPC.netUpdate = true;
                }

                break;
            case 1:
                if (AITimer++ == 30) SwapFrontArmAnimation(ARM_CLEAVER_READY);

                if (AITimer <= 30)
                {
                    var lerpValue = EaseFunction.EaseQuadOut.Ease(AITimer / 30f);
                    armRotFront = MathHelper.Lerp(-MathHelper.Pi - MathHelper.PiOver4, 0, lerpValue) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                }
                else
                {
                    NPC.LookAtEntity(attacker);
                    NPC.Move(attacker.Center, 20, 80);

                    armRotFront = MathHelper.Lerp(-MathHelper.Pi - MathHelper.PiOver4, 0, 1) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                }

                if (AITimer == 50)
                {
                    SwapFrontArmAnimation(ARM_CLEAVER_SWING);
                    AITimer = 0;
                    TimerRand = 2;
                    NPC.netUpdate = true;
                }

                break;
            case 2:
                if (AITimer++ == 0)
                {
                    SwapFrontArmAnimation(ARM_CLEAVER_SWING);

                    backFlareOpacity = 2;

                    NPC.LookAtEntity(attacker);
                    if (NPC.DistanceSQ(attacker.Center) < 300 * 300)
                        NPC.velocity += NPC.DirectionTo(attacker.Center) * 20;
                    else
                        NPC.velocity += NPC.DirectionTo(attacker.Center) * 50;
                }
                else
                {
                    NPC.velocity *= 0.95f;
                }

                if (AITimer <= 20)
                {
                    headFlareOffset = Vector2.Zero;
                    headFlareOpacity = 1;
                }

                if (AITimer <= 30f)
                {
                    if (AITimer >= 13)
                    {
                        if (AITimer <= 17)
                            SlashHitboxID = 3;
                        if (AITimer <= 15)
                            SlashHitboxID = 4;
                    }

                    if (AITimer == 10)
                    {
                        SoundEngine.PlaySound(CustomSounds.ElectricSlash.WithPitchOffset(-0.5f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkSlash.WithPitchOffset(-0.5f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(-0.5f), NPC.position);
                    }

                    headFlareOffset = Vector2.Zero;
                    headFlareOpacity = 1;

                    var lerpValue = EaseFunction.EaseQuinticInOut.Ease(AITimer / 30f);
                    armRotFront = MathHelper.Lerp(0, -MathHelper.Pi - 2.5f, lerpValue) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                }
                else
                {
                    armRotFront = MathHelper.Lerp(0, -MathHelper.Pi - 2.5f, 1) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                }

                if (AITimer < 6)
                {
                    trail = null;
                    trailVector = new Vector2[trailLength];
                }
                else
                {
                    TrailSetUp();
                }

                if (AITimer >= 60)
                {
                    AITimer = 0;
                    TimerRand = 4;
                    trail = null;
                    trailVector = new Vector2[trailLength];
                    if (RedeHelper.Chance(chance + 0.3f))
                    {
                        chance -= Main.rand.NextFloat(.2f, .3f);
                        AITimer = 0;
                        TimerRand = 3;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (RedeHelper.Chance(1 - chance) && phase >= 2)
                    {
                        chance += Main.rand.NextFloat(.2f, .3f);
                        AITimer = 0;
                        TimerRand = 0;
                        AttackChoice = 5;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.netUpdate = true;
                }
                break;
            case 3:
                if (AITimer++ == 0)
                {
                    backFlareOpacity = 2;

                    NPC.LookAtEntity(attacker);
                    if (NPC.DistanceSQ(attacker.Center) < 200 * 200)
                        NPC.velocity += NPC.DirectionTo(attacker.Center) * 20;
                    else
                        NPC.velocity += NPC.DirectionTo(attacker.Center) * 40;
                }
                else
                {
                    NPC.velocity *= 0.95f;
                }

                if (AITimer <= 20)
                {
                    headFlareOffset = Vector2.Zero;
                    headFlareOpacity = 1;
                }

                if (AITimer <= 30f)
                {
                    if (AITimer >= 13)
                    {
                        if (AITimer <= 17)
                            SlashHitboxID = 3;
                        if (AITimer <= 15)
                            SlashHitboxID = 4;
                    }

                    if (AITimer == 10)
                    {
                        SoundEngine.PlaySound(CustomSounds.ElectricSlash.WithPitchOffset(-0.5f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkSlash.WithPitchOffset(-0.5f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(-0.5f), NPC.position);
                    }

                    var lerpValue = EaseFunction.EaseQuinticInOut.Ease(AITimer / 30f);
                    armRotFront = MathHelper.Lerp(-MathHelper.Pi - 3f, 0.7f, lerpValue) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                }
                else
                {
                    armRotFront = MathHelper.Lerp(-MathHelper.Pi - 3f, 0.7f, 1) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                }

                if (AITimer < 6)
                {
                    trail = null;
                    trailVector = new Vector2[trailLength];
                }
                else
                {
                    TrailSetUp();
                }

                if (AITimer >= 60)
                {
                    AITimer = 0;
                    TimerRand = 4;
                    trail = null;
                    trailVector = new Vector2[trailLength];
                    if (RedeHelper.Chance(chance))
                    {
                        chance -= Main.rand.NextFloat(.4f, .6f);
                        AITimer = 0;
                        TimerRand = 2;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (RedeHelper.Chance(chance) && phase >= 2)
                    {
                        chance -= Main.rand.NextFloat(.2f, .3f);
                        AITimer = 0;
                        TimerRand = 0;
                        AttackChoice = 5;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.netUpdate = true;
                }
                break;
            case 4:
                armRotFront = NPC.rotation + DefaultWackyRot;
                armRotBack = NPC.rotation + DefaultWackyRot;

                SwapFrontArmAnimation(ARM_CLEAVER_END, true);

                NPC.rotation = 0;

                chance -= 1;
                AITimer = 0;
                TimerRand = 0;
                AttackChoice = -1;
                NPC.netUpdate = true;
                break;
        }
    }

    private void DoCleaverOnslaught()
    {
        disableTeleporting = true;

        HeadRotation = DefaultWackyRot;
        NPC.rotation = NPC.velocity.X * 0.02f;

        switch (TimerRand)
        {
            case 0:
                ShootPos = new Vector2(600 * NPC.RightOfDir(attacker), -200);

                if (AITimer == 30)
                    SwapFrontArmAnimation(ARM_CLEAVER_SWING);

                NPC.LookAtEntity(attacker);
                armRotFront.SlowRotation(NPC.Center.DirectionTo(attacker.Center).ToRotation(), 0.2f);// MathHelper.Lerp(-MathHelper.Pi - MathHelper.PiOver4, 0, 1) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;

                if (AITimer > 30 && NPC.DistanceSQ(attacker.Center + ShootPos) < 200 * 200)
                {
                    AITimer = 0;
                    TimerRand = 1;
                    NPC.netUpdate = true;
                    break;
                }
                else
                {
                    NPC.Move(attacker.Center + ShootPos, 30f, 14f);
                }
                AITimer++;
                break;
            case 1:
                NPC.velocity *= 0.9f;
                if (AITimer == 10)
                {
                    SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);
                    for (int i = -9; i < 12; i += 2)
                    {
                        Vector2 pos = NPC.Center + _armsOrigin + armRotFront.ToRotationVector2() * -120;
                        Shoot(pos, ProjectileType<OS_PhantomCleaver>(), NPC.damage, armRotFront.ToRotationVector2() * -20, i, Main.rand.Next(30, 51));
                    }
                }
                if (AITimer++ > 60)
                {
                    AITimer = 0;
                    TimerRand = 2;
                    AttackChoice = 4;
                    NPC.netUpdate = true;
                }
                break;
        }
    }
}