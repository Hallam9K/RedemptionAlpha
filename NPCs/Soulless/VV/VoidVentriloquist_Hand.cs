using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs.Kingdom;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class VoidVentriloquist_Hand : ModNPC
    {
        public enum ActionState
        {
            Idle,
            Raised,
            PickPuppet,
            PickPuppetOffstage,
            IdleStrung,
            ActionMovement,
            ActionWait,
            ActionSuccess,
            ActionFail,
            IdleWaveY,
            ShadeRain,
            CoverFace,
            IdleSpin,
            WipeTear,
            MarionettePlayer,
            MarionetteFreed
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float HandID => ref NPC.ai[2];
        public ref float BossWhoAmI => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 26000;
            NPC.damage = 120;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 36;
            NPC.height = 38;
            NPC.SpawnWithHigherTime(30);
            NPC.alpha = 255;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
            NPC.HitSound = SoundID.NPCHit49;
            NPC.DeathSound = SoundID.NPCDeath51;
            NPC.boss = true;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossVV");
        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsOverPlayers.Add(index);
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 20; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 50; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 2.6f;
                }
            }
        }

        List<Vector2> movePositions = new();
        Projectile strungPuppet;
        Vector2 oldPos;
        bool changeMusic;
        public override void AI()
        {
            Player player = Main.player[NPC.target];

            NPC boss = Main.npc[(int)BossWhoAmI];
            if (!boss.active || boss.type != NPCType<VoidVentriloquist>())
            {
                NPC.active = false;
                return;
            }
            if (!changeMusic && boss.ai[0] == 12 && !Main.dedServ)
            {
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Stalker2");
                changeMusic = true;
            }

            NPC.target = boss.target;

            Vector2 limbOrigin = boss.Center - new Vector2(0, 30);
            int steps = (int)limbOrigin.Distance(NPC.Center) / 8;
            for (int i = 0; i < steps; i++)
            {
                float t = (float)i / steps;
                Vector2 halfway = Vector2.Lerp(limbOrigin, NPC.Center, 0.5f) + new Vector2(0, 40);
                Vector2 position = Vector2.Lerp(Vector2.Lerp(limbOrigin, halfway, t), Vector2.Lerp(halfway, NPC.Center, t), t);
                
                if (Main.rand.NextBool(2))
                    RedeParticleManager.CreateSoullessParticle(position, RedeHelper.Spread(.5f), .7f, new Color(24, 28, 38) * NPC.Opacity, Main.rand.Next(10, 40), 0, Layer.BeforeNPCs);
            }

            if (NPC.DespawnHandler(1, 10))
                return;

            switch (AIState)
            {
                case ActionState.Idle:
                    NPC.LookAtEntity(boss, true);

                    AITimer = 0;
                    NPC.frame.X = HandID is 1 or 3 ? 1 : 0;
                    NPC.MoveToVector2(boss.Center + HandDefaultPos(), 40);

                    NPC.alpha = boss.alpha;
                    break;
                case ActionState.Raised:
                    NPC.LookAtEntity(boss, true);

                    NPC.frame.X = 0;
                    NPC.MoveToVector2(boss.Center + HandRaisedPos(), 40);

                    NPC.alpha = boss.alpha;
                    break;
                case ActionState.PickPuppet:
                    NPC.LookAtEntity(boss, true);
                    NPC.velocity *= 0;
                    if (strungPuppet != null && strungPuppet.active && strungPuppet.type == ProjectileType<VV_AudiencePuppet>() && strungPuppet.ai[1] == 0)
                    {
                        if (AITimer++ <= 80)
                        {
                            float X = MathHelper.Lerp(oldPos.X, strungPuppet.Center.X, EaseFunction.EaseCubicInOut.Ease(AITimer / 80f));
                            float Y = MathHelper.Lerp(oldPos.Y, strungPuppet.Center.Y - 90, EaseFunction.EaseCubicInOut.Ease(AITimer / 80f));
                            NPC.position.X = X - (NPC.width / 2);
                            NPC.position.Y = Y - (NPC.height / 2);
                        }
                        else
                        {
                            NPC.frame.X = 4;

                            (strungPuppet.ModProjectile as VV_AudiencePuppet).hand = NPC;
                            AITimer = 0;
                            AIState = ActionState.IdleStrung;
                        }
                        break;
                    }
                    if (PickPuppet()) // Picks a random puppet from audience
                    {
                        strungPuppet = Main.projectile[StringedPuppet];
                        oldPos = NPC.Center;
                        NPC.netUpdate = true;
                    }
                    else
                    {
                        // Spawns a puppet from below
                        AIState = ActionState.PickPuppetOffstage;
                    }
                    break;
                case ActionState.PickPuppetOffstage:
                    NPC.LookAtEntity(boss, true);
                    if (AITimer++ < 20)
                    {
                        NPC.velocity.Y -= .2f;
                    }
                    else if (AITimer >= 20 && AITimer < 80)
                    {
                        NPC.frame.X = 1;
                        NPC.velocity.Y += .3f;
                    }
                    if (AITimer == 80)
                    {
                        NPC.frame.X = 6;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            Projectile puppet = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, 90), Vector2.Zero, ProjectileType<VV_AudiencePuppet>(), 0, 0, Main.myPlayer, 0, 0, boss.whoAmI);
                            (puppet.ModProjectile as VV_AudiencePuppet).hand = NPC;
                        }
                        NPC.velocity *= 0f;
                        oldPos = NPC.Center;
                        NPC.netUpdate = true;
                    }
                    if (AITimer > 80)
                    {
                        float X = MathHelper.Lerp(oldPos.X, boss.Center.X + HandDefaultPos().X, EaseFunction.EaseCubicInOut.Ease((AITimer - 121) / 80f));
                        float Y = MathHelper.Lerp(oldPos.Y, boss.Center.Y + HandDefaultPos().Y - 90, EaseFunction.EaseCubicInOut.Ease((AITimer - 121) / 80f));
                        NPC.position.X = X + (NPC.width / 2);
                        NPC.position.Y = Y + (NPC.height / 2);
                    }
                    if (AITimer >= 160)
                    {
                        AITimer = 0;
                        AIState = ActionState.IdleStrung;
                    }
                    break;
                case ActionState.IdleStrung:
                    NPC.LookAtEntity(boss, true);

                    NPC.frame.X = HandID is 1 or 3 ? 6 : 4;
                    NPC.MoveToVector2(boss.Center + HandDefaultPos(), 20);

                    if (NPC.alpha > 0)
                        NPC.alpha -= 5;

                    break;
                case ActionState.ActionMovement:
                    NPC.LookAtEntity(boss, true);
                    if (movePositions == null || movePositions.Count == 0)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, 90), Vector2.Zero, ProjectileType<VV_ActionArrow>(), 0, 0, Main.myPlayer, 0, 0, NPC.whoAmI);

                        Rectangle zone = VoidVentriloquist.TheatreZone;
                        zone.Inflate(-32, -80);

                        int movePoints = 3;
                        if ((boss.ModNPC as VoidVentriloquist).attackPhase == 2)
                            movePoints = 30;
                        for (int i = 0; i < movePoints; i++)
                        {
                            Vector2 movePos;
                            // Position can't be too close to previous position
                            while (true)
                            {
                                movePos = RedeHelper.RandomPointInArea(zone) - new Vector2(0, 90);
                                if (i > 0 && movePos.DistanceSQ(movePositions[i - 1]) < 100 * 100)
                                    continue;
                                break;
                            }
                            movePositions.Add(movePos);
                        }
                    }
                    if (AITimer >= movePositions.Count)
                    {
                        movePositions.Clear();
                        AITimer = 0;
                        AIState = ActionState.ActionWait;
                        NPC.netUpdate = true;
                        break;
                    }

                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.type != ProjectileType<VV_ActionArrow>())
                            continue;

                        if (proj.localAI[0] is 0 && proj.DistanceSQ(NPC.Center + new Vector2(0, 90)) > 40 * 40)
                        {
                            proj.localAI[0] = 1;
                            proj.netUpdate = true;

                            NPC.localAI[0]++;
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, 90), Vector2.Zero, ProjectileType<VV_ActionArrow>(), 0, 0, Main.myPlayer, NPC.localAI[0], 0, NPC.whoAmI);
                            break;
                        }
                    }

                    int posID = (int)AITimer;
                    if (NPC.DistanceSQ(movePositions[posID]) < 60 * 60)
                    {
                        AITimer++;
                        NPC.netUpdate = true;
                        break;
                    }
                    if ((boss.ModNPC as VoidVentriloquist).attackPhase == 2)
                        NPC.Move(movePositions[posID], 30, 2);
                    else
                        NPC.Move(movePositions[posID], 6, 10);
                    break;
                case ActionState.ActionWait:
                    NPC.localAI[0] = 0;
                    NPC.LookAtEntity(boss, true);
                    NPC.velocity *= .9f;

                    bool finished = true;
                    bool safe = false;
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.type != ProjectileType<VV_ActionArrow>())
                            continue;

                        // So long as any arrow isn't green, not considered finished
                        if (proj.localAI[0] != 2)
                            finished = false;

                        // Don't begin until player is in first arrow radius
                        if (proj.localAI[0] is 1 && proj.ai[0] == 0 && proj.DistanceSQ(player.Center) >= 60 * 60)
                        {
                            safe = true;
                            break;
                        }

                        // Give arrows 3 down from current a darker colour
                        if (AITimer - 3 == proj.ai[0] && proj.localAI[0] is 2)
                        {
                            proj.localAI[1] = 1;
                            proj.netUpdate = true;
                        }

                        // Player is in current arrow radius
                        if (AITimer == proj.ai[0] && proj.DistanceSQ(player.Center) < 60 * 60)
                        {
                            safe = true;
                            // Turn arrow green
                            if (proj.localAI[0] is 1)
                            {
                                SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.5f }, player.position);
                                AITimer++;
                                proj.localAI[0] = 2;
                                proj.netUpdate = true;
                                break;
                            }
                            continue;
                        }
                        // Can be safe in radius of 2 arrows down from current
                        if ((AITimer - 1 == proj.ai[0] || AITimer - 2 == proj.ai[0]) && proj.DistanceSQ(player.Center) < 60 * 60)
                        {
                            safe = true;
                            continue;
                        }
                    }
                    if (!safe)
                    {
                        // Outside safe range
                        finished = false;
                        AIState = ActionState.ActionFail;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    // All arrows are green
                    if (finished)
                    {
                        AIState = ActionState.ActionSuccess;
                        AITimer = 0;
                        NPC.netUpdate = true;
                        break;
                    }
                    break;
                case ActionState.ActionSuccess:
                    NPC.LookAtEntity(boss, true);
                    NPC.velocity *= .9f;
                    NPC.frame.X = HandID is 1 or 3 ? 1 : 0;
                    break;
                case ActionState.ActionFail:
                    NPC.LookAtEntity(boss, true);
                    NPC.velocity *= .9f;
                    NPC.frame.X = HandID is 1 or 3 ? 1 : 0;
                    break;
                case ActionState.IdleWaveY:
                    NPC.LookAtEntity(boss, true);

                    NPC.frame.X = NPC.velocity.Y > 0 ? 0 : 1;
                    NPC.MoveToVector2(boss.Center + HandDefaultPos() + new Vector2(0, (float)Math.Sin((AITimer++ + (HandID * 30)) / 70) * 100), 40);

                    NPC.alpha = boss.alpha;
                    break;
                case ActionState.ShadeRain:
                    NPC.LookAtEntity(boss, true);

                    NPC.frame.X = 3;
                    Vector2 targetPos;
                    switch (HandID)
                    {
                        default:
                            targetPos = VoidVentriloquist.TheatreZone.TopLeft();

                            if (NPC.localAI[0] == 0)
                            {
                                if (NPC.Center.X <= targetPos.X)
                                    NPC.localAI[0] = 1;
                            }
                            else
                            {
                                targetPos += new Vector2(VoidVentriloquist.TheatreZone.Width / 4, 0);
                                if (NPC.Center.X >= targetPos.X)
                                    NPC.localAI[0] = 0;
                            }
                            break;
                        case 1:
                            targetPos = VoidVentriloquist.TheatreZone.TopLeft() + new Vector2(VoidVentriloquist.TheatreZone.Width / 4, 0);

                            if (NPC.localAI[0] != 0)
                            {
                                if (NPC.Center.X <= targetPos.X)
                                    NPC.localAI[0] = 0;
                            }
                            else
                            {
                                targetPos += new Vector2(VoidVentriloquist.TheatreZone.Width / 4, 0);
                                if (NPC.Center.X >= targetPos.X)
                                    NPC.localAI[0] = 1;
                            }
                            break;
                        case 2:
                            targetPos = VoidVentriloquist.TheatreZone.TopLeft() + new Vector2(VoidVentriloquist.TheatreZone.Width / 2, 0);

                            if (NPC.localAI[0] == 0)
                            {
                                if (NPC.Center.X <= targetPos.X)
                                    NPC.localAI[0] = 1;
                            }
                            else
                            {
                                targetPos += new Vector2(VoidVentriloquist.TheatreZone.Width / 4, 0);
                                if (NPC.Center.X >= targetPos.X)
                                    NPC.localAI[0] = 0;
                            }
                            break;
                        case 3:
                            targetPos = VoidVentriloquist.TheatreZone.TopLeft() + new Vector2(VoidVentriloquist.TheatreZone.Width * .75f, 0);

                            if (NPC.localAI[0] != 0)
                            {
                                if (NPC.Center.X <= targetPos.X)
                                    NPC.localAI[0] = 0;
                            }
                            else
                            {
                                targetPos += new Vector2(VoidVentriloquist.TheatreZone.Width / 4, 0);
                                if (NPC.Center.X >= targetPos.X)
                                    NPC.localAI[0] = 1;
                            }
                            break;
                    }
                    NPC.Move(targetPos, 6, 10);

                    if (AITimer++ >= 60 && AITimer % 15 == 0 && Main.rand.NextBool(3))
                    {
                        NPC.Shoot(NPC.Center, ProjectileType<VV_ShadeRain>(), NPC.damage, new Vector2(Main.rand.NextFloat(-2, 2), -Main.rand.NextFloat(2, 3)));
                        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = .8f }, NPC.position);
                    }

                    NPC.alpha = boss.alpha;
                    break;
                case ActionState.CoverFace: // No longer covers face because new sprite does that
                    NPC.LookAtEntity(boss, true);

                    AITimer = 0;
                    NPC.frame.X = 1;
                    NPC.MoveToVector2(boss.Center + HandDefaultPos() + RedeHelper.Spread(10), 40);

                    NPC.alpha = boss.alpha;
                    break;
                case ActionState.IdleSpin:
                    NPC.LookAtEntity(boss, true);

                    AITimer += .06f;
                    NPC.frame.X = NPC.velocity.Y > 0 ? 1 : 3;
                    NPC.MoveToVector2(boss.Center + HandDefaultPos() + RedeHelper.PolarVector(50, AITimer), 40);

                    NPC.alpha = boss.alpha;
                    break;
                case ActionState.WipeTear:
                    NPC.LookAtEntity(boss);

                    AITimer = 0;
                    NPC.frame.X = 0;
                    NPC.MoveToVector2(boss.Center + new Vector2(20 * boss.spriteDirection, -39), 40);

                    NPC.alpha = boss.alpha;
                    break;
                case ActionState.MarionettePlayer:
                    NPC.LookAtEntity(boss, true);

                    NPC.velocity *= 0;
                    NPC.frame.X = 4;
                    NPC.MoveToVector2(player.Center + new Vector2(0, -100), 40);
                    if (AITimer++ == 0)
                    {
                        oldPos = NPC.Center;
                        NPC.netUpdate = true;
                    }
                    if (AITimer < 80)
                    {
                        float X = MathHelper.Lerp(oldPos.X, player.Center.X, EaseFunction.EaseCubicIn.Ease(AITimer / 80f));
                        float Y = MathHelper.Lerp(oldPos.Y, player.Center.Y - 90, EaseFunction.EaseCubicIn.Ease(AITimer / 80f));
                        NPC.position.X = X - (NPC.width / 2);
                        NPC.position.Y = Y - (NPC.height / 2);
                    }
                    else
                    {
                        if (AITimer % 4 == 0)
                        {
                            if (arrowFrame == 0)
                                arrowFrame = 1;
                            else
                                arrowFrame = 0;
                        }

                        GrabPlayer grabPlayer = player.GetModPlayer<GrabPlayer>();
                        grabPlayer.BeingGrabbed(NPC.whoAmI, SoundID.Item1 with { Pitch = .5f }, false);

                        player.position = NPC.Center + new Vector2(10 * NPC.spriteDirection, 100) - (player.Size / 2) + RedeHelper.Spread(grabPlayer.StruggleCounter / 20f);
                        player.bodyFrame.Y = 5 * player.bodyFrame.Height;
                        player.legFrame.Y = 5 * player.legFrame.Height;
                        player.direction = NPC.spriteDirection;

                        if (AITimer == 80)
                        {
                            NPC.Shoot(VoidVentriloquist.TheatreZone.Center.ToVector2() + new Vector2(380, 100), ProjectileType<VV_ShadowMaw2>(), (int)(NPC.damage * 1.5f), new Vector2(-1, 0), ai2: NPC.whoAmI);
                            oldPos = NPC.Center;
                            NPC.netUpdate = true;
                        }
                        Vector2 stagePos = VoidVentriloquist.TheatreZone.Center.ToVector2() - new Vector2(300, 0) + RedeHelper.Spread(grabPlayer.StruggleCounter / 20f);
                        if (AITimer >= 80 && AITimer < 140)
                        {
                            float X = MathHelper.Lerp(oldPos.X, stagePos.X, EaseFunction.EaseCubicInOut.Ease((AITimer - 80) / 60f));
                            float Y = MathHelper.Lerp(oldPos.Y, stagePos.Y, EaseFunction.EaseCubicInOut.Ease((AITimer - 80) / 60f));
                            NPC.position.X = X - (NPC.width / 2);
                            NPC.position.Y = Y - (NPC.height / 2);
                        }
                        if (AITimer >= 140 && AITimer < 740)
                        {
                            Vector2 stagePos2 = VoidVentriloquist.TheatreZone.Center.ToVector2() + new Vector2(300, 0) + RedeHelper.Spread(grabPlayer.StruggleCounter / 20f);
                            float X = MathHelper.Lerp(stagePos.X, stagePos2.X, (AITimer - 140) / 600f);
                            float Y = MathHelper.Lerp(stagePos.Y, stagePos2.Y, (AITimer - 140) / 600f);
                            NPC.position.X = X - (NPC.width / 2);
                            NPC.position.Y = Y - (NPC.height / 2);
                        }

                        if (grabPlayer.StruggleCounter >= 80)
                        {
                            grabPlayer.StruggleCounter = 0;
                            AIState = ActionState.MarionetteFreed;
                            AITimer = 0;
                            NPC.netUpdate = true;
                        }
                    }


                    NPC.alpha = boss.alpha;
                    break;
            }
        }
        Vector2 HandDefaultPos()
        {
            return HandID switch
            {
                1 => new(110, 19),
                2 => new(-120, -25),
                3 => new(-110, 19),
                _ => new(120, -25),
            };
        }
        Vector2 HandCoverPos()
        {
            return HandID switch
            {
                1 => new(12, -63),
                2 => new(-2, -53),
                3 => new(-2, -63),
                _ => new(12, -53),
            };
        }
        Vector2 HandRaisedPos()
        {
            return HandID switch
            {
                1 => new(100, -30),
                2 => new(-60, -145),
                3 => new(-100, -30),
                _ => new(60, -145),
            };
        }
        int StringedPuppet;
        bool PickPuppet()
        {
            List<int> puppetWhoAmI = new();
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (proj.ModProjectile == null || proj.ModProjectile is not VV_AudiencePuppet)
                    continue;

                puppetWhoAmI.Add(proj.whoAmI);
            }
            if (puppetWhoAmI.Count == 0 || puppetWhoAmI == null)
                return false;
            StringedPuppet = Utils.Next(Main.rand, puppetWhoAmI);
            return true;
        }

        int arrowFrame;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];

            Rectangle rect = texture.Frame(8, 1, NPC.frame.X, 0);
            Vector2 origin = new(rect.Width / 2 - (16 * NPC.spriteDirection), rect.Height / 2 - 11);
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawCenter = NPC.Center;
            Color color = NPC.GetAlpha(drawColor);

            if (NPC.frame.X is 2 or 6)
                drawCenter.X -= 14 * NPC.spriteDirection;
            if (NPC.frame.X is 4 or 5)
                drawCenter.X -= 12 * NPC.spriteDirection;
            spriteBatch.Draw(texture.Value, drawCenter - screenPos, rect, color, NPC.rotation, origin, NPC.scale, effects, 0f);

            if (AIState is ActionState.MarionettePlayer && AITimer >= 80)
            {
                Asset<Texture2D> struggleArrow = Request<Texture2D>("Redemption/Textures/StruggleArrows");
                Rectangle arrowRect = struggleArrow.Frame(1, 2, 0, arrowFrame);

                spriteBatch.Draw(struggleArrow.Value, drawCenter - new Vector2(-22 * NPC.spriteDirection, 50) - screenPos, arrowRect, Color.White, NPC.rotation, arrowRect.Size() / 2, NPC.scale, effects, 0f);
            }

            return false;
        }
    }
}