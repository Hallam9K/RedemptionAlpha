using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Usable;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.NPCs.Kingdom.AncientAutomaton;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.KeepGuardian
{
    public class KeepGuardian : ModRedeNPC
    {
        public enum ActionState
        {
            StatueSpawn = -1,
            Idle,
            Wander,
            Alert,
            Block,
            ShieldSlam,
            SideSlash,
            SlamSlash,
            Parry,
            EyeZap
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float TimerRand2 => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 13;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                Position = new Vector2(24, 26),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            NPCSets.UsesGuardPoints[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.width = 74;
            NPC.height = 88;
            NPC.damage = 110;
            NPC.friendly = false;
            NPC.defense = 180;
            NPC.lifeMax = 72000;
            NPC.HitSound = CustomSounds.MetalHit;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(0, 5, 0, 0);
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            NPC.Redemption().visionRange = 1200;
            NPC.Redemption().EvEDamageScale = 10;
            NPC.RedemptionGuard().GuardPoints = NPC.lifeMax / 8;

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
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.GemEmerald);
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.MartianSaucerSpark);

                for (int i = 0; i < 10; i++)
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/KeepGuardianGore" + (i + 1)).Type, 1);
                for (int i = 0; i < 3; i++)
                {
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore6").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore7").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore8").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore9").Type, 1);
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.MartianSaucerSpark);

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

                if (AITimer >= 180 && AIState != ActionState.ShieldSlam)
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

            if (!ProjReflect.HostileReflectCheck(projectile, NPC, 10000) || ProjReflect.ProjBlockBlacklist(projectile, true))
                return;

            if (projectile.penetrate > 1)
                projectile.timeLeft = Math.Min(projectile.timeLeft, 1);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (AIState == ActionState.SlamSlash)
                target.AddBuff(BuffID.BrokenArmor, 300);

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
            if (AIState == ActionState.SlamSlash)
                target.AddBuff(BuffType<BrokenArmorDebuff>(), 300);

            if (AIState == ActionState.ShieldSlam)
            {
                SoundEngine.PlaySound(CustomSounds.ShieldBash.WithPitchOffset(-0.5f), NPC.position);
                if (hit.Damage >= 500 && target.knockBackResist > 0)
                {
                    target.AddBuff(BuffType<StunnedDebuff>(), (int)(60 * target.knockBackResist));
                }
            }
        }
        public override bool SpecialNPCTargets(NPC target)
        {
            return NPC.type == NPCType<BloodSkeleton>() || NPC.type == NPCType<BloodAmalgam>() || NPC.type == NPCType<SpineTentacle_Large>() || NPC.type == NPCType<SpineTentacle_Small>() || NPC.type == NPCType<BloodskullGhost>();
        }

        public override bool CheckActive() => false;

        private int runCooldown;
        private bool parried;
        private bool riposted;
        Vector2 storedVector;
        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            bool parryActive = false;

            Vector2 hitboxOrigin = NPC.Center + new Vector2(60 * NPC.spriteDirection, 11);
            Rectangle SlashHitbox = new((int)hitboxOrigin.X - (184 / 2), (int)hitboxOrigin.Y - (22 / 2), 184, 22);
            Vector2 slamHitboxOrigin = NPC.Center + new Vector2(52 * NPC.spriteDirection, -15);
            Rectangle SlamHitbox = new((int)slamHitboxOrigin.X - (188 / 2), (int)slamHitboxOrigin.Y - (162 / 2), 188, 162);

            switch (AIState)
            {
                case ActionState.StatueSpawn:
                    NPC.direction = (int)TimerRand;
                    NPC.spriteDirection = NPC.direction;

                    switch (TimerRand2)
                    {
                        default:
                            NPC.dontTakeDamage = true;

                            NPC.velocity *= 0;

                            int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<SlateRubbleDust>());
                            Main.dust[dust].velocity.X *= 0.5f;

                            if (AITimer++ == 60)
                            {
                                for (int i = 0; i < 15; i++)
                                {
                                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateRubbleDust>(), Scale: 1.5f);
                                }

                                SoundEngine.PlaySound(CustomSounds.RockImpact, NPC.position);
                                crackOpacity += 1f;
                            }
                            if (AITimer == 120)
                            {
                                for (int i = 0; i < 15; i++)
                                {
                                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateRubbleDust>(), Scale: 1.5f);
                                    Main.dust[dustIndex2].velocity *= 2f;
                                }

                                SoundEngine.PlaySound(CustomSounds.RockImpact, NPC.position);
                                crackOpacity += 1f;
                            }
                            if (AITimer == 110)
                                SoundEngine.PlaySound(CustomSounds.CrumblingQuake, NPC.position);

                            if (AITimer >= 170)
                                crackOpacity += .1f;

                            if (AITimer >= 180)
                            {
                                NPC.dontTakeDamage = false;
                                for (int i = 0; i < 60; i++)
                                {
                                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateRubbleDust>(), Scale: 2f);
                                    Main.dust[dustIndex2].velocity *= 2f;
                                }

                                SoundEngine.PlaySound(CustomSounds.RockImpact.WithPitchOffset(-0.4f), NPC.position);

                                NPC.position.Y -= 14;
                                NPC.velocity = new Vector2(5 * NPC.spriteDirection, -8);

                                AITimer = 0;
                                TimerRand2 = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.dontTakeDamage = false;

                            NPC.MaxFallSpeedMultiplier *= 3;
                            NPC.velocity.X *= 0.99f;
                            if (AITimer++ > 5 && (AITimer >= 300 || NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3)))
                            {
                                SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode.WithPitchOffset(-1f), NPC.position);
                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact.WithPitchOffset(-0.5f), NPC.position);

                                PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, 1f * RedeConfigClient.Instance.ShakeIntensity), 20f, 4f, 30, 1000f, "KeepGuardian");
                                Main.instance.CameraModifiers.Add(camPunch);

                                for (int k = 0; k < 40; k++)
                                {
                                    int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 4), NPC.width, 4, DustType<SlateRubbleDust>(), Scale: 2);
                                    Main.dust[dustIndex].noGravity = false;

                                    int d = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 4), NPC.width, 4, DustType<SlateRubbleDust>(), 0, -Main.rand.NextFloat(5, 25), Scale: 2);
                                    Main.dust[d].fadeIn = 300;
                                }

                                NPC.target = player.whoAmI;

                                NPC.velocity.X = 0;
                                AITimer = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                            }
                            break;
                    }

                    crackOpacity -= 0.02f;
                    crackOpacity = MathHelper.Clamp(crackOpacity, 0, 1);
                    break;
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    AITimer++;
                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(20);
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
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 0.8f, 8, 8, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    SightCheck(true);

                    int deaggro = KingdomArea.gauntletID > 0 ? 9999 : 1800;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 0, deaggro))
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
                        NPCHelper.HorizontallyMove(NPC, NPCHelper.RunAwayVector(NPC, attacker), 0.08f, 2f + speedBonus, 6, 6, NPC.Center.Y > attacker.Center.Y, attacker, false);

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
                        NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.08f, 3f + speedBonus, 6, 6, NPC.Center.Y > attacker.Center.Y, attacker, false);

                        bool outOfSight = !NPC.Sight(attacker, -1, false, true) && Main.rand.NextBool();
                        if (AITimer % 60 == 0 && outOfSight)
                        {
                            storedVector = attacker.Center;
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
                    deaggro = KingdomArea.gauntletID > 0 ? 9999 : 1800;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 0, deaggro) || NPC.RedemptionGuard().GuardBroken)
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
                    deaggro = KingdomArea.gauntletID > 0 ? 9999 : 1800;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 0, deaggro) || NPC.RedemptionGuard().GuardBroken)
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

                        DamageInHitbox(ShieldSlamHitbox, NPC.damage, 14f, parried, 10);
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
                        ProjHelper.SwordClashHostile(SlashHitbox, NPC, ref parried);
                        DamageInHitbox(SlashHitbox, NPC.damage, 6f, parried, 10);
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

                            Shoot(new Vector2(NPC.Center.X + (90f * NPC.spriteDirection), NPC.Bottom.Y), ProjectileType<FoolBoss_EmeraldWave>(), (int)(NPC.damage * 0.9f), new Vector2(1f * NPC.spriteDirection, 0), 0, riposted ? 20 : 10);
                        }
                        else
                            TimerRand = 0;

                        NPC.velocity.X += 2 * NPC.spriteDirection;
                    }

                    if (AITimer > 50 && AITimer <= 53)
                    {
                        ProjHelper.SwordClashHostile(SlamHitbox, NPC, ref parried);
                        DamageInHitbox(SlamHitbox, NPC.damage, 9f, parried, 10);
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

                            Shoot(new Vector2(NPC.Center.X + (90f * NPC.spriteDirection), NPC.Bottom.Y), ProjectileType<FoolBoss_EmeraldWave>(), (int)(NPC.damage * 0.9f), new Vector2(1f * NPC.spriteDirection, 0), 0, 10 + (TimerRand * 5));
                        }

                        NPC.velocity.X += 6 * NPC.spriteDirection;
                    }

                    if (AITimer >= 20 && AITimer <= 23)
                    {
                        ProjHelper.SwordClashHostile(SlamHitbox, NPC, ref parried);
                        DamageInHitbox(SlamHitbox, NPC.damage, 9f, parried, 10);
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
                    deaggro = KingdomArea.gauntletID > 0 ? 9999 : 1800;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 0, deaggro))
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
                        int p = Shoot(shootPos, ProjectileType<GoldZap_Proj>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(16, (storedVector - shootPos).ToRotation()), CustomSounds.Laser2);
                        Main.projectile[p].tileCollide = false;
                    }
                    if (AITimer > 60)
                    {
                        AIState = ActionState.Alert;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
            }
            NPC.Redemption().CreateParryWindow(SlashHitbox, ref parryActive);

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
        Asset<Texture2D> statueTex;
        float crackOpacity;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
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

            statueTex ??= Request<Texture2D>(Texture + "_Statue");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center;

            Rectangle rect = TextureAssets.Npc[Type].Frame(1, Main.npcFrameCount[Type], 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2 + new Vector2(-19 * NPC.spriteDirection, 6);

            int shieldX = NPC.RedemptionGuard().GuardBroken ? 1 : 0;
            Rectangle armRect = shieldTex.Frame(2, Main.npcFrameCount[Type], shieldX, NPC.frame.Y);
            Vector2 armOrigin = armRect.Size() / 2 + new Vector2(-19 * NPC.spriteDirection, 6);

            if (AIState == ActionState.StatueSpawn && TimerRand2 == 0)
            {
                float shakeAmt = AITimer / 120f;
                Vector2 shake = RedeHelper.Spread(shakeAmt);

                rect = statueTex.Frame();
                origin = rect.Size() / 2 + new Vector2(-19 * NPC.spriteDirection, 6);
                spriteBatch.Draw(statueTex.Value, pos - new Vector2(0, 5) - screenPos + shake, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }

            if (NPC.frame.Y >= SHIELDING_FRAMESTART && NPC.frame.Y < SIDE_SLASH_FRAMESTART)
            {
                rect = blockingTex.Frame(1, SHIELDING_MAX_FRAMES, 0, NPC.frame.Y - SHIELDING_FRAMESTART);
                origin = rect.Size() / 2 + new Vector2(-15 * NPC.spriteDirection, 10);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(blockingTex.Value, oldPos + NPC.Size / 2f - screenPos, rect, NPC.GetAlpha(drawColor) * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), NPC.rotation, origin, NPC.scale, effects, 0);
                }

                spriteBatch.Draw(blockingTex.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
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
                    spriteBatch.Draw(sideSlashSwordTex.Value, pos - screenPos, swordRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, swordOrigin, NPC.scale, effects, 0);
                }

                spriteBatch.Draw(sideSlashTex.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

                NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

                spriteBatch.Draw(sideSlashArmTex.Value, pos - screenPos, armRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, armOrigin, NPC.scale, effects, 0);

                if (NPC.frame.Y < SIDE_SLASH_FRAMESTART + 5)
                {
                    spriteBatch.Draw(sideSlashSwordTex.Value, pos - screenPos, swordRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, swordOrigin, NPC.scale, effects, 0);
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

                spriteBatch.Draw(slamSwordTex.Value, pos - screenPos, swordRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, swordOrigin, NPC.scale, effects, 0);

                if (NPC.frame.Y == SLAM_FRAMESTART + 9)
                {
                    Vector2 effectOrigin = slamEffectTex.Size() / 2 + new Vector2(-40 * NPC.spriteDirection, 13);

                    spriteBatch.Draw(slamEffectTex.Value, pos - screenPos, null, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, effectOrigin, NPC.scale, effects, 0);
                }

                spriteBatch.Draw(slamTex.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

                NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

                spriteBatch.Draw(slamArmTex.Value, pos - screenPos, armRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, armOrigin, NPC.scale, effects, 0);
                return false;
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            spriteBatch.Draw(shieldTex.Value, pos - screenPos, armRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, armOrigin, NPC.scale, effects, 0);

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
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange() / (focused ? 10 : 1), !focused, true))
            {
                if (!focused)
                {
                    AITimer = 0;
                    TimerRand = 0;
                }
                moveTo = NPC.FindGround(20);
                AIState = ActionState.Alert;
                NPC.target = gotPlayer;
                NPC.netUpdate = true;
                return;
            }
            int gotNPC = SSBase.GetNearestNPC(NPC, 11);
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), !focused, true))
            {
                if (!focused)
                {
                    AITimer = 0;
                    TimerRand = 0;
                }
                moveTo = NPC.FindGround(20);
                AIState = ActionState.Alert;
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                NPC.netUpdate = true;
                return;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void OnKill()
        {
            if (Main.rand.NextBool())
            {
                int chance = Main.rand.Next(1, 5);
                for (int i = 0; i < chance; i++)
                {
                    int npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Springlet>());
                    Main.npc[npc].velocity = RedeHelper.SpreadUp(10);
                }
            }
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(1.6f, 2.4f));
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemType<EvergoldKey>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<AncientAlloy>(), 1, 8, 16));
            npcLoot.Add(ItemDropRule.Common(ItemType<EvergoldOre>(), 1, 4, 8));
            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<LostSoul>()));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], true);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.KeepGuardian"))
            });
        }
    }
    internal class KeepGuardianRobePhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Kingdom/KeepGuardian/KeepGuardian_Cloth").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 7;
        public int MaxFrames => 1;
        public int FrameCounterMax => 0;
        public bool Glow => false;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return baseColour;
        }

        public Vector2 AnchorOffset => new(4, 5);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                _ => new Vector2(-4, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                0 => 8,
                _ => 8,
            };
        }

        public Rectangle GetSourceRect(Texture2D texture, int index)
        {
            return texture.Frame(NumberOfSegments, 1, NumberOfSegments - 1 - index, 0);
        }

        public Vector2 Force(Player player, int index, int dir, float gravDir, float time, NPC npc = null, Projectile proj = null)
        {
            Vector2 force = new(
                -dir * 0.5f,
                Player.defaultGravity * (0.5f + NumberOfSegments * NumberOfSegments * 0.5f / (1 + index)) // Apply scaling gravity that weakens at the tip of the chain
                );

            if (!Main.gameMenu)
            {
                float windPower = 2f * (Main.WindForVisuals * 2);

                if (npc != null)
                {
                    Vector2 force2 = RedeHelper.OffsetWithRotation(npc.rotation, windPower, MathF.Sin(time * 2f * windPower - index * MathF.Sign(force.X)) * 0.25f * windPower * gravDir);
                    // Wave in the wind
                    force.X = force2.X;
                    force -= npc.velocity / 3;
                    force.Y += force2.Y;
                }
            }
            return force;
        }
    }
}