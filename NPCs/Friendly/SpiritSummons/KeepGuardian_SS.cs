using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Kingdom.AncientAutomaton;
using Redemption.NPCs.Kingdom.KeepGuardian;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class KeepGuardian_SS : SSBase
    {
        public override string Texture => "Redemption/NPCs/Kingdom/KeepGuardian/KeepGuardian";
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            Block,
            ShieldSlam,
            SideSlash,
            SlamSlash,
            Parry,
            EyeZap,
            SoulMove = 10
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float TimerRand2 => ref NPC.ai[3];
        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 13;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCSets.UsesGuardPoints[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            NPC.width = 74;
            NPC.height = 88;
            NPC.damage = 1100;
            NPC.defense = 180;
            NPC.lifeMax = 50000;
            NPC.HitSound = CustomSounds.MetalHit;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.Redemption().visionRange = 1200;
            NPC.RedemptionGuard().GuardPoints = NPC.lifeMax / 3;
            CooldownTime = 60 * 60;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;

            robeChain = new KeepGuardianRobePhys();
        }
        protected static IPhysChain robeChain;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                RedeDraw.SpawnExplosion(NPC.Center, Color.Orange, scale: 2, shakeAmount: 10);
                for (int g = 0; g < 10; g++)
                {
                    int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, default, Main.rand.Next(61, 64));
                    Main.gore[goreIndex].scale = 1f;
                    Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                }
                for (int i = 0; i < 15; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);
                    Main.dust[dustIndex2].velocity *= 5f;
                }
                for (int i = 0; i < 15; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.Block or ActionState.Parry or ActionState.ShieldSlam && NPC.frame.Y >= SHIELDING_FRAMESTART + 2 && NPC.frame.Y <= SHIELDING_FRAMESTART + 8 && !NPC.RedemptionGuard().GuardBroken)
            {
                modifiers.DisableCrit();
                modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, CustomSounds.StoneHit, 0.1f, true, DustType<SlateRubbleDust>(), SoundID.NPCDeath43, 50, 1, 1000);

                if (AITimer >= 120 && AIState != ActionState.ShieldSlam)
                {
                    NPC.velocity.X = 0;

                    riposted = true;

                    for (int i = 0; i < 20; i++)
                    {
                        int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<DustSpark2>(), newColor: Color.IndianRed, Scale: 2f);
                        Main.dust[dust].velocity.Y = -2;
                        Main.dust[dust].velocity.X = 0;
                        Main.dust[dust].noGravity = true;
                    }
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, NPC.position);
                    SoundEngine.PlaySound(CustomSounds.Reflect.WithPitchOffset(.5f), NPC.position);

                    SwapAnimation(SLAM_SLASH_PREP);
                    AIState = ActionState.Parry;
                    TimerRand = 0;
                    AITimer = 0;

                    NPC.netUpdate = true;
                }
            }
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (!(AIState is ActionState.Block && NPC.frame.Y >= SHIELDING_FRAMESTART + 2 && NPC.frame.Y <= SHIELDING_FRAMESTART + 8 && !NPC.RedemptionGuard().GuardBroken))
                return;

            if (!ProjReflect.FriendlyReflectCheck(projectile, NPC, 10000) || ProjReflect.ProjBlockBlacklist(projectile, true))
                return;

            if (projectile.penetrate > 1)
                projectile.timeLeft = Math.Min(projectile.timeLeft, 1);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (AIState == ActionState.ShieldSlam)
            {
                SoundEngine.PlaySound(CustomSounds.ShieldBash.WithPitchOffset(-0.5f), NPC.position);
                if (hurtInfo.Damage >= 50)
                {
                    target.AddBuff(BuffType<StunnedDebuff>(), 60);
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit)
        {
            int damageDone = hit.Damage;
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            if (AIState == ActionState.ShieldSlam)
            {
                SoundEngine.PlaySound(CustomSounds.ShieldBash.WithPitchOffset(-0.5f), NPC.position);
                if (hit.Damage >= 500 && target.knockBackResist > 0)
                {
                    target.AddBuff(BuffType<StunnedDebuff>(), (int)(60 * target.knockBackResist));
                }
            }
        }

        public override bool CheckActive() => false;

        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(Type);
        }

        private int runCooldown;
        private bool parried;
        private bool riposted;
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            bool parryActive = false;

            Vector2 hitboxOrigin = NPC.Center + new Vector2(60 * NPC.spriteDirection, 11);
            Rectangle SlashHitbox = new((int)hitboxOrigin.X - (184 / 2), (int)hitboxOrigin.Y - (22 / 2), 184, 22);
            Vector2 slamHitboxOrigin = NPC.Center + new Vector2(52 * NPC.spriteDirection, -15);
            Rectangle SlamHitbox = new((int)slamHitboxOrigin.X - (188 / 2), (int)slamHitboxOrigin.Y - (162 / 2), 188, 162);

            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    AITimer++;
                    if (AITimer >= TimerRand || NPC.DistanceSQ(player.Center) > 200 * 200)
                    {
                        moveTo = NPC.FindGround(20);
                        if (NPC.DistanceSQ(player.Center) > 200 * 200)
                            moveTo = (player.Center + new Vector2(20 * NPC.RightOfDir(player), 0)) / 16;
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }

                    SightCheck();
                    break;

                case ActionState.Wander:
                    SightCheck();

                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 280);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 0.8f * GetMoveSpeed(), 8, 8, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    SightCheck(true);

                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        AITimer = 0;
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    AITimer++;

                    float speedBonus = riposted ? 2 : 1;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    if (NPC.DistanceSQ(attacker.Center) < 100 * 100)
                    {
                        NPCHelper.HorizontallyMove(NPC, NPCHelper.RunAwayVector(NPC, attacker), 0.08f, (2f + speedBonus) * GetMoveSpeed(), 6, 6, NPC.Center.Y > attacker.Center.Y, attacker, false);

                        if (AITimer % 10 == 0 && !Main.rand.NextBool(3))
                        {
                            if (!Main.rand.NextBool())
                            {
                                SwapAnimation(SLAM_SLASH_PREP);
                                AIState = ActionState.SlamSlash;
                            }
                            else
                            {
                                SwapAnimation(SIDE_SLASH_PREP);
                                AIState = ActionState.SideSlash;
                            }
                            NPC.velocity.X = 0;
                            AITimer = 0;
                            NPC.netUpdate = true;
                            break;
                        }
                    }
                    else if (NPC.DistanceSQ(attacker.Center) > 120 * 120 || !NPC.Sight(attacker, -1, false, true))
                    {
                        NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.08f, (3f + speedBonus) * GetMoveSpeed(), 6, 6, NPC.Center.Y > attacker.Center.Y, attacker, false);

                        bool outOfSight = !NPC.Sight(attacker, -1, false, true) && Main.rand.NextBool();
                        bool farAway = NPC.DistanceSQ(attacker.Center) > 800 * 800 && Main.rand.NextBool(4);
                        if (AITimer % 60 == 0 && (outOfSight || farAway))
                        {
                            AIState = ActionState.EyeZap;
                            NPC.velocity.X = 0;
                            AITimer = 0;
                            NPC.netUpdate = true;
                            break;
                        }
                    }
                    else
                    {
                        if (NPC.velocity.X < 1 && NPC.velocity.X > -1)
                            NPC.LookAtEntity(attacker);

                        if (NPC.velocity.Y == 0)
                            NPC.velocity.X *= .7f;

                        if (AITimer % 10 == 0 && !Main.rand.NextBool(3))
                        {
                            if (!Main.rand.NextBool())
                            {
                                SwapAnimation(SLAM_SLASH_PREP);
                                AIState = ActionState.SlamSlash;
                            }
                            else
                            {
                                SwapAnimation(SIDE_SLASH_PREP);
                                AIState = ActionState.SideSlash;
                            }
                            NPC.velocity.X = 0;
                            AITimer = 0;
                            NPC.netUpdate = true;
                            break;
                        }
                    }

                    if (aniType != IDLE && NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (AITimer % 180 == 0 && !Main.rand.NextBool(3) && !NPC.RedemptionGuard().GuardBroken)
                    {
                        SwapAnimation(BLOCK);
                        NPC.velocity.X = 0;
                        AITimer = 0;
                        AIState = ActionState.Block;
                        NPC.netUpdate = true;
                        break;
                    }
                    break;
                case ActionState.Block:
                    if (NPC.ThreatenedCheck(ref runCooldown, 300) || NPC.RedemptionGuard().GuardBroken)
                    {
                        AITimer = 0;
                        SwapAnimation(IDLE);
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0;

                    if (AITimer++ >= 60 && NPC.DistanceSQ(attacker.Center) < 200 * 200 && Main.rand.NextBool(30))
                    {
                        SwapAnimation(BLOCK_SLAM);
                        AITimer = 0;
                        AIState = ActionState.ShieldSlam;
                        NPC.netUpdate = true;
                    }

                    if (AITimer >= 240)
                    {
                        SwapAnimation(BLOCK_END, true);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.ShieldSlam:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300) || NPC.RedemptionGuard().GuardBroken)
                    {
                        AITimer = 0;
                        SwapAnimation(IDLE);
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (AITimer++ == 0)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 5;

                        SoundEngine.PlaySound(CustomSounds.PlungingJavelin.WithPitchOffset(-0.5f), NPC.position);

                        NPC.velocity.X += 20 * NPC.spriteDirection;
                    }

                    if (AITimer < 10)
                    {
                        Vector2 shieldSlamHitboxOrigin = NPC.Center + new Vector2(34 * NPC.spriteDirection, 3);
                        Rectangle ShieldSlamHitbox = new((int)shieldSlamHitboxOrigin.X - (64 / 2), (int)shieldSlamHitboxOrigin.Y - (82 / 2), 64, 82);

                        NPC.RedemptionHitbox().DamageInHitbox(NPC, 0, ShieldSlamHitbox, NPC.damage, 14f, parried, 10);
                    }

                    if (AITimer >= 60)
                    {
                        SwapAnimation(IDLE);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.SideSlash:
                    NPC.Redemption().ignoreNewTargeting = true;
                    NPC.LookAtEntity(attacker);
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.8f;

                    if (AITimer++ == 30)
                    {
                        parried = false;

                        SwapAnimation(SIDE_SLASH, true);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 5;

                        SoundEngine.PlaySound(CustomSounds.Slice5.WithPitchOffset(-0.5f).WithVolumeScale(0.6f), NPC.position);

                        NPC.velocity.X += 4 * NPC.spriteDirection;
                    }

                    if (AITimer >= 33 && AITimer <= 36)
                    {
                        ProjHelper.SwordClashFriendly(SlashHitbox, NPC, ref parried);
                        NPC.RedemptionHitbox().DamageInHitbox(NPC, 0, SlashHitbox, NPC.damage, 6f, parried, 10);
                        parryActive = true;
                    }

                    if (AITimer >= 50)
                    {
                        SwapAnimation(IDLE);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.SlamSlash:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.8f;

                    if (AITimer++ == 50)
                    {
                        parried = false;

                        SwapAnimation(SLAM_SLASH, true);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                        SoundEngine.PlaySound(CustomSounds.Slice5.WithPitchOffset(-0.2f).WithVolumeScale(0.8f), NPC.position);

                        Vector2 slamHitOrigin = NPC.Center + new Vector2(114 * NPC.spriteDirection, 44);
                        if (Collision.SolidCollision(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12))
                        {
                            TimerRand = 1;
                            SoundEngine.PlaySound(CustomSounds.Slam1, NPC.position);
                            SoundEngine.PlaySound(CustomSounds.Slash1, NPC.position);
                            for (int i = 0; i < 40; i++)
                            {
                                int d = Dust.NewDust(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12, DustType<SlateRubbleDust>(), 0, -4, Scale: 2);
                                Main.dust[d].fadeIn = 120;
                                Dust.NewDust(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12, DustID.Smoke, 0, -4);
                            }

                            Shoot(new Vector2(NPC.Center.X + (90f * NPC.spriteDirection), NPC.Bottom.Y), ProjectileType<FoolBoss_EmeraldWave_SS>(), (int)(NPC.damage * 0.9f), new Vector2(1f * NPC.spriteDirection, 0), 0, riposted ? 30 : 10);
                        }
                        else
                            TimerRand = 0;

                        NPC.velocity.X += 2 * NPC.spriteDirection;
                    }

                    if (AITimer > 50 && AITimer <= 53)
                    {
                        ProjHelper.SwordClashFriendly(SlamHitbox, NPC, ref parried);
                        NPC.RedemptionHitbox().DamageInHitbox(NPC, 0, SlamHitbox, NPC.damage, 9f, parried, 10);
                        parryActive = true;
                    }

                    if (AITimer == 73)
                    {
                        Vector2 slamHitOrigin = NPC.Center + new Vector2(114 * NPC.spriteDirection, 44);
                        if (Collision.SolidCollision(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12))
                        {
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 5;

                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact.WithPitchOffset(-0.3f), NPC.position);
                            for (int i = 0; i < 20; i++)
                            {
                                int d = Dust.NewDust(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12, DustType<SlateRubbleDust>(), 0, -4, Scale: 2);
                                Main.dust[d].fadeIn = 120;
                                Dust.NewDust(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12, DustID.Smoke, 0, -4);
                            }
                        }
                    }

                    if (AITimer >= 90)
                    {
                        SwapAnimation(IDLE);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Parry:
                    NPC.Redemption().ignoreNewTargeting = true;
                    NPC.LookAtEntity(attacker);
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.8f;

                    if (aniType == SLAM_SLASH_PREP)
                        NPC.frameCounter += 3;

                    if (AITimer++ == 20)
                    {
                        parried = false;

                        SwapAnimation(SLAM_SLASH, true);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 15;

                        SoundEngine.PlaySound(CustomSounds.Slice5.WithPitchOffset(-0.2f).WithVolumeScale(0.8f), NPC.position);

                        Vector2 slamHitOrigin = NPC.Center + new Vector2(114 * NPC.spriteDirection, 44);
                        if (Collision.SolidCollision(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12))
                        {
                            SoundEngine.PlaySound(CustomSounds.Slam1, NPC.position);
                            SoundEngine.PlaySound(CustomSounds.Slash1, NPC.position);
                            for (int i = 0; i < 40; i++)
                            {
                                int d = Dust.NewDust(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12, DustType<SlateRubbleDust>(), 0, -6, Scale: 2);
                                Main.dust[d].fadeIn = 120;
                                Dust.NewDust(slamHitOrigin - new Vector2(60 / 2, 12 / 2), 60, 12, DustID.Smoke, 0, -6);
                            }

                            Shoot(new Vector2(NPC.Center.X + (90f * NPC.spriteDirection), NPC.Bottom.Y), ProjectileType<FoolBoss_EmeraldWave_SS>(), (int)(NPC.damage * 0.9f), new Vector2(1f * NPC.spriteDirection, 0), 0, 30);
                        }

                        NPC.velocity.X += 6 * NPC.spriteDirection;
                    }

                    if (AITimer >= 20 && AITimer <= 23)
                    {
                        ProjHelper.SwordClashFriendly(SlamHitbox, NPC, ref parried);
                        NPC.RedemptionHitbox().DamageInHitbox(NPC, 0, SlamHitbox, NPC.damage, 9f, parried, 10);
                        parryActive = true;
                    }

                    if (AITimer >= 26)
                    {
                        if (TimerRand++ < 2)
                        {
                            SwapAnimation(SLAM_SLASH_PREP);
                            AITimer = 0;
                            NPC.netUpdate = true;
                            break;
                        }
                        SwapAnimation(IDLE);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.EyeZap:
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        AITimer = 0;
                        SwapAnimation(IDLE);
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0;

                    AITimer++;
                    if (AITimer == 5)
                    {
                        SoundEngine.PlaySound(CustomSounds.NebSound2 with { Volume = .9f }, NPC.position);
                        eyeGlow = 60 / 90f;
                    }
                    if (AITimer > 40 && AITimer % 4 == 0)
                    {
                        eyeFlare = true;
                        eyeFlareTimer = 0;

                        Vector2 shootPos = NPC.Center + RedeHelper.OffsetWithRotation(NPC, 31, -9);
                        int p = Shoot(shootPos, ProjectileType<GoldZap_Proj_SS>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(16, (attacker.Center - shootPos).ToRotation()), CustomSounds.Laser2);
                        Main.projectile[p].tileCollide = false;
                    }
                    if (AITimer > 60)
                    {
                        AIState = ActionState.Alert;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.SoulMove:
                    SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, ref moveTo, 1, 2.5f, yOffset: 24);
                    break;
            }
            Main.LocalPlayer.Redemption().CreateParryWindow(SlashHitbox, ref parryActive);

            if (AIState is not ActionState.SoulMove)
            {
                if (NoSpiritEffect(NPC))
                    NPC.alpha = 0;
                else
                {
                    NPC.alpha += Main.rand.Next(-10, 11);
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 0, 30);
                }
            }

            eyeGlow -= .02f;
            eyeGlow = MathHelper.Max(eyeGlow, 0);
            if (eyeFlare)
            {
                if (++eyeFlareTimer > 60)
                {
                    eyeFlare = false;
                    eyeFlareTimer = 0;
                }
            }

            if (riposted && Main.rand.NextBool(4))
            {
                int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<DustSpark2>(), newColor: Color.IndianRed, Scale: 2f);
                Main.dust[dust].velocity.Y = -2;
                Main.dust[dust].velocity.X = 0;
                Main.dust[dust].noGravity = true;
            }
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = robeChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = RedeHelper.OffsetWithRotation(NPC.rotation, -12 * NPC.spriteDirection, -10);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;

            switch (aniType)
            {
                case IDLE:
                    if (NPC.collideY || NPC.velocity.Y == 0)
                    {
                        NPC.rotation = 0;
                        if (NPC.velocity.X >= -0.01f && NPC.velocity.X <= 0.01f)
                        {
                            if (NPC.frameCounter++ >= 10)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y++;
                                if (NPC.frame.Y > 4)
                                    NPC.frame.Y = 0;
                            }
                        }
                        else
                        {
                            if (NPC.frame.Y < 5)
                                NPC.frame.Y = 5;

                            NPC.frameCounter += NPC.velocity.X * 0.5f;
                            if (NPC.frameCounter is >= 5 or <= -5)
                            {
                                if ((NPC.frameCounter < 0 && NPC.spriteDirection == -1) || (NPC.frameCounter >= 0 && NPC.spriteDirection == 1))
                                    NPC.frame.Y++;
                                else
                                    NPC.frame.Y--;

                                NPC.frameCounter = 0;

                                if (NPC.frame.Y == 7 || NPC.frame.Y == 11)
                                    SoundEngine.PlaySound(CustomSounds.MechFootstep.WithPitchOffset(0.2f).WithVolumeScale(0.1f), NPC.position);

                                if (NPC.frame.Y < 5)
                                    NPC.frame.Y = 12;
                                if (NPC.frame.Y > 12)
                                    NPC.frame.Y = 5;
                            }
                        }
                    }
                    else
                    {
                        NPC.rotation = NPC.velocity.X * 0.01f;
                        NPC.frame.Y = 10;
                    }
                    break;
                case BLOCK:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < SHIELDING_FRAMESTART)
                        NPC.frame.Y = SHIELDING_FRAMESTART;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > SHIELDING_FRAMESTART + 4)
                            NPC.frame.Y = SHIELDING_FRAMESTART + 4;
                    }
                    break;
                case BLOCK_SLAM:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < SHIELDING_FRAMESTART + 5)
                        NPC.frame.Y = SHIELDING_FRAMESTART + 5;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y >= SHIELDING_FRAMESTART + SHIELDING_MAX_FRAMES)
                        {
                            NPC.frame.Y = 0;
                            SwapAnimation(IDLE);
                        }
                    }
                    break;
                case BLOCK_END:
                    NPC.rotation = 0;
                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y--;
                        if (NPC.frame.Y < SHIELDING_FRAMESTART)
                        {
                            NPC.frame.Y = 0;
                            SwapAnimation(IDLE);
                        }
                    }
                    break;
                case SIDE_SLASH or SIDE_SLASH_PREP:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < SIDE_SLASH_FRAMESTART)
                        NPC.frame.Y = SIDE_SLASH_FRAMESTART;

                    if (NPC.frameCounter++ >= (aniType == SIDE_SLASH_PREP ? 7 : 3))
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;

                        if (NPC.frame.Y < SLAM_FRAMESTART)
                            SoundEngine.PlaySound(CustomSounds.WindUp.WithVolumeScale(0.4f).WithPitchOffset(0.6f), NPC.position);

                        if (aniType == SIDE_SLASH_PREP && NPC.frame.Y > SIDE_SLASH_FRAMESTART + 3)
                        {
                            NPC.frame.Y = SIDE_SLASH_FRAMESTART + 3;
                        }

                        if (NPC.frame.Y >= SIDE_SLASH_FRAMESTART + SIDE_SLASH_MAX_FRAMES)
                        {
                            NPC.frame.Y = 0;
                            SwapAnimation(IDLE);
                        }
                    }
                    break;
                case SLAM_SLASH or SLAM_SLASH_PREP:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < SLAM_FRAMESTART)
                        NPC.frame.Y = SLAM_FRAMESTART;

                    int counter = (aniType == SLAM_SLASH_PREP ? 5 : 3);
                    if (AIState != ActionState.Parry && TimerRand == 1 && NPC.frame.Y == SLAM_FRAMESTART + 10)
                        counter = 20;
                    if (NPC.frameCounter++ >= counter)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;

                        if (NPC.frame.Y < SLAM_FRAMESTART + 8)
                            SoundEngine.PlaySound(CustomSounds.WindUp.WithVolumeScale(0.6f).WithPitchOffset(-0.2f), NPC.position);

                        if (aniType == SLAM_SLASH_PREP && NPC.frame.Y > SLAM_FRAMESTART + 8)
                        {
                            NPC.frame.Y = SLAM_FRAMESTART + 8;
                        }

                        if (NPC.frame.Y >= SLAM_FRAMESTART + SLAM_MAX_FRAMES)
                        {
                            NPC.frame.Y = 0;
                            SwapAnimation(IDLE);
                        }
                    }
                    break;
            }
        }
        public int aniType;
        const short IDLE = 0, BLOCK = 1, BLOCK_SLAM = 2, BLOCK_END = 3, SIDE_SLASH_PREP = 4, SIDE_SLASH = 5, SLAM_SLASH_PREP = 6, SLAM_SLASH = 7;
        private void SwapAnimation(int type = 0, bool noResetFrame = false)
        {
            if (!noResetFrame)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = 0;
            }
            aniType = type;
        }

        const int SHIELDING_FRAMESTART = 13;
        const int SIDE_SLASH_FRAMESTART = SHIELDING_FRAMESTART + 10;
        const int SLAM_FRAMESTART = SIDE_SLASH_FRAMESTART + 8;

        const int SHIELDING_MAX_FRAMES = 10, SIDE_SLASH_MAX_FRAMES = 8, SLAM_MAX_FRAMES = 16;

        Asset<Texture2D> shieldTex;
        Asset<Texture2D> blockingTex;
        Asset<Texture2D> sideSlashTex;
        Asset<Texture2D> sideSlashArmTex;
        Asset<Texture2D> sideSlashEffectTex;
        Asset<Texture2D> sideSlashSwordTex;
        Asset<Texture2D> slamTex;
        Asset<Texture2D> slamArmTex;
        Asset<Texture2D> slamEffectTex;
        Asset<Texture2D> slamSwordTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool noSpiritEffect = NoSpiritEffect(NPC);
            Color color = noSpiritEffect ? drawColor : Color.White;
            if (!noSpiritEffect)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }

            shieldTex ??= Request<Texture2D>(Texture + "_Shield");
            blockingTex ??= Request<Texture2D>(Texture + "Shielding");

            sideSlashTex ??= Request<Texture2D>(Texture + "SideSlash");
            sideSlashArmTex ??= Request<Texture2D>(Texture + "SideSlash_Shield");
            sideSlashEffectTex ??= Request<Texture2D>(Texture + "SideSlash_Slash");
            sideSlashSwordTex ??= Request<Texture2D>(Texture + "SideSlash_Sword");

            slamTex ??= Request<Texture2D>(Texture + "Slam");
            slamArmTex ??= Request<Texture2D>(Texture + "Slam_Shield");
            slamEffectTex ??= Request<Texture2D>(Texture + "Slam_Slash");
            slamSwordTex ??= Request<Texture2D>(Texture + "Slam_Sword");

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center;

            Rectangle rect = TextureAssets.Npc[Type].Frame(1, Main.npcFrameCount[Type], 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2 + new Vector2(-19 * NPC.spriteDirection, 6);

            int shieldX = NPC.RedemptionGuard().GuardBroken ? 1 : 0;
            Rectangle armRect = shieldTex.Frame(2, Main.npcFrameCount[Type], shieldX, NPC.frame.Y);
            Vector2 armOrigin = armRect.Size() / 2 + new Vector2(-19 * NPC.spriteDirection, 6);

            if (NPC.frame.Y >= SHIELDING_FRAMESTART && NPC.frame.Y < SIDE_SLASH_FRAMESTART)
            {
                rect = blockingTex.Frame(1, SHIELDING_MAX_FRAMES, 0, NPC.frame.Y - SHIELDING_FRAMESTART);
                origin = rect.Size() / 2 + new Vector2(-15 * NPC.spriteDirection, 10);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(blockingTex.Value, oldPos + NPC.Size / 2f - screenPos, rect, NPC.GetAlpha(color) * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), NPC.rotation, origin, NPC.scale, effects, 0);
                }

                spriteBatch.Draw(blockingTex.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(color), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }
            else if (NPC.frame.Y >= SIDE_SLASH_FRAMESTART && NPC.frame.Y < SLAM_FRAMESTART)
            {
                rect = sideSlashTex.Frame(1, SIDE_SLASH_MAX_FRAMES, 0, NPC.frame.Y - SIDE_SLASH_FRAMESTART);
                origin = rect.Size() / 2 + new Vector2(8 * NPC.spriteDirection, 2);
                armRect = sideSlashArmTex.Frame(2, SIDE_SLASH_MAX_FRAMES, shieldX, NPC.frame.Y - SIDE_SLASH_FRAMESTART);
                armOrigin = armRect.Size() / 2 + new Vector2(8 * NPC.spriteDirection, 2);

                Rectangle swordRect = sideSlashSwordTex.Frame(1, SIDE_SLASH_MAX_FRAMES, 0, NPC.frame.Y - SIDE_SLASH_FRAMESTART);
                Vector2 swordOrigin = swordRect.Size() / 2 + new Vector2(-38 * NPC.spriteDirection, 3);

                if (NPC.frame.Y >= SIDE_SLASH_FRAMESTART + 5)
                {
                    spriteBatch.Draw(sideSlashSwordTex.Value, pos - screenPos, swordRect, NPC.ColorTintedAndOpacity(color), NPC.rotation, swordOrigin, NPC.scale, effects, 0);
                }

                spriteBatch.Draw(sideSlashTex.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(color), NPC.rotation, origin, NPC.scale, effects, 0);

                NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, color);

                spriteBatch.Draw(sideSlashArmTex.Value, pos - screenPos, armRect, NPC.ColorTintedAndOpacity(color), NPC.rotation, armOrigin, NPC.scale, effects, 0);

                if (NPC.frame.Y < SIDE_SLASH_FRAMESTART + 5)
                {
                    spriteBatch.Draw(sideSlashSwordTex.Value, pos - screenPos, swordRect, NPC.ColorTintedAndOpacity(color), NPC.rotation, swordOrigin, NPC.scale, effects, 0);
                }

                if (NPC.frame.Y >= SIDE_SLASH_FRAMESTART + 4 && NPC.frame.Y < SIDE_SLASH_FRAMESTART + 4 + 3)
                {
                    Rectangle effectRect = sideSlashEffectTex.Frame(1, 3, 0, NPC.frame.Y - SIDE_SLASH_FRAMESTART - 4);
                    Vector2 effectOrigin = effectRect.Size() / 2 + new Vector2(-38 * NPC.spriteDirection, 3);

                    spriteBatch.Draw(sideSlashEffectTex.Value, pos - screenPos, effectRect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, effectOrigin, NPC.scale, effects, 0);
                }
                return false;
            }
            else if (NPC.frame.Y >= SLAM_FRAMESTART)
            {
                rect = slamTex.Frame(1, SLAM_MAX_FRAMES, 0, NPC.frame.Y - SLAM_FRAMESTART);
                origin = rect.Size() / 2 + new Vector2(7 * NPC.spriteDirection, -1);
                armRect = slamArmTex.Frame(2, SLAM_MAX_FRAMES, shieldX, NPC.frame.Y - SLAM_FRAMESTART);
                armOrigin = armRect.Size() / 2 + new Vector2(7 * NPC.spriteDirection, -1);

                Rectangle swordRect = slamSwordTex.Frame(1, SLAM_MAX_FRAMES, 0, NPC.frame.Y - SLAM_FRAMESTART);
                Vector2 swordOrigin = swordRect.Size() / 2 + new Vector2(-40 * NPC.spriteDirection, 13);

                spriteBatch.Draw(slamSwordTex.Value, pos - screenPos, swordRect, NPC.ColorTintedAndOpacity(color), NPC.rotation, swordOrigin, NPC.scale, effects, 0);

                if (NPC.frame.Y == SLAM_FRAMESTART + 9)
                {
                    Vector2 effectOrigin = slamEffectTex.Size() / 2 + new Vector2(-40 * NPC.spriteDirection, 13);

                    spriteBatch.Draw(slamEffectTex.Value, pos - screenPos, null, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, effectOrigin, NPC.scale, effects, 0);
                }

                spriteBatch.Draw(slamTex.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(color), NPC.rotation, origin, NPC.scale, effects, 0);

                NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, color);

                spriteBatch.Draw(slamArmTex.Value, pos - screenPos, armRect, NPC.ColorTintedAndOpacity(color), NPC.rotation, armOrigin, NPC.scale, effects, 0);
                return false;
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(color), NPC.rotation, origin, NPC.scale, effects, 0);

            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, color);

            spriteBatch.Draw(shieldTex.Value, pos - screenPos, armRect, NPC.ColorTintedAndOpacity(color), NPC.rotation, armOrigin, NPC.scale, effects, 0);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        private float eyeGlow;
        public bool eyeFlare;
        public float eyeFlareTimer;
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (eyeFlare)
            {
                Vector2 position = NPC.Center - screenPos + RedeHelper.OffsetWithRotation(NPC, 31, -9);
                RedeDraw.DrawEyeFlare(spriteBatch, ref eyeFlareTimer, position, Color.Green, NPC.rotation, tex: Request<Texture2D>("Redemption/Textures/YellowTinyFlare").Value);
            }
            if (eyeGlow > 0)
            {
                Asset<Texture2D> glow = CommonTextures.WhiteGlow;
                Vector2 position = NPC.Center - screenPos + RedeHelper.OffsetWithRotation(NPC, 31, -9);
                spriteBatch.Draw(glow.Value, position, null, Color.LightGreen.WithAlpha(0) * (1 - eyeGlow), 0, glow.Size() / 2, NPC.scale * eyeGlow, 0, 0);
            }
        }

        public void SightCheck(bool focused = false)
        {
            Player player = Main.player[(int)NPC.ai[3]];
            int gotNPC = GetNearestNPC(NPC, 1);
            if (player.MinionAttackTargetNPC != -1)
                gotNPC = player.MinionAttackTargetNPC;
            if (gotNPC != -1 && (NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), !focused, true, false, false) || gotNPC == player.MinionAttackTargetNPC))
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                if (!focused)
                {
                    AITimer = 0;
                    TimerRand = 0;
                }
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void OnKill()
        {
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(2f, 3f));
        }
    }
    public class GoldZap_Proj_SS : GoldZap_Proj
    {
        public override string Texture => "Redemption/NPCs/Kingdom/AncientAutomaton/GoldZap_Proj";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
            Projectile.hostile = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Redemption().friendlyHostile = false;
            Projectile.Redemption().FromMinion = true;
        }
        public override bool? CanHitNPC(NPC target)
        {
            return !target.friendly ? null : false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) { }
    }
    public class FoolBoss_EmeraldWave_SS : FoolBoss_EmeraldWave
    {
        public override string Texture => "Redemption/NPCs/Bosses/Fool/FoolBoss_EmeraldWave";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
            Projectile.hostile = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.Redemption().friendlyHostile = false;
            Projectile.Redemption().FromMinion = true;
        }
        public override bool? CanHitNPC(NPC target)
        {
            return !target.friendly && Projectile.ai[0] >= 60 && Projectile.ai[1] > 1 && Projectile.alpha < 150 ? null : false;
        }
        public override bool? SafeCanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target) => false;
        public override bool PreDraw(ref Color lightColor)
        {
            bool noSpiritEffect = SSBase.NoSpiritEffect(Main.npc[(int)Projectile.ai[2]]);
            Color color = Color.White;
            if (!noSpiritEffect)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }

            Asset<Texture2D> texture = TextureAssets.Projectile[Projectile.type];
            int num214 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type];

            float direction = Projectile.velocity.X;

            if (_spikes.Length > 0)
            {
                for (int i = 0; i < _spikes.Length; i++)
                {
                    int y6 = num214 * _spikes[i].Type;
                    Main.EntitySpriteDraw(texture.Value, new Vector2(Projectile.Center.X + Projectile.width / 2 * -direction, Projectile.Bottom.Y) + _spikes[i].Position - Main.screenPosition, new Rectangle?(new Rectangle(0, y6, texture.Width(), num214)), Projectile.GetAlpha(color), _spikes[i].Rotation, new Vector2(32f, 118f), _spikes[i].Scale, SpriteEffects.None, 0);
                }
            }

            if (!noSpiritEffect)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            return false;
        }
    }
}