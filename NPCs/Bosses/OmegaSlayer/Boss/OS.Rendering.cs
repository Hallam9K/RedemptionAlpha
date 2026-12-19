using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Projectiles.Magic;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Redemption.Globals.Hooks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    #region Fields

    private int afterimageTimer;
    private int aniType;
    private const short IDLE = 0, TILT_FORWARD = 1, TILT_BACKWARD = 2, SPIN = 3, WHEELKICK = 4, KNEE_SMASH_PREP = 5, KNEE_SMASH = 6, CHARGE_PREP = 7, CHARGE = 8, DROPKICK = 9, DROPKICK_SQUISH = 10, P3_INTRO_EXPLODE = 11, P3_INTRO = 12, P3_INTRO_END = 13, DEFEAT = 14;
    private int armFAniType;
    private int armBAniType;
    private const short ARM_IDLE = 0, ARM_PISTOL = 1, ARM_PISTOL_SHOOT = 2, ARM_PISTOL_END = 3, ARM_BLADE = 4, ARM_BLADE_SLASH = 5, ARM_BLADE_END = 6, ARM_ROCKET_FIST = 7, ARM_CROSSARMS = 8, ARM_SHIELD = 9, ARM_SHIELD_END = 10, ARM_SHRUG = 11, ARM_RIFLE = 12, ARM_RIFLE_SHOOT = 13, ARM_RIFLE_END = 14, ARM_TRAP = 15, ARM_RAILGUN = 16, ARM_RAILGUN_SHOOT = 17, ARM_RAILGUN_SHOOT_END = 18, ARM_RAILGUN_END = 19, ARM_GRENADE = 20, ARM_GRENADE_SHOOT = 21, ARM_GRENADE_END = 22, ARM_CHARGING = 23, ARM_CHARGING2 = 24, ARM_CHARGING_END = 25, ARM_PUNCH_READY = 26, ARM_PUNCH_SET = 27, ARM_PUNCH_GO = 28, ARM_CLEAVER_START = 29, ARM_CLEAVER = 30, ARM_CLEAVER_READY = 31, ARM_CLEAVER_SWING = 32, ARM_CLEAVER_END = 33;

    protected int[] ArmsFrameX = new int[2];
    protected int[] ArmCounter = new int[2];

    private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Omega.Value : null;
    private static Texture2D RagnosBubble => !Main.dedServ ? Request<Texture2D>(Redemption.EMPTY_TEXTURE).Value : null;

    private float railgunSpinSpeed = RAILGUN_SPIN_MAX;
    private const float RAILGUN_SPIN_MAX = 10;

    private float NewBodyRotation;

    private Asset<Texture2D> shieldTex;
    private float shieldOpacity;

    private float backFlareOpacity;
    private float headFlareOpacity;
    private float bigGunFlareOpacity;
    private Vector2 headFlareOffset;
    private bool wackyRotation;

    private float shakeIntensity;
    private float armsShakeIntensity;
    private Vector2 armExtraOffset;

    private float DashTeleOpacity;
    private float DashTeleRotation;

    private bool BackArmInFront;
    private bool BackArmFlipped;

    public static float c = 1f / 255f;
    public Color innerColor = new(100 * c * 0.5f, 242 * c * 0.5f, 170 * c * 0.5f, 0.5f);
    public Color borderColor = new(0 * c, 242 * c, 170 * c, 1f);

    #endregion

    #region Framing

    public override void FindFrame(int frameHeight)
    {
        if (NPC.IsABestiaryIconDummy)
        {
            HeadFrame = 1;
            if (BodyFrame < 3)
                BodyFrame = 3;
            if (BodyFrame >= 6)
                BodyFrame = 3;

            NPC.frame.X = 0;
            if (++NPC.frameCounter % 3 == 0)
                if (++NPC.frame.Y >= 7)
                    NPC.frame.Y = 0;
            if (NPC.frameCounter % 10 == 0)
                if (++BodyFrame >= 6)
                    BodyFrame = 3;

            ArmsFrameX[0] = 0;
            if (++ArmCounter[0] % 5 == 0)
                if (++ArmsFrame[0] >= 6)
                    ArmsFrame[0] = 0;

            ArmsFrameX[1] = 0;
            if (++ArmCounter[1] % 5 == 0)
                if (++ArmsFrame[1] >= 6)
                    ArmsFrame[1] = 0;
        }
    }
    private void AnimationFrames()
    {
        var player = GetAnyPlayerTarget();

        switch (aniType)
        {
            case P3_INTRO_EXPLODE:
                if (++NPC.frameCounter % 10 == 0)
                {
                    if (++ArmsFrame[0] > 5)
                        ArmsFrame[0] = 5;
                    if (++ArmsFrame[1] > 5)
                        ArmsFrame[1] = 5;
                    if (++HeadFrame > 5)
                        HeadFrame = 5;
                    if (++NPC.frame.Y > 10)
                        NPC.frame.Y = 5;

                    if (NPC.frame.Y is 1 or 2)
                    {
                        if (++BodyFrame >= 3)
                            BodyFrame = 0;
                    }
                    else if (NPC.frame.Y >= 4)
                    {
                        if (BodyFrame < 6)
                            BodyFrame = 6;
                        if (++BodyFrame >= 9)
                            BodyFrame = 6;
                    }
                    else
                    {
                        if (BodyFrame < 3)
                            BodyFrame = 3;
                        if (BodyFrame >= 6)
                            BodyFrame = 3;
                        if (++BodyFrame >= 6)
                            BodyFrame = 3;
                    }
                }
                return;

            case P3_INTRO:
                if (++NPC.frameCounter % 10 == 0)
                {
                    if (++ArmsFrame[0] > 8)
                        ArmsFrame[0] = 8;
                    if (++ArmsFrame[1] > 8)
                        ArmsFrame[1] = 8;
                    if (++NPC.frame.Y > 18)
                        NPC.frame.Y = 12;
                    HeadFrame = 6;

                    if (NPC.frame.Y > 13 || NPC.frameCounter >= 30)
                    {
                        if (BodyFrame < 9)
                            BodyFrame = 9;
                        if (++BodyFrame >= 12)
                            BodyFrame = 9;
                        return;
                    }
                    if (NPC.frame.Y is 11)
                    {
                        if (++BodyFrame >= 3)
                            BodyFrame = 0;
                    }
                    else if (NPC.frame.Y is 13)
                    {
                        if (BodyFrame < 6)
                            BodyFrame = 6;
                        if (++BodyFrame >= 9)
                            BodyFrame = 6;
                    }
                    else
                    {
                        if (BodyFrame < 3)
                            BodyFrame = 3;
                        if (BodyFrame >= 6)
                            BodyFrame = 3;
                        if (++BodyFrame >= 6)
                            BodyFrame = 3;
                    }
                }
                return;

            case P3_INTRO_END:
                if (++NPC.frameCounter % 8 == 0)
                {
                    if (++NPC.frame.Y > 18)
                        NPC.frame.Y = 12;

                    if (TimerRand == 9)
                    {
                        if (++ArmsFrame[0] > 15)
                            ArmsFrame[0] = 15;
                        if (++ArmsFrame[1] > 15)
                            ArmsFrame[1] = 15;
                    }
                    HeadFrame = 6;

                    if (--BodyFrame < 3)
                        BodyFrame = 5;

                    if (BodyFrame < 9)
                        armExtraOffset = new(2, -2);
                    if (BodyFrame < 6)
                        armExtraOffset = new(4, -4);
                    return;
                }
                return;

            case DEFEAT:
                return;
        }

        var headFrameOffset = 0;
        if (phase == 1)
            headFrameOffset = 6;

        HeadFrame = (sbyte)(1 + headFrameOffset);

        float velThreshold = 5;

        var tilt = NPC.velocity.X * 0.02f;
        tilt = Math.Clamp(tilt, -0.4f, 0.4f);
        BodyRotation = tilt + NewBodyRotation;

        switch (aniType)
        {
            default:
                if ((NPC.spriteDirection == -1 && NPC.velocity.X > velThreshold) || (NPC.spriteDirection == 1 && NPC.velocity.X < -velThreshold))
                {
                    HeadFrame = (sbyte)(2 + headFrameOffset);

                    if (BodyFrame < 6)
                        BodyFrame = 6;
                    if (BodyFrame >= 9)
                        BodyFrame = 6;

                    NPC.frame.X = 1;
                    if (NPC.frame.Y < 3)
                        NPC.frame.Y = 3;
                    if (++NPC.frameCounter % 5 == 0)
                    {
                        if (++NPC.frame.Y >= 6)
                            NPC.frame.Y = 3;
                        if (++BodyFrame >= 9)
                            BodyFrame = 6;
                    }

                    break;
                }
                else if ((NPC.spriteDirection == 1 && NPC.velocity.X > velThreshold) || (NPC.spriteDirection == -1 && NPC.velocity.X < -velThreshold))
                {
                    HeadFrame = (sbyte)(0 + headFrameOffset);

                    if (BodyFrame >= 3)
                        BodyFrame = 0;

                    NPC.frame.X = 1;
                    if (NPC.frame.Y > 2)
                        NPC.frame.Y = 0;
                    if (++NPC.frameCounter % 5 == 0)
                    {
                        if (++NPC.frame.Y >= 3)
                            NPC.frame.Y = 0;
                        if (++BodyFrame >= 3)
                            BodyFrame = 0;
                    }

                    break;
                }

                if (BodyFrame < 3)
                    BodyFrame = 3;
                if (BodyFrame >= 6)
                    BodyFrame = 3;

                if (NPC.velocity.Y >= velThreshold)
                {
                    NPC.frame.X = 2;
                    if (NPC.frame.Y < 3)
                        NPC.frame.Y = 3;
                    if (++NPC.frameCounter % 5 == 0)
                    {
                        if (++NPC.frame.Y >= 6)
                            NPC.frame.Y = 3;
                        if (++BodyFrame >= 6)
                            BodyFrame = 3;
                    }

                    break;
                }
                else if (NPC.velocity.Y <= -velThreshold)
                {
                    NPC.frame.X = 2;
                    if (NPC.frame.Y > 2)
                        NPC.frame.Y = 0;
                    if (++NPC.frameCounter % 5 == 0)
                    {
                        if (++NPC.frame.Y >= 3)
                            NPC.frame.Y = 0;
                        if (++BodyFrame >= 6)
                            BodyFrame = 3;
                    }

                    break;
                }

                NPC.frame.X = 0;
                if (++NPC.frameCounter % 3 == 0)
                    if (++NPC.frame.Y >= 7)
                        NPC.frame.Y = 0;
                if (NPC.frameCounter % 10 == 0)
                    if (++BodyFrame >= 6)
                        BodyFrame = 3;
                break;
            case TILT_BACKWARD:
                HeadFrame = (sbyte)(2 + headFrameOffset);

                if (BodyFrame < 6)
                    BodyFrame = 6;
                if (BodyFrame >= 9)
                    BodyFrame = 6;

                NPC.frame.X = 1;
                if (NPC.frame.Y < 3)
                    NPC.frame.Y = 3;
                if (++NPC.frameCounter % 5 == 0)
                {
                    if (++NPC.frame.Y >= 6)
                        NPC.frame.Y = 3;
                    if (++BodyFrame >= 9)
                        BodyFrame = 6;
                }

                break;
            case TILT_FORWARD:
                HeadFrame = (sbyte)(0 + headFrameOffset);

                if (BodyFrame >= 3)
                    BodyFrame = 0;

                NPC.frame.X = 1;
                if (NPC.frame.Y > 2)
                    NPC.frame.Y = 0;
                if (++NPC.frameCounter % 5 == 0)
                {
                    if (++NPC.frame.Y >= 3)
                        NPC.frame.Y = 0;
                    if (++BodyFrame >= 3)
                        BodyFrame = 0;
                }

                break;
            case SPIN:
                if (phase < 2)
                {
                    if (NPC.frame.Y < 1)
                        NPC.frame.Y = 1;

                    BodyFrame = 0;
                    NPC.frame.X = 0;
                    if (++NPC.frameCounter % 5 == 0)
                        if (++NPC.frame.Y >= 4)
                            NPC.frame.Y = 1;
                }
                else
                {
                    BodyFrame = 0;
                    NPC.frame.Y = 0;
                    NPC.frame.X = 0;
                }
                break;
            case WHEELKICK:
                if (++NPC.frameCounter % 5 == 0)
                    if (++NPC.frame.Y >= 3)
                        NPC.frame.Y = 0;
                break;
            case KNEE_SMASH_PREP:
                if (++NPC.frameCounter % 5 == 0)
                    if (++NPC.frame.Y > 3)
                        NPC.frame.Y = 3;
                break;
            case KNEE_SMASH:
                int maxFrames = phase < 2 ? 7 : 8;

                if (NPC.frame.Y < 4)
                    NPC.frame.Y = 4;
                if (++NPC.frameCounter % 5 == 0)
                    if (++NPC.frame.Y > maxFrames)
                        NPC.frame.Y = 4;
                break;
            case DROPKICK:
                if (++NPC.frameCounter % 5 == 0)
                    if (++NPC.frame.Y > 2)
                        NPC.frame.Y = 0;
                break;
            case DROPKICK_SQUISH:
                if (NPC.frame.Y < 3)
                    NPC.frame.Y = 3;
                if (++NPC.frameCounter % 5 == 0)
                    if (++NPC.frame.Y > 11)
                    {
                        NPC.frame.Y = 0;
                        SwapBodyAnimation(IDLE);
                    }

                break;
            case CHARGE_PREP:
                if (++NPC.frameCounter % 5 == 0)
                    if (++NPC.frame.Y > 3)
                        NPC.frame.Y = 0;
                break;
            case CHARGE:
                maxFrames = phase < 2 ? 2 : 5;

                if (++NPC.frameCounter % 5 == 0)
                    if (++NPC.frame.Y > maxFrames)
                        NPC.frame.Y = 0;

                break;
        }

        BackArmInFront = false;

        // Back Arm

        #region Back Arm

        switch (armBAniType)
        {
            default:
                ArmsFrameX[0] = 0;
                if (++ArmCounter[0] % 5 == 0)
                    if (++ArmsFrame[0] >= 6)
                        ArmsFrame[0] = 0;
                break;
            case ARM_PISTOL:
                ArmsFrameX[0] = 1;

                if (++ArmCounter[0] % 5 == 0)
                {
                    if (ArmsFrame[0] == 2)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(1).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (++ArmsFrame[0] >= 8)
                        ArmsFrame[0] = 7;
                }

                break;
            case ARM_PISTOL_SHOOT:
                ArmsFrameX[0] = 1;
                if (ArmsFrame[0] < 8)
                    ArmsFrame[0] = 8;

                if (++ArmCounter[0] % 5 == 0)
                    if (++ArmsFrame[0] >= 10)
                    {
                        SwapBackArmAnimation(ARM_PISTOL, true);
                        ArmsFrame[0] = 7;
                    }

                break;
            case ARM_PISTOL_END:
                ArmsFrameX[0] = 1;
                if (ArmsFrame[0] > 5)
                    ArmsFrame[0] = 5;

                if (++ArmCounter[0] % 5 == 0)
                {
                    if (ArmsFrame[0] == 3)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.9f).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (--ArmsFrame[0] < 0)
                    {
                        if (AIState == ActionState.Dialogue)
                            SwapFrontArmAnimation(ARM_SHRUG);
                        SwapBackArmAnimation(IDLE);
                    }
                }

                break;
            case ARM_ROCKET_FIST:
                ArmsFrameX[0] = 3;

                if (++ArmCounter[0] % 5 == 0)
                {
                    if (ArmsFrame[0] == 3)
                    {
                        var armRot = armRotBack;

                        for (var i = 0; i < 20; i++)
                        {
                            var num5 = Dust.NewDust(PistolPos - new Vector2(8, 5), 16, 10, DustID.Smoke, Scale: 2);
                            Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(8, 14), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                            Main.dust[num5].velocity *= 1.5f;
                            Main.dust[num5].noGravity = true;
                            Main.dust[num5].scale = 1.4f;
                        }

                        for (var i = 0; i < 40; i++)
                        {
                            var num5 = Dust.NewDust(PistolPos - new Vector2(8, 5), 16, 10, DustID.Wraith, Scale: 2);
                            Main.dust[num5].velocity = RedeHelper.PolarVector(Main.rand.NextFloat(8, 14), armRot + Main.rand.NextFloat(-0.2f, 0.2f));
                            Main.dust[num5].velocity *= 2f;
                            Main.dust[num5].noGravity = true;
                        }
                    }

                    if (++ArmsFrame[0] >= 10)
                        SwapBackArmAnimation(IDLE);
                }

                break;
            case ARM_BLADE:
                ArmsFrameX[0] = 2;
                if (++ArmCounter[0] % 5 == 0)
                {
                    if (ArmsFrame[0] == 1)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.4f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkPierce, NPC.position);
                    }

                    if (ArmsFrame[0] == 2)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
                        Main.LocalPlayer.RedemptionScreen().Rumble(5, 5);
                        headFlareOpacity = 1;
                    }

                    if (++ArmsFrame[0] > 5)
                        ArmsFrame[0] = 5;
                }

                break;
            case ARM_BLADE_SLASH:
                ArmsFrameX[0] = 2;
                ArmsFrame[0] = 6;
                break;
            case ARM_BLADE_END:
                ArmsFrameX[0] = 2;
                if (ArmsFrame[0] > 5)
                    ArmsFrame[0] = 5;

                if (++ArmCounter[0] % 5 == 0)
                {
                    if (ArmsFrame[0] == 4)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.4f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkPierce, NPC.position);
                    }

                    if (--ArmsFrame[0] < 0)
                        SwapBackArmAnimation(ARM_IDLE);
                }

                break;
            case ARM_PUNCH_READY:
                BackArmInFront = true;
                ArmsFrameX[0] = 4;

                if (++ArmCounter[0] % 5 == 0)
                    if (++ArmsFrame[0] > 2)
                        ArmsFrame[0] = 2;
                break;
            case ARM_PUNCH_SET:
                BackArmInFront = true;
                ArmsFrameX[0] = 4;

                if (++ArmCounter[0] % 5 == 0)
                    if (++ArmsFrame[0] > 5)
                        ArmsFrame[0] = 5;
                break;
            case ARM_PUNCH_GO:
                BackArmInFront = true;
                ArmsFrameX[0] = 4;
                if (ArmsFrame[0] < 6)
                    ArmsFrame[0] = 6;

                if (++ArmCounter[0] % 5 == 0)
                    if (++ArmsFrame[0] > 12)
                        SwapFrontArmAnimation(ARM_PUNCH_READY);
                break;
        }

        #endregion

        // Front Arm

        #region Front Arm

        switch (armFAniType)
        {
            default:
                ArmsFrameX[1] = 0;
                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] >= 6)
                        ArmsFrame[1] = 0;
                break;
            case ARM_PISTOL:
                ArmsFrameX[1] = 1;
                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 1)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(1).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (++ArmsFrame[1] >= 8)
                        ArmsFrame[1] = 7;
                }

                break;
            case ARM_PISTOL_SHOOT:
                ArmsFrameX[1] = 1;
                if (ArmsFrame[1] < 8)
                    ArmsFrame[1] = 8;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] >= 10)
                    {
                        SwapFrontArmAnimation(ARM_PISTOL, true);
                        ArmsFrame[1] = 7;
                    }

                break;
            case ARM_PISTOL_END:
                ArmsFrameX[1] = 1;
                if (ArmsFrame[1] > 5)
                    ArmsFrame[1] = 5;

                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 3)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.9f).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (--ArmsFrame[1] < 0)
                        SwapFrontArmAnimation(IDLE);
                }

                break;
            case ARM_RIFLE:
                ArmsFrameX[1] = 4;
                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(1).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (++ArmsFrame[1] >= 10)
                        ArmsFrame[1] = 9;
                }

                break;
            case ARM_RIFLE_SHOOT:
                ArmsFrameX[1] = 4;
                if (ArmsFrame[1] < 10)
                    ArmsFrame[1] = 10;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] >= 12)
                    {
                        SwapFrontArmAnimation(ARM_RIFLE, true);
                        ArmsFrame[1] = 9;
                    }

                break;
            case ARM_RIFLE_END:
                ArmsFrameX[1] = 4;
                if (ArmsFrame[1] > 6)
                    ArmsFrame[1] = 6;

                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 4)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.9f).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (--ArmsFrame[1] < 0)
                        SwapFrontArmAnimation(ARM_IDLE);
                }

                break;
            case ARM_CROSSARMS:
                ArmsFrameX[1] = 0;
                if (ArmsFrame[1] < 6)
                    ArmsFrame[1] = 6;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] >= 9)
                        ArmsFrame[1] = 6;
                break;
            case ARM_SHIELD:
                ArmsFrameX[1] = 2;
                if (ArmsFrame[1] < 9)
                    ArmsFrame[1] = 9;

                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 9)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(0.1f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (++ArmsFrame[1] >= 14)
                        ArmsFrame[1] = 13;
                }

                break;
            case ARM_SHIELD_END:
                ArmsFrameX[1] = 2;
                if (ArmsFrame[1] > 13)
                    ArmsFrame[1] = 13;

                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 12)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (--ArmsFrame[1] < 9)
                        SwapFrontArmAnimation(IDLE);
                }

                break;
            case ARM_TRAP:
                ArmsFrameX[1] = 2;
                if (ArmsFrame[1] < 7)
                    ArmsFrame[1] = 7;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 8)
                        ArmsFrame[1] = 8;
                break;
            case ARM_SHRUG:
                ArmsFrameX[1] = 3;
                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] >= 15)
                    {
                        if (AIState == ActionState.Phase2Transition)
                        {
                            SwapFrontArmAnimation(ARM_BLADE);
                            SwapBackArmAnimation(ARM_BLADE);
                        }
                        else
                        {
                            SwapFrontArmAnimation(IDLE);
                        }
                    }

                break;
            case ARM_CHARGING:
                ArmsFrameX[1] = 5;
                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 4)
                        ArmsFrame[1] = 4;
                break;
            case ARM_CHARGING2:
                ArmsFrameX[1] = 5;
                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 8)
                        ArmsFrame[1] = 7;
                break;
            case ARM_CHARGING_END:
                ArmsFrameX[1] = 5;
                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 9)
                        SwapFrontArmAnimation(ARM_IDLE);
                break;
            case ARM_BLADE:
                ArmsFrameX[1] = 2;
                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 1)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.4f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkPierce, NPC.position);
                    }

                    if (ArmsFrame[1] == 2)
                    {
                        if (AIState == ActionState.Phase2Transition)
                        {
                            if (!Main.dedServ)
                            {
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2");
                                Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2")] = 1f;
                            }
                        }
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
                        Main.LocalPlayer.RedemptionScreen().Rumble(5, 5);
                        headFlareOpacity = 1;
                    }

                    if (++ArmsFrame[1] > 5)
                        ArmsFrame[1] = 5;
                }

                break;
            case ARM_BLADE_SLASH:
                ArmsFrameX[1] = 2;
                ArmsFrame[1] = 6;
                break;
            case ARM_BLADE_END:
                ArmsFrameX[1] = 2;
                if (ArmsFrame[1] > 5)
                    ArmsFrame[1] = 5;

                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 4)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.4f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkPierce, NPC.position);
                    }

                    if (--ArmsFrame[1] < 0)
                        SwapFrontArmAnimation(ARM_IDLE);
                }

                break;
            case ARM_RAILGUN:
                railgunSpinSpeed = RAILGUN_SPIN_MAX;
                ArmsFrameX[1] = 0;
                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.5f).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (ArmsFrame[1] == 5)
                    {
                        SoundEngine.PlaySound(CustomSounds.MechStomp, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.MechFootstep, NPC.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
                        Main.LocalPlayer.RedemptionScreen().Rumble(5, 5);
                        headFlareOpacity = 1;
                    }

                    if (++ArmsFrame[1] >= 10)
                        ArmsFrame[1] = 9;
                }

                break;
            case ARM_RAILGUN_SHOOT:
                ArmsFrameX[1] = 0;
                if (ArmsFrame[1] < 10)
                    ArmsFrame[1] = 10;

                if (++ArmCounter[1] >= railgunSpinSpeed)
                {
                    railgunSpinSpeed--;
                    ArmCounter[1] = 0;
                    if (++ArmsFrame[1] > 21)
                        ArmsFrame[1] = 12;
                }

                break;
            case ARM_RAILGUN_SHOOT_END:
                railgunSpinSpeed = RAILGUN_SPIN_MAX;
                ArmsFrameX[1] = 0;
                if (ArmsFrame[1] > 12)
                    ArmsFrame[1] = 12;

                if (++ArmCounter[1] % 5 == 0)
                    if (--ArmsFrame[1] < 10)
                        SwapFrontArmAnimation(ARM_RAILGUN, true);

                break;
            case ARM_RAILGUN_END:
                railgunSpinSpeed = RAILGUN_SPIN_MAX;
                ArmsFrameX[1] = 0;
                if (ArmsFrame[1] > 6)
                    ArmsFrame[1] = 6;

                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 4)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.4f).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (--ArmsFrame[1] < 0)
                        SwapFrontArmAnimation(ARM_IDLE);
                }

                break;
            case ARM_GRENADE:
                ArmsFrameX[1] = 0;
                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(1).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (++ArmsFrame[1] > 11)
                        ArmsFrame[1] = 11;
                }

                break;
            case ARM_GRENADE_SHOOT:
                ArmsFrameX[1] = 0;
                if (ArmsFrame[1] < 12)
                    ArmsFrame[1] = 12;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 17)
                    {
                        SwapFrontArmAnimation(ARM_GRENADE, true);
                        ArmsFrame[1] = 17;
                    }

                break;
            case ARM_GRENADE_END:
                ArmsFrameX[1] = 0;
                if (ArmsFrame[1] > 6)
                    ArmsFrame[1] = 6;

                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 4)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.9f).WithVolumeScale(.6f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(.6f), NPC.position);
                    }

                    if (--ArmsFrame[1] < 0)
                        SwapFrontArmAnimation(ARM_IDLE);
                }

                break;
            case ARM_PUNCH_READY:
                ArmsFrameX[1] = 6;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 2)
                        ArmsFrame[1] = 2;
                break;
            case ARM_PUNCH_SET:
                ArmsFrameX[1] = 6;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 5)
                        ArmsFrame[1] = 5;
                break;
            case ARM_PUNCH_GO:
                ArmsFrameX[1] = 6;
                if (ArmsFrame[1] < 6)
                    ArmsFrame[1] = 6;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 12)
                        SwapFrontArmAnimation(ARM_PUNCH_READY);
                break;
            case ARM_CLEAVER_START:
                ArmsFrameX[1] = 0;

                if (++ArmCounter[1] % 5 == 0)
                {
                    if (ArmsFrame[1] == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(.5f).WithVolumeScale(1f), NPC.position);
                        SoundEngine.PlaySound(CustomSounds.SparkStrike.WithPitchOffset(.2f).WithVolumeScale(1f), NPC.position);
                    }

                    if (++ArmsFrame[1] > 8)
                    {
                        armRotFront = (-MathHelper.Pi - MathHelper.PiOver4) * NPC.spriteDirection + NPC.rotation + DefaultWackyRot;
                        SwapFrontArmAnimation(ARM_CLEAVER);
                    }
                }

                break;
            case ARM_CLEAVER:
                ArmsFrameX[1] = 0;
                ArmsFrame[1] = 0;
                break;
            case ARM_CLEAVER_READY:
                ArmsFrameX[1] = 0;
                ArmsFrame[1] = 1;
                break;
            case ARM_CLEAVER_SWING:
                ArmsFrameX[1] = 0;
                ArmsFrame[1] = 2;
                break;
            case ARM_CLEAVER_END:
                ArmsFrameX[1] = 0;
                if (ArmsFrame[1] < 3)
                    ArmsFrame[1] = 3;

                if (++ArmCounter[1] % 5 == 0)
                    if (++ArmsFrame[1] > 5)
                        SwapFrontArmAnimation(ARM_IDLE);
                break;
        }

        #endregion
    }

    #endregion

    #region Rendering

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (RedeBossDowned.omega4Death >= 4)
            drawColor = RedeColor.RedPulse.WithAlpha(0.4f);

        var drawCenter = NPC.Center - screenPos;
        var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        var texture = TextureAssets.Npc[Type];
        var glow = GlowTex;
        var bigFlare = CommonTextures.BigFlare;

        float rot = 0;
        if (wackyRotation)
            rot = NPC.spriteDirection == -1 ? (float)Math.PI : 0;

        if (backFlareOpacity > 0)
        {
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            var rand = Main.rand.NextFloat(0.95f, 1.05f);
            spriteBatch.Draw(bigFlare.Value, NPC.Center - screenPos, null, Color.White * backFlareOpacity, 0, bigFlare.Size() / 2, 1f * backFlareOpacity * rand, SpriteEffects.None, 0);
            rand = Main.rand.NextFloat(0.95f, 1.05f);
            spriteBatch.Draw(bigFlare.Value, NPC.Center - screenPos, null, Color.Red * backFlareOpacity, 0, bigFlare.Size() / 2, 2f * backFlareOpacity * rand, SpriteEffects.None, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();
        }

        switch (aniType)
        {
            case SPIN:
                texture = SpinTex;
                glow = SpinGlow;
                var rect = texture.Frame(1, 4, 0, NPC.frame.Y);
                var origin = rect.Size() / 2 - new Vector2(0, 1);

                if (AfterimageOpacity > 0)
                    for (var i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    {
                        var c = i % 2 == 0 ? new Color(255, 209, 184, 0) : new Color(193, 255, 219, 0);
                        var color = NPC.GetAlpha(c * ((oldPos.Length - i) / (float)oldPos.Length)) * AfterimageOpacity;
                        spriteBatch.Draw(texture.Value, oldPos[i] - screenPos, rect, color * .5f, oldRot[i], origin, NPC.scale, effects, 0f);
                        spriteBatch.Draw(glow.Value, oldPos[i] - screenPos, rect, color * .5f, oldRot[i], origin, NPC.scale, effects, 0f);
                    }

                spriteBatch.Draw(texture.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                spriteBatch.Draw(glow.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);

                spriteBatch.Draw(bigFlare.Value, NPC.Center - screenPos, null, Color.Red.WithAlpha(0) * 1f, 0, bigFlare.Size() / 2, 1f, 0, 0);
                spriteBatch.Draw(bigFlare.Value, NPC.Center - screenPos, null, Color.IndianRed.WithAlpha(0) * 1f, 0, bigFlare.Size() / 2, .7f, 0, 0);
                spriteBatch.Draw(bigFlare.Value, NPC.Center - screenPos, null, Color.White.WithAlpha(0) * 1f, 0, bigFlare.Size() / 2, .4f, 0, 0);
                return false;
            case WHEELKICK:
                texture = WheelkickTex;
                glow = WheelkickGlow;
                rect = texture.Frame(3, 3, phase, NPC.frame.Y);
                origin = rect.Size() / 2;
                var bladeOrigin = WheelkickBlade.Size() / 2 - new Vector2(25 * NPC.spriteDirection, -5);
                var bladeOpacity = NPC.velocity.Y / 30f;
                if (AITimer < 20)
                    bladeOpacity = 0;
                bladeOpacity = MathHelper.Clamp(bladeOpacity, 0f, 1f);

                if (AfterimageOpacity > 0)
                    for (var i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    {
                        var c = i % 2 == 0 ? new Color(255, 209, 184, 0) : new Color(193, 255, 219, 0);
                        var color = NPC.GetAlpha(c * ((oldPos.Length - i) / (float)oldPos.Length)) * AfterimageOpacity;
                        spriteBatch.Draw(texture.Value, oldPos[i] - screenPos, rect, color * .5f, oldRot[i], origin, NPC.scale, effects, 0f);
                        spriteBatch.Draw(glow.Value, oldPos[i] - screenPos, rect, color * .5f, oldRot[i], origin, NPC.scale, effects, 0f);

                        spriteBatch.Draw(WheelkickBlade.Value, oldPos[i] - screenPos, null, color * bladeOpacity, oldRot[i], bladeOrigin, NPC.scale, effects, 0f);

                        spriteBatch.Draw(bigFlare.Value, oldPos[i] + RedeHelper.OffsetWithRotation(NPC, 70, 26) - screenPos, null, color * .4f * bladeOpacity, oldRot[i] - 0.3f * NPC.spriteDirection, bigFlare.Size() / 2, .5f, 0, 0);
                    }

                spriteBatch.Draw(texture.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                spriteBatch.Draw(glow.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);

                spriteBatch.Draw(WheelkickBlade.Value, drawCenter, null, NPC.ColorTintedAndOpacity(Color.White) * bladeOpacity, NPC.rotation, bladeOrigin, NPC.scale, effects, 0f);

                spriteBatch.Draw(bigFlare.Value, NPC.Center + RedeHelper.OffsetWithRotation(NPC, 70, 26) - screenPos, null, Color.White.WithAlpha(0) * 1f * bladeOpacity, NPC.rotation - 0.3f * NPC.spriteDirection, bigFlare.Size() / 2, .5f, 0, 0);
                return false;
            case KNEE_SMASH_PREP or KNEE_SMASH:
                texture = KneeSmashTex;
                glow = KneeSmashGlow;
                Asset<Texture2D> head = KneeSmashHeadTex;
                Asset<Texture2D> headGlow = KneeSmashHeadGlow;
                rect = texture.Frame(1, 8, 0, NPC.frame.Y);
                origin = rect.Size() / 2 + new Vector2(21 * NPC.spriteDirection, -7);

                var rectHead = head.Frame(2, 8, phase == 0 ? 0 : 1, NPC.frame.Y);
                var originHead = rectHead.Size() / 2 + new Vector2(7 * NPC.spriteDirection, 11);
                var headOffset = RedeHelper.OffsetWithRotation(NPC, -2, -30);

                if (phase >= 2)
                {
                    texture = KneeSmashP3Tex;
                    glow = KneeSmashP3Glow;
                    rect = texture.Frame(1, 9, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(21 * NPC.spriteDirection, -7);

                    head = KneeSmashP3HeadTex;
                    headGlow = KneeSmashP3HeadGlow;

                    rectHead = head.Frame(1, 9, 0, NPC.frame.Y);
                    originHead = rectHead.Size() / 2 + new Vector2(7 * NPC.spriteDirection, 11);
                    headOffset = RedeHelper.OffsetWithRotation(NPC, -2, -30);
                }

                if (AfterimageOpacity > 0)
                    for (var i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    {
                        var color = NPC.GetAlpha(Color.IndianRed.WithAlpha(0) * ((oldPos.Length - i) / (float)oldPos.Length)) * AfterimageOpacity;
                        spriteBatch.Draw(texture.Value, oldPos[i] - screenPos, rect, color, oldRot[i], origin, NPC.scale, effects, 0f);

                        spriteBatch.Draw(head.Value, oldPos[i] - screenPos + headOffset, rectHead, color, oldRot[i] + HeadRotation + rot, originHead, NPC.scale, effects, 0);
                    }

                spriteBatch.Draw(texture.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                spriteBatch.Draw(glow.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);

                spriteBatch.Draw(head.Value, drawCenter + headOffset, rectHead, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + HeadRotation + rot, originHead, NPC.scale, effects, 0);
                spriteBatch.Draw(headGlow.Value, drawCenter + headOffset, rectHead, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation + HeadRotation + rot, originHead, NPC.scale, effects, 0);
                return false;
            case DROPKICK or DROPKICK_SQUISH:
                texture = DropkickTex;
                glow = DropkickGlow;
                rect = texture.Frame(2, 12, phase == 0 ? 0 : 1, NPC.frame.Y);
                origin = rect.Size() / 2 + new Vector2(2 * NPC.spriteDirection, -1);

                if (phase >= 2)
                {
                    texture = DropkickP3Tex;
                    glow = DropkickP3Glow;
                    rect = texture.Frame(1, 12, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(2 * NPC.spriteDirection, -1);
                }

                if (AfterimageOpacity > 0)
                    for (var i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    {
                        var color = NPC.GetAlpha(Color.White.WithAlpha(0) * ((oldPos.Length - i) / (float)oldPos.Length)) * AfterimageOpacity;
                        spriteBatch.Draw(texture.Value, oldPos[i] - screenPos, rect, color, oldRot[i], origin, NPC.scale, effects, 0f);
                    }

                spriteBatch.Draw(texture.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                spriteBatch.Draw(glow.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                return false;
            case CHARGE_PREP:
                texture = ChargePrepTex;
                glow = ChargePrepGlow;
                rect = texture.Frame(3, 4, phase, NPC.frame.Y);
                origin = rect.Size() / 2 + new Vector2(5 * NPC.spriteDirection, 9);

                if (AfterimageOpacity > 0)
                    for (var i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    {
                        var color = NPC.GetAlpha(Color.White.WithAlpha(0) * ((oldPos.Length - i) / (float)oldPos.Length)) * AfterimageOpacity;
                        spriteBatch.Draw(texture.Value, oldPos[i] - screenPos, rect, color, oldRot[i], origin, NPC.scale, effects, 0f);
                    }

                spriteBatch.Draw(texture.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                spriteBatch.Draw(glow.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                return false;
            case CHARGE:
                texture = ChargeTex;
                glow = ChargeGlow;
                rect = texture.Frame(2, 3, phase == 0 ? 0 : 1, NPC.frame.Y);
                origin = rect.Size() / 2;

                if (phase >= 2)
                {
                    texture = ChargeP3Tex;
                    glow = ChargeP3Glow;
                    rect = texture.Frame(1, 6, 0, NPC.frame.Y);
                    origin = rect.Size() / 2;
                }

                if (AfterimageOpacity > 0)
                    for (var i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    {
                        var color = NPC.GetAlpha(Color.White.WithAlpha(0) * ((oldPos.Length - i) / (float)oldPos.Length)) * AfterimageOpacity;
                        spriteBatch.Draw(texture.Value, oldPos[i] - screenPos, rect, color, oldRot[i], origin, NPC.scale, effects, 0f);
                    }

                spriteBatch.Draw(texture.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                spriteBatch.Draw(glow.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                return false;
            case DEFEAT:
                texture = DefeatTex;
                glow = DefeatGlow;
                rect = new Rectangle(20, 30, 102, 116);
                switch (NPC.frame.Y)
                {
                    default:
                        rect = new Rectangle(20, 30, 102, 116);
                        break;
                    case 1:
                        rect = new Rectangle(20, 190, 104, 118);
                        break;
                    case 2:
                        var y = 325;

                        for (var i = 0; i < 3; i++)
                        {
                            rect = i switch
                            {
                                1 => new Rectangle(48, y + 20, 70, 68), // Upper Body
                                2 => new Rectangle(0, y + 76, 42, 20), // Arm
                                _ => new Rectangle(36, y + 90, 62, 68) // Lower Body
                            };
                            var topLeft = rect.TopLeft() - new Vector2(0, y);

                            var weight = i == 2 ? 1f : 1.5f;

                            var dir = i switch
                            {
                                1 => new Vector2(0.25f, -0.5f),
                                2 => new Vector2(-0.6f, 0.4f),
                                _ => new Vector2(0.15f, 0.9f)
                            };
                            dir.Normalize();

                            var position = NPC.position + topLeft - Main.screenPosition;
                            if (i == 2)
                                position -= new Vector2(30);
                            position += dir * NPC.localAI[2];
                            var rotation = NPC.rotation / weight * dir.X;

                            spriteBatch.Draw(texture.Value, position, rect, NPC.ColorTintedAndOpacity(drawColor), rotation, rect.Size() / 2f, NPC.scale, effects, 0f);
                            spriteBatch.Draw(glow.Value, position, rect, NPC.ColorTintedAndOpacity(Color.White), rotation, rect.Size() / 2f, NPC.scale, effects, 0f);
                        }

                        return false;
                    case 3:
                        y = 162 * 3;

                        for (var i = 0; i < 4; i++)
                        {
                            rect = i switch
                            {
                                1 => new Rectangle(48, y + 50, 70, 38), // Upper Body
                                2 => new Rectangle(0, y + 76, 42, 20), // Arm
                                3 => new Rectangle(36, y + 90, 62, 68), // Lower Body
                                _ => new Rectangle(64, y, 54, 50) // Radian
                            };
                            var topLeft = rect.TopLeft() - new Vector2(0, y);

                            var weight = i switch
                            {
                                0 => 5f,
                                1 => 1.5f,
                                _ => 1
                            };

                            var dir = i switch
                            {
                                1 => new Vector2(0.25f, -0.5f),
                                2 => new Vector2(-0.6f, 0.4f),
                                3 => new Vector2(0.15f, 0.9f),
                                _ => new Vector2(0.8f, -1f)
                            };
                            var offset = i switch
                            {
                                1 => new Vector2(-10, -12),
                                0 => new Vector2(-16, 22),
                                _ => Vector2.Zero
                            };
                            dir.Normalize();

                            var position = NPC.position + topLeft - Main.screenPosition;
                            if (i == 2)
                                position -= new Vector2(30);
                            position += dir * NPC.localAI[2] * weight + offset;
                            var rotation = NPC.rotation / weight * dir.X;

                            spriteBatch.Draw(texture.Value, position, rect, NPC.ColorTintedAndOpacity(drawColor), rotation, rect.Size() / 2f, NPC.scale, effects, 0f);
                            spriteBatch.Draw(glow.Value, position, rect, NPC.ColorTintedAndOpacity(Color.White), rotation, rect.Size() / 2f, NPC.scale, effects, 0f);
                        }

                        return false;
                    case 4:
                        y = 162 * 4;
                        for (var i = 1; i < 9; i++)
                        {
                            rect = i switch
                            {
                                1 => new Rectangle(56, y + 52, 20, 30), // Body R
                                2 => new Rectangle(84, y + 56, 34, 28), // Body L
                                3 => new Rectangle(0, y + 78, 42, 20), // Arm R
                                4 => new Rectangle(124, y + 72, 18, 40), // Arm L
                                5 => new Rectangle(44, y + 88, 18, 24), // Upper Leg R
                                6 => new Rectangle(76, y + 96, 24, 28), // Upper Leg L
                                7 => new Rectangle(32, y + 116, 22, 32), // Lower Leg R
                                8 => new Rectangle(86, y + 124, 22, 36), // Lower Leg L

                                _ => new Rectangle(64, y, 54, 50) // Radian
                            };
                            var topLeft = rect.TopLeft() - new Vector2(0, y);

                            var weight = i switch
                            {
                                1 or 2 => 1.5f,
                                7 or 8 => 1.25f,
                                _ => 1f
                            };

                            var rand = new UnifiedRandom(7483 + i);
                            var dir = Vector2.UnitX.RotatedBy(rand.NextFloat(-weight, weight));
                            dir.Y = MathHelper.Clamp(dir.Y, 0, 1);
                            var displacement = (dir + new Vector2(0, weight)) * NPC.localAI[2];
                            var rotation = displacement.ToRotation() * 0.7f + NPC.localAI[1] * 0.01f;
                            var position = NPC.position + topLeft - new Vector2(20, 20) - Main.screenPosition;
                            position += displacement;

                            spriteBatch.Draw(texture.Value, position, rect, NPC.ColorTintedAndOpacity(drawColor), rotation, rect.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
                            spriteBatch.Draw(glow.Value, position, rect, NPC.ColorTintedAndOpacity(Color.White), rotation, rect.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
                        }

                        return false;
                }
                origin = rect.Size() / 2;

                spriteBatch.Draw(texture.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                spriteBatch.Draw(glow.Value, drawCenter, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);

                return false;
        }

        SetTiltedBodyOffset();
        SetHeldOffset();
        SetHeldRotationOffset();
        if (aniType is P3_INTRO_EXPLODE or P3_INTRO or P3_INTRO_END)
        {
            SetBodyParams(new Vector2(3, 7) + RedeHelper.Spread(shakeIntensity), BodyTex.Frame(2, 12, phase < 2 ? 0 : 1, BodyFrame));
            SetHeadParams(new Vector2(-7 - _tiltedBodyOffset, -34) + RedeHelper.Spread(shakeIntensity), HeadP3IntroTex.Frame(1, 6, 0, HeadFrame));
            SetLegsParams(LegsP3IntroTex.Frame(1, 19, 0, NPC.frame.Y));

            _armsOriginFront = new Vector2(2, -9);
            _armsOrigin = new Vector2(2, -9);
            SetArmsParams(
                new Vector2(21 - _tiltedBodyOffset, -24) + armExtraOffset + RedeHelper.Spread(shakeIntensity) + RedeHelper.Spread(armsShakeIntensity), BackArmP3IntroTex.Frame(1, 17, 0, ArmsFrame[0]),
                new Vector2(-18 - _tiltedBodyOffset, -24) + armExtraOffset + RedeHelper.Spread(shakeIntensity) + RedeHelper.Spread(armsShakeIntensity), FrontArmP3IntroTex.Frame(1, 17, 0, ArmsFrame[1]));
        }
        else
        {
            SetBodyParams(new Vector2(4, 6 + BobOffset()), BodyTex.Frame(2, 12, phase < 2 ? 0 : 1, BodyFrame));

            if (phase >= 2)
            {
                _headOrigin = new Vector2(0, 14);
                SetHeadParams(new Vector2(-1, -36 + BobOffset2()), RadianHeadTex.Frame(1, 4, 0, HeadFrame));
            }
            else
            {
                _headOrigin = new Vector2(0, 10);
                SetHeadParams(new Vector2(-4, -36 + BobOffset2()), HeadTex.Frame(1, 14, 0, HeadFrame));
            }

            SetLegsParams(texture.Frame(3, 7, NPC.frame.X, NPC.frame.Y));

            _armsOrigin = new Vector2(-3, -29);
            if (HoldingRailgun())
            {
                _armsOriginFront = new Vector2(-44, -30);
                SetArmsParams(
                    new Vector2(6, -24), ArmBackTex.Frame(5, 13, ArmsFrameX[0], ArmsFrame[0]),
                    new Vector2(-18, -24), ArmBigGunTex.Frame(1, 24, 0, ArmsFrame[1]));
            }
            else if (HoldingGrenadeLauncher())
            {
                _armsOriginFront = new Vector2(-32, -14);
                SetArmsParams(
                    new Vector2(6, -24), ArmBackTex.Frame(5, 13, ArmsFrameX[0], ArmsFrame[0]),
                    new Vector2(-18, -24), ArmGrenadeLauncherTex.Frame(1, 18, 0, ArmsFrame[1]));
            }
            else if (HoldingCleaver())
            {
                if (armFAniType == ARM_CLEAVER_START)
                {
                    _armsOriginFront = new Vector2(-34, 86);
                    SetArmsParams(
                        new Vector2(6, -24), ArmBackTex.Frame(5, 13, ArmsFrameX[0], ArmsFrame[0]),
                        new Vector2(-18, -24), ArmHyperCleaverTex.Frame(1, 9, 0, ArmsFrame[1]));
                }
                else
                {
                    _armsOriginFront = new Vector2(119, -11);
                    SetArmsParams(
                        new Vector2(6, -24), ArmBackTex.Frame(5, 13, ArmsFrameX[0], ArmsFrame[0]),
                        new Vector2(1, -23), ArmHyperCleaver2Tex.Frame(1, 6, 0, ArmsFrame[1]));
                }
            }
            else
            {
                _armsOriginFront = new Vector2(2, -29);
                SetArmsParams(
                    new Vector2(6, -24), ArmBackTex.Frame(5, 13, ArmsFrameX[0], ArmsFrame[0]),
                    new Vector2(-18, -24), ArmFrontTex.Frame(7, 15, ArmsFrameX[1], ArmsFrame[1]));
            }
        }

        var r = NotAimableArmAni() ? NPC.rotation + rot : armRotFront;

        if (AfterimageOpacity > 0)
            for (var i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                var color = NPC.GetAlpha(Color.White.WithAlpha(0) * ((oldPos.Length - i) / (float)oldPos.Length)) * AfterimageOpacity;

                DrawOS(spriteBatch, screenPos, color * .5f, oldPos[i] - screenPos, oldRot[i], r + rot, armRotBack + rot, false);
            }

        DrawOS(spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), drawCenter, NPC.rotation, r + rot, armRotBack + rot);

        if (shieldOpacity > 0)
        {
            shieldTex ??= Request<Texture2D>("Redemption/Textures/BubbleShield");

            var shieldRect = shieldTex.Frame(1, 2, 0, 1);
            var shieldOrigin = shieldRect.Size() / 2;

            spriteBatch.Draw(shieldTex.Value, drawCenter, shieldRect, NPC.GetAlpha(RedeColor.FadeColour1.WithAlpha(0)) * shieldOpacity * .8f, 0, shieldOrigin, NPC.scale, effects, 0f);

            shieldRect = shieldTex.Frame(1, 2);

            spriteBatch.Draw(shieldTex.Value, drawCenter, shieldRect, NPC.GetAlpha(Color.White.WithAlpha(0)) * shieldOpacity * .6f, 0, shieldOrigin, NPC.scale, effects, 0f);
        }

        return false;
    }

    private void DrawOS(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, Vector2 pos, float rotation, float frontArmRotation, float backArmRotation, bool includeGlow = true)
    {
        var texture = TextureAssets.Npc[Type];
        var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

        var shaderApply = false; //!NPC.IsABestiaryIconDummy && NPC.dontTakeDamage && !Main.dedServ && spriteBatch != null;
        if (!includeGlow)
            shaderApply = false;

        var HexagonTexture = Request<Texture2D>(Redemption.EMPTY_TEXTURE).Value;
        var ShieldEffect = Request<Effect>("Redemption/Effects/Shield").Value;

        float rot = 0;
        if (wackyRotation)
            rot = NPC.spriteDirection == -1 ? (float)Math.PI : 0;

        if (shaderApply)
        {
            ShieldEffect.Parameters["offset"].SetValue(Vector2.Zero);
            ShieldEffect.Parameters["sampleTexture"].SetValue(HexagonTexture);
            ShieldEffect.Parameters["time"].SetValue(Main.GlobalTimeWrappedHourly * 6);
            ShieldEffect.Parameters["border"].SetValue(Color.Multiply(borderColor, Main.rand.NextFloat(50f, 101f) / 100f).ToVector4());
            ShieldEffect.Parameters["inner"].SetValue(Color.Multiply(innerColor, .3f).ToVector4());

            spriteBatch.End();
            ShieldEffect.Parameters["sinMult"].SetValue(10f);
            ShieldEffect.Parameters["spriteRatio"].SetValue(new Vector2(ArmsRect[0].Width / 2 / HexagonTexture.Width, ArmsRect[0].Height / 2 / HexagonTexture.Height));
            ShieldEffect.Parameters["conversion"].SetValue(new Vector2(1f / (ArmBackTex.Value.Width / 2), 1f / (ArmBackTex.Value.Height / 2)));
            ShieldEffect.Parameters["frameAmount"].SetValue(10f);
            spriteBatch.BeginDefault(true);
            ShieldEffect.CurrentTechnique.Passes[0].Apply();
        }

        if (!HideBackArm() && !BackArmInFront)
        {
            if (aniType is P3_INTRO_EXPLODE or P3_INTRO or P3_INTRO_END)
            {
                DrawDynamicNPCPart(ARM, BackArmP3IntroTex, spriteBatch, screenPos, drawColor, pos, backArmRotation, NPC.scale, 0, BackArmFlipped);
                if (!shaderApply && includeGlow)
                    DrawDynamicNPCPart(ARM, BackArmP3IntroGlow, spriteBatch, screenPos, Color.White, pos, backArmRotation, NPC.scale, 0, BackArmFlipped);
            }
            else
            {
                DrawDynamicNPCPart(ARM, ArmBackTex, spriteBatch, screenPos, drawColor, pos, backArmRotation, NPC.scale, 0, BackArmFlipped);
                if (!shaderApply && includeGlow)
                    DrawDynamicNPCPart(ARM, ArmBackGlow, spriteBatch, screenPos, Color.White, pos, backArmRotation, NPC.scale, 0, BackArmFlipped);
            }
        }

        if (shaderApply)
        {
            spriteBatch.End();
            ShieldEffect.Parameters["sinMult"].SetValue(10f);
            ShieldEffect.Parameters["spriteRatio"].SetValue(new Vector2(BodyRect.Width / 2 / HexagonTexture.Width, BodyRect.Height / 2 / HexagonTexture.Height));
            ShieldEffect.Parameters["conversion"].SetValue(new Vector2(1f / (BodyTex.Value.Width / 2), 1f / (BodyTex.Value.Height / 2)));
            ShieldEffect.Parameters["frameAmount"].SetValue(13f);
            spriteBatch.BeginDefault(true);
            ShieldEffect.CurrentTechnique.Passes[0].Apply();
        }

        DrawDynamicNPCPart(BODY, BodyTex, spriteBatch, screenPos, drawColor, pos, rotation, NPC.scale);
        if (!shaderApply && includeGlow)
            DrawDynamicNPCPart(BODY, BodyGlow, spriteBatch, screenPos, Color.White, pos, rotation, NPC.scale);

        if (shaderApply)
        {
            spriteBatch.End();
            ShieldEffect.Parameters["sinMult"].SetValue(10f);
            ShieldEffect.Parameters["spriteRatio"].SetValue(new Vector2(texture.Value.Width / 3f / 2 / HexagonTexture.Width, texture.Value.Height / 7 / 2 / HexagonTexture.Height));
            ShieldEffect.Parameters["conversion"].SetValue(new Vector2(1f / (texture.Value.Width / 2), 1f / (texture.Value.Height / 2)));
            ShieldEffect.Parameters["frameAmount"].SetValue(7f);
            spriteBatch.BeginDefault(true);
            ShieldEffect.CurrentTechnique.Passes[0].Apply();
        }

        if (aniType is P3_INTRO_EXPLODE or P3_INTRO or P3_INTRO_END)
        {
            Vector2 shake = RedeHelper.Spread(shakeIntensity);
            DrawDynamicNPCPart(LEGS, LegsP3IntroTex, spriteBatch, screenPos, drawColor, pos + shake, rotation, NPC.scale);
            if (!shaderApply && includeGlow)
                DrawDynamicNPCPart(LEGS, LegsP3IntroGlow, spriteBatch, screenPos, Color.White, pos + shake, rotation, NPC.scale);
        }
        else
        {
            DrawDynamicNPCPart(LEGS, texture, spriteBatch, screenPos, drawColor, pos, rotation, NPC.scale);
            if (!shaderApply && includeGlow)
                DrawDynamicNPCPart(LEGS, GlowTex, spriteBatch, screenPos, Color.White, pos, rotation, NPC.scale);
        }

        if (shaderApply)
        {
            spriteBatch.End();
            ShieldEffect.Parameters["sinMult"].SetValue(10f);
            ShieldEffect.Parameters["spriteRatio"].SetValue(new Vector2(HeadRect.Width / 2 / HexagonTexture.Width, HeadRect.Height / 2 / HexagonTexture.Height));
            ShieldEffect.Parameters["conversion"].SetValue(new Vector2(1f / (HeadTex.Value.Width / 2), 1f / (HeadTex.Value.Height / 2)));
            ShieldEffect.Parameters["frameAmount"].SetValue(14f);
            spriteBatch.BeginDefault(true);
            ShieldEffect.CurrentTechnique.Passes[0].Apply();
        }

        if (aniType is P3_INTRO_EXPLODE or P3_INTRO or P3_INTRO_END)
        {
            DrawDynamicNPCPart(HEAD, HeadP3IntroTex, spriteBatch, screenPos, drawColor, pos, rotation + rot, NPC.scale);
            if (!shaderApply && includeGlow)
                DrawDynamicNPCPart(HEAD, HeadP3IntroGlow, spriteBatch, screenPos, Color.White, pos, rotation + rot, NPC.scale);
        }
        else
        {
            if (phase >= 2)
            {
                DrawDynamicNPCPart(HEAD, RadianHeadTex, spriteBatch, screenPos, drawColor, pos, rotation + rot, NPC.scale);
                if (!shaderApply && includeGlow)
                    DrawDynamicNPCPart(HEAD, RadianHeadGlow, spriteBatch, screenPos, Color.White, pos, rotation + rot, NPC.scale);
            }
            else
            {
                DrawDynamicNPCPart(HEAD, HeadTex, spriteBatch, screenPos, drawColor, pos, rotation + rot, NPC.scale);
                if (!shaderApply && includeGlow)
                    DrawDynamicNPCPart(HEAD, HeadGlow, spriteBatch, screenPos, Color.White, pos, rotation + rot, NPC.scale);
            }
        }

        if (shaderApply)
        {
            spriteBatch.End();
            ShieldEffect.Parameters["sinMult"].SetValue(10f);
            ShieldEffect.Parameters["spriteRatio"].SetValue(new Vector2(ArmsRect[1].Width / 2 / HexagonTexture.Width, ArmsRect[1].Height / 2 / HexagonTexture.Height));
            ShieldEffect.Parameters["conversion"].SetValue(new Vector2(1f / (ArmFrontTex.Value.Width / 2), 1f / (ArmFrontTex.Value.Height / 2)));
            ShieldEffect.Parameters["frameAmount"].SetValue(15f);
            spriteBatch.BeginDefault(true);
            ShieldEffect.CurrentTechnique.Passes[0].Apply();
        }

        if (!HideBackArm() && BackArmInFront)
        {
            DrawDynamicNPCPart(ARM, ArmBackTex, spriteBatch, screenPos, drawColor, pos, backArmRotation, NPC.scale);
            if (!shaderApply && includeGlow)
                DrawDynamicNPCPart(ARM, ArmBackGlow, spriteBatch, screenPos, Color.White, pos, backArmRotation, NPC.scale);
        }

        if (HoldingRailgun())
        {
            var shakeAmt = RedeHelper.Spread(bigGunFlareOpacity * 2);

            spriteBatch.Draw(ArmBigGunTex.Value, pos + ArmsPos[1] + shakeAmt, ArmsRect[1], drawColor, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
            if (!shaderApply && includeGlow)
                spriteBatch.Draw(ArmBigGunGlow.Value, pos + ArmsPos[1] + shakeAmt, ArmsRect[1], Color.White, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
        }
        else if (HoldingGrenadeLauncher())
        {
            spriteBatch.Draw(ArmGrenadeLauncherTex.Value, pos + ArmsPos[1], ArmsRect[1], drawColor, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
            if (!shaderApply && includeGlow)
                spriteBatch.Draw(ArmGrenadeLauncherGlow.Value, pos + ArmsPos[1], ArmsRect[1], Color.White, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
        }
        else if (HoldingCleaver())
        {
            if (armFAniType == ARM_CLEAVER_START)
            {
                spriteBatch.Draw(ArmHyperCleaverTex.Value, pos + ArmsPos[1], ArmsRect[1], drawColor, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
                if (!shaderApply && includeGlow)
                    spriteBatch.Draw(ArmHyperCleaverGlow.Value, pos + ArmsPos[1], ArmsRect[1], Color.White, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
            }
            else
            {
                if (armFAniType == ARM_CLEAVER_SWING)
                    DrawTrail();

                spriteBatch.Draw(ArmHyperCleaver2Tex.Value, pos + ArmsPos[1], ArmsRect[1], drawColor, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
                if (!shaderApply && includeGlow)
                    spriteBatch.Draw(ArmHyperCleaver2Glow.Value, pos + ArmsPos[1], ArmsRect[1], Color.White, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
            }
        }
        else
        {
            if (aniType is P3_INTRO_EXPLODE or P3_INTRO or P3_INTRO_END)
            {
                spriteBatch.Draw(FrontArmP3IntroTex.Value, pos + ArmsPos[1], ArmsRect[1], drawColor, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
                if (!shaderApply && includeGlow)
                    spriteBatch.Draw(FrontArmP3IntroGlow.Value, pos + ArmsPos[1], ArmsRect[1], Color.White, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
            }
            else
            {
                spriteBatch.Draw(ArmFrontTex.Value, pos + ArmsPos[1], ArmsRect[1], drawColor, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
                if (!shaderApply && includeGlow)
                    spriteBatch.Draw(ArmFrontGlow.Value, pos + ArmsPos[1], ArmsRect[1], Color.White, frontArmRotation, ArmsOrigin[1], NPC.scale, effects, 0);
            }
        }

        if (shaderApply)
        {
            spriteBatch.End();
            spriteBatch.BeginDefault();
        }
    }

    private void ShieldDeactivateDust()
    {
        for (var k = 0; k < 20; k++)
        {
            var angle = Main.rand.NextDouble() * 2d * Math.PI;
            Vector2 vector;
            vector.X = (float)(Math.Sin(angle) * 88);
            vector.Y = (float)(Math.Cos(angle) * 88);
            var dust2 = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustID.Frost, 0f, 0f, 100, default, 3f)];
            dust2.noGravity = true;
            dust2.velocity = -NPC.DirectionTo(dust2.position) * 4f;
        }
    }

    public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        var HeadPos2 = NPC.Center + HeadPos + RedeHelper.OffsetWithRotation(NPC, 5, phase >= 2 ? 0 : -12);

        var flare = CommonTextures.BigFlare;
        var flareOrigin = flare.Size() / 2;

        var position = TeleVector - screenPos;
        var position2 = oldTeleVector - screenPos;
        var colour = Color.Lerp(Color.White, Color.Cyan, 1f / TeleGlowTimer * 10f) * (1f / TeleGlowTimer * 10f);
        if (TeleGlow)
        {
            spriteBatch.Draw(flare.Value, position, null, colour.WithAlpha(0) * ((60 - TeleGlowTimer) / 60f), 0, flareOrigin, 1f, 0, 0);
            spriteBatch.Draw(flare.Value, position, null, colour.WithAlpha(0) * 0.4f * ((60 - TeleGlowTimer) / 60f), 0, flareOrigin, 1f, 0, 0);

            spriteBatch.Draw(flare.Value, position2, null, colour.WithAlpha(0) * ((60 - TeleGlowTimer) / 60f), 0, flareOrigin, 1f, 0, 0);
            spriteBatch.Draw(flare.Value, position2, null, colour.WithAlpha(0) * 0.4f * ((60 - TeleGlowTimer) / 60f), 0, flareOrigin, 1f, 0, 0);
        }

        if (AIState is ActionState.SpecialAttacks && AttackChoice == 9 && AITimer >= 121 && AITimer <= 161)
        {
            var flare2 = CommonTextures.WhiteFlare;
            var flareOrigin2 = flare2.Size() / 2;

            Vector2 corePos = new(NPC.Center.X + 2 * NPC.spriteDirection, NPC.Center.Y - 16);
            float opacity = 1;
            if (AITimer >= 160)
                opacity = MathHelper.Lerp(1f, 0f, (AITimer - 160f) / 40f);

            var rand = Main.rand.NextFloat(.9f, 1.1f);
            spriteBatch.Draw(flare2.Value, corePos - screenPos, null, Color.IndianRed.WithAlpha(0) * .5f * opacity * rand, 0, flareOrigin2, 1.5f, 0, 0);
            spriteBatch.Draw(flare2.Value, corePos - screenPos, null, Color.White.WithAlpha(0) * opacity * rand, 0, flareOrigin2, 1f, 0, 0);
        }

        if (DashTeleOpacity > 0)
        {
            var fadeTele = CommonTextures.FadeTelegraph;
            var fadeTeleCap = CommonTextures.FadeTelegraphCap;

            var opacity = DashTeleOpacity;
            spriteBatch.Draw(fadeTele.Value, NPC.Center - screenPos, new Rectangle(0, 0, 64, 128), Color.Red.WithAlpha(0) * opacity, DashTeleRotation, new Vector2(0, 64), new Vector2(20, 1), 0, 0f);
            spriteBatch.Draw(fadeTeleCap.Value, NPC.Center - screenPos, new Rectangle(0, 0, 64, 128), Color.Red.WithAlpha(0) * opacity, DashTeleRotation + MathHelper.Pi, new Vector2(0, 64), new Vector2(1, 1), 0, 0f);

            spriteBatch.Draw(flare.Value, NPC.Center - screenPos, null, Color.Red.WithAlpha(0) * opacity, 0, flareOrigin, 4f, 0, 0);
            spriteBatch.Draw(flare.Value, NPC.Center - screenPos, null, Color.IndianRed.WithAlpha(0) * opacity, 0, flareOrigin, 2f, 0, 0);
            spriteBatch.Draw(flare.Value, NPC.Center - screenPos, null, Color.White.WithAlpha(0) * opacity, 0, flareOrigin, .7f, 0, 0);
        }

        if (TelePredictOpacity > 0)
        {
            spriteBatch.Draw(flare.Value, TelePredictVector - screenPos, null, Color.White.WithAlpha(0) * TelePredictOpacity, Main.GlobalTimeWrappedHourly * 3, flareOrigin, (float)(.5f * Math.Sin(Main.GlobalTimeWrappedHourly * 5) * .75f), 0, 0);
            spriteBatch.Draw(flare.Value, TelePredictVector - screenPos, null, Color.Cyan.WithAlpha(0) * TelePredictOpacity, -Main.GlobalTimeWrappedHourly * 3, flareOrigin, (float)(.7f * Math.Sin(Main.GlobalTimeWrappedHourly * 8) * .75f), 0, 0);
            spriteBatch.Draw(flare.Value, TelePredictVector - screenPos, null, Color.White.WithAlpha(0) * TelePredictOpacity, Main.GlobalTimeWrappedHourly * 2, flareOrigin, (float)(.5f * Math.Sin(Main.GlobalTimeWrappedHourly * 10) * .75f), 0, 0);
            spriteBatch.Draw(flare.Value, TelePredictVector - screenPos, null, Color.Cyan.WithAlpha(0) * TelePredictOpacity, -Main.GlobalTimeWrappedHourly * 2, flareOrigin, (float)(.7f * Math.Sin(Main.GlobalTimeWrappedHourly * 12) * .75f), 0, 0);

            spriteBatch.Draw(flare.Value, TelePredictVector - screenPos, null, Color.Cyan.WithAlpha(0) * TelePredictOpacity * .2f, Main.GlobalTimeWrappedHourly * 4, flareOrigin, (float)(.7f * Math.Sin(Main.GlobalTimeWrappedHourly * 12)), 0, 0);
        }

        if (headFlareOpacity > 0)
        {
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(CommonTextures.RedEyeFlare.Value, HeadPos2 + headFlareOffset - screenPos, null, Color.White * headFlareOpacity, 0, CommonTextures.RedEyeFlare.Size() / 2, 2f, SpriteEffects.None, 0);
            spriteBatch.Draw(CommonTextures.RedEyeFlare.Value, HeadPos2 + headFlareOffset - screenPos, null, Color.Red * 0.4f * headFlareOpacity, 0, CommonTextures.RedEyeFlare.Size() / 2, 1f, SpriteEffects.None, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();
        }

        if (bigGunFlareOpacity > 0)
        {
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            var shakeAmt = RedeHelper.Spread(bigGunFlareOpacity * 2);
            var extraOffset = RedeHelper.OffsetWithRotation(armRotFront, 20, 0) + shakeAmt;

            spriteBatch.Draw(CommonTextures.RedEyeFlare.Value, BigGunPos + extraOffset - screenPos, null, Color.White * bigGunFlareOpacity, 0, CommonTextures.RedEyeFlare.Size() / 2, 2f * bigGunFlareOpacity, SpriteEffects.None, 0);
            spriteBatch.Draw(CommonTextures.RedEyeFlare.Value, BigGunPos + extraOffset - screenPos, null, Color.Red * 0.4f * bigGunFlareOpacity, 0, CommonTextures.RedEyeFlare.Size() / 2, 1f * bigGunFlareOpacity, SpriteEffects.None, 0);
            spriteBatch.Draw(CommonTextures.BigFlare.Value, BigGunPos + extraOffset - screenPos, null, Color.IndianRed * bigGunFlareOpacity, 0, CommonTextures.BigFlare.Size() / 2, 1f * bigGunFlareOpacity, SpriteEffects.None, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();
        }
    }

    #endregion

    #region draw trail

    private Ellipse trail;
    private List<Vector2> trailCache = new();
    private Ellipse trail2;
    private List<Vector2> trailCache2 = new();
    private Vector2[] trailVector;
    private int trailLength = 10;

    public void TrailSetUp()
    {
        if (!Main.dedServ)
        {
            ManageCache();
            if (trailCache.Count > 3)
                ManageTrail();
        }
    }

    public void ManageCache()
    {
        var dir = NPC.spriteDirection is 1 ? 0 : 3.14f;
        var anchorPoint = NPC.Center + NPC.velocity + ArmsPos[1];
        var direction = Vector2.UnitX.RotatedBy(armRotFront + 3.14f);

        float length = 270;
        for (var i = trailVector.Length - 1; i > 0; i--) trailVector[i] = trailVector[i - 1];
        trailVector[0] = direction * length;

        trailCache = new List<Vector2>();
        float interpolantMax = 16;
        for (var i = 0; i < trailLength; i++)
            if (trailVector[i] != Vector2.Zero)
            {
                if (i >= 1)
                {
                    for (var j = 1; j < interpolantMax; j++)
                    {
                        var interpolant = Vector2.Lerp(trailVector[i - 1], trailVector[i], j / interpolantMax).SafeNormalize(Vector2.Zero) * length;
                        trailCache.Add(anchorPoint + interpolant);
                    }

                    interpolantMax = interpolantMax >= 2 ? interpolantMax - 1 : 1;
                }

                trailCache.Add(anchorPoint + trailVector[i]);
            }
    }

    public void ManageTrail()
    {
        if (NPC.IsABestiaryIconDummy)
            return;

        var anchorPoint = NPC.Center + NPC.velocity + ArmsPos[1];
        trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor => { return 1; },
            factor =>
            {
                var baseColor = Color.White;
                var endColor = Color.PaleVioletRed;
                var lp = factor.X;
                var opacity = BaseUtility.MultiLerp(lp, 1, 0);
                var col = Color.Lerp(baseColor, endColor, lp);
                return col * opacity;
            });
        trail.SetPositions(trailCache.ToArray(), anchorPoint);
    }

    public void DrawTrail()
    {
        Main.spriteBatch.End();
        Main.spriteBatch.BeginDefault(true);
        Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

        var effect = Request<Effect>("Redemption/Effects/HikariteDaggerSlash").Value;

        var world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
        var view = Main.GameViewMatrix.ZoomMatrix;
        var projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

        var texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
        effect.Parameters["transformMatrix"].SetValue(world * view * projection);
        effect.Parameters["sampleTexture"].SetValue(texture);
        effect.Parameters["horizontalFlip"].SetValue(false);
        effect.Parameters["brightTip"].SetValue(true);
        effect.Parameters["minimumDistanceFromCenter"].SetValue(1);
        effect.Parameters["squishToEdgeFactor"].SetValue(1.5f);
        effect.Parameters["squishPowerInverse"].SetValue(0.9f);
        effect.Parameters["tipColor"].SetValue(new Vector4(1, 0, 0, 1));
        effect.Parameters["interpolantStart"].SetValue(0.8f);
        effect.Parameters["interpolantEnd"].SetValue(1f);
        effect.Parameters["intensity"].SetValue(5);
        trail?.Render(effect);

        Main.spriteBatch.End();
        Main.spriteBatch.BeginDefault();
    }

    #endregion
}