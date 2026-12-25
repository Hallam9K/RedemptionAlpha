using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Dusts.Tiles;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.Utilities;

namespace Redemption.NPCs.Bosses.Fool
{
    [AutoloadBossHead]
    public partial class FoolBoss : ModRedeNPC
    {
        private Player player;
        private Entity attacker;
        bool playerDied;

        public override bool PreAI()
        {
            #region Kick Hitstop
            if (AIState == ActionState.Defeat && RedeWorld.GetAlignment() < 0 && TimerRand == 9)
            {
                afterimageOpacity = 0;

                magicOpacity = 2;
                NPC.frameCounter = 0;

                NPC.position -= NPC.velocity;
                if (NPC.localAI[0] <= 10)
                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 3f, EaseFunction.EaseCircularOut.Ease(NPC.localAI[0] / 10f));
                else
                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1, 3f, EaseFunction.EaseCircularOut.Ease(1f));

                float dist = 40;

                player.RedemptionScreen().cutscene = true;
                player.channel = false;
                player.position = NPC.Center + NPC.velocity + RedeHelper.PolarVector(dist * NPC.spriteDirection, NPC.rotation + MathHelper.PiOver2) - (player.Size / 2);
                player.AddBuff(BuffType<StunnedDebuff>(), 10);

                if (NPC.localAI[0]++ >= 80)
                {
                    player.AddBuff(BuffType<StunnedDebuff>(), 600);
                    SoundEngine.PlaySound(CustomSounds.SmashBlowAway.WithPitchOffset(-0.5f), NPC.position);

                    NPC.velocity *= -0.5f;
                    NPC.localAI[0] = -1;
                    TimerRand = 10;
                    NPC.netUpdate = true;
                }
                return false;
            }
            #endregion
            return base.PreAI();
        }

        public override void AI()
        {
            if (!Main.LocalPlayer.dead)
            {
                if (!Main.LocalPlayer.RedemptionPlayerBuff().foolHex && !Main.dedServ)
                {
                    // Spawn effect
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;

                    SoundEngine.PlaySound(SoundID.Item69);
                    SoundEngine.PlaySound(CustomSounds.StoneAura);
                    for (int i = 0; i < 15; i++)
                    {
                        Dust.NewDust(Main.LocalPlayer.position, Main.LocalPlayer.width, Main.LocalPlayer.height, DustID.Firework_Green, Scale: .6f);
                        int d = Dust.NewDust(Main.LocalPlayer.position, Main.LocalPlayer.width, Main.LocalPlayer.height, DustID.GemEmerald, Scale: 1);
                        Main.dust[d].velocity.X = 0;
                        Main.dust[d].velocity.Y = -Main.rand.NextFloat(3, 6);
                    }
                }
                Main.LocalPlayer.AddBuff(BuffType<SwordCurseDebuff>(), 10);
            }

            Lighting.AddLight(NPC.Center, .7f, .6f, .5f);
            TargetPlayerByDefault();
            SetPlayerTarget();
            player = GetPlayerTarget();
            attacker = Attacker();

            if (AIState < ActionState.Defeat && (!player.active || player.dead))
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (!player.active || player.dead)
                {
                    playerDied = true;
                }
            }

            switch (AIState)
            {
                case ActionState.PlayerKilled:
                    if (AITimer++ == 0 && !RedeBossDowned.downedFool)
                    {
                        ArenaSystem.DeactivateArena();
                        WeightedRandom<string> quote = new(Main.rand);
                        if (Main.getGoodWorld)
                            quote.Add("GFB");
                        else
                        {
                            quote.Add("1");
                            if (NPC.life < NPC.lifeMax / 4)
                                quote.Add("2", 20);
                            quote.Add("3");
                            if (RedeWorld.GetAlignment() >= 0)
                            {
                                quote.Add("1G");
                                quote.Add("2G");
                                quote.Add("3G");
                                quote.Add("4G");
                                quote.Add("5G");
                            }
                            else
                            {
                                quote.Add("1B");
                                quote.Add("2B");
                                quote.Add("3B");
                                if (NPC.life < NPC.lifeMax / 2)
                                    quote.Add("4B", 5);
                                if (NPC.life < NPC.lifeMax / 4)
                                    quote.Add("5B", 20);
                            }
                        }
                        DialogueChain chain = new();
                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.PlayerDeath." + quote), Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 3600 || RedeBossDowned.downedFool)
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
                    return;
                default:
                    switch (TimerRand)
                    {
                        default:
                            if (SubworldSystem.IsActive<SoullessSub>())
                            {
                                ArenaSystem.ActivateArena(ArenaBoss.Fool, KingdomArea.FoolArena.BottomLeft().ToTileCoordinates() + new Point(KingdomArea.FoolArena.Width
                                    / 2 / 16, 0));
                            }
                            if (RedeWorld.GetAlignment() >= 0 || RedeBossDowned.foolDeath > 2)
                            {
                                if (RedeBossDowned.foolDeath < 3 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeBossDowned.foolDeath = 3;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                                StompEffect(2);
                                afterimageOpacity = 1;
                                NPC.velocity = new Vector2(-12, -9);
                                TimerRand = 1;
                            }
                            else
                            {
                                if (RedeBossDowned.foolDeath < 3 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeBossDowned.foolDeath = 3;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                                AIState = ActionState.DashAttack;
                                SwapAnimation(CHARGE, false);
                                NPC.frame.Y = 4;
                                NPC.frame.X = 0;
                                TimerRand = 0;
                                AITimer = 140;
                            }
                            break;
                        case 1: // Good Route
                            NPC.spriteDirection = 1;
                            NPC.rotation += NPC.velocity.X / 120;
                            if (AITimer % 80 == 0 && !Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);
                            if (AITimer++ > 0 && NPC.velocity.Y == 0)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, NPC.position);
                                NPC.rotation = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NPC.spriteDirection = 1;
                            if (NPC.velocity.X < -2)
                            {
                                SwapAnimation(DOWN_SPELL, true);
                                NPC.frame.Y = 8;
                                SlideEffect();
                            }
                            NPC.velocity.X *= .97f;
                            afterimageOpacity -= .01f;
                            if (NPC.velocity.X > -1f)
                            {
                                SwapAnimation(IDLE);
                                NPC.velocity.X = 0;
                                AIState = ActionState.Idle;
                                afterimageOpacity = 0;
                                AITimer = 0;
                                TimerRand = Main.rand.Next(120, 180);
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    if (playerDied)
                    {
                        NPC.velocity.X = 0;
                        AIState = ActionState.PlayerKilled;
                        AITimer = 0;
                        TimerRand = 0;
                        TimerRand2 = 0;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (AITimer == 0)
                    {
                        SwapAnimation(IDLE);
                        if ((ArenaSystem.ArenaActive && !NPC.Hitbox.Intersects(ArenaSystem.ArenaBoundsWorld)) || Collision.SolidCollision(NPC.Center - Vector2.One * 0.5f, 1, 1))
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

                            if (ArenaSystem.ArenaActive)
                                NPC.position = ArenaSystem.ArenaOriginWorld - new Vector2(0, 150);
                            else
                                NPC.position = attacker.Center;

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
                            NPC.netUpdate = true;
                        }
                    }
                    NPC.LookAtEntity(attacker);
                    if ((AITimer++ >= TimerRand || (attacker.Center.X > NPC.Center.X - 200 && attacker.Center.X < NPC.Center.X + 200)) && NPC.velocity.Y == 0)
                    {
                        AITimer = 0;
                        TimerRand = 0;
                        TimerRand2 = 0;
                        if (!halfHealth && NPC.life <= NPC.lifeMax / 2)
                        {
                            AIState = ActionState.EmeraldGleam;
                            CopyList2.Remove((int)AIState);
                            NPC.netUpdate = true;
                            halfHealth = true;
                        }
                        else
                            AttackChoice();
                        magicCooldown--;
                        NPC.netUpdate = true;
                        break;
                    }
                    afterimageOpacity -= .06f;
                    bool far = attacker.DistanceSQ(NPC.Center) > 800 * 800;
                    if (NPC.life < (int)(NPC.lifeMax * .85f) || far)
                    {
                        int chance = 200;
                        if (NPC.life < (int)(NPC.lifeMax * .8f))
                            chance -= 50;
                        if (NPC.life < NPC.lifeMax / 2)
                            chance -= 50;
                        if (NPC.life < NPC.lifeMax / 3)
                            chance -= 25;
                        if (NPC.life < NPC.lifeMax / 4)
                            chance = 10;
                        if (far)
                            chance = 5;
                        if (NPC.velocity.Y == 0 && Main.rand.NextBool(chance) && NPC.DistanceSQ(attacker.Center) > 300 * 300)
                        {
                            if (Main.rand.NextBool(3))
                                AITimer = 500;
                            else
                            {
                                float y = BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16;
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
                                NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(attacker.Center.X, y), .4f, 10, 60, 20);
                                AITimer += 30;
                            }
                        }
                    }
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, .5f, 1f, 12, 12, false, attacker);
                    break;
                #region Physical Attacks
                case ActionState.SlashAttack:
                    DoSlashAttack();
                    break;
                case ActionState.DashAttack:
                    DoDashAttack();
                    break;
                case ActionState.ShovelAttack:
                    DoShovelAttack();
                    break;
                case ActionState.AirDash:
                    DoAirDash();
                    break;
                case ActionState.WhirlwindSpin:
                    DoWhirlwindSpin();
                    break;
                case ActionState.TenebrousBlitz:
                    DoTenebrousBlitz();
                    break;
                case ActionState.JavelinSlam:
                    DoJavelinSlam();
                    break;
                case ActionState.CorkscrewToss:
                    DoCorkscrewToss();
                    break;
                case ActionState.WhirlwindBlade:
                    DoWhirlwindBlade();
                    break;
                case ActionState.DoubleSpinAttack:
                    DoDoubleSpinAttack();
                    break;
                case ActionState.KickOverheadAttack:
                    DoKickOverheadAttack();
                    break;
                case ActionState.XSlash:
                    DoXSlash();
                    break;
                case ActionState.SprintSlash:
                    DoSprintSlash();
                    break;
                #endregion
                #region Magical Attacks
                case ActionState.EmeraldBurst:
                    DoEmeraldBurst();
                    break;
                case ActionState.EmeraldGleam:
                    DoEmeraldGleam();
                    break;
                case ActionState.EmeraldAsteroidShower:
                    DoEmeraldAsteroidShower();
                    break;
                case ActionState.EmeraldSpikeWave:
                    DoEmeraldSpikeWave();
                    break;
                case ActionState.EarthenAuger:
                    DoEarthenAuger();
                    break;
                case ActionState.ColumnLaunch:
                    DoColumnLaunch();
                    break;
                case ActionState.CrystalPillar:
                    DoCrystalPillar();
                    break;
                #endregion
                case ActionState.Parry:

                    Rectangle newRect;
                    int extend = 20;
                    newRect = new((int)NPC.Center.X - 48, (int)NPC.Center.Y - 28, 48 + extend, 52);
                    if (NPC.spriteDirection == 1)
                        newRect.X += newRect.Width - extend;

                    ParryBlockHitbox = newRect;

                    if (!NPC.RedemptionGuard().GuardBroken && !NPC.dontTakeDamage && NPC.frame.Y >= 2)
                    {
                        foreach (Projectile projectile in Main.ActiveProjectiles)
                        {
                            if (projectile.damage <= 0 || !ProjReflect.HostileReflectCheck(projectile, NPC, 10000) || ProjReflect.ProjBlockBlacklist(projectile))
                                continue;

                            Vector2 projImpact = projectile.Center - projectile.velocity;
                            if ((NPC.Center.RightOf(projImpact) && NPC.spriteDirection == -1 || projImpact.RightOf(NPC.Center) && NPC.spriteDirection == 1) && projectile.Colliding(projectile.Hitbox, ParryBlockHitbox))
                            {
                                if (!ProjReflect.ProjBlockBlacklist(projectile) && projectile.penetrate != -1)
                                {
                                    blocked = true;
                                    NPC.SimpleStrikeNPC(projectile.damage, 1);
                                    projectile.Kill();
                                }
                                if (!projBlocked.Contains(projectile.whoAmI))
                                    projBlocked.Add(projectile.whoAmI);
                            }
                        }
                    }

                    if (AITimer++ == 0)
                        SwapAnimation(PARRY);

                    NPC.LookAtEntity(attacker);

                    NPC.velocity.X *= .9f;

                    if (AITimer == 120)
                        SwapAnimation(PARRY_END);

                    if ((AITimer > 0 && aniType is IDLE) || AITimer > 150)
                    {
                        SwapAnimation(IDLE);
                        ParryBlockHitbox = Rectangle.Empty;
                        parried = false;
                        ResetVars();
                    }
                    break;
                case ActionState.StanceBreak:
                    SwapAnimation(JAVELIN_GROUNDED);
                    NPC.velocity.X *= .7f;
                    magicOpacity = 0;

                    if (AITimer++ >= 180)
                    {
                        NPC.RedemptionGuard().GuardPoints = 10000;
                        NPC.RedemptionGuard().GuardBroken = false;

                        SwapAnimation(IDLE);
                        ResetVars();
                    }
                    break;
                case ActionState.Defeat:
                    if (!player.active || player.dead)
                    {
                        NPC.TargetClosest(false);
                        player = Main.player[NPC.target];
                        if (!player.active || player.dead)
                        {
                            NPC.velocity.X = 0;
                            AIState = ActionState.PlayerKilled;
                            AITimer = 3600;
                            TimerRand = 0;
                            TimerRand2 = 0;
                            NPC.netUpdate = true;
                            break;
                        }
                    }

                    if (player.statLife < 1)
                        player.statLife = 1;

                    NPC.dontTakeDamage = true;
                    if (clockOpacity > 0 && TimerRand2++ % 24 == 0)
                        SoundEngine.PlaySound(CustomSounds.ClockTicking, NPC.position);

                    if (RedeWorld.GetAlignment() >= 0)
                    {
                        switch (TimerRand)
                        {
                            default:
                                if (!Main.dedServ)
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

                                afterimageOpacity = 1;
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Swoosh1, NPC.position);

                                float y = BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16;
                                StompEffect();
                                NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(attacker.Center.X, y), .4f, 10, 100, 35);

                                TimerRand = 1;
                                break;
                            case 1:
                                afterimageOpacity -= .05f;
                                if ((AITimer++ > 0 && NPC.velocity.Y == 0) || AITimer >= 120)
                                {
                                    AITimer = 0;
                                    NPC.velocity.X = 0;
                                    TimerRand = 2;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 2:
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 2400, 4800, 0);

                                afterimageOpacity -= .05f;

                                // Rematch
                                if (RedeBossDowned.downedFool)
                                {
                                    if (AITimer++ == 5)
                                    {
                                        NPC.LookAtEntity(player);

                                        DialogueChain chain = new();
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.Defeat.GRematch"), Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                        chain.OnEndTrigger += Chain_OnEndTrigger;
                                        ChatUI.Display();
                                        ChatUI.Add(chain);
                                    }
                                    if (AITimer >= 600)
                                    {
                                        TimerRand = 7;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                }
                                //

                                if (AITimer++ == 5)
                                {
                                    NPC.LookAtEntity(player);

                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.Defeat.G1"), Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if (AITimer >= 80)
                                {
                                    NPC.frame.Y = 2;
                                    NPC.frameCounter = 0;
                                }

                                if (AITimer >= 10000)
                                {
                                    SwapAnimation(SIDE_SPELL);

                                    AITimer = 0;
                                    TimerRand = 3;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 3:
                                NPC.LookAtEntity(player);
                                if (AITimer++ == 6 * 5)
                                {
                                    if (!Main.dedServ)
                                    {
                                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool1");
                                        Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool1")] = 1f;
                                    }

                                    magicOpacity = 2;
                                    if (!Main.dedServ)
                                    {
                                        SoundEngine.PlaySound(CustomSounds.HeavyMagic1.WithPitchOffset(.2f), NPC.position);
                                        SoundEngine.PlaySound(CustomSounds.ClockRing.WithVolumeScale(2f), NPC.position);
                                    }

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 800f);

                                        Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                        succModProj.effectColor = Color.Gold;

                                        succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 120f, 1800f);

                                        succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                        succModProj.effectColor = Color.LightGreen;
                                    }

                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 40;

                                    foreach (Player allPlayer in Main.ActivePlayers)
                                    {
                                        if (allPlayer.dead)
                                            continue;

                                        SoundEngine.PlaySound(CustomSounds.TemporalGears, allPlayer.position);
                                        allPlayer.AddBuff(BuffType<TimeFrozenDebuff>(), 1200);
                                    }
                                    foreach (NPC allNPCs in Main.ActiveNPCs)
                                    {
                                        if (!allNPCs.friendly)
                                            continue;

                                        SoundEngine.PlaySound(CustomSounds.TemporalGears, allNPCs.position);
                                        allNPCs.GetGlobalNPC<TimeStopNPC>().ResetRotation();
                                        allNPCs.AddBuff(BuffType<TimeFrozenDebuff>(), 1200);
                                    }
                                }
                                if (AITimer >= 6 * 5)
                                {
                                    NPC.frameCounter = 0;
                                    clockOpacity += .1f;
                                }

                                magicOpacity -= .1f;

                                if (AITimer >= 120)
                                {
                                    NPC.velocity.X = 0;
                                    SwapAnimation(UP_SPELL);

                                    AITimer = 0;
                                    TimerRand = 4;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 4:
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 2400, 4800, 0);

                                clockOpacity += .1f;
                                magicOpacity -= .1f;

                                AITimer++;
                                NPC.frameCounter = 0;
                                if (AITimer >= 20)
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
                                    TimerRand = 5;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 5:
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 2400, 4800, 0);

                                magicOpacity += .1f;
                                NPC.LookAtEntity(player);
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
                                    NPC.velocity.Y *= .5f;
                                }
                                if (AITimer == 20)
                                {
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.Defeat.G2"), Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }

                                if (AITimer == 50)
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.EnergyCharge.WithPitchOffset(-0.6f), NPC.position);

                                    NPC.velocity.Y += 1f;
                                    Shoot(NPC.Center, ProjectileType<FoolBoss_GleamChargeFakeOut>(), 0, Vector2.Zero);
                                }
                                if (AITimer >= 50)
                                {
                                    TimerRand2 += (AITimer - 50) / 5;
                                }

                                if (AITimer >= 410)
                                {
                                    magicOpacity = 0;
                                    NPC.noGravity = false;
                                    clockOpacity = 0;
                                    RedeDraw.SpawnExplosion(NPC.Center, Color.LightGreen, noDust: true, scale: 1f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());

                                    if (!Main.dedServ)
                                    {
                                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                                        Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool1")] = 0f;
                                        Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence")] = 1f;
                                    }

                                    if (!Main.dedServ)
                                    {
                                        SoundEngine.PlaySound(CustomSounds.GuardBreak.WithPitchOffset(.2f), NPC.position);
                                    }

                                    if (Main.netMode != NetmodeID.Server)
                                    {
                                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center + new Vector2(-40 * NPC.spriteDirection, 0), RedeHelper.Spread(4), Find<ModGore>("Redemption/FoolBoss_SwordBladeGore").Type);

                                        for (int i = 0; i < 10; i++)
                                            Gore.NewGore(NPC.GetSource_FromThis(), RedeHelper.RandAreaInEntity(NPC), RedeHelper.Spread(6), Find<ModGore>("Redemption/FoolBoss_SwordShardsGore").Type);
                                    }

                                    wackyRotation = false;
                                    NPC.rotation = 0;

                                    NPC.velocity.X = -2 * NPC.spriteDirection;

                                    SwapAnimation(JAVELIN_GROUNDED);

                                    AITimer = 0;
                                    TimerRand = 6;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 6:
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 2400, 4800, 0);

                                if (NPC.velocity.Y == 0)
                                    NPC.velocity.X = 0;
                                else
                                    NPC.velocity.X *= .98f;

                                if (AITimer++ == 60)
                                {
                                    SwapAnimation(P2_INTRO);

                                    string s3 = Mod.GetLocalization("Cutscene.Fool.Defeat.G3").Value;
                                    string s4 = Mod.GetLocalization("Cutscene.Fool.Defeat.G4").Value;
                                    string s5 = Mod.GetLocalization("Cutscene.Fool.Defeat.G5").Value;
                                    string s6 = Mod.GetLocalization("Cutscene.Fool.Defeat.G6").Value;
                                    string s7 = Mod.GetLocalization("Cutscene.Fool.Defeat.G7").Value;
                                    if (RedeQuest.ragnosDugFool)
                                        s7 = Mod.GetLocalization("Cutscene.Fool.Defeat.G7B").Value;
                                    string s8 = Mod.GetLocalization("Cutscene.Fool.Defeat.G8").Value;
                                    string s9 = Mod.GetLocalization("Cutscene.Fool.Defeat.G9").Value;
                                    string s10 = Mod.GetLocalization("Cutscene.Fool.Defeat.G10").Value;
                                    string s11 = Mod.GetLocalization("Cutscene.Fool.Defeat.G11").Value;
                                    string s12 = Mod.GetLocalization("Cutscene.Fool.Defeat.G12").Value;
                                    string s13 = Mod.GetLocalization("Cutscene.Fool.Defeat.G13").Value;

                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, s3, Color.White, Color.Gray, voice, .1f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s4, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s5, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s6, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s7, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s8, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s9, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s10, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s11, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s12, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s13, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if (AITimer == 90)
                                    SwapAnimation(P2_ANI);

                                if (AITimer == 120)
                                {
                                    foreach (Player allPlayer in Main.ActivePlayers)
                                    {
                                        if (allPlayer.dead || allPlayer.DistanceSQ(NPC.Center) > 4000 * 4000)
                                            continue;

                                        allPlayer.ClearBuff(BuffType<TimeFrozenDebuff>());
                                    }
                                    foreach (NPC allNPCs in Main.ActiveNPCs)
                                    {
                                        if (!allNPCs.friendly || allNPCs.DistanceSQ(NPC.Center) > 4000 * 4000 || !allNPCs.HasBuff<TimeFrozenDebuff>())
                                            continue;

                                        if (Main.netMode != NetmodeID.MultiplayerClient)
                                            allNPCs.DelBuff(allNPCs.FindBuffIndex(BuffType<TimeFrozenDebuff>()));
                                    }
                                }
                                if (AITimer >= 10000)
                                {
                                    AITimer = 0;
                                    TimerRand = 7;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 7:
                                if (AITimer++ < 80)
                                {
                                    if (!FadeEffect.IsFading)
                                    {
                                        FadeEffect.ResetFade();
                                        FadeEffect.StartFadeOut(0.02, selfDraw: true);
                                    }
                                    else if (AITimer >= 50)
                                        FadeEffect.StartFadeIn(0.02, selfDraw: true);
                                }
                                if (AITimer == 80)
                                {
                                    if (!FadeEffect.IsFading)
                                    {
                                        FadeEffect.ResetFade();
                                        FadeEffect.StartFadeIn(0.02, selfDraw: true);
                                    }
                                }
                                if (AITimer >= 80)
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

                                    NPC.HitSound = null;

                                    NPC.dontTakeDamage = false;
                                    NPC.netUpdate = true;

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                        NPC.StrikeInstantKill();
                                }
                                break;
                        }
                    }
                    else
                    {
                        switch (TimerRand)
                        {
                            default:
                                ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                if (AITimer >= 60)
                                    RedeSystem.Silence = true;

                                if (NPC.velocity.Y == 0)
                                    NPC.velocity.X = 0;
                                else
                                    NPC.velocity.X *= .98f;

                                if (AITimer++ == 0)
                                {
                                    magicOpacity = 0;
                                    NPC.noGravity = false;
                                    clockOpacity = 0;
                                    RedeDraw.SpawnExplosion(NPC.Center, Color.LightGreen, noDust: true, scale: 1f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());

                                    SoundEngine.PlaySound(CustomSounds.GuardBreak.WithPitchOffset(.2f), NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.Slam1.WithPitchOffset(-.5f), NPC.position);

                                    if (Main.netMode != NetmodeID.Server)
                                    {
                                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center + new Vector2(-40 * NPC.spriteDirection, 0), RedeHelper.Spread(4), Find<ModGore>("Redemption/FoolBoss_SwordBladeGore").Type);

                                        for (int i = 0; i < 10; i++)
                                            Gore.NewGore(NPC.GetSource_FromThis(), RedeHelper.RandAreaInEntity(NPC), RedeHelper.Spread(6), Find<ModGore>("Redemption/FoolBoss_SwordShardsGore").Type);
                                    }

                                    wackyRotation = false;
                                    NPC.rotation = 0;

                                    NPC.velocity.X = -2 * NPC.spriteDirection;

                                    SwapAnimation(P2_INTRO);
                                }
                                if (AITimer < 60 && NPC.frame.Y == 2)
                                {
                                    NPC.frameCounter = 0;
                                }

                                if (AITimer == 60 + 30)
                                    SwapAnimation(P2_ANI);

                                if (AITimer == 60 + 80)
                                {
                                    NPC.LookAtEntity(player);

                                    if (IsEcho)
                                    {
                                        AITimer = 60 + 300;
                                        break;
                                    }
                                    else
                                    {
                                        DialogueChain chain = new();
                                        chain.Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.0").Value, Color.White, Color.Gray, voice, .04f, 1f, .5f, true, bubble: Bubble, endID: 1));
                                        chain.OnEndTrigger += Chain_OnEndTrigger;
                                        ChatUI.Display();
                                        ChatUI.Add(chain);
                                    }
                                }
                                if (AITimer >= 60 + 300)
                                {
                                    AITimer = 0;
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                }
                                break;
                            // Move to Center of Arena
                            case 1:
                                ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                if (AITimer++ == 0)
                                {
                                    NPC.LookByVelocity();
                                    if (ArenaSystem.ArenaActive)
                                    {
                                        float y = BaseWorldGen.GetFirstTileFloor((int)ArenaSystem.ArenaOriginWorld.X / 16, ArenaSystem.ArenaBoundsWorld.Center.Y / 16) * 16;
                                        afterimageOpacity = 1;

                                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.2f }, NPC.position);

                                        NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(ArenaSystem.ArenaOriginWorld.X, y), .4f, 20, 80, 40);
                                        StompEffect(-6 * NPC.spriteDirection);
                                    }
                                }
                                if (AITimer >= 10 && BaseAI.HitTileOnSide(NPC, 3))
                                {
                                    AITimer = 0;
                                    NPC.velocity.X = 0;
                                    SwapAnimation(P2_DOWN_SPELL);
                                    TimerRand = 2;
                                }
                                break;
                            // Stomp Gravity Tug Player
                            case 2:
                                ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                NPC.LookAtEntity(player);
                                magicOpacity -= .02f;
                                if (AITimer++ == 25)
                                {
                                    magicOpacity = 1;

                                    SoundEngine.PlaySound(CustomSounds.Ghost1, NPC.position);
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
                                }
                                if (AITimer >= 25 && AITimer < 25 + 30)
                                {
                                    foreach (Player nearPlayer in Main.ActivePlayers)
                                    {
                                        if (nearPlayer.dead || nearPlayer.DistanceSQ(NPC.Center) >= 4000 * 4000)
                                            continue;

                                        nearPlayer.AddBuff(BuffType<StunnedDebuff>(), 180);
                                        if (nearPlayer.DistanceSQ(NPC.Center) >= 80 * 80)
                                        {
                                            nearPlayer.velocity = NPC.Center.DirectionFrom(nearPlayer.Center) * (NPC.Center.Distance(nearPlayer.Center) / 8);
                                        }
                                        else
                                            nearPlayer.velocity.X *= .8f;
                                    }
                                    foreach (NPC nearNPC in Main.ActiveNPCs)
                                    {
                                        if (!nearNPC.friendly || nearNPC.knockBackResist <= 0 || nearNPC.DistanceSQ(NPC.Center) >= 4000 * 4000)
                                            continue;

                                        nearNPC.AddBuff(BuffType<StunnedDebuff>(), 180);
                                        if (nearNPC.DistanceSQ(NPC.Center) >= 80 * 80)
                                        {
                                            nearNPC.velocity = NPC.Center.DirectionFrom(nearNPC.Center) * (NPC.Center.Distance(nearNPC.Center) / 8);
                                        }
                                        else
                                            nearNPC.velocity.X *= .8f;
                                    }
                                }
                                if (AITimer >= 25 + 30)
                                {
                                    SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = 1f }, player.position);

                                    SwapAnimation(P2_ANI);

                                    StompEffect(2);
                                    afterimageOpacity = 1;
                                    NPC.velocity = new Vector2(-12, -4);

                                    AITimer = 0;
                                    TimerRand = 3;
                                    NPC.netUpdate = true;
                                }
                                break;
                            // Land
                            case 3:
                                ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                if (AITimer++ >= 30 || NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3))
                                {
                                    int tilePosY = BaseWorldGen.GetFirstTileFloor((int)player.Center.X / 16, (int)player.Center.Y / 16);
                                    Shoot(new Vector2(player.Center.X, (tilePosY * 16) + 55), ProjectileType<FoolBoss_Pillar>(), 0, Vector2.Zero, player.whoAmI, 40);

                                    SwapAnimation(P2_UP_SPELL);

                                    NPC.velocity.X = 0;
                                    AITimer = 0;
                                    TimerRand = 4;
                                    NPC.netUpdate = true;
                                }
                                break;
                            // Launch Pillar
                            case 4:
                                if (AITimer <= 60)
                                {
                                    Vector2 camPos = Vector2.Lerp(NPC.Center, RedeHelper.CenterPoint(NPC.Center, player.Center), EaseFunction.EaseQuadInOut.Ease(AITimer / 60f));
                                    ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);
                                }
                                else
                                {
                                    ScreenPlayer.CutsceneLock(player, RedeHelper.CenterPoint(NPC.Center, player.Center), ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);
                                }

                                NPC.LookAtEntity(player);

                                if (AITimer++ <= 20)
                                    magicOpacity += .05f;
                                else
                                    magicOpacity -= .1f;

                                afterimageOpacity -= .06f;

                                if (AITimer >= 70)
                                {
                                    NPC.velocity.X = 0;

                                    SwapAnimation(P2_SIDE_SPELL);

                                    TimerRand = 5;
                                    AITimer = 0;
                                    break;
                                }
                                break;
                            // Time Freeze
                            case 5:
                                ScreenPlayer.CutsceneLock(player, RedeHelper.CenterPoint(NPC.Center, player.Center), ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                NPC.LookAtEntity(player);
                                if (AITimer++ == 6 * 5)
                                {
                                    magicOpacity = 2;
                                    if (!Main.dedServ)
                                    {
                                        SoundEngine.PlaySound(CustomSounds.HeavyMagic1.WithPitchOffset(.2f), NPC.position);
                                        SoundEngine.PlaySound(CustomSounds.ClockRing.WithVolumeScale(2f), NPC.position);
                                    }

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 800f);

                                        Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                        succModProj.effectColor = Color.Gold;

                                        succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 120f, 1800f);

                                        succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                        succModProj.effectColor = Color.LightGreen;
                                    }

                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 40;

                                    foreach (Player allPlayer in Main.ActivePlayers)
                                    {
                                        if (allPlayer.dead)
                                            continue;

                                        SoundEngine.PlaySound(CustomSounds.TemporalGears, allPlayer.position);
                                        allPlayer.AddBuff(BuffType<TimeFrozenDebuff>(), 1200);
                                    }
                                    foreach (NPC allNPCs in Main.ActiveNPCs)
                                    {
                                        if (!allNPCs.friendly)
                                            continue;

                                        SoundEngine.PlaySound(CustomSounds.TemporalGears, allNPCs.position);
                                        allNPCs.GetGlobalNPC<TimeStopNPC>().ResetRotation();
                                        allNPCs.AddBuff(BuffType<TimeFrozenDebuff>(), 1200);
                                    }
                                }
                                if (AITimer >= 6 * 5)
                                {
                                    NPC.frameCounter = 0;
                                    clockOpacity += .1f;
                                }

                                magicOpacity -= .1f;

                                if (AITimer >= 120)
                                {
                                    NPC.velocity.X = 0;
                                    SwapAnimation(P2_UP_SPELL);

                                    AITimer = 0;
                                    TimerRand = 6;
                                    NPC.netUpdate = true;
                                }
                                break;
                            // Stomp Upwards
                            case 6:
                                ScreenPlayer.CutsceneLock(player, RedeHelper.CenterPoint(NPC.Center, player.Center), ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                clockOpacity += .1f;
                                magicOpacity -= .1f;

                                AITimer++;
                                NPC.frameCounter = 0;
                                if (AITimer >= 20)
                                {
                                    AITimer = 0;
                                    SwapAnimation(P2_ANI);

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
                                    TimerRand = 7;
                                    NPC.netUpdate = true;
                                }
                                break;
                            // Float
                            case 7:
                                player.RedemptionScreen().cutscene = true;
                                magicOpacity += .1f;
                                NPC.LookAtEntity(player);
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
                                    NPC.velocity.Y *= .5f;

                                    NPC.noGravity = true;
                                    NPC.position.Y = MathHelper.Lerp(NPC.position.Y, player.Center.Y, .04f);
                                }

                                if (AITimer >= 60)
                                {
                                    // Kick!
                                    SwapAnimation(P2_KICK);

                                    NPC.noGravity = true;
                                    NPC.velocity = NPC.DirectionTo(player.Center) * 60;

                                    AITimer = 0;
                                    TimerRand = 8;
                                    NPC.netUpdate = true;
                                }
                                break;
                            // Kick
                            case 8:
                                NPC.rotation = -MathHelper.PiOver2;
                                player.RedemptionScreen().cutscene = true;

                                afterimageOpacity = 1;
                                if (NPC.Center.X > player.Center.X)
                                {
                                    if (!Main.dedServ)
                                    {
                                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                                        Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool1")] = 0f;
                                        Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence")] = 1f;
                                    }

                                    RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(player.Center, NPC.Center), Color.LightSeaGreen, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");
                                    RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(player.Center, NPC.Center), Color.MediumSeaGreen, 0, 0, noDust: true, scale: 5, tex: "Redemption/Textures/BigFlare");

                                    for (float i = -8; i < 9; i += .15f)
                                    {
                                        var scale = (16 - MathF.Abs(i)) * 0.1f;
                                        var squish = (16 - MathF.Abs(i)) * (0.8f + 0.4f * Main.rand.NextFloat());
                                        var angle = i * 0.05f + 0.015f * Main.rand.NextFloat();
                                        var speed = 20 + 5 * Main.rand.NextFloat();
                                        var vel = NPC.velocity.SafeNormalize(default).RotatedBy(angle);
                                        var pos = NPC.Center + vel * speed * 0.8f * (16 - MathF.Abs(i));
                                        RedeParticleManager.CreateImpactParticle(pos, vel * 10, scale, new Color(40, 255, 40, 255), 2, -0.75f, squish, 2, 80);
                                    }

                                    SoundEngine.PlaySound(CustomSounds.HeavyMagic1, NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.StoneBlast.WithPitchOffset(-1f), NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.SmashCriticalHit.WithPitchOffset(-0.3f), NPC.position);

                                    player.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                                    player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 100;
                                    foreach (Projectile proj in Main.ActiveProjectiles)
                                    {
                                        if (proj.owner != Main.myPlayer)
                                            continue;

                                        if (proj.ownerHitCheck || player.heldProj == proj.whoAmI)
                                            proj.Kill();
                                    }
                                    player.ClearBuff(BuffType<TimeFrozenDebuff>());

                                    clockOpacity = 0;

                                    CamPos = ArenaSystem.ArenaOriginWorld + new Vector2((ArenaSystem.ArenaBoundsWorld.Width / 2) - 300, -300);

                                    ArenaSystem.DeactivateArena();

                                    NPC.localAI[0] = 0;
                                    TimerRand = 9;
                                    NPC.netUpdate = true;
                                    break;
                                }
                                break;
                            // Kick Impact
                            case 9:
                                // In PreAI()
                                break;
                            case 10:
                                ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);
                                if (player.RedemptionScreen().interpolantTimer < 100)
                                    player.RedemptionScreen().interpolantTimer += 2;

                                player.RedemptionScreen().customZoom = 2f;

                                NPC.noGravity = false;
                                NPC.velocity.X *= 0.7f;
                                if (AITimer++ >= 10 && player.velocity.X == 0)
                                {
                                    SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-1));
                                    SoundEngine.PlaySound(CustomSounds.StoneBlast.WithPitchOffset(-1));
                                    player.RedemptionScreen().ScreenShakeIntensity += 100;
                                    player.RedemptionScreen().Rumble(10, 20);
                                    player.fullRotation = 0;

                                    RedeDraw.SpawnExplosion(player.Center, Color.LightSeaGreen, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare", rot: MathHelper.PiOver2);
                                    RedeDraw.SpawnExplosion(player.Center, Color.MediumSeaGreen, 0, 0, noDust: true, scale: 5, tex: "Redemption/Textures/BigFlare", rot: MathHelper.PiOver2);

                                    for (int x = 653 + SoullessArea.Offset.X; x < 665 + SoullessArea.Offset.X; x++)
                                    {
                                        for (int y = 222 + SoullessArea.Offset.Y; y < 236 + SoullessArea.Offset.Y; y++)
                                        {
                                            if (Framing.GetTileSafely(x, y).HasTile)
                                            {
                                                for (int i = 0; i < 8; i++)
                                                {
                                                    int d = Dust.NewDust(new Vector2(x, y) * 16, 16, 16, DustType<SlateRubbleDust>(), Scale: Main.rand.NextFloat(1, 1.5f));
                                                    Main.dust[d].fadeIn = 300;
                                                    Main.dust[d].velocity.Y -= Main.rand.Next(1, 4);
                                                    Main.dust[d].velocity.X += Main.rand.Next(-40, 41);
                                                }

                                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(x, y).ToWorldCoordinates(), new Vector2(Main.rand.NextFloat(5, 40), Main.rand.NextFloat(-5, 5)), ProjectileType<VisualTileDebris>(), 0, 0);

                                                WorldGen.KillTile(x, y, false, false, true);
                                            }
                                        }
                                    }

                                    if (RedeBossDowned.foolDeath < 5 && Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        RedeBossDowned.foolDeath = 5;
                                        if (Main.netMode == NetmodeID.Server)
                                            NetMessage.SendData(MessageID.WorldData);
                                    }

                                    if (Main.windSpeedTarget < .8f)
                                        Main.windSpeedTarget = .8f;

                                    AITimer = 0;
                                    TimerRand = 11;
                                    NPC.netUpdate = true;
                                    break;
                                }
                                player.velocity = new Vector2(50, -0.3f);
                                player.fullRotation = player.velocity.X * .01f;
                                break;
                            case 11:
                                ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);
                                player.RedemptionScreen().customZoom = 2f;
                                player.velocity = new Vector2(50, -0.3f);

                                if (AITimer >= 60)
                                {
                                    FadeEffect.StartFadeIn(0.0015, true);
                                    if (Main.windSpeedTarget < .8f)
                                        Main.windSpeedTarget = .8f;
                                }
                                if (AITimer == 60)
                                    SoundEngine.PlaySound(CustomSounds.PortalWub.WithPitchOffset(1));

                                magicOpacity -= 0.1f;
                                if (AITimer++ >= 300)
                                {
                                    magicOpacity = 0;
                                    Vector2 pos1 = new((SoullessArea.Offset.X + 674) * 16, (SoullessArea.Offset.Y + 241) * 16 + 6);
                                    NPC.position = pos1;
                                    SwapAnimation(P2_INTRO2);

                                    AITimer = 0;
                                    TimerRand = 12;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 12:
                                NPC.rotation = 0;

                                if (AITimer++ <= 600)
                                {
                                    Vector2 pos1 = new((SoullessArea.Offset.X + 735) * 16, (SoullessArea.Offset.Y + 204) * 16 + 6);
                                    Vector2 pos2 = new((SoullessArea.Offset.X + 735) * 16, (SoullessArea.Offset.Y + 235) * 16 + 6);

                                    CamPos = Vector2.Lerp(pos1, pos2, EaseFunction.EaseQuadOut.Ease(AITimer / 600f));
                                }
                                else
                                {
                                    if (!Main.dedServ)
                                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool2");

                                    if (AITimer <= 600 + 400)
                                    {
                                        Vector2 pos1 = new((SoullessArea.Offset.X + 735) * 16, (SoullessArea.Offset.Y + 235) * 16 + 6);
                                        Vector2 pos2 = RedeHelper.CenterPoint(NPC.Center, player.Center) - new Vector2(0, 100);

                                        player.RedemptionScreen().customZoom = MathHelper.Lerp(1f, 1.2f, EaseFunction.EaseQuadInOut.Ease((AITimer - 600) / 400f));

                                        CamPos = Vector2.Lerp(pos1, pos2, EaseFunction.EaseQuadInOut.Ease((AITimer - 600) / 400f));

                                        if (!Main.dedServ && player.TryGetModPlayer(out VignettePlayer vignettePlayer3))
                                            vignettePlayer3.SetVignette(0f, 800, 1f * EaseFunction.EaseQuadInOut.Ease((AITimer - 600) / 400f), Color.Black, Vector2.Lerp(player.Center, NPC.Center, 0.7f));
                                    }
                                    else
                                    {
                                        Vector2 pos2 = RedeHelper.CenterPoint(NPC.Center, player.Center) - new Vector2(0, 100);
                                        player.RedemptionScreen().customZoom = 1.2f;
                                        CamPos = pos2;

                                        if (!Main.dedServ && player.TryGetModPlayer(out VignettePlayer vignettePlayer3))
                                            vignettePlayer3.SetVignette(0f, 800, 1f, Color.Black, Vector2.Lerp(player.Center, NPC.Center, 0.7f));
                                    }
                                }
                                ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                player.GetModPlayer<FoolCutscene_Player>().Active = true;
                                player.GetModPlayer<FoolCutscene_Player>().CutsceneType = 1;

                                if (IsEcho)
                                {
                                    if (AITimer > 600)
                                    {
                                        if (!Main.dedServ)
                                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool2B");
                                    }

                                    if (AITimer >= 600 + 400)
                                    {
                                        TimerRand = 16;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                }

                                if (AITimer == 700)
                                {
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.1").Value, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                         .Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.2").Value, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                         .Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.3").Value, Color.White, Color.Gray, voice, .04f, 1.8f, 0.5f, true, bubble: Bubble))
                                         .Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.4").Value, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                         .Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.5").Value, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                         .Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.6").Value, Color.White, Color.Gray, voice, .04f, 1.8f, 0.5f, true, bubble: Bubble))
                                         .Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.7").Value, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                         .Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.8").Value, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                         .Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.9").Value, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 2));
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                break;
                            case 13:
                                Vector2 pos3 = player.Center + new Vector2(250, -258);
                                if (AITimer++ <= 30)
                                {
                                    Vector2 pos1 = RedeHelper.CenterPoint(NPC.Center, player.Center) - new Vector2(0, 100);

                                    CamPos = Vector2.Lerp(pos1, pos3, EaseFunction.EaseQuadOut.Ease(AITimer / 30f));
                                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1.2f, 2.2f, EaseFunction.EaseQuadOut.Ease(AITimer / 30f));
                                }
                                else
                                {
                                    CamPos = pos3;
                                    player.RedemptionScreen().customZoom = 2.2f;
                                }
                                ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                player.GetModPlayer<FoolCutscene_Player>().Active = true;
                                player.GetModPlayer<FoolCutscene_Player>().CutsceneType = 1;

                                if ((int)AITimer == 30)
                                {
                                    NPC.noGravity = true;
                                    NPC.noTileCollide = true;

                                    SwapAnimation(P2_KICK);
                                    NPC.rotation = -MathHelper.PiOver2;
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.Swoosh1, NPC.position);
                                    SoundEngine.PlaySound(CustomSounds.PlungingJavelin, NPC.position);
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

                                    NPC.position = pos3 + new Vector2(-600, -50);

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

                                    NPC.velocity.Y = 3;
                                    NPC.velocity.X = 40;
                                    afterimageOpacity = 1;
                                }
                                foreach (Projectile proj in Main.ActiveProjectiles)
                                {
                                    if (proj.ai[0] == 0 && proj.type != ProjectileType<TimeArtifact>())
                                        continue;

                                    if (NPC.Hitbox.Intersects(proj.Hitbox) || NPC.Center.X > proj.Center.X)
                                    {
                                        proj.ai[0] = 1;
                                        proj.netUpdate = true;
                                    }
                                }
                                if (NPC.Center.X > pos3.X + 200)
                                {
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
                                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);

                                    RedeParticleManager.CreatePulseParticle(NPC.Center + RedeHelper.OffsetWithRotation(NPC, 0, 30), RedeHelper.PolarVector(2, NPC.rotation + MathHelper.PiOver2), NPC.rotation, new Vector2(1.5f, .3f), Color.LightGreen, 5, 1, 16);
                                    RedeParticleManager.CreatePulseParticle(NPC.Center + RedeHelper.OffsetWithRotation(NPC, 0, 30), RedeHelper.PolarVector(4, NPC.rotation + MathHelper.PiOver2), NPC.rotation, new Vector2(.7f, .2f), Color.LightGreen, 5, 1, 16);

                                    SwapAnimation(P2_ANI);

                                    NPC.velocity *= 0;
                                    NPC.velocity.Y -= 9;
                                    NPC.velocity.X -= 5;
                                    NPC.noTileCollide = false;

                                    AITimer = 0;
                                    TimerRand = 14;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 14:
                                if (!Main.dedServ && player.TryGetModPlayer(out VignettePlayer vignettePlayer))
                                    vignettePlayer.SetVignette(0f, 600, 1f, Color.Black, NPC.Center);

                                afterimageOpacity = 1;

                                Vector2 pos4 = NPC.Center;
                                if (AITimer++ <= 120)
                                {
                                    Vector2 pos1 = player.Center + new Vector2(250, -258);
                                    CamPos = Vector2.Lerp(pos1, pos4, EaseFunction.EaseQuadOut.Ease(AITimer / 120f));
                                    player.RedemptionScreen().customZoom = MathHelper.Lerp(2.2f, 1.5f, EaseFunction.EaseQuadInOut.Ease(AITimer / 120f));
                                }
                                else
                                {
                                    CamPos = pos4;
                                    player.RedemptionScreen().customZoom = 1.5f;
                                }
                                ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                player.GetModPlayer<FoolCutscene_Player>().Active = true;
                                player.GetModPlayer<FoolCutscene_Player>().CutsceneType = 1;

                                if (AITimer <= 90)
                                    NPC.rotation = MathHelper.Lerp(-MathHelper.PiOver2, -MathHelper.TwoPi, EaseFunction.EaseQuadOut.Ease(AITimer / 90f));
                                else
                                    NPC.rotation = 0;

                                NPC.velocity.Y += 0.1f;
                                NPC.velocity.X *= .98f;
                                if ((int)AITimer == 60)
                                    SoundEngine.PlaySound(CustomSounds.StoneSlash, NPC.position);
                                if (AITimer >= 60)
                                {
                                    pillarOpacity += 0.1f;
                                    pillarOpacity = MathHelper.Min(pillarOpacity, 1);
                                    if (AITimer < 60 + 40)
                                        pillarPos = NPC.Center + new Vector2(0, MathHelper.Lerp(200, 42, EaseFunction.EaseQuadOut.Ease((AITimer - 60) / 40f)));
                                    else
                                        pillarPos = NPC.Center + new Vector2(0, 42);

                                    if (NPC.velocity.Y > 2)
                                    {
                                        if (RedeBossDowned.foolDeath < 6 && Main.netMode != NetmodeID.MultiplayerClient)
                                        {
                                            RedeBossDowned.foolDeath = 6;
                                            if (Main.netMode == NetmodeID.Server)
                                                NetMessage.SendData(MessageID.WorldData);
                                        }

                                        StompEffect();

                                        NPC.LookAtEntity(player);
                                        SwapAnimation(P2_DOWN_SPELL, true);
                                        NPC.frameCounter = 0;
                                        NPC.frame.Y = 8;
                                        NPC.velocity.Y = 0;

                                        TimerRand = 15;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                }
                                pillarRotation = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 2f) / 20f) + MathHelper.PiOver2;
                                break;
                            case 15:
                                if (AITimer < 270)
                                {
                                    if (!Main.dedServ && player.TryGetModPlayer(out VignettePlayer vignettePlayer2))
                                        vignettePlayer2.SetVignette(0f, 600, 1f, Color.Black, NPC.Center);
                                }

                                if (AITimer <= 150)
                                {
                                    NPC.frameCounter = 0;
                                    NPC.frame.Y = 8;
                                }
                                pillarRotation = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 2f) / 20f) + MathHelper.PiOver2;
                                NPC.rotation = pillarRotation + MathHelper.PiOver2;
                                NPC.Center = pillarPos - RedeHelper.OffsetWithRotation(NPC, 0, -42);

                                pos4 = NPC.Center;
                                CamPos = pos4;
                                player.RedemptionScreen().customZoom = 1.5f;
                                ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                player.GetModPlayer<FoolCutscene_Player>().Active = true;
                                player.GetModPlayer<FoolCutscene_Player>().CutsceneType = 1;

                                if ((int)AITimer++ == 60)
                                {
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, Mod.GetLocalization("Cutscene.Fool.P2.10").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if ((int)AITimer == 160)
                                {
                                    SwapAnimation(P2_CONJURE);
                                }
                                if (AITimer == 270)
                                {
                                    FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Fool2.Name", "Mods.Redemption.TitleCard.Fool2.Modifier", 120, true, Color.LightGreen, Color.LightGreen, Color.LightGreen, Color.LightGreen, "Heart of Epidotra", "musicman");
                                }
                                if (AITimer >= 270)
                                {
                                    if (AITimer++ <= 270 + 150)
                                    {
                                        player.RedemptionScreen().customZoom = MathHelper.Lerp(1.5f, 1f, EaseFunction.EaseQuadOut.Ease((AITimer - 270) / 150f));
                                    }
                                    else
                                    {
                                        player.RedemptionScreen().customZoom = 1f;
                                    }

                                    RedeParticleManager.CreateAdditiveGlowParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.UnitY * -1, new Vector2(1, 0.1f), Color.LightGreen * NPC.Opacity, 16, entity: NPC);
                                    magicOpacity = 2;
                                }
                                if (AITimer >= 420)
                                {
                                    TimerRand = 16;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                                break;
                            case 16:
                                if (IsEcho)
                                {
                                    Vector2 pos2 = RedeHelper.CenterPoint(NPC.Center, player.Center) - new Vector2(0, 100);
                                    player.RedemptionScreen().customZoom = 1.2f;
                                    CamPos = pos2;

                                    if (!Main.dedServ && player.TryGetModPlayer(out VignettePlayer vignettePlayer3))
                                        vignettePlayer3.SetVignette(0f, 800, 1f, Color.Black, Vector2.Lerp(player.Center, NPC.Center, 0.7f));
                                    ScreenPlayer.CutsceneLock(player, CamPos, ScreenPlayer.CutscenePriority.Max, 6000, 6000, 0);

                                    player.GetModPlayer<FoolCutscene_Player>().Active = true;
                                    player.GetModPlayer<FoolCutscene_Player>().CutsceneType = 1;

                                    if (AITimer++ == 0)
                                        FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Fool2.Name", "Mods.Redemption.TitleCard.Fool2.Modifier", 120, true, Color.LightGreen, Color.LightGreen, Color.LightGreen, Color.LightGreen, "Heart of Epidotra", "musicman");

                                    if (AITimer >= 60)
                                    {
                                        if (Main.netMode != NetmodeID.MultiplayerClient)
                                        {
                                            KingdomArea.foolP2RematchReady = true;
                                            KingdomArea.SyncData();
                                        }

                                        AITimer = 0;
                                        TimerRand = 0;
                                        NPC.SetDefaults(NPCType<FoolBoss_P2>());

                                        StompEffect();
                                        NPC.velocity = new Vector2(10, -20);
                                    }
                                    break;
                                }

                                AITimer = 0;
                                TimerRand = 0;
                                NPC.SetDefaults(NPCType<FoolBoss_P2>());
                                if (NPC.ModNPC is FoolBoss_P2 fool2)
                                {
                                    fool2.skipMusic = true;
                                }

                                StompEffect();
                                NPC.velocity = new Vector2(10, -20);
                                break;
                        }
                    }
                    break;
            }
            eyeFlareOpacity -= .1f;
            afterimageOpacity = MathHelper.Clamp(afterimageOpacity, 0, 1);
            magicOpacity = MathHelper.Clamp(magicOpacity, 0, 1);
            eyeFlareOpacity = MathHelper.Clamp(eyeFlareOpacity, 0, 1);
            clockOpacity = MathHelper.Clamp(clockOpacity, 0, 1);
            handRot = MathHelper.Lerp(0, MathHelper.PiOver2, TimerRand2 / 1800);
        }
        public override void PostAI()
        {
            Lighting.AddLight(NPC.Center, .5f, .5f, .5f);
            if (AIState == ActionState.Defeat && RedeWorld.GetAlignment() < 0 && TimerRand == 9)
                return;
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
            }
            oldPos[0] = NPC.Center;
            oldrot[0] = NPC.rotation;

            SlashHitboxes();
            if (AIState == ActionState.Defeat && TimerRand == 2 && AITimer >= 80)
                return;
            AnimationFrames();
        }
    }
}