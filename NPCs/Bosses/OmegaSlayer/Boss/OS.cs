using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.NPCs.Bosses.OmegaSlayer.HK;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Friendly.Ragnos;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.UI;
using Redemption.UI.ChatUI;
using ReLogic.Utilities;
using System;
using Redemption.Globals.Hooks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Redemption.Globals.UI;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    [AutoloadBossHead]
    public partial class OS : DynamicNPC
    {
        private Player player;
        private Entity attacker;
        private Vector2 TargetHead => new(attacker.Center.X, attacker.position.Y + attacker.height / 3f);
        private int DmgIncrease => NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 10 : 0;
        private bool disableTeleporting;
        float textOpacity = 0;

        bool CheckpointCheck(int num)
        {
            return RedeBossDowned.omega4Death >= 4 && RedeBossDowned.omega4Checkpoint == num;
        }

        public override bool PreAI()
        {
            #region Knee Hitstop
            if (AIState == ActionState.PhysicalAttacks && AttackChoice == 3 && TimerRand == 4)
            {
                AfterimageOpacity = .2f + (NPC.velocity.Length() / 30f);

                backFlareOpacity = 2;
                NPC.frameCounter = 0;

                NPC.position -= NPC.velocity;
                if (lockedIn >= 0)
                {
                    if (NPC.localAI[0] <= 10)
                        Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 3f, EaseFunction.EaseCircularOut.Ease(NPC.localAI[0] / 10f));
                    else
                        Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 3f, EaseFunction.EaseCircularOut.Ease(1f));

                    float dist = 20;

                    Main.player[lockedIn].channel = false;
                    Main.player[lockedIn].position = NPC.Center + NPC.velocity + RedeHelper.PolarVector(dist * NPC.spriteDirection, NPC.rotation) - (Main.player[lockedIn].Size / 2);
                    Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);
                }

                if (NPC.localAI[0]++ >= 30)
                {
                    BaseAI.DamagePlayer(Main.player[lockedIn], NPC.damage, 4, NPC, undodgable: true);

                    SoundEngine.PlaySound(CustomSounds.SmashBlowAway, NPC.position);

                    NPC.velocity *= 1.5f;
                    NPC.localAI[0] = -1;
                    TimerRand = 3;
                    NPC.netUpdate = true;
                }
                return false;
            }
            #endregion
            #region Dropkick Hitstop
            if (AIState == ActionState.PhysicalAttacks && AttackChoice == 4 && TimerRand == 3)
            {
                AfterimageOpacity = .2f + (NPC.velocity.Length() / 30f);

                backFlareOpacity = 2;
                NPC.frameCounter = 0;

                NPC.position -= NPC.velocity;
                if (lockedIn >= 0)
                {
                    if (NPC.localAI[0] <= 10)
                        Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 3f, EaseFunction.EaseCircularOut.Ease(NPC.localAI[0] / 10f));
                    else
                        Main.player[lockedIn].RedemptionScreen().customZoom = MathHelper.Lerp(1, 3f, EaseFunction.EaseCircularOut.Ease(1f));

                    float dist = 110;
                    float DefaultWackyRot = NPC.spriteDirection == 1 ? 0 : (float)Math.PI;

                    Lighting.AddLight(Main.player[lockedIn].Center, 1, .8f, .8f);

                    Main.player[lockedIn].channel = false;
                    Main.player[lockedIn].position = NPC.Center + RedeHelper.PolarVector(dist, NPC.rotation + MathHelper.PiOver2) - (Main.player[lockedIn].Size / 2);
                    Main.player[lockedIn].fullRotationOrigin = new Vector2(10, 20);
                    Main.player[lockedIn].fullRotation = NPC.rotation - MathHelper.PiOver2 + DefaultWackyRot;
                    Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);

                }

                if (NPC.localAI[0]++ >= 30)
                {
                    BaseAI.DamagePlayer(Main.player[lockedIn], NPC.damage, 0, NPC, undodgable: true);

                    NPC.velocity *= 0.02f;
                    NPC.localAI[0] = -1;
                    TimerRand = 4;
                    NPC.netUpdate = true;
                }
                return false;
            }
            #endregion
            return base.PreAI();
        }
        public override void AI()
        {
            if (Main.time > 16200)
                Main.time = 16200;
            Main.dayTime = false;
            Main.LocalPlayer.Redemption().noEnemySpawns = true;

            if (phase >= 2 && RedeBossDowned.omega4Death < 4)
            {
                /*if (AIState == ActionState.Defeat && (TimerRand > 4 || (TimerRand == 4 && NPC.localAI[1] > 300)))
                {
                    Main.rainTime = 0;
                    Main.raining = false;
                    Main.maxRaining = 0f;
                    Main.windSpeedTarget = 0;
                }
                else*/
                {
                    Main.rainTime = 3600;
                    Main.raining = true;
                    Main.maxRaining = 0.5f;
                    Main.windSpeedTarget = 1;
                }
            }

            TargetPlayerByDefault();
            SetPlayerTarget();
            player = GetPlayerTarget();
            attacker = player; // He locks in

            if (AIState is not ActionState.PlayerKilled && (!player.active || player.dead))
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (!player.active || player.dead)
                {
                    AIState = ActionState.PlayerKilled;
                    NPC.dontTakeDamage = true;
                    NPC.netUpdate = true;
                    return;
                }
            }

            NPC.DiscourageDespawn(120);

            chance = MathHelper.Clamp(chance, 0, 1);

            disableTeleporting = false;

            BackArmFlipped = false;
            headFlareOffset = Vector2.Zero;

            // Phase Changes
            #region Phase Changes
            if (phase < 1 && NPC.life < NPC.lifeMax * .75f && AIState != ActionState.Phase2Transition)
            {
                NPC.dontTakeDamage = true;
                ResetVars();
                AIState = ActionState.Phase2Transition;
                NPC.netUpdate = true;
                return;
            }
            bool phase3Change = phase < 2 && NPC.life < NPC.lifeMax * .1f && AIState != ActionState.Phase3Transition && AIState != ActionState.Phase2Transition;
            bool endCutsceneChange = phase >= 2 && NPC.life < NPC.lifeMax * .01f && AIState != ActionState.Defeat && AIState != ActionState.Phase3Transition && AIState != ActionState.Phase2Transition && RedeBossDowned.omega4Death < 4;
            if (phase3Change)
            {
                if (RedeBossDowned.omega4Death >= 4)
                {
                    NPC.dontTakeDamage = true;
                    ResetVars();
                    AIState = ActionState.Phase3Transition;
                    NPC.netUpdate = true;
                    return;
                }
                FadeEffect.StartFadeIn(0.004, true, false, Color.DarkRed);

                ResetVars();

                NPC.velocity *= 0;

                if (SpawnPosition != default)
                    Teleport(true, SpawnPosition);
                else
                    Teleport(false, Vector2.Zero);

                Vector2 playerPos = new(NPC.Center.X + (240 * NPC.spriteDirection), NPC.Center.Y - 100);
                player.position = playerPos;

                bool clear = false;
                int attempts = 0;
                while (!clear && attempts++ < 200)
                {
                    int groundY = BaseWorldGen.GetFirstTileFloor((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16, true, true);
                    int groundY2 = BaseWorldGen.GetFirstTileFloor((int)player.Center.X / 16, (int)player.Center.Y / 16, true, true);
                    float heightFromGround = MathHelper.Distance(groundY * 16, NPC.Center.Y);
                    float heightFromGround2 = MathHelper.Distance(groundY2 * 16, player.Center.Y);
                    if (heightFromGround > 30 * 16 || heightFromGround2 > 32 * 16)
                    {
                        NPC.position.Y += 10;
                        player.position.Y += 10;
                    }
                    else if (NPC.Center.Y / 16 > Main.worldSurface / 2 && (Collision.SolidCollision(NPC.position, NPC.width, NPC.height) || Collision.SolidCollision(player.position, player.width, player.height) || heightFromGround < 20 * 16))
                    {
                        NPC.position.Y -= 10;
                        player.position.Y -= 10;
                    }
                    else if (NPC.Center.Y / 16 < (Main.worldSurface / 2) - 10)
                    {
                        NPC.position.Y += 10;
                        player.position.Y += 10;
                    }
                    else
                        clear = true;
                }
                var steps = (int)NPC.Distance(oldTeleVector) / 16;
                for (var i = 0; i < steps; i++)
                    if (Main.rand.NextBool(2))
                        RedeParticleManager.CreateSpeedParticle(Vector2.Lerp(NPC.Center + new Vector2(Main.rand.Next(-20, 20), Main.rand.Next(-40, 40)), oldTeleVector + new Vector2(Main.rand.Next(-20, 20), Main.rand.Next(-40, 40)), (float)i / steps), NPC.DirectionFrom(oldTeleVector) * 20, .6f, Color.Cyan.WithAlpha(0), 0.91f, 12, 0, 200);

                TeleVector = NPC.Center;
                SoundEngine.PlaySound(SoundID.Item74, NPC.position);
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().Rumble(5, 6);

                for (var i = 0; i < 30; i++)
                {
                    var dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Frost, Scale: 3f);
                    Main.dust[dustIndex].velocity *= 6f;
                    Main.dust[dustIndex].noGravity = true;
                }

                for (var i = 0; i < 100; i++)
                {
                    RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-400, 401), 0), new Vector2(Main.rand.NextFloat(-60, 60), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Cyan, 60, Main.rand.NextFloat(.9f, 0.95f));
                    RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-100, 100), Main.rand.NextFloat(-200, 100)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Cyan, 120, Main.rand.NextFloat(.9f, 0.95f));
                }

                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.ModProjectile is OS_BallLightning or OS_BallLightning_Currents or OS_BeamCell or OS_ChainCurrents or OS_Crosshair or OS_MagnetBeam or OS_Missile or OS_PlasmaBall or OS_RocketFist or OS_SoSCrosshair or OS_SoSMissile or OSXBomb_Laser or OSXBomb)
                    {
                        proj.Kill();
                    }
                }

                backFlareOpacity = 1;
                headFlareOffset = Vector2.Zero;
                headFlareOpacity = 1;
                SoundEngine.PlaySound(CustomSounds.CyberAura, NPC.position);
                SoundEngine.PlaySound(CustomSounds.ElectricNoise, NPC.position);

                NPC.dontTakeDamage = true;
                AIState = ActionState.Phase3Transition;
                SwapFrontArmAnimation(ARM_TRAP);
                NPC.netUpdate = true;
            }
            if (endCutsceneChange)
            {
                Teleport(false, Vector2.Zero);

                NPC.dontTakeDamage = true;
                ResetVars();
                AIState = ActionState.Defeat;
                NPC.netUpdate = true;
            }
            #endregion

            switch (AIState)
            {
                case ActionState.PlayerKilled:
                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);
                    float angle2 = MathHelper.PiOver2;
                    for (int i = 0; i < 100; i++)
                    {
                        RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-1400, 500), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), 1.5f, Color.Red.WithAlpha(0), .95f, 120, extension: 200);
                        RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-1400, 500), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), 1f, Color.IndianRed.WithAlpha(0), .95f, 120, extension: 150);
                    }

                    for (int i = 0; i < 200; i++)
                    {
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-400, 401), 0), new Vector2(Main.rand.NextFloat(-80, 80), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Red, 60, Main.rand.NextFloat(.9f, 0.95f));
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-100, 100), Main.rand.NextFloat(-200, 200)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Red, 120, Main.rand.NextFloat(.9f, 0.95f));
                    }

                    RedeDraw.SpawnExplosion(NPC.Center, Color.IndianRed, 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare");
                    RedeDraw.SpawnExplosion(NPC.Center, Color.White, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");

                    NPC.active = false;
                    break;

                case ActionState.Begin:

                    SpawnPosition = player.Center;

                    NPC.LookAtEntity(player);

                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);
                    SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(-1f).WithVolumeScale(0.7f) with { MaxInstances = 2 });
                    SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(.5f) with { MaxInstances = 2 });
                    DustHelper.DrawDustImage(NPC.Center, DustID.LifeDrain, 0.2f, "Redemption/Effects/DustImages/WarpShape", 3, true, 0);
                    for (int i = 0; i < 30; i++)
                    {
                        int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, 0f, 0f, 100, default, 3f);
                        Main.dust[dustIndex].velocity *= 6f;
                        Main.dust[dustIndex].noGravity = true;
                    }

                    angle2 = MathHelper.PiOver2;
                    for (int i = 0; i < 100; i++)
                    {
                        RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-1400, 500), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), 1.5f, Color.Red.WithAlpha(0), .95f, 120, extension: 200);
                        RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-1400, 500), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(Main.rand.Next(70, 121), angle2), 1f, Color.IndianRed.WithAlpha(0), .95f, 120, extension: 150);
                    }

                    NPC.LookAtEntity(player);
                    HeadFlare(Vector2.Zero);
                    TeleVector = NPC.Center;
                    oldTeleVector = NPC.Center;
                    TeleGlow = true;
                    SwapBackArmAnimation(ARM_IDLE);

                    if (RedeBossDowned.omega4Death <= 0)
                    {
                        SwapFrontArmAnimation(ARM_TRAP);
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<OS_Ragnos_Choking>(), ai3: NPC.whoAmI);
                    }
                    else
                    {
                        SwapFrontArmAnimation(ARM_IDLE);

                        if (RedeBossDowned.omega4Death == 2 || CheckpointCheck(2))
                        {
                            if (!Main.dedServ)
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2");

                            NPC.life = (int)(NPC.lifeMax * .75f);
                            phase = 1;
                        }
                        else if (RedeBossDowned.omega4Death == 3 || CheckpointCheck(3))
                        {
                            if (!Main.dedServ)
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3B");

                            NPC.life = (int)(NPC.lifeMax * .6f);
                            phase = 2;
                        }
                    }

                    if (phase >= 2)
                    {
                        FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.OS.Name2", "Mods.Redemption.TitleCard.OS.Modifier2", 120, false, Color.Red, Color.Red, Color.Red, Color.DarkRed, "???", "MaestroVGM");
                    }
                    else
                    {
                        FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.OS.Name", "Mods.Redemption.TitleCard.OS.Modifier", 120, false, Color.Cyan, Color.Red, Color.Red, Color.DarkBlue, "Betrayal of Steel", "MaestroVGM");
                    }

                    for (int i = 0; i < 200; i++)
                    {
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-400, 401), 0), new Vector2(Main.rand.NextFloat(-80, 80), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Red, 60, Main.rand.NextFloat(.9f, 0.95f));
                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-100, 100), Main.rand.NextFloat(-200, 200)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Red, 120, Main.rand.NextFloat(.9f, 0.95f));
                    }

                    RedeDraw.SpawnExplosion(NPC.Center, Color.IndianRed, 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare");
                    RedeDraw.SpawnExplosion(NPC.Center, Color.White, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare");

                    player.GetModPlayer<ScreenPlayer>().Rumble(30, 15);
                    player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 100;

                    CamPos = NPC.Center;

                    HeadRotation = 0.2f * NPC.spriteDirection;

                    AIState = ActionState.Dialogue;
                    NPC.netUpdate = true;
                    break;

                case ActionState.Dialogue:
                    NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 10;

                    AITimer++;
                    if (RedeBossDowned.omega4Death > 0)
                    {
                        HeadRotation = 0;
                        if (AITimer == 30 && RedeBossDowned.omega4Death < 3)
                        {
                            NPC.Redemption().BlockFastForwardDialogue = false;
                            SwapFrontArmAnimation(ARM_CROSSARMS);
                            string line1;
                            line1 = Main.rand.Next(5) switch
                            {
                                1 => Mod.GetLocalization("Cutscene.OS.Resummon.1").Value,
                                2 => Mod.GetLocalization("Cutscene.OS.Resummon.2").Value,
                                3 => Mod.GetLocalization("Cutscene.OS.Resummon.3").Value,
                                4 => Mod.GetLocalization("Cutscene.OS.Resummon.4").Value,
                                5 => Mod.GetLocalization("Cutscene.OS.Resummon.5").Value,
                                _ => Mod.GetLocalization("Cutscene.OS.Resummon.6").Value,
                            };
                            DialogueChain chain = new();
                            chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, .5f, true, null, Bubble, modifier: modifier, endID: 1));
                            chain.OnEndTrigger += Chain_OnEndTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                        int time1 = RedeBossDowned.omega4Death > 2 ? 30 : 180;
                        int time2 = RedeBossDowned.omega4Death > 2 ? 120 : 600;
                        if (AITimer == time1)
                        {
                            if (RedeBossDowned.omega4Death == 2)
                            {
                                if (armFAniType != ARM_BLADE)
                                    SwapFrontArmAnimation(ARM_BLADE);
                                if (armBAniType != ARM_BLADE)
                                    SwapBackArmAnimation(ARM_BLADE);
                            }
                            else
                                SwapFrontArmAnimation(ARM_RIFLE);
                        }
                        if (AITimer > time2)
                        {
                            if (RedeBossDowned.omega4Death == 2)
                            {
                                if (armFAniType != ARM_BLADE)
                                    SwapFrontArmAnimation(ARM_BLADE);
                                if (armBAniType != ARM_BLADE)
                                    SwapBackArmAnimation(ARM_BLADE);

                                AIState = ActionState.BladeAttacks;

                            }
                            else
                            {
                                if (armFAniType != ARM_RIFLE)
                                    SwapFrontArmAnimation(ARM_RIFLE);

                                AIState = ActionState.GunAttacks;
                            }

                            NPC.Redemption().BlockFastForwardDialogue = true;
                            NPC.dontTakeDamage = false;
                            wackyRotation = true;
                            Shoot(NPC.Center, ProjectileType<OS_Shield>(), 0, Vector2.Zero);
                            Teleport(false, Vector2.Zero);
                            armRotBack = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                            armRotFront = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                            TimerRand = 0;
                            AttackChoice = 0;
                            AITimer = 0;
                            NPC.netUpdate = true;
                        }
                        break;
                    }
                    int ragnos = NPC.FindFirstNPC(NPCType<OS_Ragnos_Choking>());
                    if (AITimer < 120)
                    {
                        if (ragnos >= 0)
                            CamPos = RedeHelper.CenterPoint(NPC.Center, Main.npc[ragnos].Center);
                    }

                    if (AttackChoice < 3)
                    {
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, CamPos, ScreenPlayer.CutscenePriority.Max, 0);
                        if (AITimer <= 120)
                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.6f, EaseFunction.EaseCubicInOut.Ease(AITimer / 120f));
                        else
                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.6f, EaseFunction.EaseCubicInOut.Ease(1));
                    }
                    else
                    {
                        armRotFront = .2f * NPC.spriteDirection;

                        AttackChoice++;
                        if (AttackChoice <= 63)
                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1.6f, 1, EaseFunction.EaseCubicInOut.Ease((AttackChoice - 3) / 60f));
                    }

                    if (AITimer == 120)
                    {
                        if (ragnos == -1)
                        {
                            AITimer = 50000;
                        }
                        else
                        {
                            string s1 = Mod.GetLocalization("Cutscene.OS.Intro.4").Value;
                            string s2 = Mod.GetLocalization("Cutscene.OS.Intro.5").Value;
                            string s3 = Mod.GetLocalization("Cutscene.OS.Intro.6Ragnos").Value;
                            string s4 = Mod.GetLocalization("Cutscene.OS.Intro.7").Value;
                            string s5 = Mod.GetLocalization("Cutscene.OS.Intro.8").Value;
                            string s6 = Mod.GetLocalization("Cutscene.OS.Intro.9Ragnos").Value;
                            string s7 = Mod.GetLocalization("Cutscene.OS.Intro.10").Value;
                            string s8 = Mod.GetLocalization("Cutscene.OS.Intro.11Ragnos").Value;
                            string s9 = Mod.GetLocalization("Cutscene.OS.Intro.12").Value;
                            string s10 = Mod.GetLocalization("Cutscene.OS.Intro.13Ragnos").Value;
                            string s11 = Mod.GetLocalization("Cutscene.OS.Intro.14").Value;
                            string s12 = Mod.GetLocalization("Cutscene.OS.Intro.15").Value;
                            string s13 = Mod.GetLocalization("Cutscene.OS.Intro.16").Value;
                            string s14 = Mod.GetLocalization("Cutscene.OS.Intro.17").Value;
                            string s15 = Mod.GetLocalization("Cutscene.OS.Intro.18").Value;

                            DialogueChain chain = new();
                            chain.Add(new(NPC, s1, Color.Red, Color.DarkRed, voice, .04f, 3f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(NPC, s2, Color.Red, Color.DarkRed, voice, .04f, 3f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(Main.npc[ragnos], s3, Color.White, Color.Gray, Ragnos_Intro.voice, .03f, 1f, 1f, true, null, RagnosBubble, modifier: modifierR))
                                 .Add(new(NPC, s4, Color.Red, Color.DarkRed, voice, .04f, 2f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(NPC, s5, Color.Red, Color.DarkRed, voice, .04f, 2f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(Main.npc[ragnos], s6, Color.White, Color.Gray, Ragnos_Intro.voice, .03f, 2f, 0, false, null, RagnosBubble, modifier: modifierR))
                                 .Add(new(NPC, s7, Color.Red, Color.DarkRed, voice, .04f, 2f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(Main.npc[ragnos], s8, Color.White, Color.Gray, Ragnos_Intro.voice, .03f, 2f, 0, false, null, RagnosBubble, modifier: modifierR))
                                 .Add(new(NPC, "...", Color.Red, Color.DarkRed, voice, .04f, .1f, 2, true, null, Bubble, modifier: modifier))
                                 .Add(new(NPC, s9, Color.Red, Color.DarkRed, voice, .04f, 2f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(Main.npc[ragnos], s10, Color.White, Color.Gray, Ragnos_Intro.voice, .03f, 2f, 0, false, null, RagnosBubble, modifier: modifierR))
                                 .Add(new(NPC, s11, Color.Red, Color.DarkRed, voice, .04f, .1f, 2, true, null, Bubble, modifier: modifier))
                                 .Add(new(NPC, s12, Color.Red, Color.DarkRed, voice, .04f, 2f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(NPC, s13, Color.Red, Color.DarkRed, voice, .04f, 2f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(NPC, s14, Color.Red, Color.DarkRed, voice, .04f, 2f, 0, false, null, Bubble, modifier: modifier))
                                 .Add(new(NPC, s15, Color.Red, Color.DarkRed, voice, .04f, 2f, .8f, true, null, Bubble, modifier: modifier, endID: 1));
                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                            chain.OnEndTrigger += Chain_OnEndTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                    }
                    if (AttackChoice == 1 && ragnos >= 0)
                    {
                        armRotBack.SlowRotation(NPC.DirectionTo(Main.npc[ragnos].Center).ToRotation() + (NPC.spriteDirection == 1 ? 0 : MathHelper.Pi), (float)Math.PI / 60f);
                    }
                    else if (AttackChoice == 2)
                    {
                        NPC.localAI[1]++;
                        if (NPC.localAI[1] <= 180)
                        {
                            CamPos.X = MathHelper.Lerp(OldCamPos.X, NPC.Center.X, EaseFunction.EaseQuadInOut.Ease(NPC.localAI[1] / 180f));
                            CamPos.Y = MathHelper.Lerp(OldCamPos.Y, NPC.Center.Y, EaseFunction.EaseQuadInOut.Ease(NPC.localAI[1] / 180f));
                        }
                        armRotBack.SlowRotation(0f, (float)Math.PI / 60f);
                    }

                    if (AITimer is > 120 and < 50000 && ragnos < 0)
                    {
                        VisualTimeSlow.SetFactor(1f - MathHelper.Clamp(NPC.localAI[2], 0, 1));
                        NPC.localAI[2] = MathHelper.Lerp(NPC.localAI[2], 0, 0.05f);
                        if (NPC.localAI[2] < 0.01f)
                            NPC.localAI[2] = 0;
                    }

                    if (AITimer > 50000)
                    {
                        if (!Main.dedServ)
                        {
                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal");
                            Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal")] = 1f;
                        }

                        if (RedeBossDowned.omega4Death < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeBossDowned.omega4Death = 1;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        NPC.localAI[1] = 0;
                        NPC.localAI[2] = 0;
                        NPC.dontTakeDamage = false;
                        wackyRotation = true;
                        Shoot(NPC.Center, ProjectileType<OS_Shield>(), 0, Vector2.Zero);
                        Teleport(false, Vector2.Zero);
                        armRotBack = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                        armRotFront = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                        TimerRand = 0;
                        AttackChoice = 0;
                        AIState = ActionState.GunAttacks;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case ActionState.GunAttacks:
                    NPC.LookAtEntity(attacker);

                    AfterimageOpacity = .2f + (NPC.velocity.Length() / 30f);
                    HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
                    SnapHeadToRotArea();

                    const int MAX_GUN_ATTACKS = 6 + 1;
                    if (AttackChoice == 0)
                    {
                        armRotFront = DefaultGunRot;
                        armRotBack = DefaultWackyRot;

                        if (AITimer++ >= 30)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            AttackChoice = Main.rand.Next(1, MAX_GUN_ATTACKS);
                            chance = Main.rand.NextFloat(0.5f, 1f);
                            NPC.netUpdate = true;
                        }
                    }
                    NPC.rotation = NPC.velocity.X * 0.01f;

                    switch (AttackChoice)
                    {
                        case -1:
                            if (RedeHelper.Chance(chance) && AITimer == 0)
                            {
                                TimerRand = 0;
                                AttackChoice = Main.rand.Next(1, MAX_GUN_ATTACKS);
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                armRotFront = DefaultGunRot;
                                HeadRotation = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                NPC.velocity *= 0.9f;

                                switch (AITimer)
                                {
                                    default:
                                        bool closeRangeClass = player.HeldItem.DamageType == DamageClass.Melee;
                                        if (player.HeldItem.TryGetGlobalItem(out RedeItem item))
                                            closeRangeClass |= item.RitDagger;

                                        int max = phase > 0 ? 4 : 2;
                                        AITimer = Main.rand.Next(1, max + 1);
                                        //if (closeRangeClass && Main.rand.NextBool(3))
                                        //    AITimer = 2;

                                        NPC.netUpdate = true;
                                        break;
                                    case 1:
                                        if (armBAniType is ARM_PISTOL)
                                            SwapBackArmAnimation(ARM_PISTOL_END);
                                        if (armFAniType is ARM_RIFLE)
                                            SwapFrontArmAnimation(ARM_RIFLE_END);
                                        else if (armFAniType is ARM_PISTOL)
                                            SwapFrontArmAnimation(ARM_PISTOL_END);

                                        if (armFAniType is ARM_IDLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.SpecialAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 2:
                                        if (armBAniType is ARM_PISTOL)
                                            SwapBackArmAnimation(ARM_PISTOL_END);
                                        if (armFAniType is ARM_RIFLE)
                                            SwapFrontArmAnimation(ARM_RIFLE_END);
                                        else if (armFAniType is ARM_PISTOL)
                                            SwapFrontArmAnimation(ARM_PISTOL_END);

                                        if (armFAniType is ARM_IDLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.PhysicalAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 3:
                                        if (armBAniType is ARM_PISTOL)
                                            SwapBackArmAnimation(ARM_PISTOL_END);
                                        if (armFAniType is ARM_RIFLE)
                                            SwapFrontArmAnimation(ARM_RIFLE_END);
                                        else if (armFAniType is ARM_PISTOL)
                                            SwapFrontArmAnimation(ARM_PISTOL_END);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_RAILGUN);

                                        if (armFAniType is ARM_RAILGUN && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.BigGunAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 4:
                                        if (armBAniType is ARM_PISTOL)
                                            SwapBackArmAnimation(ARM_PISTOL_END);
                                        if (armFAniType is ARM_RIFLE)
                                            SwapFrontArmAnimation(ARM_RIFLE_END);
                                        else if (armFAniType is ARM_PISTOL)
                                            SwapFrontArmAnimation(ARM_PISTOL_END);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_BLADE);
                                        if (armBAniType is ARM_IDLE)
                                            SwapBackArmAnimation(ARM_BLADE);

                                        if (armFAniType is ARM_BLADE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.BladeAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                }
                            }
                            break;

                        case 1:
                            DoBarrageShot();
                            break;

                        case 2:
                            DoBulletSpray();
                            break;

                        case 3:
                            DoRapidfireRebound(MAX_GUN_ATTACKS);
                            break;

                        case 4:
                            DoBarrageShotII(MAX_GUN_ATTACKS);
                            break;

                        case 5:
                            DoTeleportSpam();
                            break;

                        case 6:
                            DoBlinkDash();
                            break;
                    }
                    break;

                case ActionState.SpecialAttacks:
                    if (!(AttackChoice == 9 && AITimer >= 120) && !(AttackChoice == 10 && TimerRand >= 2))
                        NPC.LookAtEntity(attacker);

                    AfterimageOpacity = .2f + (NPC.velocity.Length() / 30f);
                    HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
                    SnapHeadToRotArea();

                    const int MAX_SPECIAL_ATTACKS = 12 + 1;
                    if (AttackChoice == 0)
                    {
                        armRotFront = DefaultWackyRot;
                        armRotBack = DefaultWackyRot;

                        if (AITimer++ >= 30)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            if (phase >= 2 && !doneEsplodes)
                                AttackChoice = 12;
                            else
                                AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                            chance = Main.rand.NextFloat(0.8f, 1f);
                            NPC.netUpdate = true;
                        }
                    }
                    NPC.rotation = NPC.velocity.X * 0.01f;

                    switch (AttackChoice)
                    {
                        case -1:
                            if (RedeHelper.Chance(chance) && AITimer == 0)
                            {
                                TimerRand = 0;
                                AttackChoice = Main.rand.Next(1, MAX_SPECIAL_ATTACKS);
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                armRotFront = DefaultGunRot;
                                HeadRotation = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                NPC.velocity *= 0.9f;

                                switch (AITimer)
                                {
                                    default:
                                        if (armFAniType == ARM_CROSSARMS)
                                            SwapFrontArmAnimation(ARM_IDLE);

                                        bool closeRangeClass = player.HeldItem.DamageType == DamageClass.Melee;
                                        if (player.HeldItem.TryGetGlobalItem(out RedeItem item))
                                            closeRangeClass |= item.RitDagger;

                                        int max = phase > 0 ? 4 : 2;
                                        AITimer = Main.rand.Next(1, max + 1);
                                        //if (closeRangeClass && Main.rand.NextBool(3))
                                        //    AITimer = 1;

                                        NPC.netUpdate = true;
                                        break;
                                    case 1:
                                        if (armFAniType is ARM_SHIELD)
                                            SwapFrontArmAnimation(ARM_SHIELD_END, true);
                                        if (armFAniType is ARM_RIFLE)
                                            SwapFrontArmAnimation(ARM_RIFLE_END, true);
                                        else if (armFAniType is ARM_PISTOL)
                                            SwapFrontArmAnimation(ARM_PISTOL_END, true);
                                        if (armFAniType is ARM_BLADE)
                                            SwapFrontArmAnimation(ARM_BLADE_END, true);

                                        if (armFAniType is ARM_IDLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.PhysicalAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 2:
                                        armRotBack = DefaultGunRot;
                                        armRotFront = DefaultGunRot;

                                        if (armFAniType is ARM_SHIELD)
                                            SwapFrontArmAnimation(ARM_SHIELD_END, true);

                                        if (armFAniType is ARM_PISTOL)
                                            SwapFrontArmAnimation(ARM_PISTOL_END, true);

                                        if (armFAniType is ARM_BLADE)
                                            SwapFrontArmAnimation(ARM_BLADE_END, true);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_RIFLE);

                                        if (armFAniType is ARM_RIFLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.GunAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 3:
                                        armRotBack = DefaultGunRot;
                                        armRotFront = DefaultGunRot;

                                        if (armFAniType is ARM_SHIELD)
                                            SwapFrontArmAnimation(ARM_SHIELD_END, true);

                                        if (armFAniType is ARM_PISTOL)
                                            SwapFrontArmAnimation(ARM_PISTOL_END, true);

                                        if (armFAniType is ARM_BLADE)
                                            SwapFrontArmAnimation(ARM_BLADE_END, true);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_RAILGUN);

                                        if (armFAniType is ARM_RAILGUN && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.BigGunAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 4:
                                        if (armFAniType is ARM_SHIELD)
                                            SwapFrontArmAnimation(ARM_SHIELD_END, true);

                                        if (armFAniType is ARM_PISTOL)
                                            SwapFrontArmAnimation(ARM_PISTOL_END, true);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_BLADE);
                                        if (armBAniType is ARM_IDLE)
                                            SwapBackArmAnimation(ARM_BLADE);

                                        if (armFAniType is ARM_BLADE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.BladeAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                }
                            }
                            break;

                        case 1:
                            DoRocketFist();
                            break;

                        case 2:
                            DoRocketFistWithPistol();
                            break;

                        case 3:
                            DoDualPistols();
                            break;

                        case 4:
                            DoPistolAndDeflector(MAX_SPECIAL_ATTACKS);
                            break;

                        case 5:
                            DoShrugItOff(MAX_SPECIAL_ATTACKS);
                            break;

                        case 6:
                            DoMissileDrones(MAX_SPECIAL_ATTACKS);
                            break;

                        case 7:
                            DoEnergyMagnet(MAX_SPECIAL_ATTACKS);
                            break;

                        case 8:
                            DoMissileBarrage(MAX_SPECIAL_ATTACKS);
                            break;

                        case 9:
                            DoBeamCell(MAX_SPECIAL_ATTACKS);
                            break;

                        case 10:
                            DoMissileFlyby(MAX_SPECIAL_ATTACKS);
                            break;

                        case 11:
                            DoXBombs(MAX_SPECIAL_ATTACKS);
                            break;

                        case 12:
                            DoEsplodes(MAX_SPECIAL_ATTACKS);
                            break;
                    }
                    break;

                case ActionState.PhysicalAttacks:
                    if (!(AttackChoice == 2 && TimerRand == 2 && AITimer >= 120) && !(AttackChoice == 1 && AITimer >= 100 && AITimer < 200) && !(AttackChoice == 3) && !(AttackChoice == 4 && TimerRand >= 2) && !(AttackChoice == 5))
                        NPC.LookAtEntity(attacker);

                    AfterimageOpacity = .2f + (NPC.velocity.Length() / 30f);
                    HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
                    SnapHeadToRotArea();

                    const int MAX_PHYSICAL_ATTACKS = 5 + 1;
                    if (AttackChoice == 0)
                    {
                        armRotFront = DefaultWackyRot;
                        armRotBack = DefaultWackyRot;

                        if (AITimer++ >= 30)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            AttackChoice = Main.rand.Next(1, MAX_PHYSICAL_ATTACKS);
                            chance = Main.rand.NextFloat(0.5f, 1f);
                            NPC.netUpdate = true;
                        }
                    }

                    switch (AttackChoice)
                    {
                        case -1:
                            if (RedeHelper.Chance(chance) && AITimer == 0)
                            {
                                TimerRand = 0;
                                AttackChoice = Main.rand.Next(1, MAX_PHYSICAL_ATTACKS);
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                armRotFront = DefaultGunRot;
                                HeadRotation = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                NPC.velocity *= 0.9f;

                                switch (AITimer)
                                {
                                    default:
                                        if (armFAniType == ARM_CROSSARMS)
                                            SwapFrontArmAnimation(ARM_IDLE);

                                        int max = phase > 0 ? 4 : 2;
                                        AITimer = Main.rand.Next(1, max + 1);

                                        NPC.netUpdate = true;
                                        break;
                                    case 1:
                                        if (armFAniType != ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_IDLE);
                                        if (armBAniType != ARM_IDLE)
                                            SwapBackArmAnimation(ARM_IDLE);

                                        if (armFAniType is ARM_IDLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.SpecialAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 2:
                                        armRotBack = DefaultGunRot;
                                        armRotFront = DefaultGunRot;

                                        if (armFAniType != ARM_RIFLE)
                                            SwapFrontArmAnimation(ARM_RIFLE);

                                        if (armFAniType is ARM_RIFLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.GunAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 3:
                                        armRotBack = DefaultGunRot;
                                        armRotFront = DefaultGunRot;

                                        if (armFAniType != ARM_RAILGUN)
                                            SwapFrontArmAnimation(ARM_RAILGUN);

                                        if (armFAniType is ARM_RAILGUN && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.BigGunAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 4:
                                        if (armFAniType != ARM_BLADE)
                                            SwapFrontArmAnimation(ARM_BLADE);
                                        if (armBAniType != ARM_BLADE)
                                            SwapBackArmAnimation(ARM_BLADE);

                                        if (armFAniType is ARM_BLADE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.BladeAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                }
                            }
                            break;

                        case 1:
                            DoGuillotineWheelKick();
                            break;

                        case 2:
                            DoIronPummel();
                            break;

                        case 3:
                            DoThunderboltKnee();
                            break;

                        case 4:
                            DoHyperspearDropkick();
                            break;

                        case 5:
                            DoSlideGrab(MAX_PHYSICAL_ATTACKS);
                            break;
                    }
                    break;

                case ActionState.BigGunAttacks:
                    if (!(AttackChoice == 1 && AITimer >= 90) && !(AttackChoice == 3 && AITimer >= 90) && !(AttackChoice == 4 && AITimer >= 20) && AttackChoice != 5 && (AttackChoice != 6))
                        NPC.LookAtEntity(attacker);

                    AfterimageOpacity = .2f + (NPC.velocity.Length() / 30f);
                    HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
                    SnapHeadToRotArea();

                    const int MAX_BIG_GUN_ATTACKS = 7 + 1;
                    if (AttackChoice == 0)
                    {
                        armRotFront = DefaultGunRot;
                        if (AITimer++ >= 30)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            if (phase >= 2 && !doneSustainedBeam)
                                AttackChoice = 6;
                            else if (phase >= 2 && !doneBallLightningBomb)
                                AttackChoice = 7;
                            else
                                AttackChoice = Main.rand.Next(1, MAX_BIG_GUN_ATTACKS);
                            chance = Main.rand.NextFloat(0.8f, 1f);
                            NPC.netUpdate = true;
                        }
                    }
                    if (AttackChoice != 6)
                        NPC.rotation = NPC.velocity.X * 0.01f;

                    switch (AttackChoice)
                    {
                        case -1:
                            if (RedeHelper.Chance(chance) && AITimer == 0)
                            {
                                TimerRand = 0;
                                AttackChoice = Main.rand.Next(1, MAX_BIG_GUN_ATTACKS);
                                SnapGunToFiringArea();
                                HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
                                SnapHeadToRotArea();
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                armRotFront = DefaultGunRot;
                                HeadRotation = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                NPC.velocity *= 0.9f;

                                switch (AITimer)
                                {
                                    default:
                                        bool closeRangeClass = player.HeldItem.DamageType == DamageClass.Melee;
                                        if (player.HeldItem.TryGetGlobalItem(out RedeItem item))
                                            closeRangeClass |= item.RitDagger;

                                        AITimer = Main.rand.Next(1, 5);
                                        //if (closeRangeClass && Main.rand.NextBool(3))
                                        //    AITimer = 2;

                                        NPC.netUpdate = true;
                                        break;
                                    case 1: // Gun
                                        if (armFAniType is ARM_RAILGUN)
                                            SwapFrontArmAnimation(ARM_RAILGUN_END);
                                        if (armFAniType is ARM_RAILGUN_SHOOT)
                                            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_RIFLE);

                                        if (armFAniType is ARM_RIFLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.GunAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 2: // Special
                                        if (armFAniType is ARM_RAILGUN)
                                            SwapFrontArmAnimation(ARM_RAILGUN_END);
                                        if (armFAniType is ARM_RAILGUN_SHOOT)
                                            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END);

                                        if (armFAniType is ARM_IDLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.SpecialAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 3: // Physical
                                        if (armFAniType is ARM_RAILGUN)
                                            SwapFrontArmAnimation(ARM_RAILGUN_END);
                                        if (armFAniType is ARM_RAILGUN_SHOOT)
                                            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END);

                                        if (armFAniType is ARM_IDLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.PhysicalAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 4: // Blade
                                        if (armFAniType is ARM_RAILGUN)
                                            SwapFrontArmAnimation(ARM_RAILGUN_END);
                                        if (armFAniType is ARM_RAILGUN_SHOOT)
                                            SwapFrontArmAnimation(ARM_RAILGUN_SHOOT_END);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_BLADE);
                                        if (armBAniType is ARM_IDLE)
                                            SwapBackArmAnimation(ARM_BLADE);

                                        if (armFAniType is ARM_BLADE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.BladeAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                }
                            }
                            break;

                        case 1:
                            DoLaserSpreadfire(MAX_BIG_GUN_ATTACKS);
                            break;

                        case 2:
                            DoRailShot();
                            break;

                        case 3:
                            DoDecimationBeam(MAX_BIG_GUN_ATTACKS);
                            break;

                        case 4:
                            DoChainCurrents(MAX_BIG_GUN_ATTACKS);
                            break;

                        case 5:
                            DoBallLightning(MAX_BIG_GUN_ATTACKS);
                            break;

                        case 6:
                            DoSustainedBeam(MAX_BIG_GUN_ATTACKS);
                            break;

                        case 7:
                            DoBallLightningBomb(MAX_BIG_GUN_ATTACKS);
                            break;
                    }
                    break;

                case ActionState.BladeAttacks:
                    if (!(AttackChoice == 1 && TimerRand >= 2) && !(AttackChoice == 4))
                        NPC.LookAtEntity(attacker);

                    AfterimageOpacity = .2f + (NPC.velocity.Length() / 30f);
                    HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
                    SnapHeadToRotArea();

                    const int MAX_BLADE_ATTACKS = 4 + 1;
                    if (AttackChoice == 0)
                    {
                        armRotFront = DefaultWackyRot;
                        armRotBack = DefaultWackyRot;

                        if (AITimer++ >= 30)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            AttackChoice = Main.rand.Next(1, MAX_BLADE_ATTACKS);
                            chance = Main.rand.NextFloat(0.8f, 1f);
                            NPC.netUpdate = true;
                        }
                    }
                    if (AttackChoice <= 0)
                        NPC.rotation = NPC.velocity.X * 0.01f;

                    switch (AttackChoice)
                    {
                        case -1:
                            if (RedeHelper.Chance(chance) && AITimer == 0)
                            {
                                TimerRand = 0;
                                AttackChoice = Main.rand.Next(1, MAX_BLADE_ATTACKS);
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                armRotFront = DefaultGunRot;
                                HeadRotation = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                NPC.velocity *= 0.9f;

                                switch (AITimer)
                                {
                                    default:
                                        //bool closeRangeClass = player.HeldItem.DamageType == DamageClass.Melee;
                                        //if (player.HeldItem.TryGetGlobalItem(out RedeItem item))
                                        //    closeRangeClass |= item.RitDagger;

                                        AITimer = Main.rand.Next(1, 5);
                                        //if (closeRangeClass && Main.rand.NextBool(3))
                                        //    AITimer = 2;

                                        NPC.netUpdate = true;
                                        break;
                                    case 1: // Gun
                                        if (armFAniType is ARM_BLADE or ARM_BLADE_SLASH)
                                            SwapFrontArmAnimation(ARM_BLADE_END);
                                        if (armBAniType is ARM_BLADE or ARM_BLADE_SLASH)
                                            SwapBackArmAnimation(ARM_BLADE_END);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_RIFLE);

                                        if (armFAniType is ARM_RIFLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.GunAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 2: // Special
                                        if (armFAniType is ARM_BLADE or ARM_BLADE_SLASH)
                                            SwapFrontArmAnimation(ARM_BLADE_END);
                                        if (armBAniType is ARM_BLADE or ARM_BLADE_SLASH)
                                            SwapBackArmAnimation(ARM_BLADE_END);

                                        if (armFAniType is ARM_IDLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.SpecialAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 3: // Physical
                                        if (armFAniType is ARM_BLADE or ARM_BLADE_SLASH)
                                            SwapFrontArmAnimation(ARM_BLADE_END);
                                        if (armBAniType is ARM_BLADE or ARM_BLADE_SLASH)
                                            SwapBackArmAnimation(ARM_BLADE_END);

                                        if (armFAniType is ARM_IDLE && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.PhysicalAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 4: // Big Gun
                                        if (armFAniType is ARM_BLADE or ARM_BLADE_SLASH)
                                            SwapFrontArmAnimation(ARM_BLADE_END);
                                        if (armBAniType is ARM_BLADE or ARM_BLADE_SLASH)
                                            SwapBackArmAnimation(ARM_BLADE_END);

                                        if (armFAniType is ARM_IDLE)
                                            SwapFrontArmAnimation(ARM_RAILGUN);

                                        if (armFAniType is ARM_RAILGUN && NPC.velocity.Length() < 1f)
                                        {
                                            AITimer = 0;
                                            AIState = ActionState.BigGunAttacks;
                                            AttackChoice = 0;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                }
                            }
                            break;

                        case 1:
                            DoSlashDash();
                            break;

                        case 2:
                            DoBuzzsaw(MAX_BLADE_ATTACKS);
                            break;

                        case 3:
                            DoBuzzsawBlinkDash(MAX_BLADE_ATTACKS);
                            break;

                        case 4:
                            DoHyperCleaver(MAX_BLADE_ATTACKS);
                            break;

                        case 5:
                            DoCleaverOnslaught();
                            break;
                    }
                    break;

                // Phase Transitions
                case ActionState.Phase2Transition:
                    NPC.velocity *= 0.9f;

                    if (AITimer < 5000)
                        ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Low, 2400, 4800, 2400);

                    armRotBack = DefaultWackyRot;
                    armRotFront = DefaultWackyRot;
                    HeadRotation = DefaultWackyRot;

                    switch (TimerRand)
                    {
                        default:
                            if (AITimer < 120)
                            {
                                RedeSystem.Silence = true;
                            }
                            else
                            {
                                if (!Main.dedServ)
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2");
                            }

                            if (AITimer++ == 0)
                            {
                                BodyRotation = 0;
                                HeadRotation = 0;

                                SoundEngine.PlaySound(CustomSounds.StaticFlare, NPC.position);
                            }
                            if (AITimer < 140 && Main.rand.NextBool(10))
                            {
                                NPC.velocity += RedeHelper.Spread(3);
                                SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                                RedeDraw.SpawnExplosion(new Vector2(NPC.position.X + Main.rand.Next(NPC.width), NPC.position.Y + Main.rand.Next(NPC.height)), Color.OrangeRed, scale: .8f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
                                player.ApplyDamageToNPC(NPC, 100, 0, 1);
                            }
                            if (AITimer >= 180)
                            {
                                NPC.velocity += RedeHelper.Spread(7);
                                SoundEngine.PlaySound(SoundID.Shatter, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                                SoundEngine.PlaySound(SoundID.Tink, NPC.position);
                                RedeDraw.SpawnExplosion(NPC.Center - new Vector2(0, 34), Color.OrangeRed, scale: .5f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
                                if (Main.netMode != NetmodeID.Server)
                                {
                                    for (int i = 0; i < 30; i++)
                                    {
                                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center - new Vector2(0, 34), RedeHelper.SpreadUp(20), Find<ModGore>("Redemption/OS_Gore_Glass1").Type);
                                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center - new Vector2(0, 34), RedeHelper.SpreadUp(20), Find<ModGore>("Redemption/OS_Gore_Glass2").Type);
                                    }
                                }
                                player.ApplyDamageToNPC(NPC, 100, 0, 1);

                                phase = 1;
                                AITimer = 0;
                                TimerRand = 1;

                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (RedeBossDowned.omega4Death >= 4)
                            {
                                if (AITimer++ > 60)
                                {
                                    if (CheckpointCheck(1) && Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        RedeBossDowned.omega4Checkpoint = 2;
                                        if (Main.netMode == NetmodeID.Server)
                                            NetMessage.SendData(MessageID.WorldData);
                                    }

                                    if (!Main.dedServ)
                                    {
                                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2");
                                        Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2")] = 1f;
                                    }

                                    if (armFAniType != ARM_BLADE)
                                        SwapFrontArmAnimation(ARM_BLADE);
                                    if (armBAniType != ARM_BLADE)
                                        SwapBackArmAnimation(ARM_BLADE);

                                    NPC.dontTakeDamage = false;
                                    wackyRotation = true;
                                    Teleport(false, Vector2.Zero);
                                    armRotBack = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                    armRotFront = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                    TimerRand = 0;
                                    AttackChoice = 0;
                                    NPC.localAI[0] = 0;
                                    NPC.localAI[1] = 0;
                                    AIState = ActionState.BladeAttacks;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                                break;
                            }
                            if (AITimer++ == 60)
                            {
                                SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(-1));
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase2Change.Girus0"), 260, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer == 60 + 260)
                            {
                                SwapFrontArmAnimation(ARM_CROSSARMS);
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase2Change.Girus1"), 300, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer == 60 + 260 + 250)
                            {
                                SwapFrontArmAnimation(ARM_SHRUG);
                                string line1 = Mod.GetLocalization("Cutscene.OS.Phase2Change.0").Value;
                                DialogueChain chain = new();
                                chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer > 5000)
                            {
                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2");
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2")] = 1f;
                                }

                                if (RedeBossDowned.omega4Death < 2 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeBossDowned.omega4Death = 2;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                if (armFAniType != ARM_BLADE)
                                    SwapFrontArmAnimation(ARM_BLADE);
                                if (armBAniType != ARM_BLADE)
                                    SwapBackArmAnimation(ARM_BLADE);

                                NPC.dontTakeDamage = false;
                                wackyRotation = true;
                                Teleport(false, Vector2.Zero);
                                armRotBack = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                armRotFront = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                TimerRand = 0;
                                AttackChoice = 0;
                                NPC.localAI[0] = 0;
                                NPC.localAI[1] = 0;
                                AIState = ActionState.BladeAttacks;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Phase3Transition:
                    NPC.velocity *= 0.9f;
                    armRotBack = DefaultWackyRot;
                    armRotFront = DefaultWackyRot;
                    HeadRotation = DefaultWackyRot;

                    if (RedeBossDowned.omega4Death >= 4)
                    {
                        if (CheckpointCheck(2) && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeBossDowned.omega4Checkpoint = 3;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        if (!Main.dedServ)
                        {
                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3B");
                            Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3B")] = 1f;
                        }

                        NPC.velocity *= 0;

                        SoundEngine.PlaySound(CustomSounds.CriticalBug, NPC.position);
                        RedeDraw.SpawnExplosion(NPC.Center - new Vector2(0, 24), Color.Red, scale: .8f, tex: "Redemption/Textures/BigFlare", rot: 0);

                        phase = 2;

                        NPC.life = (int)(NPC.lifeMax * 0.6f);
                        NPC.dontTakeDamage = false;
                        wackyRotation = true;
                        Teleport(false, Vector2.Zero);
                        armRotBack = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                        armRotFront = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                        TimerRand = 0;
                        AttackChoice = 0;
                        NPC.localAI[0] = 0;
                        NPC.localAI[1] = 0;
                        AIState = ActionState.GunAttacks;
                        AITimer = 0;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (TimerRand < 4)
                        ScreenPlayer.CutsceneLock(player, RedeHelper.CenterPoint(NPC.Center, player.Center), ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);
                    else
                    {
                        if (TimerRand == 4)
                        {
                            if (AITimer <= 240)
                            {
                                float camPosX = MathHelper.Lerp(RedeHelper.CenterPoint(NPC.Center, player.Center).X, NPC.Center.X, EaseFunction.EaseCubicInOut.Ease(AITimer / 240f));
                                float camPosY = MathHelper.Lerp(RedeHelper.CenterPoint(NPC.Center, player.Center).Y, NPC.Center.Y, EaseFunction.EaseCubicInOut.Ease(AITimer / 240f));
                                ScreenPlayer.CutsceneLock(player, new Vector2(camPosX, camPosY), ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);
                            }
                            else
                                ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);
                        }
                        else
                            ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);
                    }

                    NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 10;

                    if (armFAniType == ARM_TRAP)
                    {
                        NPC.LookAtEntity(player);

                        Vector2 Pos = new(NPC.Center.X + (240 * NPC.spriteDirection), NPC.Center.Y - 100);
                        player.channel = false;
                        player.position = Pos + new Vector2(0, -(float)Math.Sin(NPC.localAI[0]++ / 20) * 3);
                        player.direction = -NPC.direction;
                        player.AddBuff(BuffType<StunnedDebuff>(), 10);
                        if (player.statLife < 1)
                            player.statLife = 1;

                        int steps = (int)NPC.Distance(player.Center) / 8;
                        for (int i = 0; i < steps; i++)
                        {
                            RedeParticleManager.CreateAdditiveGlowParticle(Vector2.Lerp(NPC.Center + new Vector2(18 * NPC.spriteDirection, -14), player.Center + new Vector2(0, 0), (float)i / steps), player.DirectionFrom(NPC.Center) * Main.rand.NextFloat(1, 2), new Vector2(Main.rand.NextFloat(.3f, .5f), Main.rand.NextFloat(.1f, .2f)) * 1.5f, new Color(0, 228, 160) * .4f, 10);
                        }
                        RedeParticleManager.CreateAdditiveGlowParticle(player.Center + new Vector2(Main.rand.Next(-10, 11), 0), Vector2.Zero, new Vector2(Main.rand.NextFloat(.4f, .7f), Main.rand.NextFloat(.05f, .1f)), new Color(0, 228, 160), 15);
                    }

                    float vignetteShrink = 0;
                    switch (TimerRand)
                    {
                        default:
                            RedeSystem.Silence = true;

                            HeadRotation = (-0.2f * NPC.spriteDirection) + DefaultWackyRot;

                            if (AITimer <= 80)
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCubicInOut.Ease(AITimer / 80f));
                            else
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCubicInOut.Ease(1));

                            if (AITimer++ == 80)
                            {
                                string line1 = Mod.GetLocalization("Cutscene.OS.Phase3Change.0").Value;
                                if (RedeBossDowned.downedSlayer)
                                    line1 += Mod.GetLocalization("Cutscene.OS.Phase3Change.0Ext").Value;

                                DialogueChain chain = new();
                                chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 1000)
                            {
                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (AITimer < 60)
                                RedeSystem.Silence = true;

                            HeadRotation = (-0.2f * NPC.spriteDirection) + DefaultWackyRot;
                            if (AITimer >= 180 + 240)
                                HeadRotation = (0.2f * NPC.spriteDirection) + DefaultWackyRot;

                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCubicInOut.Ease(1));

                            if (AITimer++ == 60)
                            {
                                if (!Main.dedServ)
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3");

                                SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(-1));
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue("...", 120, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer == 180)
                            {
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.1G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer == 180 + 240)
                            {
                                string line1 = Mod.GetLocalization("Cutscene.OS.Phase3Change.2").Value;
                                DialogueChain chain = new();
                                chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 1000)
                            {
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.3G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            HeadRotation = (-0.3f * NPC.spriteDirection) + DefaultWackyRot;

                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCubicInOut.Ease(1));

                            if (AITimer++ == 240)
                            {
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.4G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            int line5Time = 240 + 240;
                            if (AITimer == line5Time)
                            {
                                string line1 = Mod.GetLocalization("Cutscene.OS.Phase3Change.5").Value;
                                DialogueChain chain = new();
                                chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= line5Time)
                            {
                                BackArmFlipped = true;
                                if (AITimer <= line5Time + 10)
                                    armRotBack = MathHelper.Lerp(0, -1.7f, EaseFunction.EaseCubicOut.Ease((AITimer - line5Time) / 10f)) * NPC.spriteDirection + DefaultWackyRot;
                                else
                                    armRotBack = MathHelper.Lerp(0, -1.7f, EaseFunction.EaseCubicOut.Ease(1)) * NPC.spriteDirection + DefaultWackyRot;
                            }
                            if (AITimer >= 1000)
                            {
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.6G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            HeadRotation = (-0.3f * NPC.spriteDirection) + DefaultWackyRot;

                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCubicInOut.Ease(1));

                            if (AITimer++ == 240)
                            {
                                EmoteBubble.NewBubble(EmoteID.EmotionAnger, new(NPC), 240);

                                string line1 = Mod.GetLocalization("Cutscene.OS.Phase3Change.7").Value;
                                DialogueChain chain = new();
                                chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 240)
                                HeadRotation = (0.2f * NPC.spriteDirection) + DefaultWackyRot;

                            if (AITimer >= 1000)
                            {
                                //string line1 = Mod.GetLocalization("Cutscene.OS.Phase3Change.9").Value;
                                string line2 = Mod.GetLocalization("Cutscene.OS.Phase3Change.10").Value;
                                string line3 = Mod.GetLocalization("Cutscene.OS.Phase3Change.11").Value;
                                DialogueChain chain = new();
                                //chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 3f, 0f, false, null, Bubble, modifier: modifier))
                                chain.Add(new(NPC, line2, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 2))
                                     .Add(new(NPC, line3, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 4:
                            HeadRotation = (0f * NPC.spriteDirection) + DefaultWackyRot;

                            if (AITimer <= 240)
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1.4f, 1.6f, EaseFunction.EaseCubicInOut.Ease(AITimer / 240f));
                            else
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1.4f, 1.6f, EaseFunction.EaseCubicInOut.Ease(1));

                            if (AITimer++ >= 2000)
                            {
                                SwapBodyAnimation(TILT_BACKWARD);
                                NPC.velocity.Y -= 0.08f;
                                backFlareOpacity += 0.055f;
                                HeadRotation = (0.3f * NPC.spriteDirection) + DefaultWackyRot;

                                if (Main.rand.NextBool(4) || AITimer >= 2060)
                                {
                                    angle2 = MathHelper.PiOver2;
                                    RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-1400, 500), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(-Main.rand.Next(70, 121), angle2), 1.5f, Color.Red.WithAlpha(0) * .4f, .95f, 120, extension: 200);
                                    RedeParticleManager.CreateSpeedParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(-1400, 500), angle2) + RedeHelper.PolarVector(Main.rand.Next(-70, 71), angle2 + MathHelper.PiOver2), RedeHelper.PolarVector(-Main.rand.Next(70, 121), angle2), 1f, Color.IndianRed.WithAlpha(0) * .4f, .95f, 120, extension: 150);
                                }
                            }

                            if (AITimer >= 6000)
                            {
                                SwapBodyAnimation(IDLE);
                                SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(-0.8f));

                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.12G"), 180, 1, 0.6f, "Girus:", 2, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }

                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 5:
                            HeadRotation = (-0.3f * NPC.spriteDirection) + DefaultWackyRot;

                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.6f, EaseFunction.EaseCubicInOut.Ease(1));

                            if (AITimer++ == 180)
                            {
                                string line1 = Mod.GetLocalization("Cutscene.OS.Phase3Change.13").Value;
                                DialogueChain chain = new();
                                chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 1000)
                            {
                                Main.rainTime = 3600;
                                Main.raining = true;
                                Main.maxRaining = 0.5f;
                                Main.windSpeedTarget = 1;

                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.14G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }

                                AITimer = 0;
                                TimerRand = 6;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 6:
                            HeadRotation = (0f * NPC.spriteDirection) + DefaultWackyRot;

                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.6f, EaseFunction.EaseCubicInOut.Ease(1));

                            if (AITimer++ == 200)
                            {
                                SoundEngine.PlaySound(CustomSounds.PermanentDeletion.WithPitchOffset(-1f), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(-.8f), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.StaticFlare.WithPitchOffset(-.8f), NPC.position);

                                ArmsFrame[0] = 0;
                                ArmsFrame[1] = 0;
                                HeadFrame = 0;
                                BodyFrame = 0;
                                SwapBackArmAnimation(ARM_IDLE);
                                SwapFrontArmAnimation(ARM_IDLE);
                                SwapBodyAnimation(P3_INTRO_EXPLODE);
                            }
                            if (AITimer >= 200)
                            {
                                if (HeadFrame == 2)
                                {
                                    NPC.frameCounter = 0;
                                }
                                shakeIntensity = (AITimer - 200) / 300f;
                                shieldOpacity -= 0.11f;
                            }

                            if (AITimer == 280)
                            {
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.15G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer == 280 + 240)
                            {
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.16G"), 240, 1, 0.6f, "Girus:", 0, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer >= 280 + 240 + 50)
                            {
                                SoundEngine.PlaySound(CustomSounds.CriticalBug.WithPitchOffset(-0.8f));
                                AITimer = 0;
                                TimerRand = 7;
                                NPC.netUpdate = true;
                            }
                            break;

                        case 7:
                            HeadRotation = (0f * NPC.spriteDirection) + DefaultWackyRot;
                            shieldOpacity -= 0.11f;
                            if (AITimer <= 120)
                            {
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.6f, EaseFunction.EaseCubicInOut.Ease(1));
                            }
                            else
                            {
                                vignetteShrink = (AITimer - 120) * 2;
                                if (AITimer <= 340)
                                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1.6f, 2f, EaseFunction.EaseCubicInOut.Ease((AITimer - 120) / 220f));
                                else
                                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1.6f, 2f, EaseFunction.EaseCubicInOut.Ease(1));
                            }

                            if (AITimer++ == 60)
                            {
                                SoundEngine.PlaySound(CustomSounds.PermanentDeletion.WithPitchOffset(-0.5f), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(-1), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.StaticFlare.WithPitchOffset(-1), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.GigaLaserCharge.WithPitchOffset(-1f), NPC.position);

                                /*ArmsFrame[0] = 0;
                                ArmsFrame[1] = 0;
                                HeadFrame = 0;
                                BodyFrame = 0;
                                SwapBackArmAnimation(ARM_IDLE);
                                SwapFrontArmAnimation(ARM_IDLE);
                                SwapBodyAnimation(P3_INTRO_EXPLODE);*/
                            }

                            if (HeadFrame == 2 && AITimer <= 200)
                            {
                                NPC.frameCounter = 0;
                            }

                            if (AITimer >= 200)
                            {
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = Math.Max((AITimer - 200) / 60f, Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity);
                            }
                            if (AITimer == 200)
                            {
                                SoundEngine.PlaySound(CustomSounds.CriticalBug.WithPitchOffset(-1), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(1), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.StaticFlare.WithPitchOffset(1), NPC.position);
                            }
                            if (AITimer == 340 - 20)
                                NPC.Shoot(NPC.Center, ProjectileType<ShockwaveBoom>(), 0, Vector2.Zero);

                            if (AITimer == 340)
                            {
                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3")] = 0f;
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence")] = 1f;
                                }

                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 80;

                                FadeEffect.StartFadeIn(0.092, true, false, Color.Red);

                                if (Main.netMode != NetmodeID.Server)
                                {
                                    for (int i = 0; i < 60; i++)
                                    {
                                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center - new Vector2(0, 34), RedeHelper.SpreadUp(20), Find<ModGore>("Redemption/OS_Gore_Glass1").Type);
                                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center - new Vector2(0, 34), RedeHelper.SpreadUp(20), Find<ModGore>("Redemption/OS_Gore_Glass2").Type);
                                    }
                                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center - new Vector2(0, 34), new Vector2(2, -20), Find<ModGore>("Redemption/OS_Gore_Helmet").Type);

                                    for (int g = 0; g < 40; g++)
                                    {
                                        int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center - new Vector2(0, 34), default, Main.rand.Next(61, 64));
                                        Main.gore[goreIndex].scale = 1.5f;
                                        Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                                    }
                                    for (int g = 0; g < 30; g++)
                                    {
                                        int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center - new Vector2(0, 34), default, Main.rand.Next(61, 64));
                                        Main.gore[goreIndex].scale = 1.5f;
                                        Main.gore[goreIndex].velocity.X *= .1f;
                                        Main.gore[goreIndex].velocity.Y -= 2;
                                        Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                                    }
                                }

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - new Vector2(0, 34), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 80f, 1200f);

                                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = Color.IndianRed;
                                }
                                RedeDraw.SpawnFancyExplosion(NPC.Center - new Vector2(0, 34), Color.OrangeRed * .5f, 6, 1f, 40, 5, 50, .1f, RedeHelper.RandomRotation());
                                RedeDraw.SpawnFancyExplosion(NPC.Center - new Vector2(0, 34), Color.White * .5f, 6, .3f, 40, 5, 50, .1f, RedeHelper.RandomRotation());

                                SoundEngine.PlaySound(CustomSounds.NukeExplosionFar.WithPitchOffset(-1).WithVolumeScale(2), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.HeavyExplosion1, NPC.position);
                                SoundEngine.PlaySound(CustomSounds.MissileExplosion, NPC.position);

                                Main.NewLightning();
                            }

                            shakeIntensity = 0.5f + (AITimer / 180f);
                            backFlareOpacity = AITimer / 180f;

                            if (AITimer >= 340)
                            {
                                backFlareOpacity = 0;
                                shakeIntensity = 0;

                                phase = 2;
                                NPC.frameCounter = 0;
                                SwapBodyAnimation(P3_INTRO, true);

                                AITimer = 0;
                                TimerRand = 8;
                                NPC.netUpdate = true;
                            }
                            break;

                        case 8 or 9:
                            shieldOpacity -= 0.11f;

                            int girusLineTime = 920 + 240 + 120 + 180 + 128 + (20 * 8);

                            if (AITimer++ <= 30)
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(2f, 1.6f, EaseFunction.EaseCubicOut.Ease(AITimer / 30f));
                            else
                            {
                                if (AITimer <= 920)
                                    player.RedemptionScreen().customZoom = MathHelper.Lerp(2f, 1.6f, EaseFunction.EaseCubicOut.Ease(1));
                                else
                                {
                                    if (AITimer > girusLineTime)
                                    {
                                        vignetteShrink = -800;
                                        if (AITimer <= girusLineTime + 20)
                                        {
                                            Vector2 camPos = Vector2.Lerp(NPC.Center - new Vector2(0, 30), NPC.Center, EaseFunction.EaseCubicOut.Ease((AITimer - girusLineTime) / 20f));
                                            ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                                            player.RedemptionScreen().customZoom = MathHelper.Lerp(3f, 1f, EaseFunction.EaseCubicOut.Ease((AITimer - girusLineTime) / 20f));
                                        }
                                        else
                                        {
                                            ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                                            player.RedemptionScreen().customZoom = MathHelper.Lerp(3f, 1f, EaseFunction.EaseCubicOut.Ease(1));
                                        }
                                    }
                                    else
                                    {
                                        vignetteShrink = (AITimer - 920) * 2;
                                        vignetteShrink = MathHelper.Min(vignetteShrink, 400);

                                        if (AITimer <= 1040)
                                        {
                                            Vector2 camPos = Vector2.Lerp(NPC.Center, NPC.Center - new Vector2(0, 30), EaseFunction.EaseCubicInOut.Ease((AITimer - 920) / 120f));
                                            ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1.6f, 3f, EaseFunction.EaseCubicInOut.Ease((AITimer - 920) / 120f));
                                        }
                                        else
                                        {
                                            ScreenPlayer.CutsceneLock(player, NPC.Center - new Vector2(0, 30), ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                                            player.RedemptionScreen().customZoom = MathHelper.Lerp(1.6f, 3f, EaseFunction.EaseCubicInOut.Ease(1));
                                        }
                                    }
                                }
                            }

                            if (TimerRand == 8 && AITimer == 300)
                                Main.NewLightning();

                            if (AITimer == 500)
                            {
                                SoundEngine.PlaySound(CustomSounds.SystemError);
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.17G"), 180, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer == 680)
                            {
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.18G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer == 920)
                            {
                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.19G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }

                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 100, (int)NPC.Center.Y - 800, NPCType<OS_Radian>(), NPC.whoAmI);
                            }

                            if (AITimer < 920 + 240 + 120)
                            {
                                // Dust Sparks
                                if (Main.rand.NextBool(4))
                                {
                                    Dust d = Dust.NewDustPerfect(NPC.Center - new Vector2(0, 22), DustID.MartianSaucerSpark, new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-1, -4)), Scale: Main.rand.NextFloat(.4f, 1f));
                                    d.noGravity = true;
                                }
                            }
                            if (AITimer == 920 + 240 + 120)
                            {
                                armsShakeIntensity = 2;

                                if (!Main.dedServ)
                                {
                                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.OS.Phase3Change.20G"), 240, 1, 0.6f, "Girus:", 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }
                            if (AITimer == 920 + 240 + 120 + 40)
                            {
                                armsShakeIntensity = 0;
                            }
                            if (AITimer == 920 + 240 + 120 + 180 + 128)
                            {
                                BodyFrame = 11;
                                NPC.frameCounter = 0;
                                SwapBodyAnimation(P3_INTRO_END, true);
                            }
                            if (TimerRand != 9 && AITimer >= 920 + 240 + 120 + 180 + 128 + (6 * 8))
                            {
                                TimerRand = 9;
                                NPC.netUpdate = true;
                            }
                            if (AITimer == girusLineTime - 100)
                            {
                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3B");
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3B")] = 1f;
                                }
                            }
                            if (AITimer == girusLineTime)
                            {
                                Main.NewLightning();
                                FadeEffect.StartFadeIn(0.096, true, false, Color.IndianRed);
                                SoundEngine.PlaySound(CustomSounds.CriticalBug.WithPitchOffset(-0.8f));
                                SoundEngine.PlaySound(CustomSounds.HeavyMagic1.WithPitchOffset(-0.3f));
                                SoundEngine.PlaySound(SoundID.Zombie67, NPC.position);
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 50;

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - new Vector2(0, 34), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 120f, 800f);

                                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                    succModProj.effectColor = Color.Red;
                                }

                                FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.OS.Name2", "Mods.Redemption.TitleCard.OS.Modifier2", 120, false, Color.Red, Color.Red, Color.Red, Color.DarkRed, "???", "MaestroVGM");

                                string line1 = Mod.GetLocalization("Cutscene.OS.Phase3Change.21G").Value;
                                DialogueChain chain = new();
                                chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= girusLineTime)
                            {
                                SwapBodyAnimation(IDLE);
                                TimerRand = 10;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 10:
                            if (AITimer++ % 30 == 0 && AITimer < 80)
                            {
                                RedeParticleManager.CreatePulseParticle(NPC.Center - new Vector2(12 * NPC.spriteDirection, 64), Vector2.Zero, 0, new Vector2(5, .5f), Color.Cyan, 5, 1f, 40);
                            }
                            if (AITimer > 300)
                            {
                                if (RedeBossDowned.omega4Death < 3 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeBossDowned.omega4Death = 3;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                NPC.life = (int)(NPC.lifeMax * 0.6f);
                                NPC.dontTakeDamage = false;
                                wackyRotation = true;
                                Teleport(false, Vector2.Zero);
                                armRotBack = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                armRotFront = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
                                TimerRand = 0;
                                AttackChoice = 0;
                                NPC.localAI[0] = 0;
                                NPC.localAI[1] = 0;
                                AIState = ActionState.GunAttacks;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    if (!Main.dedServ && player.TryGetModPlayer(out VignettePlayer vignettePlayer))
                        vignettePlayer.SetVignette(0f, 600 - vignetteShrink, 1, Color.Black, NPC.Center);
                    break;

                case ActionState.Defeat:
                    Main.maxRaining = 0.75f;

                    shieldOpacity -= 0.11f;

                    NPC.ShowNameOnHover = false;

                    armRotBack = DefaultWackyRot;
                    armRotFront = DefaultWackyRot;
                    HeadRotation = DefaultWackyRot;
                    NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 10;

                    if (armFAniType == ARM_TRAP || TimerRand > 1.5f)
                    {
                        Vector2 Pos = new Vector2(NPC.Center.X + (240 * NPC.spriteDirection), NPC.Center.Y - 100) + new Vector2(0, -(float)Math.Sin(NPC.localAI[0]++ / 20) * 3);

                        if (TimerRand > 2.5f)
                        {
                            Pos.Y = NPC.Center.Y - 100;

                            for (int i = 0; i < 100; i++)
                            {
                                if (Collision.SolidTiles(Pos, player.width, player.height))
                                    break;

                                Pos.Y += 16;
                            }
                        }

                        player.channel = false;
                        player.position = Pos;
                        player.direction = -NPC.direction;
                        player.AddBuff(BuffType<StunnedDebuff>(), 10);
                        if (player.statLife < 1)
                            player.statLife = 1;

                        if (armFAniType == ARM_TRAP)
                        {
                            int steps = (int)NPC.Distance(player.Center) / 8;
                            for (int i = 0; i < steps; i++)
                            {
                                RedeParticleManager.CreateAdditiveGlowParticle(Vector2.Lerp(NPC.Center + new Vector2(18 * NPC.spriteDirection, -14), player.Center + new Vector2(0, 0), (float)i / steps), player.DirectionFrom(NPC.Center) * Main.rand.NextFloat(1, 2), new Vector2(Main.rand.NextFloat(.3f, .5f), Main.rand.NextFloat(.1f, .2f)) * 1.5f, new Color(0, 228, 160) * .4f, 10);
                            }

                            RedeParticleManager.CreateAdditiveGlowParticle(player.Center + new Vector2(Main.rand.Next(-10, 11), 0), Vector2.Zero, new Vector2(Main.rand.NextFloat(.4f, .7f), Main.rand.NextFloat(.05f, .1f)), new Color(0, 228, 160), 15);
                        }
                    }

                    switch (TimerRand)
                    {
                        default:
                            ScreenPlayer.CutsceneLock(player, RedeHelper.CenterPoint(NPC.Center, player.Center), ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                            HeadRotation = (NPC.Center - new Vector2(0, 34)).DirectionTo(TargetHead).ToRotation();
                            SnapHeadToRotArea();

                            if (AITimer++ == 0)
                            {
                                SoundEngine.PlaySound(CustomSounds.StaticFlare.WithPitchOffset(-0.3f), NPC.position);
                            }
                            if (AITimer >= 240)
                            {
                                ShootPos = new(player.Center.X - (240 * NPC.spriteDirection), player.Center.Y + 100);
                                NPC.Move(ShootPos, 5 + ((AITimer - 240) / 2f), 1);

                                if (NPC.DistanceSQ(ShootPos) <= 10 * 10)
                                {
                                    NPC.velocity *= 0;

                                    for (var i = 0; i < 100; i++)
                                    {
                                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-400, 401), 0), new Vector2(Main.rand.NextFloat(-60, 60), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Cyan, 60, Main.rand.NextFloat(.9f, 0.95f));
                                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-100, 100), Main.rand.NextFloat(-200, 100)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Cyan, 120, Main.rand.NextFloat(.9f, 0.95f));
                                    }

                                    if (SpawnPosition != default)
                                        Teleport(true, SpawnPosition);
                                    else
                                        Teleport(false, Vector2.Zero);

                                    bool clear = false;
                                    int attempts = 0;
                                    while (!clear && attempts++ < 200)
                                    {
                                        int groundY = BaseWorldGen.GetFirstTileFloor((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16, true, true);
                                        int groundY2 = BaseWorldGen.GetFirstTileFloor((int)player.Center.X / 16, (int)player.Center.Y / 16, true, true);
                                        float heightFromGround = MathHelper.Distance(groundY * 16, NPC.Center.Y);
                                        float heightFromGround2 = MathHelper.Distance(groundY2 * 16, player.Center.Y);
                                        if (heightFromGround > 70 * 16) //|| heightFromGround2 > 72 * 16)
                                        {
                                            NPC.position.Y += 10;
                                            player.position.Y += 10;
                                        }
                                        else if (NPC.Center.Y / 16 > Main.worldSurface / 2 && (Collision.SolidCollision(NPC.position, NPC.width, NPC.height) || Collision.SolidCollision(player.position, player.width, player.height) || heightFromGround < 50 * 16))// || heightFromGround2 < 52 * 16))
                                        {
                                            NPC.position.Y -= 10;
                                            player.position.Y -= 10;
                                        }
                                        else if (NPC.Center.Y / 16 < (Main.worldSurface / 2) - 10)
                                        {
                                            NPC.position.Y += 10;
                                            player.position.Y += 10;
                                        }
                                        else
                                            clear = true;
                                    }
                                    var steps = (int)NPC.Distance(oldTeleVector) / 16;
                                    for (var i = 0; i < steps; i++)
                                        if (Main.rand.NextBool(2))
                                            RedeParticleManager.CreateSpeedParticle(Vector2.Lerp(NPC.Center + new Vector2(Main.rand.Next(-20, 20), Main.rand.Next(-40, 40)), oldTeleVector + new Vector2(Main.rand.Next(-20, 20), Main.rand.Next(-40, 40)), (float)i / steps), NPC.DirectionFrom(oldTeleVector) * 20, .6f, Color.Cyan.WithAlpha(0), 0.91f, 12, 0, 200);

                                    TeleVector = NPC.Center;
                                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);
                                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().Rumble(5, 6);

                                    for (var i = 0; i < 30; i++)
                                    {
                                        var dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Frost, Scale: 3f);
                                        Main.dust[dustIndex].velocity *= 6f;
                                        Main.dust[dustIndex].noGravity = true;
                                    }

                                    for (var i = 0; i < 100; i++)
                                    {
                                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-400, 401), 0), new Vector2(Main.rand.NextFloat(-60, 60), 0), new Vector2(Main.rand.NextFloat(0.2f, 1f)), Color.Cyan, 60, Main.rand.NextFloat(.9f, 0.95f));
                                        RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center, new Vector2(Main.rand.NextFloat(-100, 100), Main.rand.NextFloat(-200, 100)), new Vector2(Main.rand.NextFloat(0.8f, 2f)), Color.Cyan, 120, Main.rand.NextFloat(.9f, 0.95f));
                                    }

                                    foreach (Projectile proj in Main.ActiveProjectiles)
                                    {
                                        if (proj.ModProjectile is OS_BallLightning or OS_BallLightning_Currents or OS_BeamCell or OS_ChainCurrents or OS_Crosshair or OS_MagnetBeam or OS_Missile or OS_PlasmaBall or OS_RocketFist or OS_SoSCrosshair or OS_SoSMissile or OSXBomb_Laser or OSXBomb)
                                        {
                                            proj.Kill();
                                        }
                                    }

                                    backFlareOpacity = 1;
                                    headFlareOffset = Vector2.Zero;
                                    headFlareOpacity = 1;
                                    SoundEngine.PlaySound(CustomSounds.CyberAura, NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.ElectricNoise, NPC.position);

                                    SwapFrontArmAnimation(ARM_TRAP);

                                    NPC.direction = 1;
                                    NPC.spriteDirection = NPC.direction;

                                    AITimer = 0;
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                }
                            }
                            else
                            {
                                NPC.velocity *= 0.9f;
                                if (Main.rand.NextBool(10))
                                {
                                    NPC.velocity += RedeHelper.Spread(3);
                                    SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                                    RedeDraw.SpawnExplosion(new Vector2(NPC.position.X + Main.rand.Next(NPC.width), NPC.position.Y + Main.rand.Next(NPC.height)), Color.OrangeRed, scale: .8f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
                                    player.ApplyDamageToNPC(NPC, 100, 0, 1);
                                }
                            }
                            break;
                        case 1:
                            ScreenPlayer.CutsceneLock(player, RedeHelper.CenterPoint(NPC.Center, player.Center), ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                            NPC.velocity *= 0.8f;
                            HeadRotation = (-0.2f * NPC.spriteDirection) + DefaultWackyRot;

                            if (AITimer <= 80)
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCubicInOut.Ease(AITimer / 80f));
                            else
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 1.4f, EaseFunction.EaseCubicInOut.Ease(1));

                            NPC.velocity *= 0.9f;
                            NPC.position += RedeHelper.Spread(1);
                            if (Main.rand.NextBool(30) && armBAniType != ARM_PISTOL)
                            {
                                NPC.velocity += RedeHelper.Spread(2);
                                SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                                RedeDraw.SpawnExplosion(new Vector2(NPC.position.X + Main.rand.Next(NPC.width), NPC.position.Y + Main.rand.Next(NPC.height)), Color.OrangeRed, scale: .8f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
                                player.ApplyDamageToNPC(NPC, 100, 0, 1);
                            }

                            if (AITimer++ == 80)
                            {
                                SoundEngine.PlaySound(CustomSounds.StaticFlare.WithPitchOffset(-1), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.PermanentDeletion.WithPitchOffset(-1), NPC.position);

                                string line1 = Mod.GetLocalization("Cutscene.OS.Defeat.0G").Value;
                                string line2 = Mod.GetLocalization("Cutscene.OS.Defeat.1G").Value;
                                string line3 = Mod.GetLocalization("Cutscene.OS.Defeat.2").Value;
                                DialogueChain chain = new();
                                chain.Add(new(NPC, line1, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier))
                                     .Add(new(NPC, line2, Color.Red, Color.DarkRed, voice, .03f, 2f, 1f, true, null, Bubble, modifier: modifier))
                                     .Add(new(NPC, line3, Color.Red, Color.DarkRed, voice, .03f, 1f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (armBAniType == ARM_PISTOL)
                            {
                                armRotBack = NPC.DirectionTo(attacker.Center).ToRotation();
                                SnapGunToFiringArea();
                            }

                            if (AITimer >= 1000)
                            {
                                if (armBAniType != ARM_PISTOL)
                                    SwapBackArmAnimation(ARM_PISTOL);

                                AITimer = 0;
                                TimerRand = 2;

                                Vector2 spawnPos = NPC.Center + RedeHelper.PolarVector(-1800, 0.3f);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)spawnPos.X, (int)spawnPos.Y, NPCType<OS_HolyKnight>(), NPC.whoAmI);

                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (AITimer++ < 10)
                                CamPos = Vector2.Lerp(RedeHelper.CenterPoint(NPC.Center, player.Center), NPC.Center + RedeHelper.PolarVector(-200, 0.3f), EaseFunction.EaseCubicOut.Ease(AITimer / 10f));
                            else
                                CamPos = NPC.Center + RedeHelper.PolarVector(-150, 0.3f);

                            if (AITimer < 35)
                                VisualTimeSlow.SetFactor(MathHelper.SmoothStep(1, 0, AITimer / 35f));
                            else
                                VisualTimeSlow.SetFactor(0f);

                            ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                            NPC.velocity *= 0.6f;
                            HeadRotation = (-0.2f * NPC.spriteDirection) + DefaultWackyRot;

                            armRotBack = NPC.DirectionTo(attacker.Center).ToRotation();
                            SnapGunToFiringArea();

                            if (AITimer == 10)
                            {
                                SwapBodyAnimation(DEFEAT);
                                SwapFrontArmAnimation(ARM_IDLE);
                                Main.LocalPlayer.AddBuff(BuffType<Stunned2Debuff>(), 300);

                                if (!Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3B")] = 0f;
                                    Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence")] = 1f;
                                }

                                SoundEngine.PlaySound(CustomSounds.SlowMo.WithVolumeScale(3));
                                //SoundEngine.PlaySound(CustomSounds.ThrottlingGloom.WithPitchOffset(-.5f));
                                SoundEngine.PlaySound(CustomSounds.SeleneGrace.WithPitchOffset(-1));
                                SoundEngine.PlaySound(CustomSounds.MagicReady.WithPitchOffset(-1));

                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 100;

                                Main.NewLightning();
                            }

                            if (AITimer <= 10)
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1.4f, 1.1f, EaseFunction.EaseCubicInOut.Ease(AITimer / 10f));
                            else
                            {
                                if (AITimer <= 20)
                                {
                                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1.1f, 1.5f, EaseFunction.EaseQuinticOut.Ease((AITimer - 10) / 10f));
                                }
                                else
                                    player.RedemptionScreen().customZoom = 1.5f;
                            }
                            break;
                        case 3:
                            NPC.direction = NPC.spriteDirection = -1;

                            NPC.localAI[1]++;
                            if (NPC.localAI[1] < 30)
                                Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1.5f, 0.9f, EaseFunction.EaseCircularOut.Ease(AITimer / 30f));
                            else
                            {
                                if (NPC.localAI[1] >= 250)
                                {
                                    Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(0.9f, 3f, EaseFunction.EaseQuadIn.Ease(MathHelper.Clamp((NPC.localAI[1] - 250) / 600f, 0, 1)));
                                }
                                else
                                    Main.LocalPlayer.RedemptionScreen().customZoom = 0.9f;
                            }

                            NPC.localAI[2] += MathHelper.SmoothStep(0f, 0.25f, VisualTimeSlow.Factor);
                            NPC.rotation += MathHelper.ToRadians(VisualTimeSlow.Factor) * 0.5f;

                            float a = MathHelper.ToRadians(VisualTimeSlow.Factor) * 0.5f;

                            CamPos = NPC.Center + new Vector2(200, 0);
                            if (NPC.localAI[1] > 250)
                                CamPos = NPC.Center + Vector2.Lerp(new Vector2(200, 0), Vector2.Zero, EaseFunction.EaseQuadInOut.Ease(MathHelper.Clamp((NPC.localAI[1] - 200f) / 250f, 0, 1)));
                            ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                            Main.LocalPlayer.AddBuff(BuffType<Stunned2Debuff>(), 300);

                            NPC.velocity *= 0.6f;

                            NPC.frame.Y = 2;

                            if (NPC.localAI[1] > 290 + 60 * 3f)
                            {
                                if (!RedeWorld.slicedMountain && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeWorld.slicedMountain = true;
                                    RedeWorld.SyncData();
                                }

                                TimerRand = 4;
                                AITimer = 0;
                                AttackChoice = 0;
                                NPC.localAI[1] = 0;
                                NPC.localAI[2] = 0;
                            }
                            break;
                        case 4:
                            if (NPC.localAI[1] <= 300)
                                Main.LocalPlayer.AddBuff(BuffType<Stunned2Debuff>(), 300);
                            else
                                Main.LocalPlayer.AddBuff(BuffType<StunnedDebuff>(), 300);

                            NPC.localAI[1]++;

                            NPC.rotation += MathHelper.ToRadians(VisualTimeSlow.Factor) * 0.5f;

                            Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(0.9f, 3f, EaseFunction.EaseQuadIn.Ease(MathHelper.Clamp((NPC.localAI[1] + 221) / 600f, 0, 1)));

                            if (NPC.localAI[1] > 300)
                            {
                                AITimer++;

                                switch (AttackChoice)
                                {
                                    case 0:
                                        if (!Main.dedServ)
                                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BrokenWill");

                                        if (!FadeEffect.IsFading)
                                        {
                                            FadeEffect.ResetFade();
                                            FadeEffect.StartFadeOutText(Mod.GetLocalization("Cutscene.OS.Defeat.3").Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);
                                        }
                                        else if (AITimer >= 50)
                                            FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Defeat.3").Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);

                                        if (AITimer >= 80 && AITimer < 80 + 160)
                                            textOpacity += .01f;
                                        else
                                            textOpacity -= .01f;

                                        if (AITimer >= 80 + 160 + 120)
                                        {
                                            AITimer = 0;
                                            AttackChoice = 1;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    default:
                                        FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Defeat." + (AttackChoice + 3)).Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);

                                        if (AITimer >= 0 && AITimer < 160)
                                            textOpacity += .01f;
                                        else
                                            textOpacity -= .01f;

                                        if (AITimer >= 160 + 100)
                                        {
                                            AITimer = 0;
                                            AttackChoice++;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 4 or 5 or 6:
                                        float intensity = 1;
                                        if (AttackChoice == 5)
                                            intensity = 1.5f;
                                        if (AttackChoice == 6)
                                            intensity = 2f;

                                        FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Defeat." + (AttackChoice + 3)).Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black, intensity);

                                        if (AITimer >= 0 && AITimer < 120 - (AttackChoice * 10f))
                                            textOpacity += .01f;
                                        else
                                            textOpacity -= .01f;

                                        if (AITimer >= 120 - (AttackChoice * 10f))
                                        {
                                            AITimer = 0;
                                            AttackChoice++;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 7:
                                        FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Defeat." + (AttackChoice + 3)).Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black, .5f);

                                        if (AITimer >= 0 && AITimer < 180)
                                            textOpacity += .01f;
                                        else
                                            textOpacity -= .01f;

                                        if (AITimer >= 180 + 200)
                                        {
                                            AITimer = 0;
                                            AttackChoice++;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 9:
                                        FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Defeat.12").Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black, .5f);

                                        if (AITimer >= 160 && AITimer < 360)
                                            textOpacity += .01f;
                                        else
                                            textOpacity -= .01f;

                                        if (AITimer >= 360 + 100)
                                        {
                                            AITimer = 0;
                                            AttackChoice = 10;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 10:
                                        FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Defeat.13").Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);

                                        if (AITimer >= 160 && AITimer < 360)
                                            textOpacity += .01f;
                                        else
                                            textOpacity -= .01f;

                                        if (AITimer >= 360 + 100)
                                        {
                                            AITimer = 0;
                                            AttackChoice = 11;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 11:
                                        Color textColor = Color.Red;
                                        float textIntensity = 1;
                                        if (AITimer >= 60 && AITimer < 260)
                                        {
                                            textColor = Color.Lerp(Color.Red, Color.Cyan, (AITimer - 60) / 200f);
                                            textIntensity = MathHelper.Lerp(1, 0, (AITimer - 60) / 200f);
                                        }
                                        else if (AITimer >= 260)
                                        {
                                            textColor = Color.Cyan;
                                            textIntensity = 0;
                                        }

                                        if (AITimer == 240)
                                        {
                                            SoundEngine.PlaySound(CustomSounds.Transformation.WithPitchOffset(-1));
                                        }
                                        Color bgColor = Color.Black;
                                        if (AITimer >= 240 && AITimer < 460)
                                        {
                                            bgColor = Color.Lerp(Color.Black, Color.White, (AITimer - 240) / 220f);
                                        }
                                        else if (AITimer >= 460)
                                        {
                                            bgColor = Color.White;
                                        }

                                        FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Defeat.14").Value, textColor * textOpacity, 0.02, selfDraw: true, false, bgColor, textIntensity);

                                        if (AITimer >= 60 && AITimer < 260)
                                            textOpacity += .01f;
                                        else
                                            textOpacity -= .01f;

                                        if (AITimer == 260)
                                        {
                                            SoundEngine.PlaySound(CustomSounds.NukeExplosionFar.WithPitchOffset(-.5f));
                                        }

                                        if (AITimer >= 260 + 200 + 300)
                                        {
                                            if (!Main.dedServ)
                                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

                                            NPC.alpha = 255;
                                            AITimer = 0;
                                            AttackChoice = 12;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    case 12:
                                        const float end_time = 300;

                                        if (NPC.localAI[1] > end_time - 50)
                                            NPC.localAI[2] = MathHelper.SmoothStep(0, 1, (NPC.localAI[1] - end_time + 50) / 50); // local ai 2 is used for the fade out here

                                        if (NPC.localAI[1] > end_time)
                                        {
                                            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 2000, (int)NPC.Center.Y, NPCType<OS_GirusTalk>());

                                            NPC.localAI[1] = 0;
                                            NPC.localAI[2] = 50;
                                            NPC.rotation = MathHelper.PiOver4;
                                            TimerRand = 5;
                                            Main.LocalPlayer.RedemptionScreen().customZoom = 1.2f;
                                        }
                                        break;
                                }
                            }

                            textOpacity = MathHelper.Clamp(textOpacity, 0, 1);

                            CamPos = NPC.Center;
                            ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);
                            break;
                        case 5:
                            Main.time = Main.nightLength - (60 * 30);
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                Main.StopRain();

                            NPC.HitSound = null;
                            NPC.DeathSound = null;
                            NPC.dontTakeDamage = false;
                            NPC.immortal = false;

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                NPC.StrikeInstantKill();
                            break;
                    }
                    break;
            }
            #region Teleporting
            if (!disableTeleporting && Vector2.Distance(NPC.Center, player.Center) >= 1100 && AIState > ActionState.Dialogue && !player.RedemptionScreen().lockScreen)
            {
                if (AttackChoice == 6)
                    return;
                Teleport(false, Vector2.Zero);
            }
            #endregion
        }

        public override void PostAI()
        {
            Lighting.AddLight(NPC.Center, .8f, .3f, .6f);

            bool updateAfterimage = true;
            if (AIState == ActionState.PhysicalAttacks && AttackChoice == 3 && TimerRand == 4)
                updateAfterimage = false;

            if (updateAfterimage && ((aniType != SPIN && aniType != KNEE_SMASH) || afterimageTimer++ % 2 == 0))
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                    oldRot[k] = oldRot[k - 1];
                }
                oldPos[0] = NPC.Center;
                oldRot[0] = NPC.rotation;
            }

            if (NPC.dontTakeDamage)
                shieldOpacity += .1f;
            else
                shieldOpacity -= .1f;

            backFlareOpacity -= .05f;
            headFlareOpacity -= .05f;
            bigGunFlareOpacity -= .05f;
            AfterimageOpacity -= .05f;
            TelePredictOpacity -= .1f;
            DashTeleOpacity -= .04f;
            AfterimageOpacity = MathHelper.Clamp(AfterimageOpacity, 0, 1);
            backFlareOpacity = MathHelper.Clamp(backFlareOpacity, 0, 4);
            headFlareOpacity = MathHelper.Clamp(headFlareOpacity, 0, 1);
            bigGunFlareOpacity = MathHelper.Clamp(bigGunFlareOpacity, 0, 5);
            shieldOpacity = MathHelper.Clamp(shieldOpacity, 0, 1);
            TelePredictOpacity = MathHelper.Clamp(TelePredictOpacity, 0, 1);
            DashTeleOpacity = MathHelper.Clamp(DashTeleOpacity, 0, 1);
            railgunSpinSpeed = MathHelper.Clamp(railgunSpinSpeed, 2, 10);

            if (TeleGlow)
            {
                TeleGlowTimer += 3;
                if (TeleGlowTimer > 60)
                {
                    TeleGlow = false;
                    TeleGlowTimer = 0;
                }
            }

            if (aniType == SPIN)
            {
                if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_sawSound, out _))
                {
                    NPCAudioTracker tracker = new(NPC);
                    _sawSound = SoundEngine.PlaySound(CustomSounds.WeirdBuzzsaw, NPC.Center, soundInstance =>
                    {
                        soundInstance.Position = NPC.Center;
                        soundInstance.Volume = MathHelper.Clamp(Math.Abs(NPC.velocity.Length()) / 20f, 0f, 3f);
                        soundInstance.Pitch = MathHelper.Clamp(Math.Abs(NPC.velocity.Length()) / 40f, -0.5f, .5f);
                        return tracker.IsActiveAndInGame() && aniType == SPIN;
                    });
                }

                Rectangle Hitbox = new((int)NPC.Center.X - 67, (int)NPC.Center.Y - 67, 134, 134);
                DamageInHitbox(Hitbox, NPC.damage, 4.5f);
            }
            else
            {
                _sawSound = SlotId.Invalid;
            }

            SlashHitboxes();
            AnimationFrames();

            if (UISystem.IsActive<MoRDialogueUI>())
                UISystem.GetState<MoRDialogueUI>().TextColor = RedeColor.GirusTier;
        }
    }
}
