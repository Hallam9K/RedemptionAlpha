using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.UI.ChatUI;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public partial class FoolBoss_P2
    {
        bool IsEcho => RedeBossDowned.foolDeath >= 7;

        public void SlashHitboxes()
        {
            Rectangle newRect = default;
            bool parryActive = false;
            if (aniType is CHARGE_SLASH && AIState != ActionState.ChronoBlitz)
            {
                if (NPC.frame.Y is 3)
                {
                    newRect = new((int)NPC.position.X - 78, (int)NPC.position.Y - 10, 154, 100);
                    if (NPC.direction == 1)
                        newRect.X += newRect.Width / 4;

                    ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                    DamageInHitbox(newRect, NPC.damage, 6, parried);
                    parryActive = true;
                }
            }
            if (aniType is FORWARD_SPIKE)
            {
                if (NPC.frame.Y is 4)
                {
                    Vector2 hitboxOrigin = NPC.Center + new Vector2(40 * NPC.spriteDirection, -3);
                    newRect = new((int)hitboxOrigin.X - (86 / 2), (int)hitboxOrigin.Y - (114 / 2), 86, 114);

                    ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                    DamageInHitbox(newRect, NPC.damage, 6, parried);
                    parryActive = true;
                }
            }
            if (AIState == ActionState.MidairMove)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<FoolBoss_P2_EmeraldGreatblade>())
                        continue;

                    if (proj.Redemption().swordHitbox != default && proj.hostile)
                    {
                        newRect = proj.Redemption().swordHitbox;
                        parryActive = true;
                    }
                    break;
                }
            }
            NPC.Redemption().CreateParryWindow(newRect, ref parryActive);
        }
        List<ActionState> patternUsedList = new();
        void AttackChoice()
        {
            player = GetAnyPlayerTarget();

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (AIState == ActionState.Idle)
            {
                //possible pattern that start from the floor
                List<ActionState> attacks;
                if (phase <= 0)
                    attacks = [ActionState.MidairMove, ActionState.RapidStabs, ActionState.DrillRush, ActionState.EmeraldSlab, ActionState.EmeraldGleam, ActionState.EmeraldWardTrap, ActionState.EmeraldGreatblade];
                else
                    attacks = [ActionState.MidairMove, ActionState.EmeraldSlab, ActionState.EmeraldWardTrap, ActionState.EmeraldGreatblade, ActionState.TimeBubble, ActionState.EmeraldGrab, ActionState.EmeraldSkewer, ActionState.ChronoBlitzLite, ActionState.RapidDrillRush, ActionState.GiantEmeraldPillar];

                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type == ProjectileType<FoolBoss_P2_WardTrap>())
                    {
                        attacks.Remove(ActionState.EmeraldWardTrap);
                        attacks.Remove(ActionState.ChronoBlitzLite);
                    }

                    if (proj.type == ProjectileType<FoolBoss_P2_TimeBubble>())
                        attacks.Remove(ActionState.TimeBubble);

                    if (proj.type == ProjectileType<FoolBoss_P2_GiantCrystalPillar>() || proj.type == ProjectileType<FoolBoss_P2_GiantCrystalPillar_Horizontal>())
                        attacks.Remove(ActionState.GiantEmeraldPillar);
                }
                //prevent emerald grab
                if (MathF.Abs(NPC.position.X - attacker.Center.X) < 100 || !NPC.HasPlayerTarget)
                {
                    attacks.Remove(ActionState.EmeraldGrab);
                }
                // Lite Chrono Blitz is rarer
                if (!Main.rand.NextBool(5))
                {
                    attacks.Remove(ActionState.ChronoBlitzLite);
                }
                //prevent unpleasant wall jump chase
                if (wallJumped || NPC.DistanceSQ(attacker.Center) < 500 * 500)
                {
                    attacks.Remove(ActionState.MidairMove);
                }
                //use jump if nothing left to select
                if (attacks.Count == 0)
                    attacks.Add(ActionState.MidairMove);

                foreach (ActionState action in patternUsedList)
                    attacks.Remove(action);
                if (patternUsedList.Count >= 3)
                    patternUsedList.RemoveAt(0);
                ActionState attackChoice = Utils.Next(Main.rand, attacks);

                //phase transition
                if (phase <= 0 && NPC.life < NPC.lifeMax * 6 / 10)
                    attackChoice = ActionState.ChronoBlitz;
                if (phase == 1 && NPC.life < NPC.lifeMax / 10)
                    attackChoice = ActionState.EmeraldGleam;

                //choose slab kick
                int slabExist = 0;
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<FoolBoss_P2_Emerald_Slab>())
                        continue;

                    slabExist = 1;
                    if (proj.velocity.Length() < 4f && proj.ai[0] <= 2)
                    {
                        if (NPC.Center.Distance(proj.Center) < 500)
                            attackChoice = ActionState.EmeraldSlab;
                    }
                }
                //choose basalt throw
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<FoolBoss_P2_Basalt>())
                        continue;

                    if (!(proj.ai[0] >= 60 && proj.localAI[0] == 2))
                        continue;

                    attackChoice = ActionState.ThrowBasalts;
                    break;
                }
                //choose greatblade slash
                bool greatBlade = false;
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<FoolBoss_P2_EmeraldGreatblade>())
                        continue;

                    attackChoice = ActionState.EmeraldGreatblade;
                    greatBlade = true;
                    break;
                }
                //attackChoice = ActionState.Phase3Transition;

                switch (attackChoice)
                {
                    case ActionState.MidairMove:
                        AIState = ActionState.MidairMove;
                        ResetVars(1, CalculateDirection(true));
                        break;
                    case ActionState.RapidStabs:
                        AIState = ActionState.RapidStabs;
                        ResetVars();
                        break;
                    case ActionState.DrillRush:
                        AIState = ActionState.DrillRush;
                        ResetVars();
                        break;
                    case ActionState.EmeraldSlab:
                        AIState = ActionState.EmeraldSlab;
                        ResetVars(slabExist);
                        break;
                    case ActionState.EmeraldGleam:
                        AIState = ActionState.EmeraldGleam;
                        ResetVars();
                        break;
                    case ActionState.EmeraldWardTrap:
                        AIState = ActionState.EmeraldWardTrap;
                        ResetVars();
                        break;
                    case ActionState.EmeraldGreatblade:
                        AIState = ActionState.EmeraldGreatblade;
                        ResetVars(!greatBlade ? 0 : 4);
                        break;
                    case ActionState.TimeBubble:
                        AIState = ActionState.TimeBubble;
                        ResetVars();
                        break;
                    case ActionState.ThrowBasalts:
                        AIState = ActionState.ThrowBasalts;
                        ResetVars();
                        break;
                    case ActionState.GiantEmeraldPillar:
                        AIState = ActionState.GiantEmeraldPillar;
                        ResetVars(Main.rand.Next(2));
                        break;
                    case ActionState.EmeraldGrab:
                        AIState = ActionState.EmeraldGrab;
                        ResetVars();
                        break;
                    case ActionState.ChronoBlitz:
                        AIState = ActionState.ChronoBlitz; //will only happen on phase 3 transition
                        ResetVars();
                        break;
                    case ActionState.Phase3Transition:
                        AIState = ActionState.Phase3Transition;
                        ResetVars();
                        break;
                    case ActionState.ChronoBlitzLite:
                        AIState = ActionState.ChronoBlitzLite;
                        ResetVars();
                        break;
                    case ActionState.RapidDrillRush:
                        AIState = ActionState.RapidDrillRush;
                        ResetVars();
                        break;
                    case ActionState.EmeraldSkewer:
                        AIState = ActionState.EmeraldSkewer;
                        ResetVars();
                        break;
                }

                patternUsedList.Add(attackChoice);
            }
            else if (AIState == ActionState.Wall_Idle)
            {
                //possible pattern that start from the wall
                List<ActionState> attacks;
                if (phase <= 0)
                    attacks = [ActionState.EmeraldStream, ActionState.PsychicSlash, ActionState.EmeraldSlab, ActionState.EmeraldGreatblade, ActionState.RapidStabs, ActionState.EmeraldWardTrap, ActionState.EmeraldGleam, ActionState.ChargeSlash, ActionState.DrillRush, ActionState.DownwardThrust];
                else
                    attacks = [ActionState.EmeraldStream, ActionState.PsychicSlash, ActionState.EmeraldSlab, ActionState.EmeraldGreatblade, ActionState.TimeBubble, ActionState.EmeraldWardTrap, ActionState.EmeraldSkewer, ActionState.ChronoBlitzLite, ActionState.RapidDrillRush, ActionState.GiantEmeraldPillar];

                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type == ProjectileType<FoolBoss_P2_Basalt>())
                        attacks.Remove(ActionState.DownwardThrust);

                    if (proj.type == ProjectileType<FoolBoss_P2_TimeBubble>())
                        attacks.Remove(ActionState.TimeBubble);

                    if (proj.type == ProjectileType<FoolBoss_P2_WardTrap>())
                    {
                        attacks.Remove(ActionState.EmeraldWardTrap);
                        attacks.Remove(ActionState.ChronoBlitzLite);
                    }

                    if (proj.type == ProjectileType<FoolBoss_P2_GiantCrystalPillar>() || proj.type == ProjectileType<FoolBoss_P2_GiantCrystalPillar_Horizontal>())
                        attacks.Remove(ActionState.GiantEmeraldPillar);
                }
                //prevent emerald grab
                if (MathF.Abs(NPC.position.X - attacker.Center.X) < 100 || !NPC.HasPlayerTarget)
                {
                    attacks.Remove(ActionState.EmeraldGrab);
                }
                //prevent immediate downward thrust
                if (MathF.Abs(NPC.position.X - attacker.Center.X) < 100)
                {
                    attacks.Remove(ActionState.DownwardThrust);
                }
                // Lite Chrono Blitz is rarer
                if (!Main.rand.NextBool(5))
                    attacks.Remove(ActionState.ChronoBlitzLite);
                //prevent unpleasant wall jump chase
                if (wallJumped || NPC.DistanceSQ(attacker.Center) < 500 * 500)
                {
                    attacks.Remove(ActionState.MidairMove);
                }
                //use jump if nothing left to select
                if (attacks.Count == 0)
                    attacks.Add(ActionState.MidairMove);
                //cast barrier rarely
                if (NPC.RedemptionGuard().GuardBroken && Main.rand.NextBool(10))
                    attacks.Add(ActionState.CastBarrier);

                foreach (ActionState action in patternUsedList)
                    attacks.Remove(action);
                if (patternUsedList.Count >= 3)
                    patternUsedList.RemoveAt(0);
                ActionState attackChoice = Utils.Next(Main.rand, attacks);

                //phase transition
                if (phase <= 0 && NPC.life < NPC.lifeMax * 6 / 10)
                    attackChoice = ActionState.ChronoBlitz;
                if (phase == 1 && NPC.life < NPC.lifeMax / 10)
                    attackChoice = ActionState.TimeBubble;

                //choose slab kick
                int slabExist = 0;
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<FoolBoss_P2_Emerald_Slab>())
                        continue;

                    slabExist = 1;
                    if (proj.velocity.Length() < 4f && proj.ai[0] <= 2)
                    {
                        if (NPC.Center.Distance(proj.Center) < 500)
                            attackChoice = ActionState.EmeraldSlab;
                    }
                }
                //choose basalt throw
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<FoolBoss_P2_Basalt>())
                        continue;

                    if (!(proj.ai[0] >= 60 && proj.localAI[0] == 2))
                        continue;

                    attackChoice = ActionState.ThrowBasalts;
                    break;
                }
                //choose greatblade slash
                bool greatBlade = false;
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<FoolBoss_P2_EmeraldGreatblade>())
                        continue;

                    attackChoice = ActionState.EmeraldGreatblade;
                    greatBlade = true;
                    break;
                }

                switch (attackChoice)
                {
                    case ActionState.MidairMove:
                        AIState = ActionState.MidairMove;
                        ResetVars();
                        break;
                    case ActionState.RapidStabs:
                        AIState = ActionState.RapidStabs;
                        ResetVars();
                        break;
                    case ActionState.ChargeSlash:
                        AIState = ActionState.ChargeSlash;
                        ResetVars();
                        break;
                    case ActionState.DrillRush:
                        AIState = ActionState.DrillRush;
                        ResetVars(0, 1);
                        break;
                    case ActionState.EmeraldStream:
                        AIState = ActionState.EmeraldStream;
                        ResetVars();
                        break;
                    case ActionState.PsychicSlash:
                        AIState = ActionState.PsychicSlash;
                        ResetVars();
                        break;
                    case ActionState.CastBarrier:
                        AIState = ActionState.CastBarrier;
                        ResetVars();
                        break;
                    case ActionState.EmeraldSlab:
                        AIState = ActionState.EmeraldSlab;
                        ResetVars(slabExist, 1);
                        break;
                    case ActionState.ForwardSpike:
                        AIState = ActionState.ForwardSpike;
                        ResetVars();
                        break;
                    case ActionState.DownwardThrust:
                        AIState = ActionState.DownwardThrust;
                        ResetVars();
                        break;
                    case ActionState.ThrowBasalts:
                        AIState = ActionState.ThrowBasalts;
                        ResetVars(0, 1);
                        break;
                    case ActionState.EmeraldGreatblade:
                        AIState = ActionState.EmeraldGreatblade;
                        ResetVars(!greatBlade ? 0 : 4);
                        break;
                    case ActionState.TimeBubble:
                        AIState = ActionState.TimeBubble;
                        ResetVars(0, 1);
                        break;
                    case ActionState.EmeraldWardTrap:
                        AIState = ActionState.EmeraldWardTrap;
                        ResetVars(0, 1);
                        break;
                    case ActionState.EmeraldGrab:
                        AIState = ActionState.EmeraldGrab;
                        ResetVars(0, 1);
                        break;
                    case ActionState.ChronoBlitz:
                        AIState = ActionState.ChronoBlitz; //will only happen on phase 3 transition
                        ResetVars();
                        break;
                    case ActionState.Phase3Transition:
                        AIState = ActionState.Phase3Transition;
                        ResetVars();
                        break;
                    case ActionState.ChronoBlitzLite:
                        AIState = ActionState.ChronoBlitzLite;
                        ResetVars(0, 1);
                        break;
                    case ActionState.GiantEmeraldPillar:
                        AIState = ActionState.GiantEmeraldPillar;
                        ResetVars(Main.rand.Next(2), 1);
                        break;
                    case ActionState.RapidDrillRush:
                        AIState = ActionState.RapidDrillRush;
                        ResetVars(0, 1);
                        break;
                    case ActionState.EmeraldSkewer:
                        AIState = ActionState.EmeraldSkewer;
                        ResetVars(0, 1);
                        break;
                }

                patternUsedList.Add(attackChoice);
            }
        }
        void ResetVars(float timerRand = 0, float attackVariant = 0)
        {
            //Main.NewText(AIState.ToString() + TimerRand.ToString() + AttackVariant.ToString() + AITimer.ToString());
            AITimer = AITimer >= 0 ? 0 : AITimer;
            TimerRand = timerRand;
            AttackVariant = attackVariant;
            afterimageOpacity = 0;
            clockOpacity = 0;
            attackDelay = 0;
            parried = false;
            NPC.rotation = 0;
            NPC.noTileCollide = false;
            //NPC.noGravity = false;
            NPC.netUpdate = true;
        }

        void StompEffect(Vector2 offset = default)
        {
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
            if (NPC.velocity.Y != 0 && !BaseAI.HitTileOnSide(NPC, 3, false, false))
            {
                RedeParticleManager.CreatePulseParticle(NPC.Center + RedeHelper.OffsetWithRotation(NPC, 0, 30), RedeHelper.PolarVector(2, NPC.rotation + MathHelper.PiOver2), NPC.rotation, new Vector2(1.5f, .3f), Color.LightGreen, 5, 1, 16);
                RedeParticleManager.CreatePulseParticle(NPC.Center + RedeHelper.OffsetWithRotation(NPC, 0, 30), RedeHelper.PolarVector(4, NPC.rotation + MathHelper.PiOver2), NPC.rotation, new Vector2(.7f, .2f), Color.LightGreen, 5, 1, 16);

                if (aniType == IDLE)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y = 5;
                }
                return;
            }
            for (int i = 0; i < 20; i++)
            {
                int dustIndex = Dust.NewDust(NPC.BottomLeft + offset, NPC.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                Main.dust[dustIndex].velocity.Y -= 4f;
                Main.dust[dustIndex].noGravity = false;
            }
            for (int i = 0; i < 30; i++)
            {
                int d = Dust.NewDust(NPC.BottomLeft + offset, NPC.width, 2, DustType<SlateRubbleDust>());
                Main.dust[d].fadeIn = 300;
                Main.dust[d].velocity.Y -= Main.rand.Next(1, 4);
            }
            inAir = true;
            wallClinged = false;
            wallJumped = true;
        }
        void SlideEffect()
        {
            if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_slideSound, out _))
            {
                NPCAudioTracker tracker = new(NPC);
                _slideSound = SoundEngine.PlaySound(CustomSounds.Slide with { Pitch = .2f }, NPC.Center, soundInstance =>
                {
                    soundInstance.Position = NPC.Center;
                    soundInstance.Volume = MathHelper.Clamp(Math.Abs(NPC.velocity.X) / 4f, 0f, .6f);
                    return tracker.IsActiveAndInGame() && (NPC.velocity.X > 1f || NPC.velocity.X < -1f) && NPC.velocity.Y == 0f;
                });
            }

            if (NPC.velocity.X > 4f || NPC.velocity.X < -4f)
            {
                int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                Main.dust[dustIndex].velocity.X += -NPC.velocity.X / 2;
                Main.dust[dustIndex].noGravity = false;

                int d = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>());
                Main.dust[d].fadeIn = 300;
                Main.dust[d].velocity.X += -NPC.velocity.X / 2;
            }
        }
        void EyeGlint(Vector2 offset)
        {
            eyeFlareOffset = offset;
            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = .5f }, attacker.position);
            RedeDraw.SpawnWarningSign(NPC.Top, Color.LightGoldenrodYellow, NPC.velocity, 0.75f, 1);
            eyeFlareOpacity = 1;
        }
        const float rotLimit = MathHelper.PiOver2;
        void SnapToAimingArea()
        {
            //set boundries
            float firingRegionCenter = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
            float minFiringRegion = firingRegionCenter - (rotLimit + .5f) / 2f;
            float maxFiringRegion = firingRegionCenter + (rotLimit + .5f) / 2f;

            //convert rot to equivilent angles within a certian range
            while (NPC.rotation < -(float)Math.PI / 2)
            {
                NPC.rotation += (float)Math.PI * 2f;
            }
            while (NPC.rotation > 3f * (float)Math.PI / 2f)
            {
                NPC.rotation -= (float)Math.PI * 2f;
            }

            //detect if rot points outside the firing area
            if (NPC.rotation > maxFiringRegion || NPC.rotation < minFiringRegion)
            {
                float distFromMin = RedeHelper.AngularDifference(minFiringRegion, NPC.rotation);
                float distFromMax = RedeHelper.AngularDifference(maxFiringRegion, NPC.rotation);

                if (distFromMin < distFromMax)
                    NPC.rotation = minFiringRegion;
                else
                    NPC.rotation = maxFiringRegion;
            }
        }
        private void SwapAnimation(int type = 0, bool noResetFrame = false)
        {
            NPC.frameCounter = 0;
            if (!noResetFrame)
            {
                NPC.frame.Y = 0;
                NPC.frame.X = 0;
            }
            aniType = type;
        }
        void AnimationBeginEffects(Player player)
        {
            Entity attacker = Attacker();

            if (aniType is CHARGE_SLASH && NPC.frame.Y is 2)
            {
                parried = false;
                SoundEngine.PlaySound(CustomSounds.QuickBlade with { Pitch = 0.3f }, NPC.position);
                //SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = -0.3f }, NPC.position);

                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 3;

                Vector2 drawPos = NPC.Center + NPC.velocity * 7;
                Vector2 randVel = Vector2.One.RotatedByRandom(MathHelper.PiOver4);
                RedeParticleManager.CreateSlashParticle(drawPos, randVel * 200, 3f, new(232, 177, 18, 255), 12);
                RedeParticleManager.CreateSlashParticle(drawPos, randVel * 100, 2f, new(242, 245, 191, 255), 12);
                randVel = Vector2.One.RotatedByRandom(MathHelper.PiOver4);
                RedeParticleManager.CreateSlashParticle(drawPos, randVel * 200, 3f, new(232, 177, 18, 255), 12);
                RedeParticleManager.CreateSlashParticle(drawPos, randVel * 100, 2f, new(242, 245, 191, 255), 12);
            }
            if (aniType is FORWARD_SPIKE && NPC.frame.Y is 3)
            {
                parried = false;
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = 0.3f }, NPC.position);
                SoundEngine.PlaySound(CustomSounds.QuickBlade with { Pitch = 0.3f }, NPC.position);
            }
        }
        void IsStuck()
        {
            bool arena = ArenaSystem.ArenaActive && !NPC.Hitbox.Intersects(ArenaSystem.ArenaBoundsWorld);
            bool left = BaseAI.HitTileOnSide(NPC, 0, false, false);
            bool right = BaseAI.HitTileOnSide(NPC, 1, false, false);
            bool up = BaseAI.HitTileOnSide(NPC, 2, false, false);
            bool down = BaseAI.HitTileOnSide(NPC, 3, false, false);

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
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (proj.type != ProjectileType<FoolBoss_P2_EmeraldGreatblade>())
                    continue;
                proj.Kill();
                break;
            }
            NPC.netUpdate = true;
        }
        private void SpawnGreenLightning()
        {
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 5;

            switch (Main.rand.Next(5))
            {
                default:
                    SoundEngine.PlaySound(CustomSounds.Zap1.WithVolumeScale(.4f) with { PitchVariance = .4f }, NPC.position);
                    break;
                case 1:
                    SoundEngine.PlaySound(CustomSounds.Zap2.WithVolumeScale(.3f) with { PitchVariance = .4f }, NPC.position);
                    break;
                case 2:
                    SoundEngine.PlaySound(CustomSounds.Spark1.WithVolumeScale(.4f) with { PitchVariance = .4f }, NPC.position);
                    break;
                case 3:
                    SoundEngine.PlaySound(CustomSounds.ChainCurrents.WithVolumeScale(.4f).WithPitchOffset(.4f) with { PitchVariance = .2f }, NPC.position);
                    break;
                case 4:
                    SoundEngine.PlaySound(CustomSounds.NerveSpasm.WithVolumeScale(.4f).WithPitchOffset(.4f) with { PitchVariance = .2f }, NPC.position);
                    break;
            }

            for (int i = 0; i < 2; i++)
            {
                int maxTime = Main.rand.Next(20, 30);
                Vector2 zapEnd = NPC.Center + RedeHelper.PolarVector(Main.rand.Next(300, 400), RedeHelper.RandomRotation());
                Vector2 direction = zapEnd - NPC.Center;
                ParticleSystem.NewParticle(NPC.Center, direction * 1f, new ElectricParticle(maxTime, 60, 1), Color.LightGreen.WithAlpha(0) * .1f, 1);

                RedeParticleManager.CreateDevilsPactParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(50, 400), RedeHelper.RandomRotation()), Vector2.Zero, 5f, Color.LightGreen.WithAlpha(0), 294);
                RedeParticleManager.CreateSimpleStarParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(50, 400), RedeHelper.RandomRotation()), Vector2.Zero, 1f, Color.LightGreen.WithAlpha(0), 1, 0.98f, 20);
            }
            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
            {
                PositionInWorld = NPC.RandAreaInEntity(),
                MovementVector = Vector2.Zero
            });
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    NPC.frame.Y = 2;
                    break;
                case "b":
                    NPC.frame.Y = 1;
                    break;
                case "c":
                    AITimer = 0;
                    TimerRand = 3;
                    NPC.netUpdate = true;
                    break;
                case "d":
                    AITimer = 10000;
                    NPC.netUpdate = true;
                    break;
                case "e":
                    TimerRand = 4;
                    NPC.netUpdate = true;
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 9999;
        }
    }
}
