using System;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.UI.ChatUI;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    #region Positions

    private Vector2 PistolPos => NPC.Center + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation, 6 * NPC.spriteDirection, -24) + RedeHelper.OffsetWithRotation(armRotBack, 46, 5 * NPC.spriteDirection);
    private Vector2 PistolPosFront => NPC.Center + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation, -18 * NPC.spriteDirection, -24) + RedeHelper.OffsetWithRotation(armRotFront, 40, 7 * NPC.spriteDirection);
    private Vector2 RiflePos => NPC.Center + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation, -18 * NPC.spriteDirection, -24) + RedeHelper.OffsetWithRotation(armRotFront, 64, 10 * NPC.spriteDirection);
    private Vector2 GrenadePos => NPC.Center + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation, -18 * NPC.spriteDirection, -24) + RedeHelper.OffsetWithRotation(armRotFront, 70, 7 * NPC.spriteDirection);
    private Vector2 BigGunPos => NPC.Center + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation, -18 * NPC.spriteDirection, -24) + RedeHelper.OffsetWithRotation(armRotFront, 50, 34 * NPC.spriteDirection);

    public static Vector2 GetBigGunPos(NPC npc)
    {
        return npc.ModNPC is OS os ? os.BigGunPos : npc.Center;
    }

    #endregion

    #region General

    public void Teleport(bool specialPos, Vector2 teleportPos)
    {
        var attacker = Attacker();

        TeleGlow = true;
        TeleGlowTimer = 0;
        oldTeleVector = NPC.Center;
        if (Main.netMode != NetmodeID.MultiplayerClient)
        {
            if (!specialPos)
            {
                switch (Main.rand.Next(2))
                {
                    case 0:
                        Vector2 newPos = new(Main.rand.Next(-400, -250), Main.rand.Next(-200, 50));
                        NPC.Center = attacker.Center + newPos;
                        NPC.netUpdate = true;
                        break;
                    case 1:
                        Vector2 newPos2 = new(Main.rand.Next(250, 400), Main.rand.Next(-200, 50));
                        NPC.Center = attacker.Center + newPos2;
                        NPC.netUpdate = true;
                        break;
                }
            }
            else
            {
                NPC.Center = teleportPos;
                NPC.netUpdate = true;
            }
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
    }

    public void SlashHitboxes()
    {
        Rectangle newRect = default;
        var parryActive = false;

        switch (SlashHitboxID)
        {
            default:
                parried = false;
                break;
            case 1 or 2:
                var tip = NPC.Center + RedeHelper.PolarVector(20 * NPC.spriteDirection, NPC.rotation);
                newRect = new Rectangle((int)(tip.X - 15), (int)(tip.Y - 15), 15 * 2, 15 * 2);

                if (SlashHitboxID == 2)
                {
                    parryActive = true;
                    ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                }

                DamageInHitbox(newRect, NPC.damage, 1 + NPC.velocity.Length() / 3, parried);
                break;
            case 3 or 4:
                tip = NPC.Center + RedeHelper.OffsetWithRotation(NPC, 20, -50);
                newRect = new Rectangle((int)(tip.X - 240), (int)(tip.Y - 250), 240 * 2, 250 * 2);

                if (SlashHitboxID == 4)
                {
                    parryActive = true;
                    ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                }

                DamageInHitbox(newRect, NPC.damage, 1 + NPC.velocity.Length() / 3, parried);
                break;
        }

        NPC.Redemption().CreateParryWindow(newRect, ref parryActive);

        SlashHitboxID = 0;
    }

    private void ResetVars()
    {
        NPC.rotation = 0;
        BodyRotation = 0;
        NewBodyRotation = 0;
        HeadRotation = 0;
        armRotBack = DefaultWackyRot;
        armRotFront = DefaultWackyRot;
        HeadRotation = DefaultWackyRot;
        SwapBodyAnimation();
        if (armBAniType is ARM_PISTOL)
            SwapBackArmAnimation(ARM_PISTOL_END);
        else
            SwapBackArmAnimation();

        if (armFAniType is ARM_RIFLE)
            SwapFrontArmAnimation(ARM_RIFLE_END);
        else if (armFAniType is ARM_PISTOL)
            SwapFrontArmAnimation(ARM_PISTOL_END);
        else
            SwapFrontArmAnimation();
        NPC.localAI[0] = 0;
        NPC.localAI[1] = 0;
        AITimer = 0;
        TimerRand = 0;
    }

    #endregion

    #region Animation / Body Part

    private void SnapGunToFiringArea()
    {
        //set bpoundries
        var firingRegionCenter = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
        var minFiringRegion = firingRegionCenter - gunRotLimit / 2f;
        var maxFiringRegion = firingRegionCenter + gunRotLimit / 2f;

        //convert gunRot to equivilent angles within a certian range
        while (armRotFront < -(float)Math.PI / 2) armRotFront += (float)Math.PI * 2f;
        while (armRotFront > 3f * (float)Math.PI / 2f) armRotFront -= (float)Math.PI * 2f;

        //detect if gun points outside the firing area
        if (armRotFront > maxFiringRegion || armRotFront < minFiringRegion)
        {
            var distFromMin = RedeHelper.AngularDifference(minFiringRegion, armRotFront);
            var distFromMax = RedeHelper.AngularDifference(maxFiringRegion, armRotFront);

            if (distFromMin < distFromMax)
                armRotFront = minFiringRegion;
            else
                armRotFront = maxFiringRegion;
        }

        //convert gunRot to equivilent angles within a certian range
        while (armRotBack < -(float)Math.PI / 2) armRotBack += (float)Math.PI * 2f;
        while (armRotBack > 3f * (float)Math.PI / 2f) armRotBack -= (float)Math.PI * 2f;

        //detect if gun points outside the firing area
        if (armRotBack > maxFiringRegion || armRotBack < minFiringRegion)
        {
            var distFromMin = RedeHelper.AngularDifference(minFiringRegion, armRotBack);
            var distFromMax = RedeHelper.AngularDifference(maxFiringRegion, armRotBack);

            if (distFromMin < distFromMax)
                armRotBack = minFiringRegion;
            else
                armRotBack = maxFiringRegion;
        }
    }

    protected void SnapHeadToRotArea()
    {
        //set bpoundries
        var rotRegionCenter = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;
        var minRotRegion = rotRegionCenter - headRotLimit / 2f;
        var maxRotRegion = rotRegionCenter + headRotLimit / 2f;

        //convert HeadRotation to equivilent angles within a certian range
        while (HeadRotation < -(float)Math.PI / 2) HeadRotation += (float)Math.PI * 2f;
        while (HeadRotation > 3f * (float)Math.PI / 2f) HeadRotation -= (float)Math.PI * 2f;

        if (HeadRotation > maxRotRegion || HeadRotation < minRotRegion)
        {
            var distFromMin = RedeHelper.AngularDifference(minRotRegion, HeadRotation);
            var distFromMax = RedeHelper.AngularDifference(maxRotRegion, HeadRotation);

            if (distFromMin < distFromMax)
                HeadRotation = minRotRegion;
            else
                HeadRotation = maxRotRegion;
        }
    }

    private void SwapBodyAnimation(int type = 0, bool noResetFrame = false)
    {
        NPC.frameCounter = 0;
        if (!noResetFrame)
        {
            NPC.frame.Y = 0;
            NPC.frame.X = 0;
        }

        aniType = type;
    }

    private void SwapFrontArmAnimation(int type = 0, bool noResetFrame = false)
    {
        ArmCounter[1] = 0;
        if (!noResetFrame)
        {
            ArmsFrame[1] = 0;
            ArmsFrameX[1] = 0;
        }

        armFAniType = type;

        if (HideBackArm())
            armBAniType = ARM_IDLE;

        switch (type)
        {
            case ARM_PISTOL_SHOOT:
                var armRot = armRotFront;

                for (var i = 0; i < 10; i++)
                {
                    var num5 = Dust.NewDust(PistolPosFront - new Vector2(4, 4), 8, 8, DustID.Smoke, Scale: 2);
                    Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(6, 8), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                    Main.dust[num5].velocity *= 1.5f;
                    Main.dust[num5].noGravity = true;
                    Main.dust[num5].scale = 1.4f;
                }

                for (var i = 0; i < 20; i++)
                {
                    var num5 = Dust.NewDust(PistolPosFront - new Vector2(4, 4), 8, 8, DustID.Wraith, Scale: 2);
                    Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(6, 8), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                    Main.dust[num5].velocity *= 2f;
                    Main.dust[num5].noGravity = true;
                }

                break;
            case ARM_RIFLE_SHOOT:
                armRot = armRotFront;
                var RiflePos = NPC.Center + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation + armRotFront, 64, -11 * NPC.spriteDirection);

                for (var i = 0; i < 10; i++)
                {
                    var num5 = Dust.NewDust(RiflePos - new Vector2(4, 4), 8, 8, DustID.Smoke, Scale: 2);
                    Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(6, 8), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                    Main.dust[num5].velocity *= 1.5f;
                    Main.dust[num5].noGravity = true;
                    Main.dust[num5].scale = 1.4f;
                }

                for (var i = 0; i < 20; i++)
                {
                    var num5 = Dust.NewDust(RiflePos - new Vector2(4, 4), 8, 8, DustID.Wraith, Scale: 2);
                    Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(6, 8), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                    Main.dust[num5].velocity *= 2f;
                    Main.dust[num5].noGravity = true;
                }

                break;
            case ARM_GRENADE_SHOOT:
                armRot = armRotFront;
                for (var i = 0; i < 10; i++)
                {
                    var num5 = Dust.NewDust(GrenadePos - new Vector2(4, 4), 8, 8, DustID.Smoke, Scale: 2);
                    Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(6, 8), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                    Main.dust[num5].velocity *= 2.5f;
                    Main.dust[num5].noGravity = true;
                    Main.dust[num5].scale = 1.4f;
                }

                for (var i = 0; i < 20; i++)
                {
                    var num5 = Dust.NewDust(GrenadePos - new Vector2(4, 4), 8, 8, DustID.Wraith, Scale: 2);
                    Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(6, 8), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                    Main.dust[num5].velocity *= 4f;
                    Main.dust[num5].noGravity = true;
                }

                break;
            case ARM_RAILGUN_SHOOT:
                SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-1f), NPC.position);
                SoundEngine.PlaySound(CustomSounds.GigaLaserCharge.WithPitchOffset(1f).WithVolumeScale(2f), NPC.position);
                SoundEngine.PlaySound(CustomSounds.VoidGate.WithVolumeScale(2f), NPC.position);
                break;
        }
    }

    private void SwapBackArmAnimation(int type = 0, bool noResetFrame = false)
    {
        ArmCounter[0] = 0;
        if (!noResetFrame)
        {
            ArmsFrame[0] = 0;
            ArmsFrameX[0] = 0;
        }

        armBAniType = type;

        switch (type)
        {
            case ARM_PISTOL_SHOOT:
                var armRot = armRotBack;

                for (var i = 0; i < 10; i++)
                {
                    var num5 = Dust.NewDust(PistolPos - new Vector2(4, 4), 8, 8, DustID.Smoke, Scale: 2);
                    Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(6, 8), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                    Main.dust[num5].velocity *= 1.5f;
                    Main.dust[num5].noGravity = true;
                    Main.dust[num5].scale = 1.4f;
                }

                for (var i = 0; i < 20; i++)
                {
                    var num5 = Dust.NewDust(PistolPos - new Vector2(4, 4), 8, 8, DustID.Wraith, Scale: 2);
                    Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(6, 8), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                    Main.dust[num5].velocity *= 2f;
                    Main.dust[num5].noGravity = true;
                }

                break;
        }
    }

    private void HeadFlare(Vector2 offset)
    {
        headFlareOffset = offset;
        SoundEngine.PlaySound(SoundID.Item4 with { Pitch = .5f }, NPC.position);
        headFlareOpacity = 1;
    }

    private bool HoldingRailgun()
    {
        return armFAniType >= ARM_RAILGUN && armFAniType <= ARM_RAILGUN_END;
    }

    private bool HoldingGrenadeLauncher()
    {
        return armFAniType >= ARM_GRENADE && armFAniType <= ARM_GRENADE_END;
    }

    private bool HoldingCleaver()
    {
        return armFAniType >= ARM_CLEAVER_START && armFAniType <= ARM_CLEAVER_END;
    }

    private bool NotAimableArmAni()
    {
        return armFAniType is ARM_CROSSARMS or ARM_SHRUG or ARM_CHARGING or ARM_CHARGING2 or ARM_CHARGING_END;
    }

    private bool HideBackArm()
    {
        if (armFAniType is ARM_RIFLE or ARM_RIFLE_SHOOT && ArmsFrame[1] >= 4)
            return true;
        if (HoldingRailgun() || HoldingGrenadeLauncher() || HoldingCleaver())
            return true;
        return NotAimableArmAni();
    }

    #endregion

    #region Offsets

    protected override void SetTiltedBodyOffset()
    {
        _tiltedBodyOffset = BodyFrame switch
        {
            0 or 1 or 2 => 4,
            6 or 7 or 8 => -4,
            _ => 0
        };
    }

    private int BobOffset()
    {
        return NPC.frame.X switch
        {
            1 => NPC.frame.Y switch
            {
                _ => 0
            },
            2 => NPC.frame.Y switch
            {
                0 => 2,
                1 => 2,
                2 => 2,
                _ => 0
            },
            _ => NPC.frame.Y switch
            {
                0 => 0,
                1 => 2,
                2 => 2,
                3 => 2,
                _ => 0
            }
        };
    }

    private int BobOffset2()
    {
        return NPC.frame.X switch
        {
            1 => NPC.frame.Y switch
            {
                _ => 0
            },
            2 => NPC.frame.Y switch
            {
                0 => -2,
                3 => 2,
                _ => 0
            },
            _ => NPC.frame.Y switch
            {
                1 => -2,
                4 => 2,
                _ => 0
            }
        };
    }

    #endregion

    #region Dialogue

    private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
    {
        switch (signature)
        {
            case "g":
                HeadRotation = -.1f * NPC.spriteDirection;
                HeadFrame = 0;
                break;
            case "a":
                SwapBackArmAnimation(ARM_PISTOL);
                AttackChoice = 1;
                NPC.netUpdate = true;
                break;
            case "b":
                var ragnos = NPC.FindFirstNPC(NPCType<OS_Ragnos_Choking>());
                if (ragnos >= 0)
                {
                    Main.npc[ragnos].ai[0] = 2;
                    Main.npc[ragnos].netUpdate = true;
                }

                break;
            case "c":
                ragnos = NPC.FindFirstNPC(NPCType<OS_Ragnos_Choking>());
                var armRot = armRotBack + (NPC.spriteDirection == 1 ? 0 : (float)Math.PI);
                if (ragnos >= 0)
                {
	                Main.npc[ragnos].ai[0] = 3;
	                Main.npc[ragnos].ai[2] = armRot;
                    Main.npc[ragnos].netUpdate = true;
                }

                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().Rumble(10, 3);
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 30;
                SwapBackArmAnimation(ARM_PISTOL_SHOOT);
                SwapFrontArmAnimation(IDLE);
                NPC.localAI[2] = 1.1f;
                NPC.Shoot(PistolPos, ProjectileType<OS_PistolBoolet>(), 0, RedeHelper.PolarVector(30, armRot), CustomSounds.Gun1);
                break;
            case "d":
                HeadRotation = 0;
                HeadFrame = 1;
                OldCamPos = CamPos;

                SwapBackArmAnimation(ARM_PISTOL_END, true);
                AttackChoice = 2;
                NPC.netUpdate = true;
                break;
            case "e":
                SwapFrontArmAnimation(ARM_CROSSARMS);
                break;
            case "f":
                SwapFrontArmAnimation(ARM_RIFLE);
                AttackChoice = 3;
                NPC.netUpdate = true;
                break;
            case "j":
                break;
            case "end":
                AITimer = 50000;
                NPC.netUpdate = true;
                break;
        }
    }

    private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
    {
        if (ID == 1)
        {
            if (AIState == ActionState.Defeat && TimerRand >= 2)
                return;

            AITimer = 50000;
        }
        else
        {
            SoundEngine.PlaySound(CustomSounds.GigaLaserCharge.WithPitchOffset(-0.8f).WithVolumeScale(2f), NPC.position);
            AITimer = 2000;
        }
    }

    #endregion
}