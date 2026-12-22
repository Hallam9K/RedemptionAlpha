using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public partial class FoolBoss_P2
    {
        private void DoRapidStab()
        {
            NPC.gravity *= 2;
            switch (TimerRand)
            {
                default:
                    NPC.noGravity = false;
                    NPC.MaxFallSpeedMultiplier *= 5;
                    NPC.gravity *= 2;
                    if (AITimer++ <= 10)
                    {
                        int dustIndex = Dust.NewDust(pillarPos - new Vector2(34 / 2, 112 / 2), 34, 112, DustType<SlateRubbleDust>(), Scale: 1);
                        Main.dust[dustIndex].noGravity = false;

                        int d = Dust.NewDust(pillarPos - new Vector2(34 / 2, 112 / 2), 34, 112, DustType<SlateRubbleDust>());
                        Main.dust[d].fadeIn = 300;

                        NPC.velocity.X *= 0.9f;
                        if (NPC.velocity.Y == 0)
                            NPC.velocity.X = 0;

                        float amount = AITimer / 10f;

                        pillarRotation = 0;
                        pillarOpacity = MathHelper.Lerp(0, 1, amount);
                        pillarPos = Vector2.Lerp(NPC.Center + new Vector2(0, 600), NPC.Center + new Vector2(0, 80), amount);
                        pillarLastPos = pillarPos;
                    }
                    else
                    {
                        if (AITimer <= 10 + 30)
                        {
                            float amount = EaseFunction.EaseCircularOut.Ease((AITimer - 10) / 30f);
                            NPC.rotation = MathHelper.Lerp(0, MathHelper.TwoPi * 2, amount);
                        }

                        if (AITimer <= 10 + 40)
                        {
                            float amount = EaseFunction.EaseCircularOut.Ease((AITimer - 10) / 40f);

                            pillarPos = Vector2.Lerp(pillarLastPos, new Vector2(NPC.Center.X, NPC.Center.Y + 46), amount);
                            pillarRotation = MathHelper.Lerp(0, MathHelper.TwoPi + MathHelper.PiOver2, amount);
                        }
                        else
                        {
                            pillarPos = Vector2.Lerp(pillarPos, new Vector2(NPC.Center.X, NPC.Center.Y + 44), .8f);
                        }
                    }
                    if (AITimer == 10)
                    {
                        NPC.noTileCollide = true;
                        SoundEngine.PlaySound(SoundID.Item14, pillarPos);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = pillarPos;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                        for (int i = 0; i < 40; i++)
                        {
                            int d = Dust.NewDust(pillarPos - new Vector2(34 / 2, 112 / 2), 34, 2, DustType<SlateRubbleDust>(), Scale: 2);
                            Main.dust[d].fadeIn = 300;
                            Main.dust[d].velocity.Y -= Main.rand.Next(3, 15);
                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom, pillarPos);

                        SwapAnimation(IDLE);

                        targetPos = attacker.Center - new Vector2(200 * RedeHelper.RightOfDir(attacker.Center, ArenaSystem.ArenaOriginWorld), 100);
                        NPC.velocity = RedeHelper.GetArcVel(NPC, targetPos, NPC.gravity, 200);

                        StompEffect();
                    }

                    if (AITimer >= 40 && NPC.velocity.Y > 0 && NPC.Center.Y > targetPos.Y)
                    {
                        pillarLastPos = pillarPos;

                        NPC.velocity.Y = 0;
                        StompEffect();
                        SwapAnimation(GROUNDED);

                        NPC.noGravity = true;
                        NPC.noTileCollide = false;
                        NPC.velocity *= 0;

                        AITimer = 0;
                        TimerRand = 1;
                    }
                    break;
                case 1:
                    pillarPos = pillarLastPos;
                    pillarRotation = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 5f) / 10f) + MathHelper.PiOver2;

                    NPC.rotation = pillarRotation - MathHelper.PiOver2;
                    NPC.Center = pillarPos - RedeHelper.OffsetWithRotation(NPC, 0, 44);

                    if (AITimer == 20)
                    {
                        NPC.velocity *= 0;
                        SwapAnimation(RAPID_STAB_PREPARE);
                        NPC.LookAtEntity(attacker);

                        for (int i = 0; i < 3; i++)
                        {
                            Vector2 pos = NPC.Center + new Vector2(40 * NPC.spriteDirection, 10);
                            Vector2 vel = Vector2.UnitX * 15 * NPC.spriteDirection;
                            if (i == 1)
                            {
                                pos.Y -= 10;
                                vel = vel.RotatedBy(-0.4f * NPC.spriteDirection);
                            }
                            else if (i == 2)
                            {
                                pos.Y += 10;
                                vel = vel.RotatedBy(0.4f * NPC.spriteDirection);
                            }
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                int proj = Projectile.NewProjectile(null, pos, vel, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, attacker.whoAmI, ai2: NPC.whoAmI);
                                FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                                telegraph.TeleMaxTime = 15;
                                telegraph.TeleColor = Color.Orange;
                                telegraph.TeleLength = 10;
                                telegraph.TeleWidth = 0.5f;
                            }
                        }
                    }

                    if (AITimer++ > 38)
                    {
                        AITimer = 0;
                        TimerRand = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    pillarPos = pillarLastPos;
                    pillarRotation = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 5f) / 10f) + MathHelper.PiOver2;

                    NPC.rotation = pillarRotation - MathHelper.PiOver2;
                    NPC.Center = pillarPos - RedeHelper.OffsetWithRotation(NPC, 0, 44);

                    if (AITimer == 0)
                    {
                        NPC.velocity *= 0;
                        SwapAnimation(RAPID_STAB);
                    }
                    if (AITimer % 12 == 0)
                    {
                        Vector2 pos = NPC.Center + new Vector2(40 * NPC.spriteDirection, 10);
                        Vector2 vel = Vector2.UnitX * 15 * NPC.spriteDirection;
                        if (AITimer == 12)
                        {
                            pos.Y -= 10;
                            vel = vel.RotatedBy(-0.4f * NPC.spriteDirection);
                        }
                        else if (AITimer == 24)
                        {
                            pos.Y += 10;
                            vel = vel.RotatedBy(0.4f * NPC.spriteDirection);
                        }
                        Shoot(pos, ProjectileType<FoolBoss_P2_RapidStabs_Shockwave>(), NPC.damage, vel, attacker.whoAmI);
                    }
                    if (AITimer++ > 46)
                    {
                        SwapAnimation(STOMP);

                        AITimer = 0;
                        TimerRand = 3;
                    }
                    break;
                case 3:
                    pillarPos = pillarLastPos;
                    if (AITimer++ < 30)
                    {
                        pillarRotation = MathHelper.Lerp(MathHelper.PiOver2, (attacker.Center - NPC.Center).ToRotation(), EaseFunction.EaseCubicOut.Ease(AITimer / 30f));
                        NPC.rotation = pillarRotation - MathHelper.PiOver2;
                        NPC.Center = pillarPos - RedeHelper.OffsetWithRotation(NPC, 0, 44);
                    }
                    if (AITimer == 30)
                    {
                        SwapAnimation(MIDAIR_KICK);

                        NPC.noGravity = false;

                        for (int i = 0; i < 40; i++)
                        {
                            Dust d = Dust.NewDustPerfect(pillarPos + RedeHelper.PolarVector(Main.rand.Next(-112, 112) / 2, pillarRotation + MathHelper.PiOver2), DustType<SlateRubbleDust>(), RedeHelper.PolarVector(Main.rand.NextFloat(10, 30), pillarRotation).RotatedByRandom(.3f), Scale: 2);
                            d.fadeIn = 300;
                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.2f), pillarPos);

                        for (int i = 0; i < 14; i++)
                        {
                            Shoot(pillarPos + RedeHelper.PolarVector(Main.rand.Next(-112, 112) / 2, pillarRotation + MathHelper.PiOver2), ProjectileType<FoolBoss_SlateRocks>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(Main.rand.NextFloat(20, 30), pillarRotation).RotatedByRandom(.3f), Main.rand.Next(4), Main.rand.Next(1, 3));
                        }
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 18;

                        NPC.velocity = RedeHelper.PolarVector(-20, NPC.rotation + MathHelper.PiOver2);
                        StompEffect();

                        pillarOpacity = 0;
                        pillarPos = Vector2.One;
                    }
                    if (AITimer >= 30)
                    {
                        NPC.noGravity = true;

                        if (NPC.velocity.X == 0)
                            NPC.rotation.SlowRotation(0, MathHelper.Pi / 30);
                        else
                            NPC.rotation += NPC.velocity.X / 120;

                        if (AITimer % 80 == 0 && !Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);

                        NPC.velocity.Y += 0.5f;

                        if (Landing())
                        {
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, NPC.position);
                            ResetVars();
                            AITimer = -10;
                            break;
                        }

                        if (AITimer > 60)
                        {
                            AIState = ActionState.MidairMove;
                            StompEffect();
                            ResetVars(1, CalculateDirection());
                            break;
                        }
                    }
                    break;
            }
        }
        private void DoDrillRush(int charge = 40)
        {
            if (AITimer == 0)
            {
                SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-0.5f), NPC.position);
                SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(-0.5f).WithVolumeScale(2f), NPC.position);

                if (AttackVariant == 0)
                {
                    NPC.LookAtEntity(attacker);
                    NPC.velocity = new Vector2(NPC.direction * -4, -6);
                    SwapAnimation(RAPID_STAB_PREPARE);
                }
                else
                    SwapAnimation(WALL_DRILLRUSH);
            }
            if (AITimer < charge)
            {
                for (int i = 0; i < 30; i++)
                {
                    float distance = Main.rand.Next(25) * 4;
                    Vector2 dustRotation = new Vector2(distance, 0f).RotatedBy(MathHelper.ToRadians(i * 12));
                    Vector2 dustPosition = NPC.Center + dustRotation;
                    Vector2 nextDustPosition = NPC.Center + dustRotation.RotatedBy(MathHelper.ToRadians(-4));
                    Vector2 dustVelocity = dustPosition - nextDustPosition + NPC.velocity;
                    if (Main.rand.NextBool(2))
                    {
                        Dust dust = Dust.NewDustPerfect(dustPosition, DustType<DustSpark>(), dustVelocity, 0, Scale: 1.5f);
                        dust.color = !noBlade ? new Color(232, 177, 18) : new Color(18, 255, 150);
                        dust.noGravity = true;
                        dust.alpha += 10;
                        dust.rotation = dustRotation.ToRotation();
                    }
                }

                if (aniType == RAPID_STAB_PREPARE)
                {
                    NPC.LookAtEntity(attacker);
                    if (NPC.velocity.Y == 0)
                        NPC.rotation = 0;
                    else
                        NPC.rotation = (attacker.Center - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? 0 : MathHelper.Pi);
                }

                if (AttackVariant == 0)
                {
                    NPC.velocity.X *= 0.95f;
                    NPC.GravityMultiplier *= 0.5f;
                }

                if (AttackVariant == 1)
                {
                    if (!Collision.CanHit(NPC, attacker) || (NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1))
                    {
                        JumpTo(-1);
                        SwapAnimation(RAPID_STAB_PREPARE);
                        attackDelay = 20;
                        AttackVariant = 0;
                    }
                    else
                    {
                        NPC.noGravity = true;
                        NPC.velocity.Y *= 0;
                    }
                }
            }
            if (AITimer == charge)
            {
                for (int i = 0; i < 30; i++)
                {
                    float distance = Main.rand.Next(25) * 4;
                    Vector2 dustRotation = new Vector2(distance, 0f).RotatedBy(MathHelper.ToRadians(i * 12));
                    Vector2 dustPosition = NPC.Center + dustRotation;
                    Vector2 nextDustPosition = NPC.Center + dustRotation.RotatedBy(MathHelper.ToRadians(-4));
                    Vector2 dustVelocity = dustPosition - nextDustPosition + NPC.velocity;
                    if (Main.rand.NextBool(2))
                    {
                        Dust dust = Dust.NewDustPerfect(dustPosition, DustType<DustSpark>(), dustVelocity, 0, Scale: 1.5f);
                        dust.color = !noBlade ? new Color(232, 177, 18) : new Color(18, 255, 150);
                        dust.noGravity = true;
                        dust.alpha += 10;
                        dust.rotation = dustRotation.ToRotation();
                    }
                }
                if (attackDelay-- > 0)
                    return;

                SwapAnimation(DRILLRUSH);
                SoundEngine.PlaySound(CustomSounds.Swoosh1, NPC.position);

                NPC.Move(attacker.Center, 30, 0);
                NPC.rotation = NPC.velocity.ToRotation() + 1.57f;

                afterimageOpacity = 1;
                for (int k = oldPos.Length - 1; k >= 0; k--)
                    oldRot[k] = NPC.rotation;
            }
            if (AITimer > charge)
            {
                afterimageOpacity *= 0.95f;

                if (NPC.Center.DistanceSQ(attacker.Center) < 500 * 500)
                {
                    float origRotation = NPC.velocity.ToRotation();
                    float targetRotation = NPC.Center.DirectionTo(attacker.Center).ToRotation();
                    origRotation.SlowRotation(targetRotation, .02f);
                    NPC.velocity = origRotation.ToRotationVector2() * 30;
                }
                NPC.rotation = NPC.velocity.ToRotation() + 1.57f;
                NPC.noGravity = true;
                //bounce back when colliding with walls
                int attempt = 0;
                Vector2 collidePos = NPC.position + NPC.velocity;
                while (Collision.SolidCollision(collidePos, NPC.width, NPC.height, false) && attempt < 16 && MathF.Abs(MathF.Cos(NPC.velocity.ToRotation())) > 0.5f)
                {
                    NPC.position.Y -= 2;
                    collidePos.Y -= 2;
                    attempt++;
                    if (attempt >= 16)
                    {
                        if(phase == 0)
                        {
                            SwapAnimation(WALL_IDLE);
                            AIState = ActionState.ChargeSlash;
                            ResetVars(1, 2);
                        }
                        else
                        {
                            NPC.velocity.X *= -0.5f;
                            SwapAnimation(GRAB);
                            AIState = ActionState.EmeraldGrab;
                            ResetVars(1);
                        }
                        return;
                    }
                }
                //bounce back when colliding with floors
                collidePos = NPC.position + NPC.velocity;
                if (Collision.SolidCollision(collidePos, NPC.width, NPC.height, false) && MathF.Abs(MathF.Sin(NPC.velocity.ToRotation())) > 0.5f)
                {
                    NPC.velocity *= -0.5f;
                    NPC.position += NPC.velocity;
                    SwapAnimation(IDLE);
                    AIState = ActionState.MidairMove;
                    ResetVars(2);
                    return;
                }
            }
            if (AITimer++ > charge + 40)
            {
                SwapAnimation(IDLE);
                AIState = ActionState.MidairMove;
                ResetVars(2);
            }
        }
        private void DoRapidDrillRush()
        {
            int charge = 60;
            switch (TimerRand)
            {
                default:
                    if (AITimer == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-0.5f), NPC.position);
                        SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(-0.5f).WithVolumeScale(2f), NPC.position);

                        if (AttackVariant == 0)
                        {
                            NPC.LookAtEntity(attacker);
                            NPC.velocity = new Vector2(NPC.direction * -4, -6);
                            SwapAnimation(MIDAIR_THROW);
                        }
                        else
                        {
                            JumpTo(-1);
                            SwapAnimation(MIDAIR_THROW);
                        }
                    }
                    if (AITimer is 30 or 45 or 52 or 55 or 57 or 59 or 60)
                    {
                        SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-0.5f + AITimer / 60f), NPC.position);
                        SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(-0.5f + AITimer / 60f).WithVolumeScale(2f), NPC.position);
                    }
                    if (AITimer++ < charge)
                    {
                        for (int i = 0; i < 30; i++)
                        {
                            float distance = Main.rand.Next(25) * 4;
                            Vector2 dustRotation = new Vector2(distance, 0f).RotatedBy(MathHelper.ToRadians(i * 12));
                            Vector2 dustPosition = NPC.Center + dustRotation;
                            Vector2 nextDustPosition = NPC.Center + dustRotation.RotatedBy(MathHelper.ToRadians(-4));
                            Vector2 dustVelocity = dustPosition - nextDustPosition + NPC.velocity;
                            if (Main.rand.NextBool(2))
                            {
                                Dust dust = Dust.NewDustPerfect(dustPosition, DustType<DustSpark>(), dustVelocity, 0, Scale: 1.5f);
                                dust.color = !noBlade ? new Color(232, 177, 18) : new Color(18, 255, 150);
                                dust.noGravity = true;
                                dust.alpha += 10;
                                dust.rotation = dustRotation.ToRotation();
                            }
                        }

                        if (aniType == MIDAIR_THROW)
                        {
                            NPC.LookAtEntity(attacker);
                            if (NPC.velocity.Y == 0)
                                NPC.rotation = 0;
                            else
                                NPC.rotation = (attacker.Center - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? 0 : MathHelper.Pi);
                        }

                        NPC.velocity.X *= 0.94f;
                        NPC.GravityMultiplier *= 0.5f;

                        if (AttackVariant == 1)
                        {
                            if (!Collision.CanHit(NPC, attacker) || (NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1))
                            {
                                JumpTo(-1);
                                SwapAnimation(MIDAIR_THROW);
                                AttackVariant = 0;
                            }
                        }
                    }
                    else
                    {
                        AITimer = 20;
                        TimerRand = 1;
                    }
                    break;
                case 1 or 2 or 3 or 4:
                    charge = 20;
                    if(AITimer < 0)
                    {
                        NPC.velocity *= 0.91f;
                    }
                    if (AITimer == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-0.5f), NPC.position);
                        SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(-0.5f).WithVolumeScale(2f), NPC.position);

                        NPC.LookAtEntity(attacker);
                        SwapAnimation(MIDAIR_THROW);
                    }
                    if (AITimer < charge)
                    {
                        for (int i = 0; i < 30; i++)
                        {
                            float distance = Main.rand.Next(25) * 4;
                            Vector2 dustRotation = new Vector2(distance, 0f).RotatedBy(MathHelper.ToRadians(i * 12));
                            Vector2 dustPosition = NPC.Center + dustRotation;
                            Vector2 nextDustPosition = NPC.Center + dustRotation.RotatedBy(MathHelper.ToRadians(-4));
                            Vector2 dustVelocity = dustPosition - nextDustPosition + NPC.velocity;
                            if (Main.rand.NextBool(2))
                            {
                                Dust dust = Dust.NewDustPerfect(dustPosition, DustType<DustSpark>(), dustVelocity, 0, Scale: 1.5f);
                                dust.color = !noBlade ? new Color(232, 177, 18) : new Color(18, 255, 150);
                                dust.noGravity = true;
                                dust.alpha += 10;
                                dust.rotation = dustRotation.ToRotation();
                            }
                        }

                        if (aniType == MIDAIR_THROW)
                        {
                            NPC.LookAtEntity(attacker);
                            if (NPC.velocity.Y == 0)
                                NPC.rotation = 0;
                            else
                                NPC.rotation = (attacker.Center - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? 0 : MathHelper.Pi);
                        }
                        NPC.velocity.X *= 0.9f;
                        NPC.GravityMultiplier *= 0.5f;
                    }
                    if (AITimer == charge)
                    {
                        SwapAnimation(DRILLRUSH);
                        SoundEngine.PlaySound(CustomSounds.Swoosh1, NPC.position);

                        NPC.Move(attacker.Center, 30, 0);
                        NPC.rotation = NPC.velocity.ToRotation() + 1.57f;

                        afterimageOpacity = 1;
                        for (int k = oldPos.Length - 1; k >= 0; k--)
                            oldRot[k] = NPC.rotation;
                    }
                    if (AITimer > charge)
                    {
                        afterimageOpacity *= 0.95f;

                        if (NPC.Center.DistanceSQ(attacker.Center) < 500 * 500)
                        {
                            float origRotation = NPC.velocity.ToRotation();
                            float targetRotation = NPC.Center.DirectionTo(attacker.Center).ToRotation();
                            origRotation.SlowRotation(targetRotation, .02f);
                            NPC.velocity = origRotation.ToRotationVector2() * 30;
                        }
                        NPC.rotation = NPC.velocity.ToRotation() + 1.57f;
                        NPC.noGravity = true;
                        //bounce back when colliding with walls
                        int attempt = 0;
                        Vector2 collidePos = NPC.position + Vector2.UnitX * NPC.velocity.X;
                        while (Collision.SolidCollision(collidePos, NPC.width, NPC.height, false) && attempt < 16 && MathF.Abs(MathF.Cos(NPC.velocity.ToRotation())) > 0.5f)
                        {
                            NPC.position.Y -= 2;
                            collidePos.Y -= 2;
                            attempt++;
                            if (attempt >= 16)
                            {
                                NPC.velocity = -NPC.velocity * 0.5f;
                                SwapAnimation(IDLE);
                                AITimer = -10;
                                TimerRand++;
                                if (TimerRand > 4)
                                {
                                    NPC.velocity *= -0.9f;
                                    SwapAnimation(IDLE);
                                    AIState = ActionState.MidairMove;
                                    ResetVars(2);
                                    return;
                                }
                            }
                        }
                        //bounce back when colliding with floors
                        collidePos = NPC.position + NPC.velocity;
                        if (Collision.SolidCollision(collidePos, NPC.width, NPC.height, false) && MathF.Abs(MathF.Sin(NPC.velocity.ToRotation())) > 0.5f)
                        {
                            NPC.velocity = -NPC.velocity * 0.5f;
                            SwapAnimation(IDLE);
                            AITimer = -10;
                            TimerRand++;
                            if (TimerRand > 4)
                            {
                                NPC.velocity *= -1;
                                NPC.position += NPC.velocity;
                                SwapAnimation(IDLE);
                                AIState = ActionState.MidairMove;
                                ResetVars(2);
                                return;
                            }
                        }
                    }
                    if (AITimer++ > charge + 30)
                    {
                        SwapAnimation(IDLE);
                        AITimer = -10;
                        TimerRand++;
                        if (TimerRand > 4)
                        {
                            SwapAnimation(IDLE);
                            AIState = ActionState.MidairMove;
                            ResetVars(2);
                        }
                    }
                    break;
            }
        }
        private void DoEmeraldGreatBlade()
        {
            switch (TimerRand)
            {
                default:
                    NPC.noGravity = false;
                    NPC.MaxFallSpeedMultiplier *= 5;
                    NPC.gravity *= 2;
                    if (AITimer++ <= 10)
                    {
                        int dustIndex = Dust.NewDust(pillarPos - new Vector2(34 / 2, 112 / 2), 34, 112, DustType<SlateRubbleDust>(), Scale: 1);
                        Main.dust[dustIndex].noGravity = false;

                        int d = Dust.NewDust(pillarPos - new Vector2(34 / 2, 112 / 2), 34, 112, DustType<SlateRubbleDust>());
                        Main.dust[d].fadeIn = 300;

                        NPC.velocity.X *= 0.9f;
                        if (NPC.velocity.Y == 0)
                            NPC.velocity.X = 0;

                        float amount = AITimer / 10f;

                        pillarRotation = 0;
                        pillarOpacity = MathHelper.Lerp(0, 1, amount);
                        pillarPos = Vector2.Lerp(NPC.Center + new Vector2(0, 600), NPC.Center + new Vector2(0, 80), amount);
                        pillarLastPos = pillarPos;
                    }
                    else
                    {
                        if (AITimer <= 10 + 30)
                        {
                            float amount = EaseFunction.EaseCircularOut.Ease((AITimer - 10) / 30f);
                            NPC.rotation = MathHelper.Lerp(0, MathHelper.TwoPi * 2, amount);
                        }

                        if (AITimer <= 10 + 40)
                        {
                            float amount = EaseFunction.EaseCircularOut.Ease((AITimer - 10) / 40f);

                            pillarPos = Vector2.Lerp(pillarLastPos, new Vector2(NPC.Center.X, NPC.Center.Y + 46), amount);
                            pillarRotation = MathHelper.Lerp(0, MathHelper.TwoPi + MathHelper.PiOver2, amount);
                        }
                        else
                        {
                            pillarPos = Vector2.Lerp(pillarPos, new Vector2(NPC.Center.X, NPC.Center.Y + 44), .8f);
                        }
                    }
                    if (AITimer == 10)
                    {
                        NPC.noTileCollide = true;
                        SoundEngine.PlaySound(SoundID.Item14, pillarPos);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = pillarPos;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                        for (int i = 0; i < 40; i++)
                        {
                            int d = Dust.NewDust(pillarPos - new Vector2(34 / 2, 112 / 2), 34, 2, DustType<SlateRubbleDust>(), Scale: 2);
                            Main.dust[d].fadeIn = 300;
                            Main.dust[d].velocity.Y -= Main.rand.Next(3, 15);
                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom, pillarPos);

                        SwapAnimation(IDLE);

                        targetPos = attacker.Center + attacker.velocity - new Vector2(200 * RedeHelper.RightOfDir(attacker.Center, ArenaSystem.ArenaOriginWorld), 100);
                        NPC.velocity = RedeHelper.GetArcVel(NPC, targetPos, NPC.gravity, 200);
                        StompEffect();
                    }

                    if (AITimer >= 40 && NPC.velocity.Y > 0 && NPC.Center.Y > targetPos.Y)
                    {
                        pillarLastPos = pillarPos;

                        NPC.velocity.Y = 0;
                        StompEffect();
                        SwapAnimation(CONJURE_BLADE);

                        NPC.noGravity = true;
                        NPC.noTileCollide = false;
                        NPC.velocity *= 0;

                        AITimer = 0;
                        TimerRand = 1;
                    }
                    break;
                case 1:
                    pillarPos = pillarLastPos;
                    pillarRotation = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 5f) / 10f) + MathHelper.PiOver2;

                    NPC.rotation = pillarRotation - MathHelper.PiOver2;
                    NPC.Center = pillarPos - RedeHelper.OffsetWithRotation(NPC, 0, 44);

                    if (AITimer++ == 25)
                    {
                        NPC.velocity *= 0;
                        Shoot(NPC.Center + new Vector2(NPC.direction * 27, -50), ProjectileType<FoolBoss_P2_EmeraldGreatblade>(), NPC.damage, Vector2.Zero);
                    }
                    if (AITimer > 50 + 25)
                    {
                        SwapAnimation(STOMP);

                        AITimer = 0;
                        TimerRand = 3;
                    }
                    break;
                case 3:
                    pillarPos = pillarLastPos;
                    if (AITimer++ < 30)
                    {
                        pillarRotation = MathHelper.Lerp(MathHelper.PiOver2, (attacker.Center - NPC.Center).ToRotation(), EaseFunction.EaseCubicOut.Ease(AITimer / 30f));
                        NPC.rotation = pillarRotation - MathHelper.PiOver2;
                        NPC.Center = pillarPos - RedeHelper.OffsetWithRotation(NPC, 0, 44);
                    }
                    if (AITimer == 30)
                    {
                        SwapAnimation(MIDAIR_KICK);

                        NPC.noGravity = false;

                        for (int i = 0; i < 40; i++)
                        {
                            Dust d = Dust.NewDustPerfect(pillarPos + RedeHelper.PolarVector(Main.rand.Next(-112, 112) / 2, pillarRotation + MathHelper.PiOver2), DustType<SlateRubbleDust>(), RedeHelper.PolarVector(Main.rand.NextFloat(10, 30), pillarRotation).RotatedByRandom(.3f), Scale: 2);
                            d.fadeIn = 300;
                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.2f), pillarPos);

                        for (int i = 0; i < 14; i++)
                        {
                            Shoot(pillarPos + RedeHelper.PolarVector(Main.rand.Next(-112, 112) / 2, pillarRotation + MathHelper.PiOver2), ProjectileType<FoolBoss_SlateRocks>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(Main.rand.NextFloat(20, 30), pillarRotation).RotatedByRandom(.3f), Main.rand.Next(4), Main.rand.Next(1, 3));
                        }
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 18;

                        NPC.velocity = RedeHelper.PolarVector(-20, NPC.rotation + MathHelper.PiOver2);
                        StompEffect();

                        pillarOpacity = 0;
                        pillarPos = Vector2.One;
                    }
                    if (AITimer >= 30)
                    {
                        NPC.noGravity = true;

                        if (NPC.velocity.X == 0)
                            NPC.rotation.SlowRotation(0, MathHelper.Pi / 30);
                        else
                            NPC.rotation += NPC.velocity.X / 120;

                        if (AITimer % 80 == 0 && !Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);

                        NPC.velocity.Y += 0.5f;

                        var checkUp = 0;
                        while (Collision.SolidCollision(NPC.position, NPC.width, NPC.height, false) && checkUp < 16)
                        {
                            NPC.position.Y -= 16;
                            checkUp++;
                        }

                        if (Landing())
                        {
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, NPC.position);
                            ResetVars();
                            AITimer = -10;
                            break;
                        }

                        if (AITimer > 60)
                        {
                            StompEffect();
                            ResetVars(4);
                            break;
                        }
                    }
                    break;
                case 4:
                    int timerMax = 80;
                    if (AITimer++ == 0)
                    {
                        EyeGlint(Vector2.Zero);
                        targetOffset = Vector2.UnitY * -200;
                        if (wallClinged && !Collision.CanHit(NPC, attacker))
                        {
                            JumpTo(-1);
                            SwapAnimation(IDLE);
                            attackDelay = 30;
                            break;
                        }
                        if (wallClinged && ((NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1)))
                        {
                            JumpTo(-1);
                            SwapAnimation(IDLE);
                            attackDelay = 30;
                            break;
                        }
                        if (MathF.Abs(NPC.Center.Y - attacker.Center.Y) > 300)
                        {
                            NPC.LookAtEntity(attacker);
                            if (wallClinged)
                                JumpTo(-1);
                            else
                            {
                                JumpToWall(-NPC.direction);
                                NPC.velocity.Y *= 1.2f;
                            }
                            SwapAnimation(IDLE);
                            attackDelay = 30;
                            break;
                        }
                        NPC.LookAtEntity(attacker);
                        if (!wallClinged)
                        {
                            JumpToWall(-NPC.direction);
                            NPC.velocity.Y *= 1.2f;
                            NPC.velocity.X *= 0.8f;
                        }
                        attackDelay = 30;
                    }
                    if (AITimer < timerMax)
                    {
                        magicOpacity = 2;

                        if (--attackDelay > 0)
                        {
                            NPC.LookAtEntity(attacker);
                            if (attackDelay < 8)
                                NPC.velocity *= 0.85f;
                            return;
                        }

                        if (aniType != MIDAIR_THROW)
                        {
                            NPC.noGravity = true;
                            StompEffect();
                            SwapAnimation(MIDAIR_THROW);
                        }

                        targetPos.Y += 5;
                        NPC.Move(attacker.Center + targetOffset, 30, 0);
                        NPC.LookByVelocity();

                        if (NPC.DistanceSQ(attacker.Center) < 500 * 500)
                        {
                            foreach (Projectile proj in Main.ActiveProjectiles)
                            {
                                if (!proj.active || proj.type != ProjectileType<FoolBoss_P2_EmeraldGreatblade>())
                                    continue;

                                proj.localAI[0] = 1;
                                proj.localAI[1] = MathHelper.Clamp(MathF.Sqrt(NPC.DistanceSQ(attacker.Center)) * 0.06f, 20, 30);
                                AITimer = timerMax;

                                targetPos = attacker.Center + attacker.velocity - Vector2.UnitY * 100;
                                NPC.Move(targetPos, 30, 0);

                                RedeParticleManager.CreatePulseParticle(NPC.Center, NPC.velocity * -0.2f, NPC.velocity.ToRotation(), new Vector2(.25f, 1), Color.LightGreen, 5, 1, 10);
                            }
                        }
                    }
                    else
                    {
                        AIState = ActionState.MidairMove;
                        ResetVars(2);
                        AITimer = -40;
                        break;
                    }
                    break;
            }
        }

        int attackDelay;
        private void DoChargeSlash()
        {
            NPC.MaxFallSpeedMultiplier *= 5;
            int timerMax = 80;
            switch (TimerRand)
            {
                default:
                    if (AITimer == 0)
                    {
                        NPC.noGravity = true;
                        NPC.velocity *= 0;
                        attackDelay = (int)(30 + 10 * Utils.GetLerpValue(400 * 400, 0, NPC.DistanceSQ(attacker.Center), true));
                        EyeGlint(Vector2.Zero);
                    }
                    if (AITimer++ > attackDelay)
                        ResetVars(1);
                    break;
                case 1:
                    if (AITimer == 0)
                    {
                        SwapAnimation(IDLE);
                        targetOffset = Vector2.UnitY * -300;

                        if (!Collision.CanHit(NPC, attacker) || (NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1))
                        {
                            JumpTo(-1);
                            attackDelay = 40;
                        }

                        if (AttackVariant >= 1)
                        {
                            EyeGlint(Vector2.Zero);
                            SwapAnimation(WALL_IDLE);

                            NPC.noGravity = true;
                            NPC.velocity *= 0;
                            attackDelay = AttackVariant == 1 ? 30 : 8;
                            AITimer++;
                            return;
                        }
                    }
                    if (AITimer++ < timerMax)
                    {
                        targetOffset.Y += 5;
                        if (--attackDelay > 0)
                        {
                            NPC.LookAtEntity(attacker);
                            if (attackDelay < 8)
                                NPC.velocity *= 0.85f;
                            return;
                        }

                        if (aniType != CHARGE_SLASH)
                        {
                            StompEffect();
                            SwapAnimation(CHARGE_SLASH);
                        }
                        NPC.Move(attacker.Center + targetOffset, 30, 0);
                        NPC.LookByVelocity();

                        if (BaseAI.HitTileOnSide(NPC, 2, false))
                            targetOffset.Y += 40;

                        if (NPC.frame.Y >= 1)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y = 1;
                        }

                        if (NPC.DistanceSQ(attacker.Center + targetOffset) < 300 * 300)
                        {
                            targetOffset = attacker.velocity;
                            NPC.Move(attacker.Center + targetOffset, 30, 1);

                            RedeParticleManager.CreatePulseParticle(NPC.Center, NPC.velocity * -0.2f, NPC.velocity.ToRotation(), new Vector2(.25f, 1), Color.LightGreen, 5, 1, 10);
                            AITimer = timerMax;
                        }
                    }
                    else
                    {
                        NPC.velocity *= 0.98f;
                        NPC.LookByVelocity();
                        NPC.gravity *= 2;

                        if (Landing())
                        {
                            ResetVars();
                            break;
                        }
                        if (AITimer > timerMax + 30)
                        {
                            if (AttackVariant >= 1)
                            {
                                SwapAnimation(IDLE);
                                AIState = ActionState.MidairMove;
                                ResetVars(2);
                                break;
                            }
                            SwapAnimation(IDLE);
                            AIState = ActionState.ForwardSpike;
                            ResetVars();
                        }
                    }
                    break;
            }
        }
        private void DoForwardSpike()
        {
            NPC.MaxFallSpeedMultiplier *= 5;
            int timerMax = 80;
            switch (TimerRand)
            {
                default:
                    if (AITimer == 0)
                    {
                        EyeGlint(Vector2.Zero);

                        JumpToWall(NPC.direction);
                        ResetVars(1);
                        attackDelay = 30;
                    }
                    break;
                case 1:
                    if (AITimer == 0)
                    {
                        SwapAnimation(IDLE);
                        targetOffset = Vector2.UnitY * -300;
                        if (!Collision.CanHit(NPC, attacker) || (NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1))
                        {
                            JumpTo(-1);
                            attackDelay = 40;
                        }
                        if (AttackVariant == 1)
                        {
                            EyeGlint(Vector2.Zero);
                            SwapAnimation(WALL_IDLE);

                            NPC.noGravity = true;
                            NPC.velocity *= 0;
                            attackDelay = 30;
                            AITimer++;
                            return;
                        }
                    }
                    if (AITimer++ < timerMax)
                    {
                        targetOffset.Y += 5;
                        if (--attackDelay > 0)
                        {
                            NPC.LookAtEntity(attacker);
                            if (attackDelay < 8)
                                NPC.velocity *= 0.85f;
                            return;
                        }

                        if (aniType != FORWARD_SPIKE)
                        {
                            StompEffect();
                            SwapAnimation(FORWARD_SPIKE);
                        }
                        NPC.Move(attacker.Center + targetOffset, 30, 0);
                        NPC.LookByVelocity();

                        if (BaseAI.HitTileOnSide(NPC, 2, false))
                            targetOffset.Y += 40;

                        if (NPC.frame.Y >= 2)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y = 2;
                        }

                        if (NPC.DistanceSQ(attacker.Center + targetOffset) < 200 * 200)
                        {
                            magicOpacity = 2;

                            SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(-0.5f), NPC.Center);
                            SoundEngine.PlaySound(CustomSounds.Slice5.WithPitchOffset(-0.2f), NPC.Center);
                            AITimer = timerMax;
                            NPC.frame.Y++;
                            NPC.noGravity = false;

                            targetOffset = attacker.velocity;
                            NPC.Move(attacker.Center + targetOffset, 30, 1);

                            RedeParticleManager.CreatePulseParticle(NPC.Center, NPC.velocity * -0.2f, NPC.velocity.ToRotation(), new Vector2(.25f, 1), Color.LightGreen, 5, 1, 10);
                        }
                    }
                    else
                    {
                        NPC.LookByVelocity();
                        NPC.gravity *= 2;
                        NPC.velocity.X *= 0.93f;

                        if (AITimer < timerMax + 8)// total 15 frame window
                        {
                            NPC.velocity.Y *= 0.97f;
                            NPC.frameCounter = 0;
                            NPC.frame.Y = 4;
                        }
                        if (AITimer >= timerMax + 30 || Collision.SolidCollision(NPC.position + NPC.velocity, NPC.width, NPC.height, false))
                        {
                            SwapAnimation(IDLE);
                            AIState = ActionState.MidairMove;
                            ResetVars(2);
                        }
                    }
                    break;
            }
        }
        private void DoDownwardThrust()
        {
            NPC.MaxFallSpeedMultiplier *= 5;
            Rectangle skewerHitbox = new(NPC.Hitbox.X, NPC.Hitbox.Y + 40, NPC.width, NPC.height);
            int timerMax = 60;
            switch (TimerRand)
            {
                default:
                    if (AITimer == 0)
                    {
                        NPC.noGravity = true;
                        NPC.velocity *= 0;
                        attackDelay = (int)(30 + 10 * Utils.GetLerpValue(400 * 400, 0, NPC.DistanceSQ(attacker.Center), true));
                        EyeGlint(Vector2.Zero);
                    }
                    if (AITimer++ > attackDelay)
                        ResetVars(1);
                    break;
                case 1:
                    if (AITimer == 0)
                    {
                        SwapAnimation(IDLE);
                        targetOffset = Vector2.UnitY * -400;
                        if (!Collision.CanHit(NPC, attacker) || (NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1))
                        {
                            JumpTo(-1);
                            NPC.velocity.Y = 0;
                            attackDelay = 30;
                        }
                    }
                    if (AITimer++ < timerMax)
                    {
                        targetOffset.Y += 5;
                        if (--attackDelay > 0)
                            return;

                        NPC.Move(attacker.Center + targetOffset, 30, 0);
                        NPC.LookByVelocity();

                        if (BaseAI.HitTileOnSide(NPC, 2, false))
                            targetOffset.Y += 40;

                        if (MathF.Abs(NPC.Center.X - (attacker.Center + targetOffset).X) < 100 || Collision.SolidCollision(NPC.position + NPC.velocity * 4, NPC.width, NPC.height))
                        {
                            SwapAnimation(FORWARD_SPIKE);
                            NPC.velocity.Y *= 0.5f;
                            AITimer = timerMax;
                        }
                    }
                    else
                    {
                        NPC.velocity.X *= 0.85f;
                        NPC.LookByVelocity();

                        if (AITimer == timerMax + 4)
                        {
                            SoundEngine.PlaySound(CustomSounds.CrumblingQuake.WithPitchOffset(-0.1f).WithVolumeScale(2f), NPC.position);

                            SwapAnimation(DOWNWARD_THRUST);
                        }

                        if (AITimer >= timerMax + 10)
                        {
                            NPC.velocity.Y += 4;

                            foreach (Player player in Main.ActivePlayers)
                            {
                                if (!player.Hitbox.Intersects(skewerHitbox) || player.immune)
                                    continue;

                                player.AddBuff(BuffType<StunnedDebuff>(), 10);
                                player.position = new Vector2(skewerHitbox.X, skewerHitbox.Y) + NPC.velocity;
                                player.channel = false;
                                player.fullRotationOrigin = new Vector2(10, 20);
                                player.fullRotation = 1.57f * NPC.direction;

                                if (Collision.SolidCollision(player.position, player.width, player.height, false))
                                {
                                    SoundEngine.PlaySound(CustomSounds.Slash2, player.Center);

                                    BaseAI.DamagePlayer(player, NPC.damage, 0, NPC);
                                    player.fullRotation = 0;
                                    var checkUp = 0;
                                    while (Collision.SolidCollision(player.position, player.width, player.height, false) && checkUp < 6)
                                    {
                                        player.position.Y -= 16;
                                        checkUp++;
                                    }
                                    break;
                                }
                            }
                            if (BaseAI.HitTileOnSide(NPC, 3, false, false))
                            {
                                var checkUp = 0;
                                while (Collision.SolidCollision(NPC.position, NPC.width, NPC.height, false) && checkUp < 16)
                                {
                                    NPC.position.Y -= 16;
                                    checkUp++;
                                }
                                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 30;

                                SwapAnimation(GROUNDED);
                                NPC.noGravity = false;
                                TimerRand = 2;
                                AITimer = 0;
                            }
                        }
                    }
                    break;
                case 2:
                    if (AITimer == 0)
                    {
                        NPC.velocity *= 0;
                        SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.5f), NPC.position);

                        PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, 1f * RedeConfigClient.Instance.ShakeIntensity), 40f, 4f, 30, 2000f, "Fool");
                        Main.instance.CameraModifiers.Add(camPunch);

                        for (int k = 0; k < 70; k++)
                        {
                            int dustIndex = Dust.NewDust(NPC.Center - new Vector2(20, 40), 40, 40, DustID.SolarFlare, 0, -Main.rand.NextFloat(5, 25));
                            Main.dust[dustIndex].noGravity = false;
                            dustIndex = Dust.NewDust(NPC.Center - new Vector2(20, 40), 40, 40, DustID.InfernoFork, 0, -Main.rand.NextFloat(5, 25), Scale: 1.5f);
                            Main.dust[dustIndex].noGravity = false;

                            dustIndex = Dust.NewDust(NPC.Center - new Vector2(20, 40), 40, 40, DustType<SlateRubbleDust>(), Scale: 2);
                            Main.dust[dustIndex].noGravity = false;

                            int d = Dust.NewDust(NPC.Center - new Vector2(20, 40), 40, 40, DustType<SlateRubbleDust>(), 0, -Main.rand.NextFloat(5, 25), Scale: 2);
                            Main.dust[d].fadeIn = 300;
                        }

                        for (int i = 0; i < 10; i++)
                        {
                            Vector2 pos = Vector2.UnitX * Main.rand.NextFloat(-600, 600);
                            Vector2 vel = Vector2.UnitY * -Main.rand.NextFloat(12, 24);

                            for (int k = 0; k < 2; k++)
                            {
                                int dustIndex = Dust.NewDust(NPC.Center + pos - new Vector2(20, 40), 40, 40, DustID.SolarFlare, 0, -Main.rand.NextFloat(5, 15));
                                Main.dust[dustIndex].noGravity = false;
                                dustIndex = Dust.NewDust(NPC.Center + pos - new Vector2(20, 40), 40, 40, DustID.InfernoFork, 0, -Main.rand.NextFloat(5, 15), Scale: 1.5f);
                                Main.dust[dustIndex].noGravity = false;

                                dustIndex = Dust.NewDust(NPC.Center + pos - new Vector2(20, 40), 40, 40, DustType<SlateRubbleDust>(), Scale: 2);
                                Main.dust[dustIndex].noGravity = false;

                                int d = Dust.NewDust(NPC.Center + pos - new Vector2(20, 40), 40, 40, DustType<SlateRubbleDust>(), 0, -Main.rand.NextFloat(5, 15), Scale: 2);
                                Main.dust[d].fadeIn = 300;
                            }

                            Shoot(NPC.Center + pos, ProjectileType<FoolBoss_P2_Basalt>(), NPC.damage, vel);
                        }
                    }
                    if (AITimer++ > 40)
                    {
                        AIState = ActionState.Idle;
                        ResetVars();
                    }
                    break;
            }
        }
        int grabbedPlayer;
        private void DoEmeraldGrab()
        {
            NPC.MaxFallSpeedMultiplier *= 5;
            switch (TimerRand)
            {
                default:
                    if (AITimer == 0)
                    {
                        NPC.noGravity = true;
                        NPC.velocity *= 0;
                        attackDelay = (int)(30 + 10 * Utils.GetLerpValue(400 * 400, 0, NPC.DistanceSQ(attacker.Center), true));
                        EyeGlint(Vector2.Zero);
                    }
                    if (AITimer++ > attackDelay)
                        ResetVars(1);
                    break;
                case 1:
                    if (AITimer == 0)
                    {
                        SwapAnimation(IDLE);
                        targetOffset = Vector2.UnitY * -300;
                        if (!Collision.CanHit(NPC, attacker) || (NPC.Center.X <= attacker.Center.X && NPC.direction == -1) || (NPC.Center.X >= attacker.Center.X && NPC.direction == 1))
                        {
                            JumpTo(-1);
                            attackDelay = 40;
                        }
                        if (AttackVariant == 1)
                        {
                            EyeGlint(Vector2.Zero);
                            JumpToWall(-NPC.direction);
                            NPC.velocity.X *= 0.5f;
                            attackDelay = 30;
                        }
                    }
                    if (AITimer++ < 20)
                    {
                        if (--attackDelay > 0)
                            return;

                        if (aniType != GRAB)
                        {
                            StompEffect();
                            SwapAnimation(GRAB);
                            targetPos = attacker.Center + (attacker.velocity * 10);
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { pitch = -0.5f }, NPC.Center);
                        }
                        NPC.Move(targetPos, 30, 0);
                        NPC.rotation = (targetPos - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? 0 : MathHelper.Pi);

                        afterimageOpacity = 1;
                        magicOpacity = 2f;

                        if (NPC.Center.Distance(targetPos) < 50)
                            AITimer = 21;
                    }
                    if (AITimer >= 20)
                    {
                        NPC.velocity.X *= 0.95f;

                        Rectangle grabHitbox = new(NPC.Hitbox.X, NPC.Hitbox.Y, NPC.width, NPC.height);
                        bool grabbed = false;
                        foreach (Player player in Main.ActivePlayers)
                        {
                            if (!player.Hitbox.Intersects(grabHitbox) || player.immune || player.CCed)
                                continue;

                            NPC.rotation = 0;
                            player.AddBuff(BuffType<StunnedDebuff>(), 60);
                            player.position = new Vector2(grabHitbox.X, grabHitbox.Y);
                            player.channel = false;
                            grabbed = true;
                            grabbedPlayer = player.whoAmI;
                            break;
                        }
                        if (grabbed)
                        {
                            TimerRand = 2;
                            AITimer = 0;
                            break;
                        }
                        if (Landing())
                        {
                            AITimer = -20;
                            ResetVars();
                            break;
                        }
                    }
                    if (AITimer > 40)
                    {
                        NPC.rotation = 0;
                        SwapAnimation(IDLE);
                        AIState = ActionState.MidairMove;
                        ResetVars(2);
                    }
                    break;
                case 2:
                    if (AITimer == 0)
                    {
                        targetPos = attacker.Center - Vector2.UnitY * 300;
                        NPC.Move(targetPos, 20, 0);
                    }
                    if (AITimer < 30)
                    {
                        NPC.velocity *= 0.9f;

                        float rot = BaseUtility.MultiLerp(EaseFunction.EaseQuadOut.Ease(AITimer / 30f), 0, -1.57f);
                        if (AITimer > 26)
                            rot = BaseUtility.MultiLerp(EaseFunction.EaseQuadOut.Ease((AITimer - 26) / 4f), -1.57f, 0);

                        Vector2 dir = rot.ToRotationVector2();
                        dir.X *= NPC.direction;
                        Main.player[grabbedPlayer].Center = NPC.Center + dir * 20;
                    }
                    if (AITimer == 10)
                    {
                        float bottom = BaseWorldGen.GetFirstTileFloor((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16) * 16;
                        int p = Shoot(new Vector2(NPC.Center.X + 20 * NPC.direction, bottom), ProjectileType<FoolBoss_P2_CrystalSpike>(), (int)(NPC.damage * 1.25f), Vector2.Zero);
                        Main.projectile[p].timeLeft = 120 * 4;
                        (Main.projectile[p].ModProjectile as FoolBoss_P2_CrystalSpike).maxTimeLeft = 120 * 4;
                    }
                    if (AITimer == 30)
                    {
                        SwapAnimation(GRAB_END);

                        SoundEngine.PlaySound(CustomSounds.Swoosh1, Main.player[grabbedPlayer].Center);
                        Main.player[grabbedPlayer].velocity = Vector2.UnitY * 80;
                        grabbedPlayer = -1;
                    }
                    if (AITimer++ > 40)
                    {
                        SwapAnimation(IDLE);
                        AIState = ActionState.MidairMove;
                        ResetVars(2);
                    }
                    break;
            }
        }

        #region Unused
        private void DoCounterStance()
        {
            if (AITimer == 0)
            {
                clockTimer = Main.rand.Next(0, 1800);

                NPC.velocity.X *= 0;

                SoundEngine.PlaySound(CustomSounds.Saint1, NPC.position);

                Vector2 pos = NPC.Center + new Vector2(NPC.spriteDirection * 10, -10);
                RedeParticleManager.CreateSlashParticle(pos, Vector2.UnitX * 20, .5f, Color.LightGoldenrodYellow, 6);
                RedeParticleManager.CreateSlashParticle(pos, Vector2.UnitX.RotatedBy(1.57f) * 20, .5f, Color.LightGoldenrodYellow, 6);
            }

            clockOpacity = .25f;

            NPC.LookAtEntity(attacker);

            if (AITimer == 20)
            {
                SwapAnimation(COUNTER_STANCE);
            }
            if (AITimer++ >= 90)
            {
                SwapAnimation(IDLE);
                AIState = ActionState.Idle;
                ResetVars();
            }
        }
        private void DoChronoCounter()
        {
            if (AITimer++ == 0)
            {
                foreach (Player allPlayer in Main.ActivePlayers)
                {
                    if (allPlayer.dead)
                        continue;

                    SoundEngine.PlaySound(CustomSounds.TemporalGears, allPlayer.position);
                    SoundEngine.PlaySound(CustomSounds.ClockBreak, allPlayer.position);
                    allPlayer.AddBuff(BuffType<TimeFrozenDebuff>(), 60);
                }
                foreach (NPC allNPCs in Main.ActiveNPCs)
                {
                    if (!allNPCs.friendly)
                        continue;

                    SoundEngine.PlaySound(CustomSounds.TemporalGears, allNPCs.position);
                    allNPCs.GetGlobalNPC<TimeStopNPC>().ResetRotation();
                    allNPCs.AddBuff(BuffType<TimeFrozenDebuff>(), 60);
                }

                clockOpacity = 1;

                SwapAnimation(DRILLRUSH);
                AIState = ActionState.DrillRush;
                ResetVars();
            }
        }
        #endregion
    }
}
