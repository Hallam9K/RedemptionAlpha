using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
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
        private void DoEmeraldBurst()
        {
            if (AITimer++ == 0)
            {
                NPC.velocity.X = 0;
                SwapAnimation(DOWN_SPELL);
            }
            NPC.LookAtEntity(attacker);
            magicOpacity -= .02f;
            if (AITimer == 25)
            {
                magicOpacity = 1;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = .2f }, NPC.position);
                SoundEngine.PlaySound(SoundID.Item117, NPC.position);
                PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, -1f * RedeConfigClient.Instance.ShakeIntensity), 20f, 6f, 30, 1000f, "Fool");
                Main.instance.CameraModifiers.Add(camPunch);

                for (int i = 0; i < 20; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 14), 160, 2, DustID.Firework_Green, Scale: 1);
                    Main.dust[dustIndex].velocity.Y -= Main.rand.Next(1, 7);
                    Main.dust[dustIndex].noGravity = false;
                }
                for (int i = 0; i < 16; i++)
                {
                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                    {
                        PositionInWorld = NPC.Center - new Vector2(80, -(NPC.width / 2) + 14) + new Vector2(Main.rand.Next(160), Main.rand.Next(2)),
                        MovementVector = RedeHelper.Spread(8)
                    });
                }
                for (int i = 0; i < 10; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 10), 160, 2, DustType<SlateRubbleDust>());
                    Main.dust[dustIndex].velocity.Y -= Main.rand.Next(1, 7);
                    Main.dust[dustIndex].noGravity = false;
                }
                for (int i = 0; i < 15; i++)
                {
                    int d = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 10), 160, 2, DustType<SlateRubbleDust>());
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y -= Main.rand.Next(1, 7);
                }

                for (int i = 0; i < 7; i++)
                {
                    Shoot(NPC.Center + new Vector2(Main.rand.Next(-80, 80), NPC.width / 2), ProjectileType<FoolBoss_CrystalShard>(), (int)(NPC.damage * .8f), new Vector2(0, -Main.rand.Next(5, 9)), 0, i);
                }
            }
            if (AITimer == 45)
            {
                SwapAnimation(IDLE);
                afterimageOpacity = 1;
                if (attacker.Center.X > NPC.Center.X + 300 || attacker.Center.X < NPC.Center.X - 300)
                    NPC.velocity = new Vector2(5 * NPC.spriteDirection, -12);
                else
                    NPC.velocity = new Vector2(-5 * NPC.spriteDirection, -12);
                StompEffect();
            }
            afterimageOpacity -= .01f;
            if (NPC.velocity.Y > 0 && (AITimer is >= 80 and < 110))
                NPC.velocity *= .9f;
            if (AITimer == 95)
            {
                NPC.LookAtEntity(attacker);
                magicOpacity = 1;
            }
            if (AITimer > 50 && BaseAI.HitTileOnSide(NPC, 3) && aniType is IDLE)
                ResetVars();

        }
        private void DoEmeraldGleam()
        {
            switch (TimerRand2)
            {
                case 0:
                    if (AITimer++ == 0)
                    {
                        NPC.LookByVelocity();
                        if (ArenaSystem.ArenaActive)
                        {
                            float y = BaseWorldGen.GetFirstTileFloor((int)ArenaSystem.ArenaOriginWorld.X / 16, ArenaSystem.ArenaBoundsWorld.Center.Y / 16) * 16;
                            afterimageOpacity = 1;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.2f }, NPC.position);

                            NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(ArenaSystem.ArenaOriginWorld.X, y), .4f, 20, 80, 40);
                            StompEffect(-6 * NPC.spriteDirection);
                        }
                    }
                    if (AITimer >= 10 && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        AITimer = 0;
                        NPC.velocity.X = 0;
                        SwapAnimation(DOWN_SPELL);
                        NPC.frame.Y = 8;
                        TimerRand2 = 1;
                    }
                    break;
                case 1:
                    ScreenPlayer.CutsceneLock(player, RedeHelper.CenterPoint(NPC.Center, player.Center), ScreenPlayer.CutscenePriority.None, 3000, 3000, 0);

                    if (aniType is IDLE)
                    {
                        SwapAnimation(SIDE_SPELL);
                        NPC.LookAtEntity(player);
                    }
                    if (AITimer++ == 30)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EnergyCharge, NPC.position);

                        Shoot(NPC.Center, ProjectileType<FoolBoss_GleamCharge>(), NPC.damage, Vector2.Zero);
                    }
                    if (AITimer < 210)
                    {
                        if (aniType is SIDE_SPELL && NPC.frame.Y is 4)
                        {
                            magicOpacity += .02f;
                            NPC.frameCounter = 0;
                            Vector2 vector2;
                            double angle2 = Main.rand.NextDouble() * 2d * Math.PI;
                            vector2.X = (float)(Math.Sin(angle2) * 200);
                            vector2.Y = (float)(Math.Cos(angle2) * 200);
                            Dust dust = Main.dust[Dust.NewDust(NPC.Center + vector2, 2, 2, DustType<DustSpark2>(), newColor: Color.LightGreen with { A = 0 })];
                            dust.noGravity = true;
                            dust.velocity = dust.position.DirectionTo(NPC.Center) * 8f;
                        }
                    }
                    else
                    {
                        if (aniType is SIDE_SPELL && NPC.frame.Y is 5)
                            NPC.frameCounter = 0;

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = Math.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 10);

                        gleamFlare = true;

                        if (AITimer % 5 == 0 && !Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Teleport1 with { Pitch = 0.4f }, NPC.position);

                        NPC.velocity.X = -1 * NPC.spriteDirection;
                        Shoot(NPC.Center + new Vector2(Main.rand.Next(20, 40) * NPC.spriteDirection, -Main.rand.Next(-30, 60)), ProjectileType<FoolBoss_CrystalShard2>(), (int)(NPC.damage * .75f), new Vector2(16 * NPC.spriteDirection, Main.rand.NextFloat(-.1f, .1f) - (AITimer > 280 ? ((AITimer - 280) / 20) : 0)), 2);
                        if (AITimer % 2 == 0)
                            Shoot(NPC.Center + new Vector2(Main.rand.Next(20, 40) * NPC.spriteDirection, -Main.rand.Next(-30, 60)), ProjectileType<FoolBoss_CrystalShard>(), (int)(NPC.damage * .8f), new Vector2(16 * NPC.spriteDirection, Main.rand.NextFloat(-.1f, .1f) - (AITimer > 280 ? ((AITimer - 280) / 20) : 0)), 2);
                    }

                    if (AITimer > 360)
                    {
                        NPC.velocity.X = 0;
                        AITimer = 0;
                        TimerRand2 = 2;
                    }
                    break;
                case 2:
                    magicOpacity -= .1f;

                    if (AITimer++ > 50 && aniType is IDLE)
                    {
                        gleamFlare = false;
                        ResetVars();
                    }
                    break;
            }

        }
        private void DoEmeraldAsteroidShower()
        {
            if (AITimer++ == 0)
            {
                NPC.velocity.X = 0;
                SwapAnimation(UP_SPELL);
            }
            NPC.LookAtEntity(attacker);
            if (AITimer < 100)
                magicOpacity += .02f;
            else
                magicOpacity -= .06f;
            if (AITimer < 90 && NPC.frame.Y is 4 && aniType is UP_SPELL)
                NPC.frameCounter = 0;

            if (AITimer == 20)
            {
                magicOpacity = 1;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 40;
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.NebMeteor);
                    SoundEngine.PlaySound(CustomSounds.HeavyMagic1);
                }

                string path = "Redemption/Textures/BigFlare";
                Vector2 pos = NPC.Center + new Vector2(21 * NPC.spriteDirection, 9);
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
                    int dustIndex = Dust.NewDust(NPC.Center - new Vector2(200, -(NPC.width / 2) + 14), 400, 2, DustID.Firework_Green, Scale: 1);
                    Main.dust[dustIndex].velocity.Y -= Main.rand.Next(2, 11);
                    Main.dust[dustIndex].noGravity = false;
                }
            }
            if (AITimer == 100)
            {
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalOpen);
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.NebSound3 with { Volume = .6f, Pitch = .5f }, NPC.position);
                    SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Custom/GaussRifleShot") { Pitch = -.6f }, NPC.position);
                }
                Vector2 pos = NPC.Center + new Vector2(20 * NPC.spriteDirection, -18);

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
                    int dustIndex = Dust.NewDust(NPC.Center - new Vector2(200, -(NPC.width / 2) + 14), 400, 2, DustID.Firework_Green, Scale: 1);
                    Main.dust[dustIndex].velocity.Y -= Main.rand.Next(2, 11);
                    Main.dust[dustIndex].noGravity = false;
                }

                for (int i = 0; i < 3; i++)
                {
                    Vector2 pos2;
                    if (SubworldSystem.IsActive<SoullessSub>())
                        pos2 = new(ArenaSystem.ArenaBoundsWorld.X + Main.rand.Next(180 + ((int)(ArenaSystem.ArenaBoundsWorld.Width / 3) * i), (int)(ArenaSystem.ArenaBoundsWorld.Width / (3 - i)) - 180), ArenaSystem.ArenaBoundsWorld.Y + Main.rand.Next(180, 240));
                    else
                        pos2 = new(NPC.Center.X - 600 + Main.rand.Next(180 + (50 * i), (1800 / (3 - i)) - 180), NPC.Center.Y - 600 + Main.rand.Next(180, 240));

                    DustHelper.DrawParticleElectricity(pos, pos2, 2f, 30, 0.05f, 5);
                    DustHelper.DrawParticleElectricity(pos, pos2, 2f, 30, 0.05f, 5);
                    Shoot(pos2, ProjectileType<FoolBoss_AsteroidGate>(), NPC.damage, Vector2.Zero);
                }
            }
            if (AITimer > 180 && aniType is IDLE)
                ResetVars();

        }
        private void DoEmeraldSpikeWave()
        {
            if (AITimer++ == 0)
            {
                EyeGlint(new Vector2(5 * NPC.spriteDirection, -9));

                NPC.LookAtEntity(attacker);
                NPC.velocity.X = 0;
                SwapAnimation(DOWN_SPELL);

                if (attacker.Center.X > NPC.Center.X - 500 && attacker.Center.X < NPC.Center.X + 500)
                {
                    SwapAnimation(IDLE);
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
            }
            if (AITimer > 5 && NPC.velocity.Y == 0 && TimerRand2 <= 0)
            {
                TimerRand2 = 1;
                SwapAnimation(DOWN_SPELL);
                NPC.velocity.X = 0;
            }
            if (TimerRand2 > 0)
                TimerRand2++;
            magicOpacity -= .06f;
            afterimageOpacity -= .06f;
            if (TimerRand2 == 25)
            {
                magicOpacity = 1;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = .2f }, NPC.position);
                SoundEngine.PlaySound(SoundID.Item117, NPC.position);
                PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, -1f * RedeConfigClient.Instance.ShakeIntensity), 20f, 6f, 30, 1000f, "Fool");
                Main.instance.CameraModifiers.Add(camPunch);

                for (int i = 0; i < 20; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 14), 160, 2, DustID.Firework_Green, Scale: 1);
                    Main.dust[dustIndex].velocity.Y -= Main.rand.Next(1, 7);
                    Main.dust[dustIndex].noGravity = false;
                }
                for (int i = 0; i < 16; i++)
                {
                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                    {
                        PositionInWorld = NPC.Center - new Vector2(80, -(NPC.width / 2) + 14) + new Vector2(Main.rand.Next(160), Main.rand.Next(2)),
                        MovementVector = RedeHelper.Spread(8)
                    });
                }
                for (int i = 0; i < 10; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 10), 160, 2, DustType<SlateRubbleDust>());
                    Main.dust[dustIndex].velocity.Y -= Main.rand.Next(1, 7);
                    Main.dust[dustIndex].noGravity = false;
                }
                for (int i = 0; i < 15; i++)
                {
                    int d = Dust.NewDust(NPC.Center - new Vector2(80, -(NPC.width / 2) + 10), 160, 2, DustType<SlateRubbleDust>());
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y -= Main.rand.Next(1, 7);
                }

                Shoot(new Vector2(NPC.Center.X + (60f * NPC.spriteDirection), NPC.Bottom.Y), ProjectileType<FoolBoss_EmeraldWave>(), (int)(NPC.damage * 0.9f), new Vector2(1f * NPC.spriteDirection, 0), 0, 100);
            }
            if (TimerRand2 > 80 && aniType is IDLE)
                ResetVars();

        }
        private void DoEarthenAuger()
        {

        }
        private void DoColumnLaunch()
        {
            switch (TimerRand2)
            {
                default:
                    if (AITimer++ == 0)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = 1f }, player.position);

                        NPC.LookAtEntity(player);
                        NPC.velocity.X = 0;
                        SwapAnimation(IDLE);

                        if (player.Center.X > NPC.Center.X - 500 && player.Center.X < NPC.Center.X + 500)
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
                    }
                    afterimageOpacity -= .06f;
                    if (AITimer > 0 && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        int tilePosY = BaseWorldGen.GetFirstTileFloor((int)player.Center.X / 16, (int)player.Center.Y / 16);
                        Shoot(new Vector2(player.Center.X, (tilePosY * 16) + 55), ProjectileType<FoolBoss_Pillar>(), (int)(NPC.damage * .9f), Vector2.Zero, player.whoAmI);

                        AITimer = 0;
                        TimerRand2 = 1;
                        SwapAnimation(UP_SPELL);
                        NPC.velocity.X = 0;
                    }
                    break;
                case 1:
                    if (AITimer++ < 45 && NPC.frame.Y is 2 && aniType is UP_SPELL)
                        NPC.frameCounter = 0;

                    NPC.LookAtEntity(player);

                    if (AITimer <= 60)
                        magicOpacity += .05f;
                    else
                        magicOpacity -= .1f;

                    afterimageOpacity -= .06f;

                    if (player.HasBuff<StunnedDebuff>() && aniType is IDLE)
                    {
                        TimerRand2 = 2;
                        AITimer = 0;
                        break;
                    }
                    if (AITimer > 80 && aniType is IDLE)
                    {
                        ResetVars();
                    }
                    break;
                case 2:
                    NPC.LookAtEntity(player);
                    if (AITimer++ == 0)
                    {
                        afterimageOpacity = 1;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .2f }, NPC.position);
                        SoundEngine.PlaySound(SoundID.Item69, NPC.position);

                        PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, -1f * RedeConfigClient.Instance.ShakeIntensity), 20f, 6f, 30, 1000f, "Fool");
                        Main.instance.CameraModifiers.Add(camPunch);
                        for (int l = 0; l < 20; l++)
                        {
                            int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke);
                            Main.dust[dust].velocity *= 0.2f;
                            Main.dust[dust].noGravity = true;
                        }
                        StompEffect(-6 * NPC.spriteDirection);
                        StompEffect(-6 * NPC.spriteDirection);
                        NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(player.Center.X + (-200 * NPC.spriteDirection), player.Center.Y), .4f);
                        NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -50, 50);
                    }

                    if (NPC.Center.Y < player.Center.Y + player.velocity.Y)
                    {
                        magicOpacity = 1;
                        NPC.velocity.Y = 0;
                        NPC.velocity.X = 50 * NPC.spriteDirection;
                        SwapAnimation(SIDEWAYS_SLASH);
                        NPC.frame.Y = 4;
                        AITimer = 0;
                        TimerRand2 = 3;
                    }
                    break;
                case 3:
                    if (AITimer++ > 3)
                    {
                        magicOpacity -= .05f;
                        afterimageOpacity -= .05f;
                        NPC.velocity.X *= .9f;
                    }
                    else
                        NPC.velocity.Y = 0;
                    if (AITimer < 20 && (BaseAI.HitTileOnSide(NPC, 0, false) || BaseAI.HitTileOnSide(NPC, 1, false) || BaseAI.HitTileOnSide(NPC, 2, false)))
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
                        NPC.rotation = 0;
                        TimerRand2 = 1;
                        AIState = ActionState.DashAttack;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (BaseAI.HitTileOnSide(NPC, 3))
                        ResetVars();
                    break;
            }

        }
        private void DoCrystalPillar()
        {
            switch (TimerRand2)
            {
                default:
                    if (AITimer++ == 0)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = 1f }, attacker.position);

                        NPC.LookAtEntity(attacker);
                        NPC.velocity.X = 0;
                        SwapAnimation(IDLE);

                        if (attacker.Center.X > NPC.Center.X - 500 && attacker.Center.X < NPC.Center.X + 500)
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
                    }
                    if (AITimer > 0 && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        bool stardash = player.RedemptionAbility().Stardash;
                        Shoot(new Vector2(NPC.Center.X + (150 * NPC.spriteDirection), NPC.Bottom.Y + 108), ProjectileType<FoolBoss_CrystalPillar>(), (int)(NPC.damage * .9f), Vector2.Zero, stardash ? 0 : 1);

                        AITimer = 0;
                        TimerRand2 = 1;
                        SwapAnimation(UP_SPELL);
                        NPC.velocity.X = 0;
                    }
                    break;
                case 1:
                    if (aniType is UP_SPELL)
                        magicOpacity += .06f;
                    else
                        magicOpacity -= .06f;

                    if (aniType is IDLE or DOWN_SPELL)
                    {
                        if (AITimer++ < 30)
                        {
                            SwapAnimation(DOWN_SPELL);
                            NPC.frame.Y = 8;
                        }
                        if (AITimer == 30)
                        {
                            SwapAnimation(IDLE);
                            afterimageOpacity = 1;
                            StompEffect(3);
                            NPC.velocity.X = 17 * NPC.spriteDirection;
                            NPC.velocity.Y = -8;
                        }
                        if (AITimer is > 30 and <= 100)
                        {
                            NPC.frame.Y = 13;
                            NPC.rotation -= .05f * NPC.spriteDirection;
                        }
                        else if (AITimer > 100)
                        {
                            magicOpacity = 0;
                            SwapAnimation(IDLE);
                            StompEffect(4 * NPC.spriteDirection);
                            afterimageOpacity = 1;
                            int y = -9;
                            if (NPC.Center.Y < ArenaSystem.ArenaBoundsWorld.Center.Y)
                                y = 0;
                            NPC.velocity = new Vector2(-12 * NPC.spriteDirection, y);
                            TimerRand2 = 1;
                            AIState = ActionState.DashAttack;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
            }

        }
    }
}