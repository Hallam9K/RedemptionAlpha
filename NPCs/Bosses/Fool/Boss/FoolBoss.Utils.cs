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
using Terraria.GameContent.UI;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public partial class FoolBoss
    {
        bool IsEcho => RedeBossDowned.foolDeath >= 7;

        public void SlashHitboxes()
        {
            Rectangle newRect = default;
            bool parryActive = false;
            if (aniType is IDLE && NPC.velocity.Y == 0 && NPC.velocity.X != 0)
            {
                if (NPC.frameCounter % 5 == 0)
                {
                    Dust.NewDustPerfect(NPC.Center + new Vector2(-Main.rand.Next(86, 96) * NPC.spriteDirection, NPC.height / 2), DustID.TreasureSparkle, new Vector2(-Main.rand.NextFloat(0, 1) * NPC.spriteDirection, -Main.rand.NextFloat(0, 1)), 0, new Color(255, 230, 60) * 0.8f, .5f);
                }
            }
            else if (aniType is DUAL_SLASH2)
            {
                if (NPC.frame.Y is 0)
                {
                    int extend = 18;
                    newRect = new((int)NPC.Center.X - 106, (int)NPC.Center.Y - 98, 106 + extend, 156);
                    if (NPC.spriteDirection == 1)
                        newRect.X += newRect.Width - extend;
                    if (NPC.frameCounter < 5)
                    {
                        ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                        DamageInHitbox(newRect, NPC.damage, 8, parried);
                    }
                    parryActive = true;
                }
                else if (NPC.frame.Y is 5)
                {
                    int extend = 68;
                    newRect = new((int)NPC.Center.X - 194, (int)NPC.Center.Y - 6, 194 + extend, 30);
                    if (NPC.spriteDirection == 1)
                        newRect.X += newRect.Width - extend;
                    if (NPC.frameCounter < 5 * 6)
                    {
                        ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                        DamageInHitbox(newRect, NPC.damage, 6, parried);
                    }
                    parryActive = true;
                }
            }
            else if (aniType is SHOVEL_SLASH2)
            {
                if (NPC.frame.Y is 0)
                {
                    int extend = -50;
                    newRect = new((int)NPC.Center.X - 124, (int)NPC.Center.Y - 52, 124 + extend, 80);
                    if (NPC.spriteDirection == 1)
                        newRect.X += newRect.Width - extend;
                    if (NPC.frameCounter < 5)
                    {
                        ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                        DamageInHitbox(newRect, NPC.damage, 10, parried);
                    }
                    parryActive = true;
                }
                else if (NPC.frame.Y is 1)
                {
                    int extend = -10;
                    newRect = new((int)NPC.Center.X - 124, (int)NPC.Center.Y - 108, 124 + extend, 136);
                    if (NPC.spriteDirection == 1)
                        newRect.X += newRect.Width - extend;
                    if (NPC.frameCounter < 10)
                    {
                        ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                        DamageInHitbox(newRect, NPC.damage, 10, parried);
                    }
                    parryActive = true;
                }
            }
            else if (aniType is SIDEWAYS_SLASH)
            {
                if (NPC.frame.Y is 4)
                {
                    int extend = 68;
                    newRect = new((int)NPC.Center.X - 194, (int)NPC.Center.Y - 6, 194 + extend, 30);
                    if (NPC.spriteDirection == 1)
                        newRect.X += newRect.Width - extend;
                    if (NPC.frameCounter < 5 * 5)
                    {
                        ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                        DamageInHitbox(newRect, NPC.damage, 6, parried);
                    }
                    parryActive = true;
                }
            }
            else if (aniType is CHARGE && NPC.frame.Y is 4 && NPC.frame.X < 2)
            {
                if (NPC.frameCounter % 3 == 0)
                    RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, 0.75f, Color.Goldenrod.WithAlpha(0));

                float rot = 0;
                if (wackyRotation)
                    rot = NPC.spriteDirection == -1 ? (float)Math.PI : 0;

                Vector2 tip = NPC.Center + RedeHelper.PolarVector(144 * NPC.spriteDirection, NPC.rotation + rot);
                NPC.RedemptionHitbox().CreateExtendedHitbox(new Rectangle((int)(tip.X - 26), (int)(tip.Y - 26), 52, 52));
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC target = Main.npc[i];
                    if (!target.active || target.whoAmI == NPC.whoAmI || (!target.friendly &&
                        !NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[target.type]))
                        continue;

                    float c = 0;
                    if (target.Redemption().immuneToNPC[NPC.whoAmI] > 0 || !Collision.CheckAABBvLineCollision(target.position, target.Size, NPC.Center, NPC.Center + RedeHelper.PolarVector(144 * NPC.spriteDirection, NPC.rotation + rot), 26, ref c))
                        continue;

                    target.Redemption().immuneToNPC[NPC.whoAmI] = 30;
                    int hitDirection = NPC.Center.X > target.Center.X ? -1 : 1;
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        BaseAI.DamageNPC(target, NPC.damage, 1 + (NPC.velocity.Length() / 3), hitDirection, NPC);
                }
                for (int p = 0; p < Main.maxPlayers; p++)
                {
                    Player target = Main.player[p];
                    if (!target.active || target.dead)
                        continue;

                    float c = 0;
                    if (!Collision.CheckAABBvLineCollision(target.position, target.Size, NPC.Center, NPC.Center + RedeHelper.PolarVector(144 * NPC.spriteDirection, NPC.rotation + rot), 26, ref c))
                        continue;

                    int hitDirection = NPC.Center.X > target.Center.X ? -1 : 1;
                    if (Main.netMode != NetmodeID.Server)
                        BaseAI.DamagePlayer(target, NPC.damage, 1 + (NPC.velocity.Length() / 3), hitDirection, NPC);
                }
            }
            else if (aniType is SPRINT_SLASH)
            {
                if (NPC.frame.Y is 2)
                {
                    int extend = 48;
                    newRect = new((int)NPC.Center.X - 96, (int)NPC.Center.Y - 44, 96 + extend, 98);
                    if (NPC.spriteDirection == 1)
                        newRect.X += newRect.Width - extend;
                    if (NPC.frameCounter < 33)
                    {
                        ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                        DamageInHitbox(newRect, NPC.damage, 15, parried);
                    }
                    parryActive = true;
                }
                else if (NPC.frame.Y is 3)
                {
                    int extend = -4;
                    newRect = new((int)NPC.Center.X - 94, (int)NPC.Center.Y - 88, 90 + extend, 132);
                    if (NPC.spriteDirection == 1)
                        newRect.X += newRect.Width - extend;
                    if (NPC.frameCounter < 41)
                    {
                        ProjHelper.SwordClashHostile(newRect, NPC, ref parried);
                        DamageInHitbox(newRect, NPC.damage, 10, parried);
                    }
                    parryActive = true;
                }
            }
            else if (aniType is JAVELIN_FALL)
            {
                int extend = 6;
                newRect = new((int)NPC.Center.X - 32, (int)NPC.Center.Y + 24, 32 + extend, 68);
                if (NPC.spriteDirection == 1)
                    newRect.X += newRect.Width - extend;

                DamageInHitbox(newRect, NPC.damage, 8, parried);
                parryActive = true;
            }
            NPC.Redemption().CreateParryWindow(newRect, ref parryActive);

            if (parried)
            {
                NPC.frame.Y = 5;
                SwapAnimation(PARRY_HIT, true);
                NPC.velocity.X = -4 * NPC.spriteDirection;
                afterimageOpacity = 0;
                magicOpacity = 0;
                AITimer = 60;
                TimerRand = 0;
                TimerRand2 = 0;
                AIState = ActionState.Parry;
                parried = false;
                NPC.netUpdate = true;
            }
        }

        private Rectangle ParryBlockHitbox;
        private bool blocked;
        private void ParryHit(ref NPC.HitModifiers modifiers)
        {
            NPC.frame.Y = 5;
            SwapAnimation(PARRY_HIT, true);

            NPC.velocity.X -= 1 * NPC.spriteDirection;

            Vector2 randPoint = RedeHelper.RandomPointInArea(ParryBlockHitbox.TopLeft(), ParryBlockHitbox.BottomRight());
            RedeDraw.SpawnExplosion(randPoint, Color.White, shakeAmount: 0, scale: .5f, noDust: true, rot: Main.rand.NextFloat(MathHelper.PiOver4, 3 * MathHelper.PiOver4), tex: "Redemption/Textures/SwordClash");

            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.SwordClash with { Volume = .3f }, NPC.position);
            DustHelper.DrawCircle(randPoint, DustID.SilverCoin, 1, 4, 4, nogravity: true);

            modifiers.DisableCrit();
            modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, SoundID.Tink, 0.2f, true, DustID.GoldCoin);

            if (AITimer >= 70 && AITimer < 120)
            {
                NPC.velocity.X = 0;

                magicOpacity = 1f;
                SoundEngine.PlaySound(CustomSounds.Reflect.WithPitchOffset(.5f), NPC.position);

                AIState = ActionState.DashAttack;
                SwapAnimation(CHARGE, false);
                NPC.frame.Y = 0;
                NPC.frame.X = 0;
                TimerRand = 0;
                TimerRand2 = 0;
                AITimer = 19;

                NPC.netUpdate = true;
            }
        }

        public List<int> AttackList = new() { 2, 4, 5, 7, 8, 9, 14, 22 };
        public List<int> MagicList = new() { 15, 16, 17, 18, 20, 21 };
        public List<int> CopyList = null;
        public List<int> CopyList2 = null;
        void AttackChoice()
        {
            Player player = GetAnyPlayerTarget();
            bool far = player.DistanceSQ(NPC.Center) > 800 * 800;
            bool near = player.DistanceSQ(NPC.Center) < 200 * 200;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int attempts = 0;
            while (attempts == 0)
            {
                if (magicCooldown > 0)
                {
                    if (CopyList == null || CopyList.Count == 0)
                        CopyList = new List<int>(AttackList);
                    AIState = (ActionState)CopyList[Main.rand.Next(0, CopyList.Count)];

                    CopyList.Remove((int)AIState);
                    NPC.netUpdate = true;

                    if (AIState is ActionState.SlashAttack && !near)
                        continue;
                    if ((AIState is ActionState.ShovelAttack or ActionState.TenebrousBlitz or ActionState.CorkscrewToss or ActionState.SprintSlash) && near)
                        continue;
                    if (AIState is ActionState.SlashAttack && !near)
                        continue;
                    if (AIState is ActionState.AirDash && near && !Main.rand.NextBool(3))
                        continue;
                    if (AIState is ActionState.Parry && ((near && !Main.rand.NextBool(3)) || (!near && !Main.rand.NextBool(6))))
                        continue;
                    if (AIState is ActionState.JavelinSlam && (NPC.life > (int)(NPC.lifeMax * .75f) || !Main.rand.NextBool(3)))
                        continue;
                }
                else
                {
                    if (CopyList2 == null || CopyList2.Count == 0)
                        CopyList2 = new List<int>(MagicList);
                    AIState = (ActionState)CopyList2[Main.rand.Next(0, CopyList2.Count)];
                    if (AIState is ActionState.EmeraldGleam && CopyList2.Count != 1)
                        continue;

                    CopyList2.Remove((int)AIState);
                    NPC.netUpdate = true;

                    if (AIState is ActionState.EmeraldGleam && NPC.life > NPC.lifeMax / 2)
                        continue;
                    if (AIState is ActionState.EmeraldAsteroidShower && NPC.life > NPC.lifeMax / 3)
                        continue;

                    magicCooldown = Main.rand.Next(2, 6);
                }
                attempts++;
            }
        }

        void ResetVars()
        {
            afterimageOpacity = 0;
            magicOpacity = 0;
            AITimer = 0;
            TimerRand = Main.rand.Next(120, 180);
            TimerRand2 = 0;
            AIState = ActionState.Idle;
            NPC.netUpdate = true;
        }

        void StompEffect(float skewX = 0)
        {
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
            for (int i = 0; i < 20; i++)
            {
                int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                Main.dust[dustIndex].velocity.Y -= 2f;
                Main.dust[dustIndex].velocity.X += skewX;
                Main.dust[dustIndex].noGravity = false;
            }
            for (int i = 0; i < 30; i++)
            {
                int d = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>());
                Main.dust[d].fadeIn = 300;
                Main.dust[d].velocity.Y -= Main.rand.Next(1, 4);
                Main.dust[d].velocity.X += skewX;
            }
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
            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = .5f }, NPC.position);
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

            if (aniType is DUAL_SLASH2 && NPC.frame.Y is 0)
            {
                parried = false;
                if (attacker.DistanceSQ(NPC.Center) > 100 * 100)
                {
                    afterimageOpacity = 1;
                    NPC.velocity.X += 8 * NPC.spriteDirection;
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = .1f }, NPC.position);
            }
            else if ((aniType is DUAL_SLASH2 && NPC.frame.Y is 5) || (aniType is SIDEWAYS_SLASH && NPC.frame.Y is 4))
            {
                parried = false;
                if (attacker.DistanceSQ(NPC.Center) > 180 * 180)
                {
                    afterimageOpacity = 1;
                    NPC.velocity.X += 16 * NPC.spriteDirection;
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Slice5, NPC.position);
            }
            else if (aniType is SHOVEL_SLASH1 && NPC.frame.Y is 4)
            {
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 3;
                for (int i = 0; i < 20; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(-33 * NPC.spriteDirection, 10), NPC.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                    Main.dust[dustIndex].velocity.Y -= 2f;
                    Main.dust[dustIndex].noGravity = false;
                }
                for (int i = 0; i < 30; i++)
                {
                    int d = Dust.NewDust(NPC.BottomLeft - new Vector2(-33 * NPC.spriteDirection, 10), NPC.width, 2, DustType<SlateRubbleDust>());
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y -= Main.rand.Next(1, 4);
                }
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.BrickHit with { Pitch = -0.1f }, NPC.position);
                    SoundEngine.PlaySound(CustomSounds.Slice5, NPC.position);
                }
            }
            else if (aniType is SHOVEL_SLASH2 && NPC.frame.Y is 0)
            {
                parried = false;
                for (int i = 0; i < 40; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(NPC.spriteDirection == -1 ? 66 : -33, 10), NPC.width * 2, 2, DustType<SlateRubbleDust>(), Scale: Main.rand.NextFloat(.5f, 2f));
                    Main.dust[dustIndex].velocity.Y -= 6f;
                    Main.dust[dustIndex].velocity.X += 10f * NPC.spriteDirection;
                    Main.dust[dustIndex].noGravity = false;
                }
                for (int i = 0; i < 60; i++)
                {
                    int d = Dust.NewDust(NPC.BottomLeft - new Vector2(-33 * NPC.spriteDirection, 10), NPC.width * 2, 2, DustType<SlateRubbleDust>(), Scale: Main.rand.NextFloat(.5f, 2f));
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.X += 10f * NPC.spriteDirection;
                    Main.dust[d].velocity.Y -= Main.rand.Next(1, 11);
                }
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = -0.1f }, NPC.position);
                    SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = -0.1f }, NPC.position);
                }
            }
            else if (aniType is SPRINT_SLASH && NPC.frame.Y is 1)
            {
                parried = false;
                NPC.velocity.X += 16 * NPC.spriteDirection;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = .1f }, NPC.position);
            }
            else if (aniType is PARRY && NPC.frame.Y is 2)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Slam1 with { Pitch = .2f }, NPC.position);
            }
            else if (aniType is JAVELIN_PREPARE)
            {
                if (NPC.frame.Y is 1)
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
                }
                if (NPC.frame.Y is 3)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .2f }, NPC.position);
                }
                if (NPC.frame.Y is 8)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = .6f }, NPC.position);
                }
            }
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    AITimer = 0;
                    TimerRand = 13;
                    NPC.netUpdate = true;
                    break;
                case "b":
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            if (ID == 2)
            {
                AITimer = 0;
                TimerRand = 13;
                NPC.netUpdate = true;
                return;
            }
            AITimer = 9999;
        }
    }
}