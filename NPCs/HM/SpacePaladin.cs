using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Particles;
using Redemption.Projectiles.Hostile;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace Redemption.NPCs.HM
{
    public class SpacePaladin : ModRedeNPC
    {
        private static Asset<Texture2D> glow;
        private static Asset<Texture2D> upper;
        private static Asset<Texture2D> upperGlow;
        private static Asset<Texture2D> upperA;
        private static Asset<Texture2D> upperAGlow;
        private static Asset<Texture2D> shieldBack;
        private static Asset<Texture2D> shieldFront;
        private static Asset<Texture2D> slash;
        private static Asset<Texture2D> slashGlow;
        private static Asset<Texture2D> sword;
        private static Asset<Texture2D> swordGlow;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            glow = Request<Texture2D>(Texture + "_Glow");
            upper = Request<Texture2D>(Texture + "_Upper_Calm");
            upperGlow = Request<Texture2D>(Texture + "_Upper_Calm_Glow");
            upperA = Request<Texture2D>(Texture + "_Upper_Angry");
            upperAGlow = Request<Texture2D>(Texture + "_Upper_Angry_Glow");
            shieldBack = Request<Texture2D>(Texture + "_Shield_B");
            shieldFront = Request<Texture2D>(Texture + "_Shield_F");
            slash = Request<Texture2D>(Texture + "_Slash");
            slashGlow = Request<Texture2D>(Texture + "_Slash_Glow");
            sword = Request<Texture2D>(Texture + "_Sword");
            swordGlow = Request<Texture2D>(Texture + "_Sword_Glow");
        }
        public override void Unload()
        {
            glow = null;
            upper = null;
            upperGlow = null;
            upperA = null;
            upperAGlow = null;
            shieldBack = null;
            shieldFront = null;
            slash = null;
            slashGlow = null;
            sword = null;
            swordGlow = null;
        }

        public enum ActionState
        {
            Idle,
            Wander,
            Alert = 3,
            Laser,
            Slash,
            Stomp,
            Teleport
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];

        public ref float TimerRand => ref NPC.ai[2];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Space Paladin Mk.I");
            Main.npcFrameCount[NPC.type] = 12;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1f,
                Position = new Vector2(0, 64),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            NPCSets.UsesGuardPoints[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 92;
            NPC.friendly = false;
            NPC.damage = 80;
            NPC.defense = 50;
            NPC.lifeMax = 3450;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.aiStyle = -1;
            NPC.value = 9000;
            NPC.knockBackResist = 0.001f;
            NPC.lavaImmune = true;
            Banner = NPC.type;
            BannerItem = ItemType<SpacePaladinBanner>();
            NPC.RedemptionGuard().GuardPoints = 300;
            NPC.Redemption().visionRange = 900;

            InitializeTrail();
        }

        public override void OnKill()
        {
            if (!RedeBossDowned.downedSpacePaladin)
            {
                RedeBossDowned.downedSpacePaladin = true;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }

        private int runCooldown;
        public override void OnSpawn(IEntitySource source)
        {
            TimerRand = Main.rand.Next(80, 120);
        }
        private readonly List<int> projBlocked = new();
        private bool blocked;
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (blocked && !NPC.RedemptionGuard().GuardBroken)
            {
                modifiers.DisableCrit();
                modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, SoundID.NPCHit34, 0.25f, true, DustID.Electric, SoundID.NPCDeath37, 10, 1);
            }
            blocked = false;
        }
        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (AIState is not ActionState.Alert && AIState is not ActionState.Laser)
                return;
            if (NPC.RedemptionGuard().GuardBroken)
                return;
            Rectangle ShieldHitbox = new((int)(NPC.spriteDirection == -1 ? NPC.Center.X - 62 : NPC.Center.X), (int)(NPC.Center.Y - 54), 62, 92);
            if (item.noMelee || item.damage <= 0 || (NPC.RightOf(player) && NPC.spriteDirection == 1) || (player.RightOf(NPC) && NPC.spriteDirection == -1))
                return;

            if (player.Redemption().meleeHitbox.Intersects(ShieldHitbox))
            {
                if (!NPC.RedemptionGuard().GuardBroken)
                {
                    modifiers.DisableCrit();
                    modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, SoundID.NPCHit34, 0.25f, true, DustID.Electric, SoundID.NPCDeath37, 10, 1);
                    blocked = false;
                }
            }
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (AIState is not ActionState.Alert && AIState is not ActionState.Laser)
                return;
            if (NPC.RedemptionGuard().GuardBroken)
                return;
            Vector2 projImpact = projectile.Center - projectile.velocity;
            Rectangle ShieldHitbox = new((int)(NPC.spriteDirection == -1 ? NPC.Center.X - 62 : NPC.Center.X), (int)(NPC.Center.Y - 54), 62, 92);
            if (!projBlocked.Contains(projectile.whoAmI) && (!projectile.active || (NPC.Center.RightOf(projImpact) && NPC.spriteDirection == 1) || (projImpact.RightOf(NPC.Center) && NPC.spriteDirection == -1)))
                return;

            Rectangle projectileHitbox = projectile.Hitbox;
            if (projectile.Redemption().swordHitbox != default)
                projectileHitbox = projectile.Redemption().swordHitbox;
            if (projectile.Colliding(projectileHitbox, ShieldHitbox))
            {
                projBlocked.Remove(projectile.whoAmI);
                if (projectile.penetrate > 1)
                    projectile.timeLeft = Math.Min(projectile.timeLeft, 1);
                if (!NPC.RedemptionGuard().GuardBroken)
                {
                    modifiers.DisableCrit();
                    modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, SoundID.NPCHit34, 0.25f, true, DustID.Electric, SoundID.NPCDeath37, 10, 1);
                    blocked = false;
                }
            }
        }
        private Vector2 p;
        private int shieldCooldown;
        private bool parried;

        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            bool parryActive = false;

            int extend = 38;
            Rectangle SlashHitbox = new((int)NPC.Center.X - 88, (int)NPC.Center.Y - 67, 88 + extend, 122);
            if (NPC.spriteDirection == 1)
                SlashHitbox.X += SlashHitbox.Width - (extend * 2);

            if (AIState != ActionState.Alert && AIState != ActionState.Slash)
                NPC.LookByVelocity();

            if (!NPC.RedemptionGuard().GuardBroken && AIState is ActionState.Alert)
            {
                Rectangle ShieldHitbox = new((int)(NPC.spriteDirection == -1 ? NPC.Center.X - 62 : NPC.Center.X), (int)(NPC.Center.Y - 54), 62, 92);
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    Vector2 projImpact = proj.Center - proj.velocity;
                    if (!ProjReflect.HostileReflectCheck(proj, NPC, 10000) || ProjReflect.ProjBlockBlacklist(proj) || (NPC.Center.RightOf(projImpact) && NPC.spriteDirection == 1) || (projImpact.RightOf(NPC.Center) && NPC.spriteDirection == -1))
                        continue;

                    if (proj.Hitbox.Intersects(ShieldHitbox))
                    {
                        if (!projBlocked.Contains(proj.whoAmI))
                            projBlocked.Add(proj.whoAmI);
                        if (!ProjReflect.ProjBlockBlacklist(proj) && proj.penetrate != -1)
                        {
                            blocked = true;
                            NPC.SimpleStrikeNPC(proj.damage, 1);
                            if (proj.penetrate > 1)
                                proj.timeLeft = Math.Min(proj.timeLeft, 1);
                            else
                                proj.Kill();
                        }
                    }
                }
            }

            if (NPC.RedemptionGuard().GuardBroken && shieldCooldown++ >= 300)
            {
                SoundEngine.PlaySound(CustomSounds.ShieldActivate, NPC.position);
                NPC.RedemptionGuard().GuardPoints = 300;
                NPC.RedemptionGuard().GuardBroken = false;
                shieldCooldown = 0;
                NPC.netUpdate = true;
            }

            switch (AIState)
            {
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
                        TimerRand = Main.rand.Next(80, 120);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 30, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 0.6f, 28, 36, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 3))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    else
                    {
                        NPC.LookAtEntity(attacker);
                        foreach (NPC others in Main.ActiveNPCs)
                        {
                            if (others.whoAmI == NPC.whoAmI || others.ai[0] >= 3)
                                continue;

                            if (others.type != Type && others.type != NPCType<Android>() && others.type != NPCType<PrototypeSilver>())
                                continue;

                            if (NPC.DistanceSQ(others.Center) >= 900 * 900)
                                continue;

                            others.target = NPC.target;
                            others.ai[1] = 0;
                            others.ai[0] = 3;
                        }
                    }
                    if (NPC.life <= NPC.lifeMax / 5 && player.Redemption().slayerStarRating <= 4)
                    {
                        EmoteBubble.NewBubble(3, new WorldUIAnchor(NPC), 60);
                        runCooldown = 0;
                        AITimer = 0;
                        AIState = ActionState.Teleport;
                        break;
                    }

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), true, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    if (Main.rand.NextBool(5) && NPC.velocity.Y == 0 && NPC.DistanceSQ(attacker.Center) <= 140 * 140)
                    {
                        NPC.LookAtEntity(attacker);
                        swordRot = 0;
                        NPC.frameCounter = 0;
                        NPC.frame.Y = 0;
                        AITimer = 0;
                        NPC.velocity.X = 0;
                        AIState = ActionState.Slash;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (Main.rand.NextBool(150) && NPC.velocity.Y == 0 && NPC.DistanceSQ(attacker.Center) > 80 * 80)
                    {
                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        NPC.velocity.X = 0;
                        AIState = ActionState.Laser;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (Main.rand.NextBool(150) && NPC.velocity.Y == 0 && NPC.DistanceSQ(attacker.Center) > 60 * 60)
                    {
                        NPC.LookAtEntity(attacker);
                        TimerRand = 0;
                        AITimer = 0;
                        NPC.velocity.X = 0;
                        AIState = ActionState.Stomp;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 30, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.15f, 1.6f, 28, 36, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    break;

                case ActionState.Laser:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 3))
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        moveTo = NPC.FindGround(20);
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    Vector2 originPos = NPC.Center + new Vector2(8 * NPC.spriteDirection, -50);
                    if (++AITimer < 60)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            Vector2 vector;
                            double angle = Main.rand.NextDouble() * 2d * Math.PI;
                            vector.X = (float)(Math.Sin(angle) * 20);
                            vector.Y = (float)(Math.Cos(angle) * 20);
                            Dust dust2 = Main.dust[Dust.NewDust(originPos + vector, 2, 2, DustID.Frost)];
                            dust2.noGravity = true;
                            dust2.velocity = dust2.position.DirectionTo(originPos) * 2f;
                        }
                    }
                    if (AITimer == 56 || AITimer == 61 || AITimer == 66 || AITimer == 71)
                        p = attacker.Center;
                    if (AITimer == 60 || AITimer == 65 || AITimer == 70 || AITimer == 75)
                    {
                        Shoot(originPos + new Vector2(-2 * NPC.spriteDirection, 4), ProjectileType<PrototypeSilver_Beam>(), NPC.damage, RedeHelper.PolarVector(2, (p - originPos).ToRotation()), CustomSounds.Zap2 with { Pitch = 0.2f, Volume = 0.6f });
                        NPC.velocity.X -= 1 * NPC.spriteDirection;
                    }
                    if (AITimer >= 90)
                    {
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;

                case ActionState.Slash:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 3))
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        moveTo = NPC.FindGround(20);
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (AITimer < 20)
                        NPC.LookAtEntity(attacker);

                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (AITimer++ < 40 && NPC.frame.Y / 94 == 3)
                        NPC.frameCounter = 0;

                    if (AITimer == 40)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;

                        SoundEngine.PlaySound(CustomSounds.Slice5 with { Pitch = -.2f }, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.ElectricSlash, NPC.position);
                    }
                    if (AITimer == 48)
                        Shoot(NPC.Center, ProjectileType<SpacePaladin_Slash>(), NPC.damage, new Vector2(50 * NPC.spriteDirection, 0));

                    if (AITimer >= 48 && AITimer < 60)
                        parryActive = true;

                    // Sword rotates
                    if (AITimer >= 40 && AITimer <= 70)
                    {
                        flareIntensity = MathHelper.Lerp(1f, 0, EaseFunction.EaseQuadInOut.Ease((AITimer - 40) / 30f));
                        swordRot = MathHelper.Lerp(0, MathHelper.ToRadians(-240 * NPC.spriteDirection), EaseFunction.EaseQuinticOut.Ease((AITimer - 40) / 30f));
                    }
                    if (AITimer >= 48 && AITimer < 60)
                    {
                        if (NPC.frameCounter == 0)
                            parried = false;
                        ProjHelper.SwordClashHostile(SlashHitbox, NPC, ref parried);
                        DamageInHitbox(SlashHitbox, NPC.damage, 10f, parried, 10);
                    }
                    if (AITimer >= 80)
                    {
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    if (!Main.dedServ)
                    {
                        ManageCache();
                        if (cache.Count > 3)
                            ManageTrail();
                    }
                    break;

                case ActionState.Stomp:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 3))
                    {
                        NPC.rotation = 0;
                        NPC.noGravity = false;
                        runCooldown = 0;
                        AITimer = 0;
                        moveTo = NPC.FindGround(20);
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    switch (TimerRand)
                    {
                        case 0:
                            NPC.knockBackResist = 0f;
                            if (AITimer++ == 20)
                            {
                                NPC.LookAtEntity(attacker);
                                NPC.velocity.Y = -Main.rand.Next(17, 21);
                                NPC.velocity.X = Main.rand.Next(3, 8) * NPC.spriteDirection;
                            }
                            if (AITimer > 20)
                                NPC.rotation += 0.1f * NPC.spriteDirection;

                            if (AITimer > 20 && NPC.velocity.Y >= 0)
                            {
                                NPC.noGravity = true;
                                AITimer = 0;
                                NPC.velocity.Y = 24;
                                NPC.velocity.X = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (BaseAI.HitTileOnSide(NPC, 3) || NPC.velocity.Y == 0)
                            {
                                NPC.noGravity = false;

                                for (int i = 0; i < 40; i++)
                                    Dust.NewDust(NPC.BottomLeft, Main.rand.Next(NPC.width), 1, DustID.Smoke, 0, -7);
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.EarthBoom, NPC.position);
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    for (int i = 0; i < 8; i++)
                                    {
                                        int proj = Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(NPC.Center.X, NPC.Center.Y + 42),
                                            RedeHelper.PolarVector(8, MathHelper.ToRadians(45) * i), ProjectileID.MartianTurretBolt, NPCHelper.HostileProjDamage(NPC.damage), 0, Main.myPlayer);
                                        Main.projectile[proj].tileCollide = false;
                                        Main.projectile[proj].timeLeft = 200;
                                        Main.projectile[proj].netUpdate = true;
                                    }
                                    for (int i = 0; i < 18; i++)
                                    {
                                        int proj = Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(NPC.Center.X, NPC.Center.Y + 42),
                                            RedeHelper.PolarVector(7, MathHelper.ToRadians(20) * i), ProjectileID.MartianTurretBolt, NPCHelper.HostileProjDamage(NPC.damage), 0, Main.myPlayer);
                                        Main.projectile[proj].tileCollide = false;
                                        Main.projectile[proj].timeLeft = 200;
                                        Main.projectile[proj].netUpdate = true;
                                    }
                                }
                                slamOrigin = NPC.Center;
                                slam = true;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.rotation.SlowRotation(0, (float)Math.PI / 10);
                            }
                            break;
                        case 2:
                            if (AITimer++ >= 20)
                            {
                                NPC.rotation = 0;
                                NPC.knockBackResist = 0.001f;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.Teleport:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (NPC.life > NPC.lifeMax / 5)
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        moveTo = NPC.FindGround(20);
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }

                    AITimer++;
                    if (AITimer >= 20)
                    {
                        if (AITimer % 3 == 0)
                        {
                            int dust = Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y - 800), NPC.width, NPC.height + 750, DustID.Frost);
                            Main.dust[dust].noGravity = true;
                        }
                    }
                    if (AITimer++ >= 180)
                    {
                        SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.1f }, NPC.position);
                        DustHelper.DrawDustImage(NPC.Center, DustID.Frost, 0.2f, "Redemption/Effects/DustImages/WarpShape", 2, true, 0);
                        for (int i = 0; i < 25; i++)
                        {
                            RedeParticleManager.CreateLightningParticle(NPC.RandAreaInEntity(), RedeHelper.SpreadUp(1), 4, RedeParticleManager.lightningColors, true);
                            int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Frost, Scale: 3f);
                            Main.dust[dust].velocity *= 6f;
                            Main.dust[dust].noGravity = true;
                        }
                        NPC.netUpdate = true;
                        if (player.Redemption().slayerStarRating <= 4 && !NPC.AnyNPCs(NPCType<SlayerSpawner>()))
                        {
                            player.Redemption().slayerStarRating++;
                            NPC.SetDefaults(NPCType<SlayerSpawner>());
                        }
                        else
                            NPC.active = false;
                    }
                    break;
            }
            if (slam)
                SlamShockActive();

            NPC.Redemption().CreateParryWindow(SlashHitbox, ref parryActive);
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            if (AIState is ActionState.Slash)
            {
                NPC.rotation = 0;
                if (++NPC.frameCounter >= 7)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 4 * frameHeight)
                        NPC.frame.Y = 4 * frameHeight;
                }
                return;
            }
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                    NPC.frame.Y = 0;
                else
                {
                    if (NPC.frame.Y < 1 * frameHeight)
                        NPC.frame.Y = 1 * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 3 or <= -3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y == 5 * frameHeight || NPC.frame.Y == 10 * frameHeight)
                            SoundEngine.PlaySound(CustomSounds.MechFootstep.WithVolumeScale(0.5f), NPC.Bottom);

                        if (NPC.frame.Y > 11 * frameHeight)
                            NPC.frame.Y = 2 * frameHeight;
                    }
                }
            }
            else
            {
                if (AIState is not ActionState.Stomp && TimerRand <= 1)
                    NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 10 * frameHeight;
            }
        }
        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer >= 0 && Main.player[gotPlayer].Redemption().slayerStarRating > 0)
            {
                if (NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), false, true, true))
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC others = Main.npc[i];
                        if (!others.active || others.whoAmI == NPC.whoAmI || others.ai[0] >= 3)
                            continue;

                        if (others.type != Type && others.type != NPCType<Android>() && others.type != NPCType<PrototypeSilver>())
                            continue;

                        if (NPC.DistanceSQ(others.Center) >= 900 * 900)
                            continue;

                        others.target = gotPlayer;
                        others.ai[1] = 0;
                        others.ai[0] = 3;
                    }
                    NPC.target = gotPlayer;
                    moveTo = NPC.FindGround(20);
                    AITimer = 0;
                    AIState = ActionState.Alert;
                    NPC.netUpdate = true;
                }
            }
        }
        private bool slam;
        private int slamTimer;
        private Vector2 slamOrigin;
        public void SlamShockActive()
        {
            if (slamTimer++ % 1 == 0)
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    Vector2 origin = slamOrigin;
                    origin.X += slamTimer * 32 * i;
                    int numtries = 0;
                    int x = (int)(origin.X / 16);
                    int y = (int)(origin.Y / 16);
                    while (WorldGen.InWorld(x, y) && Framing.GetTileSafely(x, y) != null && !WorldGen.SolidTile2(x, y) && Framing.GetTileSafely(x - 1, y) != null && !WorldGen.SolidTile2(x - 1, y) && Framing.GetTileSafely(x + 1, y) != null && !WorldGen.SolidTile2(x + 1, y))
                    {
                        y++;
                        origin.Y = y * 16;
                    }
                    while (WorldGen.InWorld(x, y) && (WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 20)
                    {
                        numtries++;
                        y--;
                        origin.Y = y * 16;
                    }
                    if (numtries >= 20)
                        break;

                    Shoot(origin - new Vector2(0, 8), ProjectileType<SpacePaladin_GroundShock>(), NPC.damage, Vector2.Zero, SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.2f });
                }
            }
            if (slamTimer >= 60)
            {
                slam = false;
                slamTimer = 0;
                NPC.netUpdate = true;
            }
        }
        public static float c = 1f / 255f;
        public Color innerColor = new(100 * c * 0.5f, 242 * c * 0.5f, 170 * c * 0.5f, 0.5f);
        public Color borderColor = new(0 * c, 242 * c, 170 * c, 1f);

        float swordRot;
        float flareIntensity;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center + new Vector2(0, 3);
            int frameY = NPC.frame.Y / 94;

            if (AIState is ActionState.Slash)
            {
                spriteBatch.Draw(shieldBack.Value, pos - screenPos, null, NPC.ColorTintedAndOpacity(drawColor) * 0.5f, NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == -1 ? 26 : -18, 6), NPC.scale, effects, 0);

                Rectangle slashRect = slash.Frame(1, 5, 0, frameY);
                Vector2 slashOrigin = slashRect.Size() / 2 + new Vector2(45 * NPC.spriteDirection, 5);
                spriteBatch.Draw(slash.Value, pos - screenPos, slashRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, slashOrigin, NPC.scale, effects, 0);
                spriteBatch.Draw(slashGlow.Value, pos - screenPos, slashRect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, slashOrigin, NPC.scale, effects, 0);

                // Sword as separate texture to rotate
                if (NPC.frame.Y >= 94 * 4)
                {
                    if (AITimer < 60)
                        DrawTrail();
                    // Anchor of rotation, would be at where the shoulderpad is on the texture
                    Vector2 swordOrigin = sword.Size() / 2 + new Vector2(49 * NPC.spriteDirection, 4);

                    // Position's offset is relative to the anchor, positioned on the body's shoulder
                    Vector2 offset = new(16 * NPC.spriteDirection, 29);
                    spriteBatch.Draw(sword.Value, pos - offset - screenPos, null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + swordRot, swordOrigin, NPC.scale, effects, 0);
                    spriteBatch.Draw(swordGlow.Value, pos - offset - screenPos, null, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation + swordRot, swordOrigin, NPC.scale, effects, 0);

                    spriteBatch.Draw(CommonTextures.BigFlare.Value, pos - offset + RedeHelper.OffsetWithRotation(swordRot, -99 * NPC.spriteDirection, 1) - screenPos, null, NPC.ColorTintedAndOpacity(new Color(193, 255, 219, 0)) * flareIntensity, 0, CommonTextures.BigFlare.Size() / 2, (NPC.scale * .2f) + flareIntensity, effects, 0);
                    spriteBatch.Draw(CommonTextures.BigFlare.Value, pos - offset + RedeHelper.OffsetWithRotation(swordRot, -99 * NPC.spriteDirection, 1) - screenPos, null, NPC.ColorTintedAndOpacity(new Color(193, 255, 219, 0)) * flareIntensity, MathHelper.PiOver2, CommonTextures.BigFlare.Size() / 2, (NPC.scale * .1f) + flareIntensity, effects, 0);
                }
                return false;
            }

            if (AIState is not ActionState.Alert && AIState is not ActionState.Laser)
                spriteBatch.Draw(shieldBack.Value, pos - screenPos, null, NPC.ColorTintedAndOpacity(drawColor) * 0.5f, NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == -1 ? 26 : -18, 6), NPC.scale, effects, 0);

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            spriteBatch.Draw(glow.Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (AIState is not ActionState.Alert && AIState is not ActionState.Laser)
            {
                Rectangle UpperRect = upper.Frame(1, 12, 0, frameY);
                spriteBatch.Draw(upper.Value, pos - screenPos, UpperRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == -1 ? 4 : 10, 24), NPC.scale, effects, 0);
                spriteBatch.Draw(upperGlow.Value, pos - screenPos, UpperRect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == -1 ? 4 : 10, 24), NPC.scale, effects, 0);
            }
            if (AIState is ActionState.Alert || AIState is ActionState.Laser)
            {
                Rectangle UpperARect = upperA.Frame(1, 12, 0, frameY);
                spriteBatch.Draw(upperA.Value, pos - screenPos, UpperARect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == -1 ? 8 : 16, 22), NPC.scale, effects, 0);
                spriteBatch.Draw(upperAGlow.Value, pos - screenPos, UpperARect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == -1 ? 8 : 16, 22), NPC.scale, effects, 0);

                if (!NPC.RedemptionGuard().GuardBroken)
                {
                    Texture2D HexagonTexture = Request<Texture2D>("Redemption/Empty").Value;
                    Effect ShieldEffect = Request<Effect>("Redemption/Effects/Shield").Value;
                    ShieldEffect.Parameters["offset"]?.SetValue(Vector2.Zero);
                    ShieldEffect.Parameters["sampleTexture"]?.SetValue(HexagonTexture);
                    ShieldEffect.Parameters["time"]?.SetValue(Main.GlobalTimeWrappedHourly * 6);
                    ShieldEffect.Parameters["border"]?.SetValue(Color.Multiply(borderColor, Main.rand.NextFloat(50f, 101f) / 100f * 0.6f).ToVector4());
                    ShieldEffect.Parameters["inner"]?.SetValue(Color.Multiply(innerColor, 0.6f).ToVector4());

                    spriteBatch.End();
                    ShieldEffect.Parameters["sinMult"]?.SetValue(10f);
                    ShieldEffect.Parameters["spriteRatio"]?.SetValue(new Vector2(shieldFront.Value.Width / 2f / HexagonTexture.Width, shieldFront.Value.Height / 2f / HexagonTexture.Height));
                    ShieldEffect.Parameters["conversion"]?.SetValue(new Vector2(1f / (shieldFront.Value.Width / 2), 1f / (shieldFront.Value.Height / 2)));
                    ShieldEffect.Parameters["frameAmount"]?.SetValue(1f);
                    spriteBatch.BeginDefault(true);
                    ShieldEffect.CurrentTechnique.Passes[0].Apply();
                }

                spriteBatch.Draw(shieldFront.Value, pos - screenPos, null, NPC.ColorTintedAndOpacity(drawColor) * 0.5f, NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == -1 ? 30 : -24, 10), NPC.scale, effects, 0);

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState == ActionState.Stomp && NPC.velocity.Length() > 0;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<SpacePaladinFigurine>()));

            npcLoot.Add(ItemDropRule.Common(ItemType<BustedCyberTech>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<CarbonMyofibre>(), 1, 8, 12));
            npcLoot.Add(ItemDropRule.Common(ItemType<Plating>(), 1, 4, 8));
            npcLoot.Add(ItemDropRule.Common(ItemType<Capacitor>(), 2, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ItemType<AIChip>(), 2, 1, 1));
            npcLoot.Add(ItemDropRule.Common(ItemType<EnergyCell>(), 2, 1, 3));
            npcLoot.Add(ItemDropRule.Food(ItemType<P0T4T0>(), 150));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 26; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Electric);
                    Main.dust[dustIndex].velocity *= 5;
                }
                for (int i = 0; i < 7; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/SpacePaladinGore" + (i + 1)).Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Electric, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return SpawnCondition.OverworldDay.Chance * (Main.hardMode && spawnInfo.Player.Redemption().slayerStarRating > 2 ? 0.01f : 0f);
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], false, 5);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.SpacePaladin"))
            });
        }
        private List<Vector2> cache = new();
        private DanTrail trail;
        private readonly int NumPoints = 20;
        public void ManageCache()
        {
            Vector2 anchorPoint = NPC.Center - new Vector2(16 * NPC.spriteDirection, 29);
            Vector2 direction = Vector2.UnitX.RotatedBy(NPC.spriteDirection is 1 ? swordRot + 3.14f : swordRot);

            cache ??= new();
            cache.Add(anchorPoint + direction * 75);
            while (cache.Count > NumPoints)
            {
                cache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            if (NPC.IsABestiaryIconDummy)
                return;
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float x = factor;
                return 25;
            },
            factor =>
            {
                Color baseColor = Color.Cyan;
                Color endColor = Color.LightCyan;

                float lp = factor.X;
                float opacity = BaseUtility.MultiLerp(lp, 0, 0, 1);
                Color lerpColor = BaseUtility.MultiLerpColor(lp, baseColor, endColor);
                Color resultColor = BaseUtility.MultiLerpColor(lp, Color.Transparent, Color.Transparent, lerpColor); //lerpColor * BaseUtility.MultiLerp(lp, 0, 0, 1);

                return resultColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Vector2.Zero);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["uTime"]?.SetValue(2);
            effect.Parameters["repeats"]?.SetValue(-1);
            effect.Parameters["verticalFlip"]?.SetValue(NPC.spriteDirection == 1);

            trail?.Render(effect);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}
