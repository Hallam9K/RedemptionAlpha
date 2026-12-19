using System;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    private void DoGuillotineWheelKick()
    {
        disableTeleporting = true;
        NPC.Redemption().ignoreNewTargeting = true;

        armRotBack = DefaultWackyRot;
        armRotFront = DefaultWackyRot;

        if (AITimer++ == 0)
        {
            SwapBackArmAnimation(ARM_PUNCH_READY);
            SwapFrontArmAnimation(ARM_PUNCH_READY);
        }

        if (AITimer <= 40)
        {
            NPC.rotation = NPC.velocity.X * 0.01f;
            ShootPos = new Vector2(200 * NPC.RightOfDir(attacker), -60);
            NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 20f : 17f, 5f);
        }

        if (AITimer == 40) SwapBodyAnimation(WHEELKICK);

        if (AITimer > 40 && AITimer < 100)
        {
            if (AITimer % 10 == 0)
                SoundEngine.PlaySound(CustomSounds.PlungingJavelin.WithPitchOffset(.2f), NPC.position);

            NPC.rotation += .3f * NPC.spriteDirection;
            ShootPos = new Vector2(attacker.velocity.X * 30, -600);
            if (NPC.Center.Y < attacker.Center.Y - 600 || AITimer > 80)
            {
                NPC.velocity *= 0.2f;
                AITimer = 100;

                SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(0.9f), NPC.position);
                for (var i = 1; i <= 10; i++)
                {
                    var p = Shoot(NPC.Center, ProjectileType<OS_Wheelkick_Holo>(), NPC.damage, new Vector2(10 * i, -2 * i), phase);
                    Main.projectile[p].spriteDirection = NPC.spriteDirection;
                    p = Shoot(NPC.Center, ProjectileType<OS_Wheelkick_Holo>(), NPC.damage, new Vector2(-10 * i, -2 * i), phase);
                    Main.projectile[p].spriteDirection = NPC.spriteDirection;
                }

                NPC.netUpdate = true;
            }
            else
            {
                NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 34f : 26f, 3f);
            }
        }
        else if (AITimer >= 100 && AITimer < 200)
        {
            if (AITimer >= 100 && AITimer < 110)
            {
                NPC.rotation = 0;
                NPC.velocity.Y -= 0.01f;
            }

            if (AITimer == 110)
            {
                SoundEngine.PlaySound(CustomSounds.SparkSlash, NPC.position);
                SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(-0.3f), NPC.position);
                NPC.velocity.Y += 50f;
            }

            if (AITimer >= 110)
            {
                headFlareOffset = new Vector2(6 * NPC.spriteDirection, 26);
                headFlareOpacity += 0.2f;

                Rectangle Hitbox = new((int)NPC.Center.X - 50 + 8 * NPC.spriteDirection, (int)NPC.Center.Y - 42 - 5, 100, 84);
                DamageInHitbox(Hitbox, NPC.damage, 4.5f);
            }

            if (AITimer > 160 || NPC.Center.Y > attacker.Center.Y + 400)
            {
                AITimer = 200;
                SwapBodyAnimation(IDLE);
                NPC.netUpdate = true;
            }
        }
        else if (AITimer >= 200)
        {
            NPC.rotation = NPC.velocity.X * 0.01f;
            if (AITimer > 220)
            {
                ShootPos = new Vector2(200 * NPC.RightOfDir(attacker), -60);
                NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 30f : 22f, 8f);
            }
            else
            {
                NPC.velocity *= 0.8f;
            }
        }

        if (AITimer > 240)
        {
            NPC.rotation = 0;
            chance -= Main.rand.NextFloat(0.1f, 0.3f);
            TimerRand = 0;
            AITimer = 0;
            AttackChoice = -1;
            NPC.netUpdate = true;
        }
    }

    private void DoIronPummel()
    {
        NPC.Redemption().ignoreNewTargeting = true;

        armRotBack = DefaultWackyRot;
        armRotFront = DefaultWackyRot;

        switch (TimerRand)
        {
            default:
                if (NPC.localAI[0] == 0 && Main.rand.NextBool())
                {
                    AttackChoice = Main.rand.Next(1, 5 + 1);
                    AITimer = 0;
                    NPC.netUpdate = true;
                    break;
                }

                SwapBackArmAnimation(ARM_PUNCH_READY);
                SwapFrontArmAnimation(ARM_PUNCH_READY);

                if (NPC.DistanceSQ(attacker.Center) > 300 * 300) Teleport(false, Vector2.Zero);
                AITimer = 0;
                TimerRand = 1;
                break;
            case 1:
                NPC.LookAtEntity(attacker);

                ShootPos = new Vector2(200 * NPC.RightOfDir(attacker), 20);

                if (NPC.DistanceSQ(attacker.Center + ShootPos) < 80 * 80 || AITimer++ > 40)
                {
                    TimerRand = 2;

                    SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-0.2f), NPC.position);
                    NPC.frameCounter = 0;
                    if (Main.rand.NextBool(2))
                        SwapBackArmAnimation(ARM_PUNCH_SET, true);
                    else
                        SwapFrontArmAnimation(ARM_PUNCH_SET, true);
                }
                else
                {
                    NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 400 * 400 ? 35f : 25f, 5f);
                }

                break;
            case 2:
                var punchStart = 40 - (int)(NPC.localAI[0] * 2);
                punchStart = (int)MathHelper.Max(punchStart, 0);

                if (AITimer++ <= punchStart - 3)
                {
                    var progress = MathHelper.SmoothStep(0, 1, AITimer / (float)punchStart);
                    for (var i = 0; i < MathHelper.Lerp(2, 6, progress); i++)
                    {
                        var originPos = NPC.Center - new Vector2(20 * NPC.spriteDirection, 20);
                        var position = originPos + Main.rand.NextVector2CircularEdge(100, 100) * Main.rand.NextFloat(0.75f, 2 - progress);
                        var color = Color.Lerp(Color.Red with { A = 0 } * 0.5f, Color.IndianRed with { A = 0 }, progress);
                        RedeParticleManager.CreateSpeedParticle(position, position.DirectionTo(originPos) * Main.rand.NextFloat(20, 40), Main.rand.NextFloat(1f, 1.5f), color);
                    }

                    NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 400 * 400 ? 35f : 25f, 15f);
                }

                if (AITimer == punchStart)
                {
                    if (armFAniType == ARM_PUNCH_SET)
                        SwapFrontArmAnimation(ARM_PUNCH_GO);
                    if (armBAniType == ARM_PUNCH_SET)
                        SwapBackArmAnimation(ARM_PUNCH_GO);
                }

                if (AITimer >= punchStart && AITimer < punchStart + 10)
                    NPC.velocity *= 0.9f;

                if (AITimer == punchStart + 10)
                {
                    headFlareOpacity = 1;
                    SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch.WithPitchOffset(.5f), NPC.position);
                    SoundEngine.PlaySound(CustomSounds.SparkStrike, NPC.position);
                    SoundEngine.PlaySound(CustomSounds.Swoosh1, NPC.position);
                    NPC.velocity.X = 40 * NPC.spriteDirection;

                    RedeDraw.SpawnExplosion(NPC.Center + NPC.velocity - new Vector2(20 * NPC.spriteDirection, 20), Color.IndianRed, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare", rot: 0);
                }

                if (AITimer >= punchStart + 20)
                    NPC.velocity *= 0.9f;

                if (AITimer >= punchStart + 10 && AITimer <= punchStart + 20)
                {
                    Rectangle Hitbox = new((int)NPC.Center.X - 6 + 28 * NPC.spriteDirection, (int)NPC.Center.Y - 6 - 18, 12, 12);
                    DamageInHitbox(Hitbox, (int)(NPC.damage * .9f));
                }

                if (phase >= 2 && AITimer == punchStart + 12)
                {
                    Shoot(new Vector2(NPC.Center.X + 15 * NPC.spriteDirection, NPC.Center.Y - 11), ProjectileType<OS_RocketFist>(), NPC.damage, new Vector2(40 * NPC.spriteDirection, 0), CustomSounds.MissileFire1);
                }

                var end = punchStart + (60 - (int)(NPC.localAI[0] * 10));
                end = (int)MathHelper.Max(end, punchStart + 20);
                if (AITimer >= end)
                {
                    if (NPC.localAI[0]++ <= 3 || RedeHelper.Chance(0.35f))
                    {
                        SwapBackArmAnimation(ARM_PUNCH_READY, true);
                        SwapFrontArmAnimation(ARM_PUNCH_READY, true);

                        TimerRand = 0;
                        AITimer = 1;
                        NPC.netUpdate = true;
                    }
                    else
                    {
                        SwapBackArmAnimation(ARM_IDLE);
                        SwapFrontArmAnimation(ARM_IDLE);

                        NPC.LookAtEntity(attacker);
                        chance -= Main.rand.NextFloat(0.05f, 0.1f);
                        NPC.localAI[0] = 0;
                        TimerRand = 0;
                        AITimer = 0;
                        AttackChoice = -1;
                        NPC.netUpdate = true;
                    }
                }

                break;
        }
    }

    private void DoThunderboltKnee()
    {
        NPC.Redemption().ignoreNewTargeting = true;
        disableTeleporting = true;

        armRotBack = NPC.rotation + DefaultWackyRot;
        armRotFront = NPC.rotation + DefaultWackyRot;

        HeadRotation = DefaultWackyRot;

        Lighting.AddLight(NPC.Center + NPC.velocity, 1f, .7f, .7f);

        switch (TimerRand)
        {
            default:
                if (NPC.DistanceSQ(attacker.Center) > 500 * 500) Teleport(false, Vector2.Zero);
                AITimer = 0;
                TimerRand = 1;
                break;
            case 1:
                NPC.LookAtEntity(attacker);

                ShootPos = new Vector2(500 * NPC.RightOfDir(attacker), 160);

                NPC.rotation.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation() + DefaultWackyRot, (float)Math.PI / 60f);

                if (NPC.DistanceSQ(attacker.Center + ShootPos) < 80 * 80 || AITimer++ > 30)
                {
                    SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-0.2f), NPC.position);

                    AITimer = 0;
                    TimerRand = 2;
                    SwapBodyAnimation(KNEE_SMASH_PREP);
                    NPC.netUpdate = true;
                }
                else
                {
                    NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 35f : 25f, 15f);
                }

                break;
            case 2:
                if (AITimer < 30)
                    NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 35f : 25f, 15f);
                else
                    NPC.velocity *= 0.8f;

                NPC.position += RedeHelper.Spread(AITimer / 5f);
                NPC.rotation.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation() + DefaultWackyRot, (float)Math.PI / 30f);

                backFlareOpacity += 0.07f;

                var spawnPos = NPC.Center + Vector2.UnitX.RotateRandom(6.28f) * 10;
                var velocity = spawnPos.DirectionTo(NPC.Center) * Main.rand.NextFloat(150, 180);

                if (AITimer == 45)
                    SwapBodyAnimation(KNEE_SMASH);

                if (AITimer++ >= 50)
                {
                    headFlareOpacity = 1;
                    SoundEngine.PlaySound(SoundID.Item74.WithPitchOffset(0.5f), NPC.position);

                    for (var i = 0; i < 50; i++)
                    {
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-100, 100), 0), new Vector2(Main.rand.NextFloat(-30, 30), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Cyan, 60, Main.rand.NextFloat(.9f, 0.95f));
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-100, 100), Main.rand.NextFloat(-30, 30)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Cyan, 120, Main.rand.NextFloat(.9f, 0.95f));
                    }

                    RedeDraw.SpawnExplosion(NPC.Center, Color.Cyan, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");
                    RedeDraw.SpawnExplosion(NPC.Center, Color.White, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");

                    player.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                    player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 10;

                    TargetPos = attacker.Center + attacker.velocity * 2;

                    NPC.velocity = NPC.DirectionTo(TargetPos) * 70;
                    NPC.rotation = NPC.velocity.ToRotation() + DefaultWackyRot;
                    SwapBodyAnimation(KNEE_SMASH);
                    AITimer = 0;
                    TimerRand = 3;
                    NPC.netUpdate = true;
                }

                break;
            case 3:
                if (AITimer++ >= 30)
                    NPC.velocity *= 0.98f;

                backFlareOpacity = 1;

                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1f, Color.Red.WithAlpha(0) * .5f, .9f, 120, extension: 150);
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1f, Color.DarkRed.WithAlpha(0) * .5f, .9f, 120, extension: 150);

                Rectangle Hitbox = new((int)NPC.Center.X - 20, (int)NPC.Center.Y - 20, 40, 40);
                if (NPC.localAI[0] >= 0 && Main.LocalPlayer.Hitbox.Intersects(Hitbox))
                {
                    RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(Main.LocalPlayer.Center, NPC.Center), Color.IndianRed, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");
                    RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(Main.LocalPlayer.Center, NPC.Center), Color.Red, 0, 0, noDust: true, scale: 5, tex: "Redemption/Textures/BigFlare");

                    for (float i = -8; i < 9; i += .15f)
                    {
                        var scale = (16 - MathF.Abs(i)) * 0.1f;
                        var squish = (16 - MathF.Abs(i)) * (0.8f + 0.4f * Main.rand.NextFloat());
                        var angle = i * 0.05f + 0.015f * Main.rand.NextFloat();
                        var speed = 20 + 5 * Main.rand.NextFloat();
                        var vel = NPC.velocity.SafeNormalize(default).RotatedBy(angle);
                        var pos = NPC.Center + vel * speed * 0.8f * (16 - MathF.Abs(i));
                        RedeParticleManager.CreateImpactParticle(pos, vel * 10, scale, new Color(255, 0, 0, 255), 2, -0.4f, squish, 2, 30);
                    }

                    SoundEngine.PlaySound(CustomSounds.SmashCriticalHit, NPC.position);

                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 100;
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.owner != Main.myPlayer)
                            continue;

                        if (proj.ownerHitCheck || Main.LocalPlayer.heldProj == proj.whoAmI)
                            proj.Kill();
                    }

                    lockedIn = Main.LocalPlayer.whoAmI;
                    NPC.localAI[0] = 0;
                    TimerRand = 4;
                    NPC.netUpdate = true;
                    break;
                }

                if (AITimer >= 40)
                {
                    headFlareOffset = Vector2.Zero;
                    NPC.rotation = 0;

                    SwapBodyAnimation(IDLE);
                    Teleport(false, Vector2.Zero);

                    NPC.LookAtEntity(attacker);
                    chance -= Main.rand.NextFloat(0.05f, 0.1f);
                    NPC.localAI[0] = 0;
                    TimerRand = 0;
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;

            // Got Hit
            case 4:
                // In PreAI()
                break;
        }
    }

    private void DoHyperspearDropkick()
    {
        NPC.Redemption().ignoreNewTargeting = true;
        disableTeleporting = true;

        switch (TimerRand)
        {
            default:
                NPC.rotation = 0;
                if (NPC.DistanceSQ(attacker.Center + ShootPos) < 100 * 100 || AITimer++ > 50)
                {
                    ShootPos = new Vector2(150 * NPC.RightOfDir(attacker), 200);
                    AITimer = 0;
                    TimerRand = 1;
                    NPC.velocity.X = 0;
                    NPC.velocity.Y = -50;

                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);
                    NPC.netUpdate = true;
                }
                else
                {
                    NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 20f : 17f, 5f);
                }

                break;
            case 1:
                NPC.velocity *= 0.96f;
                if (AITimer++ == 40)
                    SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.5f), NPC.position);

                if (NPC.velocity.Length() < 5 || AITimer > 80)
                {
                    AITimer = 0;
                    TimerRand = 2;
                    NPC.velocity *= 0f;
                    SwapBodyAnimation(DROPKICK);
                    NPC.rotation = (attacker.Center + attacker.velocity * 20f - NPC.Center).ToRotation() + (float)(-Math.PI / 2) + 0.1f * NPC.spriteDirection;
                    NPC.Dash(50, true, SoundID.Item74, attacker.Center + attacker.velocity * 10f);

                    DashTeleRotation = NPC.velocity.ToRotation();
                    DashTeleOpacity = 1;

                    NPC.netUpdate = true;
                }

                break;
            case 2:
                HeadRotation = DefaultWackyRot;

                DashTeleOpacity -= 0.05f;
                if (NPC.localAI[0] >= 0 && Main.LocalPlayer.Hitbox.Intersects(NPC.Hitbox))
                {
                    RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(Main.LocalPlayer.Center, NPC.Center), Color.IndianRed, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");
                    RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(Main.LocalPlayer.Center, NPC.Center), Color.Red, 0, 0, noDust: true, scale: 5, tex: "Redemption/Textures/BigFlare");

                    for (float i = -8; i < 9; i += .25f)
                    {
                        var scale = (16 - MathF.Abs(i)) * 0.1f;
                        var squish = (16 - MathF.Abs(i)) * (0.8f + 0.4f * Main.rand.NextFloat());
                        var angle = i * 0.05f + 0.015f * Main.rand.NextFloat();
                        var speed = 20 + 5 * Main.rand.NextFloat();
                        var vel = NPC.velocity.SafeNormalize(default).RotatedBy(angle);
                        var pos = NPC.Center + vel * speed * 0.8f * (16 - MathF.Abs(i));
                        RedeParticleManager.CreateImpactParticle(pos, vel * 10, scale, new Color(255, 0, 0, 255), 2, -0.4f, squish, 2, 30);
                    }

                    SoundEngine.PlaySound(CustomSounds.SmashCriticalHit, NPC.position);

                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 100;
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.owner != Main.myPlayer)
                            continue;

                        if (proj.ownerHitCheck || Main.LocalPlayer.heldProj == proj.whoAmI)
                            proj.Kill();
                    }

                    lockedIn = Main.LocalPlayer.whoAmI;
                    NPC.localAI[0] = 0;
                    TimerRand = 3;
                    NPC.netUpdate = true;
                    break;
                }

                if (AITimer++ > 60 || NPC.Center.Y > attacker.Center.Y + 800)
                {
                    SwapBodyAnimation(IDLE);

                    Teleport(false, Vector2.Zero);

                    NPC.rotation = 0;
                    NPC.velocity *= 0f;
                    chance -= Main.rand.NextFloat(0f, 0.05f);
                    NPC.localAI[0] = 0;
                    TimerRand = 0;
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;

            case 3:
                // In PreAI()
                break;

            case 4:
                DashTeleOpacity -= 0.05f;
                if (NPC.velocity.Length() < 160)
                    NPC.velocity *= 1.25f;

                if (lockedIn >= 0)
                {
                    var lockedPlayer = Main.player[lockedIn];
                    float dist = 70;

                    lockedPlayer.channel = false;
                    lockedPlayer.position = NPC.Center + RedeHelper.PolarVector(dist, NPC.rotation + MathHelper.PiOver2) - Main.player[lockedIn].Size / 2;
                    lockedPlayer.position += NPC.velocity;
                    lockedPlayer.fullRotationOrigin = new Vector2(10, 20);
                    lockedPlayer.fullRotation = NPC.rotation - MathHelper.PiOver2 + DefaultWackyRot;
                    lockedPlayer.AddBuff(BuffType<StunnedDebuff>(), 10);

                    if (NPC.velocity.Length() > 80)
                        for (var i = 0; i < 5; i++)
                        {
                            var unitDir = NPC.velocity.SafeNormalize(default);
                            var v = unitDir * Main.rand.Next(1600, 2401) + unitDir.RotatedBy(1.57f) * Main.rand.Next(-2400, 2401);
                            var pos = lockedPlayer.position + v;
                            var _depth = Main.rand.NextFloat(.7f, 1.3f);
                            var col = new Color(255, 100, 100);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                        }

                    if (Collision.SolidCollision(lockedPlayer.position, lockedPlayer.width, lockedPlayer.height))
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            for (var i = 0; i < 15; i++)
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), Main.player[lockedIn].Center + NPC.velocity + Main.rand.NextVector2Circular(25, 2), new Vector2(Main.rand.NextFloat(-15, 15), Main.rand.NextFloat(-30, -15)), ProjectileType<VisualTileDebris>(), 0, 0);

                        if (NPC.velocity.Length() > 80)
                            for (var i = 0; i < 15; i++)
                            {
                                var unitDir = NPC.velocity.SafeNormalize(default);
                                var v = unitDir * Main.rand.Next(1600, 2401) + unitDir.RotatedBy(1.57f) * Main.rand.Next(-2400, 2401);
                                var pos = lockedPlayer.position + v;
                                var _depth = Main.rand.NextFloat(.7f, 1.3f);
                                var col = new Color(255, 100, 100);
                                RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                                RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                                RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                                RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                                RedeParticleManager.CreateAdditiveGlowParticle(pos, NPC.velocity * -1, new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            }

                        while (Collision.SolidCollision(lockedPlayer.position, lockedPlayer.width, lockedPlayer.height))
                        {
                            NPC.position -= RedeHelper.PolarVector(2, NPC.velocity.ToRotation());
                            lockedPlayer.position = NPC.Center + NPC.velocity + RedeHelper.PolarVector(dist, NPC.rotation + MathHelper.PiOver2) - Main.player[lockedIn].Size / 2;
                        }

                        NPC.position += RedeHelper.PolarVector(40 + NPC.velocity.Length(), NPC.velocity.ToRotation());
                        if (Collision.SolidCollision(lockedPlayer.position, lockedPlayer.width, lockedPlayer.height + 4))
                            NPC.rotation = 0;
                        else if (NPC.velocity.X > 40)
                            NPC.rotation = -MathHelper.PiOver2;
                        else if (NPC.velocity.X < -40)
                            NPC.rotation = MathHelper.PiOver2;
                        else
                            NPC.rotation = MathHelper.Pi;

                        NPC.velocity *= 0;
                        lockedPlayer.velocity *= 0;

                        Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 30;

                        RedeDraw.SpawnExplosion(lockedPlayer.Bottom, Color.Red, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");

                        if (Main.netMode != NetmodeID.Server)
                            for (var g = 0; g < 10; g++)
                            {
                                var goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), lockedPlayer.Bottom, default, Main.rand.Next(61, 64));
                                Main.gore[goreIndex].scale = 2f;
                                Main.gore[goreIndex].velocity.X *= 6f;
                                Main.gore[goreIndex].velocity.Y *= .1f;
                                goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), lockedPlayer.Bottom, default, Main.rand.Next(61, 64));
                                Main.gore[goreIndex].scale = 1.5f;
                                Main.gore[goreIndex].velocity.X *= 7f;
                                Main.gore[goreIndex].velocity.Y *= .1f;
                                goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), lockedPlayer.Bottom, default, Main.rand.Next(61, 64));
                                Main.gore[goreIndex].velocity.X *= 8f;
                                Main.gore[goreIndex].velocity.Y *= .1f;
                            }

                        SoundEngine.PlaySound(CustomSounds.MechFootstep, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-.5f), NPC.position);
                        SwapBodyAnimation(DROPKICK_SQUISH);

                        AITimer = 0;
                        TimerRand = 5;
                        NPC.netUpdate = true;
                    }
                }

                if (AITimer++ > 120 || NPC.Center.Y > attacker.Center.Y + 800 || NPC.Center.Y < 50 * 16 || NPC.Center.X < 50 * 16 || NPC.Center.X > (Main.maxTilesX - 50) * 16)
                {
                    if (lockedIn >= 0)
                        Main.player[lockedIn].fullRotation = 0;
                    lockedIn = -1;

                    SwapBodyAnimation(IDLE);

                    Teleport(false, Vector2.Zero);

                    NPC.rotation = 0;
                    NPC.velocity *= 0f;
                    chance -= Main.rand.NextFloat(0.2f, 0.5f);
                    NPC.localAI[0] = 0;
                    TimerRand = 0;
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;

            case 5:
                if (AITimer++ < 20)
                    NPC.velocity *= 0;

                if (AITimer == 10)
                    SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(2f), NPC.position);

                if (AITimer > 10 && AITimer < 25) NPC.frameCounter = 0;
                if (AITimer == 45)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        for (var i = 0; i < 22; i++)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom + new Vector2(0, 4) + Main.rand.NextVector2Circular(25, 2), new Vector2(Main.rand.NextFloat(-20, 20), Main.rand.NextFloat(-50, -25)), ProjectileType<VisualTileDebris>(), 0, 0);

                    SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(1f), NPC.position);

                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 30;

                    RedeDraw.SpawnExplosion(NPC.Bottom, Color.White, 0, 0, noDust: true, scale: 1, tex: "Redemption/Textures/BigFlare");
                    RedeDraw.SpawnExplosion(NPC.Bottom, Color.Cyan, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");

                    if (Main.netMode != NetmodeID.Server)
                        for (var g = 0; g < 10; g++)
                        {
                            var goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, default, Main.rand.Next(61, 64));
                            Main.gore[goreIndex].scale = 2f;
                            Main.gore[goreIndex].velocity.X *= 6f;
                            Main.gore[goreIndex].velocity.Y -= Main.rand.NextFloat(4, 6);
                            goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, default, Main.rand.Next(61, 64));
                            Main.gore[goreIndex].scale = 1.5f;
                            Main.gore[goreIndex].velocity.X *= 7f;
                            Main.gore[goreIndex].velocity.Y -= Main.rand.NextFloat(4, 6);
                            goreIndex = Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, default, Main.rand.Next(61, 64));
                            Main.gore[goreIndex].velocity.X *= 8f;
                            Main.gore[goreIndex].velocity.Y -= Main.rand.NextFloat(4, 6);
                        }

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        var succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 40f, 1200f);

                        var succModProj = (Scream)Main.projectile[succ].ModProjectile;
                        succModProj.effectColor = Color.Cyan;
                    }

                    RedeDraw.SpawnFancyExplosion(NPC.Bottom, Color.Cyan * .5f, 6, 2f, 40, 5, 50, .1f, RedeHelper.RandomRotation());

                    NPC.velocity = RedeHelper.PolarVector(60, NPC.rotation - MathHelper.PiOver2);
                    var blastCenter = NPC.Center + RedeHelper.OffsetWithRotation(NPC, 0, 57);
                    Rectangle Hitbox = new((int)blastCenter.X - 75, (int)blastCenter.Y - 75, 150, 150);
                    DamageInHitbox(Hitbox, (int)(NPC.damage * .9f));
                }

                if (AITimer >= 45)
                {
                    RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), NPC.velocity, 1f, Color.Cyan.WithAlpha(0) * .5f, .9f, 120, extension: 150);
                    RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), NPC.velocity, 1f, Color.LightBlue.WithAlpha(0) * .5f, .9f, 120, extension: 150);
                }

                if (AITimer > 100)
                {
                    if (lockedIn >= 0)
                        Main.player[lockedIn].fullRotation = 0;
                    lockedIn = -1;

                    SwapBodyAnimation(IDLE);

                    Teleport(false, Vector2.Zero);

                    NPC.rotation = 0;
                    NPC.velocity *= 0f;
                    chance -= Main.rand.NextFloat(0.2f, 0.5f);
                    NPC.localAI[0] = 0;
                    TimerRand = 0;
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;
        }
    }

    private void DoSlideGrab(int MAX_PHYSICAL_ATTACKS)
    {
        if (phase <= 0)
        {
            AttackChoice = Main.rand.Next(1, MAX_PHYSICAL_ATTACKS);
            AITimer = 0;
            NPC.netUpdate = true;
            return;
        }

        NPC.Redemption().ignoreNewTargeting = true;
        disableTeleporting = true;

        armRotBack = DefaultWackyRot;
        armRotFront = DefaultWackyRot;

        Lighting.AddLight(NPC.Center + NPC.velocity, 1f, .7f, .7f);

        switch (TimerRand)
        {
            default:
                if (NPC.DistanceSQ(attacker.Center) > 500 * 500) Teleport(false, Vector2.Zero);
                AITimer = 0;
                TimerRand = 1;
                break;
            case 1:
                NPC.LookAtEntity(attacker);

                ShootPos = new Vector2(400 * NPC.RightOfDir(attacker), -100);

                NPC.rotation.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation() + DefaultWackyRot, (float)Math.PI / 60f);

                if (NPC.DistanceSQ(attacker.Center + ShootPos) < 80 * 80 || AITimer++ > 30)
                {
                    SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(0.4f), NPC.position);

                    AITimer = 0;
                    TimerRand = 2;
                    SwapBodyAnimation(CHARGE_PREP);
                    NPC.netUpdate = true;
                }
                else
                {
                    NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 35f : 25f, 15f);
                }

                break;
            case 2:
                NPC.LookAtEntity(attacker);

                if (AITimer < 5)
                    NPC.Move(attacker.Center + ShootPos, NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 35f : 25f, 15f);
                else
                    NPC.velocity *= 0.8f;

                NPC.rotation.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation() + DefaultWackyRot, (float)Math.PI / 30f);

                backFlareOpacity += 0.07f;

                var spawnPos = NPC.Center + Vector2.UnitX.RotateRandom(6.28f) * 10;
                var velocity = spawnPos.DirectionTo(NPC.Center) * Main.rand.NextFloat(150, 180);

                if (AITimer++ >= 30)
                {
                    NPC.Shoot(NPC.Center, ProjectileType<ShockwaveBoom>(), 0, Vector2.Zero);

                    headFlareOffset = RedeHelper.OffsetWithRotation(NPC, 43, 43);
                    headFlareOpacity = 1;
                    SoundEngine.PlaySound(SoundID.Item74.WithPitchOffset(0.5f), NPC.position);
                    SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(0.4f), NPC.position);

                    for (var i = 0; i < 25; i++)
                    {
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-60, 60), 0), new Vector2(Main.rand.NextFloat(-30, 30), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Cyan, 60, Main.rand.NextFloat(.9f, 0.95f));
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-60, 60), Main.rand.NextFloat(-30, 30)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Cyan, 120, Main.rand.NextFloat(.9f, 0.95f));
                    }

                    RedeDraw.SpawnExplosion(NPC.Center, Color.Cyan, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");
                    RedeDraw.SpawnExplosion(NPC.Center, Color.White, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        var succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 40f, 1200f);

                        var succModProj = (Scream)Main.projectile[succ].ModProjectile;
                        succModProj.effectColor = Color.Cyan;
                    }

                    RedeDraw.SpawnFancyExplosion(NPC.Bottom, Color.Cyan * .5f, 6, 2f, 40, 5, 50, .1f, RedeHelper.RandomRotation());

                    player.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                    player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 10;

                    TargetPos = attacker.Center + attacker.velocity;
                    ShootPos = NPC.Center;

                    NPC.velocity = NPC.DirectionTo(TargetPos) * 60;
                    NPC.rotation = NPC.velocity.ToRotation() + DefaultWackyRot;
                    SwapBodyAnimation(CHARGE);
                    AITimer = 0;
                    TimerRand = 3;
                    NPC.netUpdate = true;
                }

                break;
            case 3:
                NPC.LookByVelocity();

                backFlareOpacity = 1;

                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1f, Color.Red.WithAlpha(0) * .5f, .9f, 120, extension: 150);
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1f, Color.DarkRed.WithAlpha(0) * .5f, .9f, 120, extension: 150);

                var grabOrigin = NPC.Center + RedeHelper.OffsetWithRotation(NPC, 53, 16);
                Rectangle Hitbox = new((int)grabOrigin.X - 24, (int)grabOrigin.Y - 15, 48, 30);
                if (NPC.localAI[0] >= 0 && Main.LocalPlayer.Hitbox.Intersects(Hitbox))
                {
                    SoundEngine.PlaySound(CustomSounds.SmashBlowAway.WithPitchOffset(-1f), NPC.position);

                    lockedIn = Main.LocalPlayer.whoAmI;
                    NPC.localAI[0] = 0;
                    TimerRand = 4;
                    NPC.netUpdate = true;
                    break;
                }

                if (AITimer++ >= 40)
                {
                    headFlareOffset = Vector2.Zero;
                    NPC.rotation = 0;

                    SwapBodyAnimation(IDLE);
                    Teleport(false, Vector2.Zero);

                    NPC.velocity *= 0;
                    NPC.LookAtEntity(attacker);
                    chance -= Main.rand.NextFloat(0f, 0.05f);
                    NPC.localAI[0] = 0;
                    TimerRand = 0;
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;

            // Got Grabbed
            case 4:
                NPC.LookByVelocity();
                backFlareOpacity = 1;

                AITimer++;

                NPC.velocity = NPC.velocity.RotatedBy((NPC.velocity.Y > 20 ? -0.01f : 0.01f) * NPC.spriteDirection);
                NPC.rotation = NPC.velocity.ToRotation() + DefaultWackyRot;

                if (NPC.HasPlayerTarget && NPC.Hitbox.Intersects(player.Hitbox)) lockedIn = player.whoAmI;

                var grabbedPlayerInactiveCheck = false;
                if (lockedIn >= 0)
                {
                    float dist = 69;

                    if (!Main.player[lockedIn].active || Main.player[lockedIn].dead)
                        grabbedPlayerInactiveCheck = true;

                    Main.player[lockedIn].channel = false;
                    Main.player[lockedIn].position = NPC.Center + NPC.velocity + RedeHelper.OffsetWithRotation(NPC, dist, 16) - Main.player[lockedIn].Size / 2;
                    Main.player[lockedIn].fullRotation = NPC.rotation;
                    Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);

                    if (AITimer <= 40)
                        Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCircularOut.Ease(AITimer / 40f));
                    else
                        Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCircularOut.Ease(1f));

                    for (var i = 0; i < 2; i++)
                    {
                        var unitDir = NPC.velocity.X > 0 ? Vector2.UnitX : -Vector2.UnitX;
                        var v = unitDir * Main.rand.Next(1600, 2401) + unitDir.RotatedBy(1.57f) * Main.rand.Next(-2400, 2401);
                        var pos = Main.player[lockedIn].position + v;
                        var _depth = Main.rand.NextFloat(.7f, 1.3f);
                        var col = new Color(255, 100, 100);
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                    }
                }

                var playerCollision = Collision.SolidCollision(player.position, player.width, player.height);
                if (playerCollision)
                {
                    while (NPC.velocity.Y > 20) NPC.velocity = NPC.velocity.RotatedBy(-0.01f * NPC.spriteDirection);
                    var checkUp = 0;
                    while (Collision.SolidCollision(player.position, player.width, player.height) && checkUp < 6)
                    {
                        NPC.position.Y -= 16;
                        player.position.Y -= 16;
                        checkUp++;
                    }

                    Main.player[lockedIn].RedemptionScreen().Rumble(2, 6);

                    if (NPC.localAI[0] == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-2));
                        SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-1));
                        NPC.localAI[0] = 1;
                    }

                    BaseAI.DamagePlayer(Main.player[lockedIn], (int)(NPC.damage * .8f), 0, NPC);
                    TimerRand = 5;
                    AITimer = 0;
                    NPC.netUpdate = true;
                    break;
                }

                if ((AITimer >= 120 && !playerCollision) || grabbedPlayerInactiveCheck || lockedIn < 0 || NPC.Center.Y < 50 * 16 || NPC.Center.X < 50 * 16 || NPC.Center.X > (Main.maxTilesX - 50) * 16)
                {
                    if (lockedIn >= 0)
                    {
                        Main.player[lockedIn].fullRotation = 0;
                        Main.player[lockedIn].velocity = NPC.velocity / 2;
                    }

                    lockedIn = -1;

                    SwapBodyAnimation(IDLE);

                    Teleport(false, Vector2.Zero);

                    NPC.rotation = 0;
                    NPC.velocity *= 0f;
                    chance -= Main.rand.NextFloat(0.2f, 0.5f);
                    NPC.localAI[0] = 0;
                    TimerRand = 0;
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;

            // Slide across ground
            case 5:
                NPC.LookByVelocity();
                NPC.rotation = NPC.velocity.ToRotation() + DefaultWackyRot;

                backFlareOpacity = 1;

                AITimer++;

                var isColliding = false;

                // If lower player is not colliding with anything
                var downos = 0;
                while (!Collision.SolidCollision(player.position + NPC.velocity, player.width, player.height - 8) && downos < 16)
                {
                    NPC.position.Y += 2;
                    player.position.Y += 2;
                    downos++;
                }

                // If lower player is colliding with anything
                var uppies = 0;
                var uppiesLimit = AITimer > 60 ? 128 : 64;
                var collidePos = player.position + NPC.velocity;
                while (Collision.SolidCollision(collidePos, player.width, player.height - 8) && uppies < uppiesLimit)
                {
                    isColliding = true;
                    NPC.position.Y -= 2;
                    collidePos.Y -= 2;
                    uppies++;
                }

                var aboutToGoIntoCave = !Collision.CanHitLine(NPC.position + NPC.velocity, NPC.width, 2, NPC.position + NPC.velocity - new Vector2(0, 750), NPC.width, 2)
                                        && !Collision.CanHitLine(NPC.position, NPC.width, 2, NPC.position + new Vector2(NPC.velocity.SafeNormalize(Vector2.UnitX).X, 0) * 750, NPC.width, 2);
                while (aboutToGoIntoCave && uppies < uppiesLimit)
                    uppies++;

                grabbedPlayerInactiveCheck = false;
                if (lockedIn >= 0)
                {
                    if (!Main.player[lockedIn].active || Main.player[lockedIn].dead)
                        grabbedPlayerInactiveCheck = true;

                    if (uppies >= uppiesLimit)
                    {
                        SoundEngine.PlaySound(CustomSounds.EarthBoom, Main.player[lockedIn].position);

                        Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = Main.player[lockedIn].position;
                        Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 30;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            for (int i = 0; i < 25; i++)
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), Main.player[lockedIn].Center + NPC.velocity, new Vector2(-NPC.spriteDirection * Main.rand.NextFloat(15, 30), Main.rand.NextFloat(-15, 15)), ProjectileType<VisualTileDebris>(), 0, 0);

                        for (var i = 0; i < 7; i++)
                            RedeParticleManager.CreateImpactParticle(Main.player[lockedIn].position + NPC.velocity, Main.rand.NextVector2Circular(25, 25), .9f, Color.Salmon * 1);

                        Main.player[lockedIn].position -= NPC.velocity;
                        Main.player[lockedIn].velocity = -NPC.velocity / 2;

                        BaseAI.DamagePlayer(Main.player[lockedIn], NPC.damage, 0, NPC);
                        AITimer = 120;
                    }
                    else
                    {
                        if (AITimer < 3)
                            slideCameraPositionY = Main.player[lockedIn].Center.Y;
                        else
                            slideCameraPositionY = MathHelper.Lerp(slideCameraPositionY, NPC.Center.Y, 0.25f) + Main.rand.NextFloat(-3, 3);

                        float dist = 69;

                        Main.player[lockedIn].channel = false;
                        Main.player[lockedIn].position = NPC.Center + NPC.velocity + RedeHelper.OffsetWithRotation(NPC, dist, 16) - Main.player[lockedIn].Size / 2;
                        Main.player[lockedIn].fullRotation = NPC.rotation;
                        Main.player[lockedIn].gfxOffY = 0;
                        Main.player[lockedIn].direction = -NPC.direction;
                        Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);
                        Main.player[lockedIn].AddBuff(BuffID.Suffocation, 10);
                        ScreenPlayer.CutsceneLock(Main.player[lockedIn], new Vector2(NPC.Center.X - NPC.velocity.X * 3, slideCameraPositionY), ScreenPlayer.CutscenePriority.None, 0, 10000);
                        if (Main.player[lockedIn].RedemptionScreen().interpolantTimer < 100)
                            Main.player[lockedIn].RedemptionScreen().interpolantTimer += 2;

                        if (AITimer <= 40)
                            Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 0.8f, EaseFunction.EaseCircularOut.Ease(AITimer / 40f));
                        else
                            Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 0.8f, EaseFunction.EaseCircularOut.Ease(1f));

                        NPC.rotation += Main.rand.NextFloat(-0.25f, 0.25f);

                        for (var i = 0; i < 2; i++)
                        {
                            var unitDir = NPC.velocity.X > 0 ? Vector2.UnitX : -Vector2.UnitX;
                            var v = unitDir * Main.rand.Next(1600, 2401) + unitDir.RotatedBy(1.57f) * Main.rand.Next(-2400, 2401);
                            var pos = Main.player[lockedIn].position + v;
                            var _depth = Main.rand.NextFloat(.7f, 1.3f);
                            var col = new Color(255, 100, 100);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, -unitDir * 2 * NPC.velocity.Length(), new Vector2(5, .1f), col, 90, .91f, ParticleBehaviors.ParticleFlags.Basic, depth: _depth);
                        }

                        if (isColliding)
                        {
                            if (Main.player[lockedIn].HasBuff(BuffID.Suffocation))
                                Main.player[lockedIn].ClearBuff(BuffID.Suffocation);

                            Main.player[lockedIn].RedemptionScreen().Rumble(2, 7);
                            SoundEngine.PlaySound(CustomSounds.Quake.WithPitchOffset(-1f).WithVolumeScale(3) with { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew });
                            Collision.HitTiles(Main.player[lockedIn].position, NPC.velocity, Main.player[lockedIn].width, Main.player[lockedIn].height * 2);

                            for (var i = 0; i < 12; i++)
                            {
                                var pos = Main.player[lockedIn].Bottom + Vector2.UnitX * NPC.velocity.X * (-1.5f + i / 6f) + Vector2.UnitY * -16 * Main.rand.NextFloat();
                                var vel = Vector2.UnitX.RotatedBy(Main.rand.NextFloat(0.2f) * NPC.spriteDirection) * NPC.velocity.Length() * NPC.spriteDirection * -0.5f;
                                RedeParticleManager.CreateOSDustParticle(pos, vel, vel.ToRotation(), new Vector2(4, .15f), new Color(80, 80, 80, 255), 16, .98f, 0.08f * NPC.spriteDirection);


                                var debrisPos = Main.player[lockedIn].Bottom + Main.rand.NextVector2Circular(10, 2);
                                if (i % 2 == 0) Dust.NewDustPerfect(debrisPos + NPC.velocity, DustID.Smoke, new Vector2(Main.rand.NextFloat(-4, 4), Main.rand.NextFloat(-20, -10)), Scale: Main.rand.NextFloat(1.5f, 3));
                                if (i % 4 == 0)
                                {
                                    var col = new Color(255, 100, 100);
                                    RedeParticleManager.CreateOSDustParticle(debrisPos - new Vector2(0, 16), new Vector2(Main.rand.NextFloat(-4, 4), Main.rand.NextFloat(-20, -10)), -Vector2.UnitY.ToRotation(), new Vector2(2, .1f) * Main.rand.NextFloat(0.5f, 1f), col, 32, 1.05f, 0.08f * NPC.spriteDirection);

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Main.player[lockedIn].Bottom, new Vector2(NPC.spriteDirection * Main.rand.NextFloat(10, 20), Main.rand.NextFloat(-30, -20)), ProjectileType<VisualTileDebris>(), 0, 0);
                                }
                            }
                        }
                    }
                }

                if (AITimer >= 120 || grabbedPlayerInactiveCheck || lockedIn < 0 || NPC.Center.Y < 50 * 16 || NPC.Center.X < 50 * 16 || NPC.Center.X > (Main.maxTilesX - 50) * 16)
                {
                    if (lockedIn >= 0)
                    {
                        Main.player[lockedIn].fullRotation = 0;
                        var checkUp = 0;
                        while (Collision.SolidCollision(player.position, player.width, player.height) && checkUp < 6)
                        {
                            Main.player[lockedIn].position.Y -= 16;
                            checkUp++;
                        }
                    }
                    lockedIn = -1;

                    SwapBodyAnimation(IDLE);

                    Teleport(false, Vector2.Zero);
                    NPC.behindTiles = false;

                    NPC.rotation = 0;
                    NPC.velocity *= 0f;
                    chance -= Main.rand.NextFloat(0.2f, 0.5f);
                    NPC.localAI[0] = 0;
                    TimerRand = 0;
                    AITimer = 0;
                    AttackChoice = -1;
                    NPC.netUpdate = true;
                }

                break;
        }
    }
}