using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public partial class FoolBoss
    {
        private void DoSlashAttack()
        {
            if (AITimer++ == 0)
            {
                NPC.velocity.X = 0;
                NPC.LookAtEntity(attacker);
                SwapAnimation(Main.rand.NextBool() ? DUAL_SLASH1 : SIDEWAYS_SLASH);
            }

            NPC.velocity.X *= 0.9f;
            afterimageOpacity -= .1f;

            if (aniType is DUAL_SLASH1 && AITimer >= 30)
            {
                SwapAnimation(DUAL_SLASH2);
                if (NPC.DistanceSQ(attacker.Center) < 200 * 200)
                    TimerRand = 1;
            }
            if (aniType is DUAL_SLASH2 && NPC.frame.Y >= 4 && TimerRand is 1)
                SwapAnimation(IDLE);
            if (AITimer > 10 && aniType is IDLE)
            {
                afterimageOpacity = 0;
                AITimer = 0;
                if (TimerRand is 0 && (Main.rand.NextBool(8) || NPC.DistanceSQ(attacker.Center) > 300 * 300))
                {
                    AIState = ActionState.DashAttack;
                    NPC.netUpdate = true;
                    return;
                }
                ResetVars();
            }
            BaseAI.WalkupHalfBricks(NPC);

        }
        private void DoDashAttack()
        {
            magicOpacity -= .1f;

            switch (TimerRand2)
            {
                default:
                    if (AITimer++ <= 20 || aniType != CHARGE)
                    {
                        NPC.velocity.X = 0;
                        NPC.LookAtEntity(attacker);
                        SwapAnimation(CHARGE);
                    }
                    if (NPC.life < NPC.lifeMax / 2)
                    {
                        if (AITimer == 20)
                        {
                            EyeGlint(new Vector2(11 * NPC.spriteDirection, -1));
                            AITimer += 10;
                        }
                    }
                    else
                    {
                        if (AITimer == 30)
                            EyeGlint(new Vector2(11 * NPC.spriteDirection, -1));
                    }

                    if (aniType is CHARGE && AITimer < 40 && NPC.frame.Y is 3)
                    {
                        NPC.LookAtEntity(attacker);
                        NPC.frameCounter = 0;
                    }

                    if (NPC.velocity.X != 0)
                        SlideEffect();

                    if (TimerRand is 1 && AITimer > 160 || (AITimer > 40 && attacker.Center.X > NPC.Center.X - 20 && attacker.Center.X < NPC.Center.X + 20))
                        TimerRand = 2;
                    if (TimerRand is 2)
                    {
                        NPC.velocity.X *= 0.9f;
                        afterimageOpacity -= .1f;
                    }

                    if (aniType is CHARGE && NPC.frame.Y is 4 && TimerRand is 0)
                    {
                        NPC.frame.X = 0;
                        afterimageOpacity = 1;
                        NPC.velocity.X += 30 * NPC.spriteDirection;
                        SoundEngine.PlaySound(SoundID.Item88 with { Pitch = -.4f }, NPC.position);
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);
                        }
                        TimerRand = 1;
                    }
                    if (TimerRand is 1 or 2 && (AITimer > 200 || (NPC.velocity.X > -1 && NPC.velocity.X < 1)))
                    {
                        SwapAnimation(IDLE);
                        if (AITimer < 70 || TimerRand < 2)
                        {
                            AITimer = 0;
                            StompEffect(4 * NPC.spriteDirection);
                            afterimageOpacity = 1;
                            NPC.velocity = new Vector2(-12 * NPC.spriteDirection, -9);

                            TimerRand2 = 1;
                            NPC.netUpdate = true;
                            break;
                        }
                        ResetVars();
                    }
                    BaseAI.WalkupHalfBricks(NPC);
                    break;
                case 1:
                    if (NPC.velocity.X == 0)
                        NPC.rotation.SlowRotation(0, MathHelper.Pi / 30);
                    else
                        NPC.rotation += NPC.velocity.X / 120;
                    if (AITimer % 80 == 0 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);
                    if (AITimer++ > 0 && NPC.velocity.Y == 0)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, NPC.position);
                        NPC.rotation = 0;
                        TimerRand2 = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (NPC.velocity.X < -2 || NPC.velocity.X > 2)
                    {
                        SwapAnimation(DOWN_SPELL, true);
                        NPC.frame.Y = 8;
                        SlideEffect();
                    }
                    NPC.velocity.X *= .97f;
                    afterimageOpacity -= .01f;
                    if (NPC.velocity.X > -1f && NPC.velocity.X < 1)
                    {
                        SwapAnimation(IDLE);
                        NPC.velocity.X = 0;
                        ResetVars();
                    }
                    break;
            }

        }
        private void DoShovelAttack()
        {
            if (AITimer++ == 0)
            {
                NPC.velocity.X = 0;
                NPC.LookAtEntity(attacker);
                SwapAnimation(SHOVEL_SLASH1);
            }
            if (aniType is SHOVEL_SLASH1 && AITimer >= 50)
                SwapAnimation(SHOVEL_SLASH2);

            NPC.velocity.X *= .5f;

            if (AITimer == 50)
            {
                for (int i = 0; i < 14; i++)
                {
                    Shoot(NPC.Center + new Vector2(30 * NPC.spriteDirection, 0), ProjectileType<FoolBoss_SlateRocks>(), (int)(NPC.damage * .9f), new Vector2(Main.rand.NextFloat(5f, 15f) * NPC.spriteDirection, -Main.rand.NextFloat(6f, 9f)) * Main.rand.NextFloat(.6f, 2f), Main.rand.Next(4), Main.rand.Next(1, 3));
                }
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 18;
            }

            if (AITimer > 10 && aniType is IDLE)
                ResetVars();
        }
        private void DoAirDash()
        {
            switch (TimerRand2)
            {
                default:
                    if (AITimer++ == 0)
                    {
                        NPC.velocity.X = 0;
                        NPC.LookAtEntity(attacker);
                        SwapAnimation(UP_SPELL);
                    }
                    NPC.frameCounter = 0;
                    if (AITimer >= 30)
                    {
                        AITimer = 0;
                        SwapAnimation(IDLE);

                        afterimageOpacity = 1;
                        NPC.velocity = new Vector2(-6 * NPC.spriteDirection, -16);
                        StompEffect();
                        for (int i = 0; i < 8; i++)
                        {
                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                            {
                                PositionInWorld = NPC.BottomLeft + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(0, 2)),
                                MovementVector = RedeHelper.Spread(8)
                            });
                        }
                        TimerRand2 = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    magicOpacity += .1f;
                    NPC.LookAtEntity(attacker);
                    bool flip = false;
                    if (NPC.spriteDirection == 1)
                    {
                        if (faceLeft)
                        {
                            NPC.rotation -= MathHelper.Pi;
                            faceLeft = false;
                            flip = true;
                        }
                    }
                    else
                    {
                        if (!faceLeft)
                        {
                            NPC.rotation += MathHelper.Pi;
                            faceLeft = true;
                            flip = true;
                        }
                    }
                    wackyRotation = true;
                    NPC.rotation.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation(), flip ? (float)Math.PI : (float)Math.PI / 60f);
                    SnapToAimingArea();
                    if (AITimer++ >= 20)
                    {
                        SwapAnimation(MISC_FRAMES);
                        NPC.velocity.X *= .94f;
                        NPC.velocity.Y *= .88f;
                    }
                    if (AITimer == 50 && NPC.life < NPC.lifeMax / 2)
                        AITimer += 20;
                    if (AITimer >= 50)
                        NPC.noGravity = true;

                    if (AITimer == 70)
                        EyeGlint(RedeHelper.OffsetWithRotation(NPC, 13 * NPC.spriteDirection, -7 * NPC.spriteDirection));

                    if (AITimer >= 80)
                    {
                        SoundEngine.PlaySound(SoundID.Item88 with { Pitch = -.4f }, NPC.position);
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);
                        }

                        NPC.velocity = RedeHelper.PolarVector(40, NPC.rotation);
                        AITimer = 0;
                        SwapAnimation(CHARGE);
                        NPC.frame.Y = 4;
                        NPC.frame.X = 0;
                        TimerRand2 = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (BaseAI.HitTileOnSide(NPC, 0, false) || BaseAI.HitTileOnSide(NPC, 1, false) || BaseAI.HitTileOnSide(NPC, 2, false))
                    {
                        magicOpacity = 0;
                        SwapAnimation(IDLE);
                        StompEffect(4 * NPC.spriteDirection);
                        afterimageOpacity = 1;
                        int y = -9;
                        if (NPC.Center.Y < ArenaSystem.ArenaBoundsWorld.Center.Y)
                            y = 0;
                        NPC.velocity = new Vector2(-12 * NPC.spriteDirection, y);
                        NPC.noGravity = false;
                        wackyRotation = false;
                        NPC.rotation = 0;
                        TimerRand2 = 1;
                        AIState = ActionState.DashAttack;
                        NPC.netUpdate = true;
                        break;

                    }
                    if (BaseAI.HitTileOnSide(NPC, 3, false))
                    {
                        NPC.noGravity = false;
                        wackyRotation = false;
                        NPC.rotation = 0;
                        SwapAnimation(SIDEWAYS_SLASH);
                        NPC.frame.Y = 4;
                        TimerRand2 = 3;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    NPC.velocity.X *= 0.9f;
                    afterimageOpacity -= .1f;
                    magicOpacity -= .1f;
                    if (aniType is IDLE)
                        ResetVars();

                    BaseAI.WalkupHalfBricks(NPC);
                    break;
            }
        }
        private void DoWhirlwindSpin()
        {

        }
        private void DoTenebrousBlitz()
        {
            switch (TimerRand2)
            {
                default:
                    NPC.LookAtEntity(attacker);
                    if (AITimer++ == 0)
                    {
                        NPC.velocity.X = 0;
                        SwapAnimation(DOWN_SPELL);
                    }
                    magicOpacity -= .06f;
                    if (AITimer == 25)
                    {
                        magicOpacity = 1;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = .2f }, NPC.position);
                        SoundEngine.PlaySound(SoundID.Item69, NPC.position);
                        PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, -1f * RedeConfigClient.Instance.ShakeIntensity), 20f, 6f, 30, 1000f, "Fool");
                        Main.instance.CameraModifiers.Add(camPunch);

                        for (int i = 0; i < 20; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 14), 160, 2, DustID.Firework_Green, Scale: 1);
                            Main.dust[dustIndex].velocity.Y -= Main.rand.Next(1, 7);
                            Main.dust[dustIndex].noGravity = false;
                        }
                        for (int i = 0; i < 20; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 10), 160, 2, DustType<SlateRubbleDust>());
                            Main.dust[dustIndex].velocity.Y -= Main.rand.Next(1, 7);
                            Main.dust[dustIndex].noGravity = false;
                        }
                        for (int i = 0; i < 30; i++)
                        {
                            int d = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 10), 160, 2, DustType<SlateRubbleDust>());
                            Main.dust[d].fadeIn = 300;
                            Main.dust[d].velocity.Y -= Main.rand.Next(1, 7);
                        }

                        for (int i = 0; i < 5; i++)
                        {
                            Shoot(NPC.Center + new Vector2(Main.rand.Next(-80, 80), NPC.width / 2), ProjectileType<FoolBoss_SlateSpike3>(), (int)(NPC.damage * .8f), new Vector2(0, -Main.rand.Next(2, 11)));
                        }

                    }
                    if (AITimer == 45)
                        SwapAnimation(SIDE_SPELL);

                    if (aniType is SIDE_SPELL && NPC.frame.Y is 4 && AITimer <= 85)
                        NPC.frameCounter = 0;
                    if (AITimer == 90)
                    {
                        SoundEngine.PlaySound(SoundID.Item70, NPC.position);
                        magicOpacity = 1;
                    }
                    if (AITimer >= 90 && aniType is IDLE)
                    {
                        float y = BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16;
                        float dist = y - attacker.Center.Y;
                        if (dist > 20 * 16)
                        {
                            ResetVars();
                            break;
                        }
                        AITimer = 0;
                        afterimageOpacity = 1;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1, NPC.position);
                        if (NPC.life > NPC.lifeMax / 2)
                            NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(attacker.Center.X, y), .4f, 10, 40, 20);
                        else
                            NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(attacker.Center.X, y), .4f, 10, 100, 35);
                        TimerRand2 = 1;
                    }
                    break;
                case 1:
                    if (AITimer++ > 0 && NPC.velocity.Y == 0)
                    {
                        SwapAnimation(SIDEWAYS_SLASH);
                        NPC.frame.Y = 4;
                        TimerRand2 = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    NPC.velocity.X *= 0.9f;
                    afterimageOpacity -= .1f;
                    magicOpacity -= .1f;
                    if (aniType is IDLE)
                        ResetVars();

                    BaseAI.WalkupHalfBricks(NPC);
                    break;
            }
        }
        private void DoJavelinSlam()
        {
            switch (TimerRand2)
            {
                default:
                    if (AITimer++ == 0)
                    {
                        NPC.velocity.X = 0;
                        NPC.LookAtEntity(attacker);
                        SwapAnimation(JAVELIN_PREPARE);
                    }

                    if (aniType is JAVELIN_PREPARE)
                    {
                        if (NPC.frame.Y >= 0 && AITimer <= 15)
                            NPC.frameCounter = 0;
                        if (NPC.frame.Y >= 2 && AITimer <= 60)
                            NPC.frameCounter = 0;
                    }

                    if (aniType is JAVELIN_PREPARE && NPC.frame.Y >= 10 && NPC.frameCounter >= 5)
                        SwapAnimation(JAVELIN_IDLE);

                    if (aniType is JAVELIN_IDLE)
                        NPC.LookAtEntity(attacker);

                    magicOpacity -= .04f;

                    if (AITimer >= 80 + 50)
                    {
                        AITimer = 0;
                        SwapAnimation(JAVELIN_JUMP);

                        afterimageOpacity = 1;
                        NPC.velocity = new Vector2(5 * NPC.spriteDirection, -16);
                        StompEffect();

                        TimerRand2 = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (AITimer == 0 && NPC.velocity.Y >= 0)
                    {
                        SwapAnimation(JAVELIN_FALL);
                        NPC.noGravity = true;
                        NPC.behindTiles = true;
                        NPC.velocity.Y = 30;
                        NPC.velocity.X = 0;
                        AITimer = 1;
                    }
                    if (aniType is JAVELIN_FALL && NPC.frameCounter % 2 == 0)
                        RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 0.75f, Color.Goldenrod.WithAlpha(0));

                    if (BaseAI.HitTileOnSide(NPC, 3, false))
                    {
                        PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, -1f * RedeConfigClient.Instance.ShakeIntensity), 40f, 6f, 30, 1000f, "Fool");
                        Main.instance.CameraModifiers.Add(camPunch);

                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = .5f }, NPC.position);
                        SoundEngine.PlaySound(SoundID.Item69, NPC.position);
                        for (int i = 0; i < 40; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                            Main.dust[dustIndex].velocity.Y -= 8f;
                            Main.dust[dustIndex].noGravity = false;
                        }
                        for (int i = 0; i < 60; i++)
                        {
                            int d = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>());
                            Main.dust[d].fadeIn = 300;
                            Main.dust[d].velocity.Y -= Main.rand.Next(4, 8);
                        }
                        for (int i = 0; i < 60; i++)
                        {
                            int d = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>(), Scale: 2);
                            Main.dust[d].fadeIn = 300;
                            Main.dust[d].velocity.Y -= Main.rand.Next(1, 6);
                        }
                        for (int i = 0; i < 30; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustID.Firework_Green, Scale: 1);
                            Main.dust[dustIndex].velocity.Y -= Main.rand.Next(1, 9);
                            Main.dust[dustIndex].noGravity = false;
                        }
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            for (int i = 0; i < 10; i++)
                            {
                                Vector2 pos = NPC.Bottom - new Vector2(Main.rand.Next(-500, 500), 10);
                                int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), (int)pos.X, (int)pos.Y, Main.rand.NextFloat(-7f, 7f), Main.rand.NextFloat(-20f, -2f), ProjectileType<DancingLights>(), 0, 0, Main.myPlayer);
                                Main.projectile[p].timeLeft = 160;
                            }
                        }

                        NPC.position.Y = (BaseWorldGen.FindGroundVertical(NPC.Bottom.ToTileCoordinates()).Y * 16) - NPC.height;
                        SwapAnimation(JAVELIN_GROUNDED);
                        NPC.noGravity = false;
                        AITimer = 0;
                        TimerRand2 = Main.rand.Next(2, 5); // 2-4
                        NPC.netUpdate = true;
                    }
                    break;
                case 2: // Magma Pillars

                    if (AITimer++ % 3 == 0 && TimerRand < 20)
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            Vector2 origin = NPC.Bottom;
                            origin.X += (300 + Main.rand.Next(-25, 26)) * TimerRand * i;

                            if ((origin.X <= ArenaSystem.ArenaBoundsWorld.X || origin.X >= ArenaSystem.ArenaBoundsWorld.X + ArenaSystem.ArenaBoundsWorld.Width) && SubworldSystem.IsActive<SoullessSub>())
                                continue;

                            int numtries = 0;
                            int x = (int)(origin.X / 16);
                            int y = (int)(origin.Y / 16);
                            while (y < Main.maxTilesY - 10 && Main.tile[x, y] != null && !WorldGen.SolidTile2(x, y) && Main.tile[x - 1, y] != null && !WorldGen.SolidTile2(x - 1, y) && Main.tile[x + 1, y] != null && !WorldGen.SolidTile2(x + 1, y))
                            {
                                y++;
                                origin.Y = y * 16;
                            }
                            while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 20)
                            {
                                numtries++;
                                y--;
                                origin.Y = y * 16;
                            }
                            if (numtries < 20)
                            {
                                int length;
                                if (TimerRand == 0)
                                    length = 700;
                                else
                                    length = 600 + Main.rand.Next(-50, 51) - (int)(TimerRand * 20);

                                Shoot(origin + new Vector2(0, 20), ProjectileType<FoolBoss_MagmaPillar>(), NPC.damage, new Vector2(0, -1), 60, length, 0);
                            }
                        }
                        TimerRand++;
                    }

                    if (AITimer >= 80)
                    {
                        SwapAnimation(BACKFLIP);
                        StompEffect(4 * NPC.spriteDirection);
                        afterimageOpacity = .5f;
                        int y = -8;
                        if (NPC.Center.Y < ArenaSystem.ArenaBoundsWorld.Center.Y)
                            y = 0;
                        NPC.velocity = new Vector2(-8 * NPC.spriteDirection, y);
                        TimerRand2 = 5;
                        TimerRand = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3: // Javelin Tug

                    magicOpacity = 1;
                    if (AITimer++ == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.Ghost1, NPC.position);
                        //SoundEngine.PlaySound(CustomSounds.WailingSoul, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.Reflect.WithPitchOffset(-1f).WithVolumeScale(2f), NPC.position);
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, 0f), Vector2.Zero, ProjectileType<GravityZone>(), 0, 0f, Main.myPlayer, 60f, 2000f);
                            Main.projectile[succ].extraUpdates = 1;

                            GravityZone succModProj = (GravityZone)Main.projectile[succ].ModProjectile;
                            succModProj.effectColor = new Color(201, 237, 138);

                            succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, 0f), Vector2.Zero, ProjectileType<GravityZone>(), 0, 0f, Main.myPlayer, 120f, 4000f);
                            Main.projectile[succ].extraUpdates = 2;

                            succModProj = (GravityZone)Main.projectile[succ].ModProjectile;
                            succModProj.effectColor = new Color(201, 237, 138);
                            succModProj.strengthLeast = -30f;
                            succModProj.strengthMost = -40f;
                        }
                    }

                    if (AITimer < 30)
                    {
                        foreach (Player nearPlayer in Main.ActivePlayers)
                        {
                            if (nearPlayer.dead || nearPlayer.DistanceSQ(NPC.Center) >= 4000 * 4000)
                                continue;

                            if (AITimer < 20 && nearPlayer.DistanceSQ(NPC.Center) >= 80 * 80)
                            {
                                nearPlayer.velocity = NPC.Center.DirectionFrom(nearPlayer.Center) * (NPC.Center.Distance(nearPlayer.Center) / 8);
                                nearPlayer.AddBuff(BuffType<StunnedDebuff>(), 10);
                            }
                            else
                                nearPlayer.velocity.X *= .8f;
                        }
                        foreach (NPC nearNPC in Main.ActiveNPCs)
                        {
                            if (!nearNPC.friendly || nearNPC.knockBackResist <= 0 || nearNPC.DistanceSQ(NPC.Center) >= 4000 * 4000)
                                continue;

                            if (AITimer < 20 && nearNPC.DistanceSQ(NPC.Center) >= 80 * 80)
                            {
                                nearNPC.velocity = NPC.Center.DirectionFrom(nearNPC.Center) * (NPC.Center.Distance(nearNPC.Center) / 8);
                                nearNPC.AddBuff(BuffType<StunnedDebuff>(), 10);
                            }
                            else
                                nearNPC.velocity.X *= .8f;
                        }
                    }

                    if (AITimer >= 45)
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            int p = Shoot(new Vector2(NPC.Center.X + (30f * NPC.spriteDirection), NPC.Bottom.Y - 20), ProjectileType<FoolBoss_EmeraldWave>(), (int)(NPC.damage * 0.9f), new Vector2(1f * i, 0), 0, 4);
                            Main.projectile[p].timeLeft = 120 * 4;
                            (Main.projectile[p].ModProjectile as FoolBoss_EmeraldWave).offsetY = -20;
                            (Main.projectile[p].ModProjectile as FoolBoss_EmeraldWave).maxTimeLeft = 120 * 4;
                        }

                        SwapAnimation(BACKFLIP);
                        StompEffect(4 * NPC.spriteDirection);
                        afterimageOpacity = .5f;
                        int y = -8;
                        if (NPC.Center.Y < ArenaSystem.ArenaBoundsWorld.Center.Y)
                            y = 0;
                        NPC.velocity = new Vector2(-8 * NPC.spriteDirection, y);
                        TimerRand2 = 5;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4: // Magma Shower

                    if (AITimer++ == 0)
                        Shoot(NPC.Bottom, ProjectileType<FoolBoss_MagmaPillar>(), (int)(NPC.damage * 1.1f), new Vector2(0, -1), 180, 1400, 0);

                    if (AITimer >= 80)
                    {
                        SwapAnimation(BACKFLIP);
                        StompEffect(4 * NPC.spriteDirection);
                        afterimageOpacity = .5f;
                        int y = -8;
                        if (NPC.Center.Y < ArenaSystem.ArenaBoundsWorld.Center.Y)
                            y = 0;
                        NPC.velocity = new Vector2(-8 * NPC.spriteDirection, y);
                        TimerRand2 = 5;
                        NPC.netUpdate = true;
                    }
                    break;
                case 5:

                    magicOpacity -= .1f;
                    if (NPC.velocity.X == 0)
                        NPC.rotation.SlowRotation(0, MathHelper.Pi / 20);
                    else
                        NPC.rotation += NPC.velocity.X / 90;
                    if (AITimer % 80 == 0 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);
                    if (AITimer++ > 0 && NPC.velocity.Y == 0)
                    {
                        magicOpacity = 0;
                        NPC.behindTiles = false;
                        afterimageOpacity = 0;
                        NPC.frame.Y = 8;
                        SwapAnimation(DOWN_SPELL, true);
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, NPC.position);
                        NPC.rotation = 0;
                        TimerRand2 = 6;
                        NPC.netUpdate = true;
                    }
                    break;
                case 6:
                    if (NPC.velocity.X < -2 || NPC.velocity.X > 2)
                    {
                        SwapAnimation(DOWN_SPELL, true);
                        NPC.frame.Y = 8;
                        SlideEffect();
                    }
                    NPC.velocity.X *= .97f;
                    if (NPC.velocity.X > -1f && NPC.velocity.X < 1)
                    {
                        SwapAnimation(IDLE);
                        NPC.velocity.X = 0;
                        ResetVars();
                    }
                    break;
            }
        }
        private void DoCorkscrewToss()
        {
            switch (TimerRand2)
            {
                default:
                    if (AITimer++ == 0)
                    {
                        NPC.velocity.X = 0;
                        NPC.LookAtEntity(attacker);
                        SwapAnimation(CORKSCREW);
                    }

                    NPC.velocity.X *= 0.9f;

                    if (AITimer == 35)
                    {
                        Shoot(NPC.Center + new Vector2(15 * NPC.spriteDirection, 10), ProjectileType<KingSword_Skewer>(), NPC.damage, Vector2.Zero, CustomSounds.Slice2);
                        if (NPC.life < NPC.lifeMax / 2)
                            AITimer += 42;
                    }
                    if (AITimer >= 35)
                    {
                        if (AITimer < 140)
                            NPC.LookAtEntity(attacker);
                        magicOpacity += .01f;
                    }
                    if (AITimer == 145)
                        EyeGlint(new Vector2(11 * NPC.spriteDirection, -1));

                    if (aniType is CORKSCREW && NPC.frame.Y is 7 && AITimer < 155)
                        NPC.frameCounter = 0;
                    if (aniType is CORKSCREW && NPC.frame.Y is 11)
                        NPC.frameCounter = 0;

                    if (AITimer >= 280)
                    {
                        magicOpacity -= .1f;
                        if (!RedeHelper.AnyProjectiles(ProjectileType<KingSword_Skewer>()))
                        {
                            AITimer = 0;
                            SoundEngine.PlaySound(CustomSounds.ShootChange, NPC.position);
                            PunchCameraModifier camPunch = new(NPC.Center, new Vector2(-1f * RedeConfigClient.Instance.ShakeIntensity, 0f), 5f, 6f, 15, 1000f, "Fool");
                            Main.instance.CameraModifiers.Add(camPunch);

                            if (attacker.DistanceSQ(NPC.Center) < 160 * 160)
                            {
                                afterimageOpacity = 1;
                                NPC.LookAtEntity(attacker);
                                SwapAnimation(DUAL_SLASH1);
                                NPC.frame.Y = 1;
                                TimerRand2 = 1;
                                NPC.netUpdate = true;
                                break;
                            }

                            NPC.velocity.X -= 6 * NPC.spriteDirection;
                            magicOpacity = 0;
                            afterimageOpacity = 0;
                            TimerRand2 = 2;
                            NPC.netUpdate = true;
                        }
                    }
                    else
                        magicOpacity += .01f;
                    break;
                case 1:
                    NPC.velocity.X *= 0.9f;
                    afterimageOpacity -= .1f;
                    magicOpacity -= .1f;

                    AITimer++;
                    if (aniType is DUAL_SLASH1 && AITimer >= 30)
                    {
                        SwapAnimation(DUAL_SLASH2);
                    }
                    if (aniType is DUAL_SLASH2 && NPC.frame.Y >= 4)
                        SwapAnimation(IDLE);
                    if (AITimer > 10 && aniType is IDLE)
                        ResetVars();

                    BaseAI.WalkupHalfBricks(NPC);
                    break;
                case 2:
                    if (NPC.velocity.X < -1 || NPC.velocity.X > 1)
                        SlideEffect();
                    NPC.frame.Y = 2;
                    NPC.frameCounter = 0;
                    NPC.velocity.X *= .94f;
                    afterimageOpacity -= .01f;
                    if (NPC.velocity.X > -1f && NPC.velocity.X < 1)
                    {
                        SwapAnimation(IDLE);
                        NPC.velocity.X = 0;
                        ResetVars();
                    }
                    break;
            }
        }
        private void DoWhirlwindBlade()
        {

        }
        private void DoDoubleSpinAttack()
        {

        }
        private void DoKickOverheadAttack()
        {

        }
        private void DoXSlash()
        {

        }
        private void DoSprintSlash()
        {
            switch (TimerRand2)
            {
                default:
                    NPC.LookByVelocity();

                    if (AITimer++ == 0 && attacker.Center.X > NPC.Center.X - 200 && attacker.Center.X < NPC.Center.X + 200)
                    {
                        afterimageOpacity = 1;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .2f }, NPC.position);
                        for (int l = 0; l < 20; l++)
                        {
                            int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke);
                            Main.dust[dust].velocity *= 0.2f;
                            Main.dust[dust].noGravity = true;
                        }
                        StompEffect(-6 * NPC.spriteDirection);
                        NPC.velocity = new Vector2(-16 * NPC.spriteDirection, -4);
                    }
                    afterimageOpacity -= .06f;

                    if ((AITimer > 5 && attacker.Center.X > NPC.Center.X - 200 && attacker.Center.X < NPC.Center.X + 200) && NPC.velocity.Y == 0)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);

                        SwapAnimation(SPRINT_WINDUP);
                        AITimer = 0;
                        TimerRand2 = 1;
                        break;
                    }

                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 1f, 7f, 18, 18, false, attacker);
                    break;
                case 1:
                    AITimer++;

                    NPC.velocity.X *= .97f;

                    if (aniType is SPRINT_WINDUP)
                    {
                        if (AITimer >= 14)
                            SwapAnimation(SPRINT_SLASH);
                    }
                    if (aniType is SPRINT_SLASH)
                    {
                        NPC.velocity.X *= .97f;

                        NPC.frameCounter++;
                        if (NPC.frame.Y > 5)
                            NPC.velocity.X *= .9f;
                    }
                    else if (aniType is IDLE)
                    {
                        ResetVars();
                    }

                    BaseAI.WalkupHalfBricks(NPC);
                    break;
            }
        }
    }
}