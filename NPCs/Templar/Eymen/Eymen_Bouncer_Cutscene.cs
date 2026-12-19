using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.NPCs.Bastion;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Templar.Eymen
{
    public class Eymen_Bouncer_Cutscene : Eymen
    {
        public override string Texture => "Redemption/NPCs/Templar/Eymen/Eymen";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 74;
            NPC.lifeMax = 330000;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            SetFrameCounts(0, 0, 0, 0);
            SetOrigins(new(0, 12), new(0, 11), new(-9, -8), new(-1, -22), new(6.5f, 0.5f));

            robeChain = new EymenRobePhys();
        }
        public override void OnKill() { }
        public override void ModifyNPCLoot(NPCLoot npcLoot) { }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) { }

        Vector2 CamLock;
        public override bool PreAI()
        {
            Lighting.AddLight(NPC.Center, 1f, 1f, 1f);
            RedeSystem.Silence = true;

            if (NPC.target < 255)
            {
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.type != NPCType<BalvathBouncer>() || npc.ai[0] != (float)BalvathBouncer.ActionState.QuestEnd)
                        continue;

                    NPC.target = npc.WhoAmIToTargettingIndex;
                }
            }
            Entity attacker = Attacker();

            NPC.spriteDirection = NPC.direction;
            if (!NPC.HasNPCTarget || (TimerRand == 0 && Main.npc[NPC.TranslatedTargetIndex].type != NPCType<BalvathBouncer>()))
            {
                NPC.active = false;
                return false;
            }

            switch (TimerRand)
            {
                default:
                    AITimer++;
                    if (AITimer < 60 && NPC.HasNPCTarget)
                         CamLock = Main.npc[NPC.TranslatedTargetIndex].Center;

                    if (AITimer == 60)
                    {
                        if (!FadeEffect.IsFading)
                            FadeEffect.StartFadeOut(0.016, selfDraw: true);
                    }

                    if (AITimer >= 124 && AITimer < 175)
                        FadeEffect.StartFadeIn(0.02, selfDraw: true);

                    if (AITimer == 175)
                    {
                        FadeEffect.StartFadeIn(.01, true);
                    }
                    if (AITimer >= 135 && CamLock != Vector2.Zero)
                    {
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, CamLock, ScreenPlayer.CutscenePriority.Max, 20000, 40000, 20000);
                    }

                    if (AITimer == 240)
                    {
                        AfterimageOpacity = 1;
                        SwapWingAnimation(WING_FLY);
                    }

                    if (AITimer >= 240)
                    {
                        NPC.LookAtEntity(attacker);
                        AfterimageOpacity -= .05f;
                        NPC.rotation = 0;
                        NPC.velocity.X *= .98f;
                    }

                    NPC.alpha = (int)MathHelper.Max(NPC.alpha, 0);

                    if (AITimer == 240 + (6 * 5))
                    {
                        NPC.noGravity = false;
                        NPC.velocity.Y = -22;
                        NPC.velocity.X = 7;
                        NPC.netUpdate = true;
                    }
                    if (AITimer >= 240 + (6 * 5))
                        NPC.alpha -= 50;

                    if (AITimer == 240 + (120 - 15))
                    {
                        SwapWingAnimation(WING_DASH);
                    }

                    if (AITimer >= 240 + 120)
                    {
                        NPC.noGravity = true;

                        AfterimageOpacity = 2f;

                        NPC.velocity = NPC.DirectionTo(CamLock) * 40;
                        NPC.rotation = NPC.velocity.ToRotation() + (NPC.spriteDirection == -1 ? MathHelper.Pi : 0);

                        AITimer = 0;
                        TimerRand = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (CamLock != Vector2.Zero)
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, CamLock, ScreenPlayer.CutscenePriority.Max, 20000, 40000, 20000);

                    NewArmsRotation[1] = 0.4f * NPC.spriteDirection;

                    RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 1.6f, Color.LightYellow.WithAlpha(0), deAcc: .96f, extension: 150);

                    if (AITimer++ >= 2)
                    {
                        SoundEngine.PlaySound(CustomSounds.QuickBlade, NPC.position);
                        SoundEngine.PlaySound(SoundID.Item71, NPC.position);

                        AITimer = 0;
                        TimerRand = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (CamLock != Vector2.Zero)
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, CamLock, ScreenPlayer.CutscenePriority.Max, 20000, 40000, 20000);

                    NewArmsFrame[1] = 4;
                    float targetAngle = MathHelper.Pi + MathHelper.PiOver4 + .3f;
                    if (AITimer++ <= 30)
                    {
                        NewArmsRotation[1] = MathHelper.Lerp(0.4f, targetAngle, EaseFunction.EaseCircularOut.Ease(AITimer / 30f)) * -NPC.spriteDirection;
                    }
                    else
                        NewArmsRotation[1] = targetAngle * -NPC.spriteDirection;

                    NPC.velocity *= .96f;

                    if (AITimer == 30)
                    {
                        TeleportVisuals(NPC.velocity.ToRotation(), false);

                        NPC.alpha = 255;
                    }
                    if (AITimer >= 120)
                    {
                        NPC.active = false;
                    }
                    break;
            }

            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
            {
                oldRot[k] = oldRot[k - 1];
                oldRotArm[k] = oldRotArm[k - 1];
                oldPos[k] = oldPos[k - 1];
            }
            oldRot[0] = NPC.rotation;
            oldRotArm[0] = ArmsRotation[1];
            oldPos[0] = NPC.Center;

            if (TeleGlow)
            {
                TeleGlowTimer += 3;
                if (TeleGlowTimer > 60)
                {
                    TeleGlow = false;
                    TeleGlowTimer = 0;
                }
            }

            FindFrame();
            return false;
        }
    }
}