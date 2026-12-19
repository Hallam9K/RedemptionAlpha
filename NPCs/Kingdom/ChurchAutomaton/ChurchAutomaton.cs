using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Kingdom.AncientAutomaton;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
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
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.ChurchAutomaton
{
    [AutoloadBossHead]
    public class ChurchAutomaton : ModRedeNPC
    {
        public enum ActionState
        {
            Start,
            Idle,
            ShieldDash,
            Cast,
            ShieldSlam,
            EyeZap,
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public int AITimer
        {
            get => (int)NPC.ai[1];
            set => NPC.ai[1] = value;
        }

        public ref float TimerRand => ref NPC.ai[2];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 22;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 18),
                PortraitPositionYOverride = 0
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 200000;
            NPC.damage = 150;
            NPC.defense = 120;
            NPC.knockBackResist = 0f;
            NPC.width = 48;
            NPC.height = 68;
            NPC.value = Item.buyPrice(0, 10, 0, 0);
            NPC.npcSlots = 10f;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = false;
            NPC.dontTakeDamage = true;
            if (!NPC.IsABestiaryIconDummy)
                NPC.alpha = 255;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossRK");

            NPC.Redemption().EvEDamageScale = 10;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Holy] *= .8f;

            scarfChain = new ChurchAutomatonScarfPhys();
            scarfChain1 = new ChurchAutomatonScarfPhys();
            scarfChain2 = new ChurchAutomatonScarfPhys();
        }
        private static IPhysChain scarfChain;
        private static IPhysChain scarfChain1;
        private static IPhysChain scarfChain2;

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.ChurchAutomaton"))
            });
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void OnKill()
        {
            if (Main.rand.NextBool())
            {
                int chance = Main.rand.Next(1, 4);
                for (int i = 0; i < chance; i++)
                {
                    int npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Springlet>());
                    Main.npc[npc].velocity = RedeHelper.SpreadUp(10);
                }
            }
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), 2f);
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedChurchAutomaton, -1);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<PriestAutomatonFigurine>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<EvergoldKey>(), 1, 2, 2));
            npcLoot.Add(ItemDropRule.Common(ItemType<AncientAlloy>(), 1, 12, 20));

            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<LostSoul>()));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                RedeDraw.SpawnExplosion(NPC.Center, Color.Orange, scale: 3, shakeAmount: 10);
                RedeDraw.SpawnFancyExplosion(NPC.Center, Color.Orange, 1, 1, 20, 3, 30, 0.5f);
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
                for (int i = 0; i < 5; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/ChurchAutomatonGore" + (i + 1)).Type, 1);
                for (int i = 0; i < 2; i++)
                {
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore6").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore7").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore8").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore9").Type, 1);
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.MartianSaucerSpark);
        }

        public override bool SpecialNPCTargets(NPC target)
        {
            return NPC.type == NPCType<BloodSkeleton>() || NPC.type == NPCType<BloodAmalgam>() || NPC.type == NPCType<SpineTentacle_Large>() || NPC.type == NPCType<SpineTentacle_Small>() || NPC.type == NPCType<BloodskullGhost>();
        }

        public override bool CheckActive() => false;

        public List<int> AttackList = new() { (int)ActionState.ShieldDash, (int)ActionState.ShieldSlam, (int)ActionState.Cast, (int)ActionState.EyeZap, };
        public List<int> CopyList = new();
        void AttackChoice()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int attempts = 0;
            while (attempts == 0)
            {
                if (CopyList == null || CopyList.Count == 0)
                    CopyList = new List<int>(AttackList);
                AIState = (ActionState)CopyList[Main.rand.Next(0, CopyList.Count)];
                CopyList.Remove((int)AIState);
                NPC.netUpdate = true;

                attempts++;
            }
        }

        public Vector2 shootVel;
        public float afterimageOpacity;
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, .8f * NPC.Opacity, .7f * NPC.Opacity, .4f * NPC.Opacity);

            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            switch (AIState)
            {
                case ActionState.Start:
                    NPC.alpha -= 2;
                    if (NPC.alpha <= 0)
                    {
                        NPC.dontTakeDamage = false;

                        NPC.alpha = 0;
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Idle:
                    NPC.LookAtEntity(attacker);

                    afterimageOpacity -= 0.1f;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    int idleTime = 90;
                    if (NPC.life <= NPC.lifeMax / 2)
                        idleTime -= 30;

                    if (AITimer++ == 10 && NPC.DistanceSQ(attacker.Center) > 400 * 400)
                    {
                        NPC.velocity.X += Main.rand.Next(8, 13) * NPC.spriteDirection;
                        NPC.velocity.Y -= Main.rand.Next(6, 10);
                    }
                    if (AITimer >= idleTime)
                    {
                        AITimer = 0;
                        TimerRand = 0;
                        AttackChoice();

                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.ShieldDash:
                    switch (TimerRand)
                    {
                        default:
                            if (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false))
                            {
                                NPC.velocity.X = 0;
                                SwapAnimation(DASH_PREP);
                                TimerRand = 1;
                            }
                            break;
                        case 1:
                            NPC.LookAtEntity(attacker);

                            if (AITimer++ >= 60)
                            {
                                SwapAnimation(DASH);

                                SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(-1f), NPC.position);

                                NPC.velocity.X = 20 * NPC.spriteDirection;
                                NPC.velocity.Y = 0;

                                AITimer = 0;
                                TimerRand = 2;
                            }
                            break;
                        case 2:
                            NPC.LookByVelocity();

                            afterimageOpacity += 0.1f;
                            if (NPC.velocity.X == 0 || AITimer++ >= 300)
                            {
                                if (NPC.velocity.X == 0)
                                {
                                    SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.2f), NPC.position);

                                    PunchCameraModifier camPunch = new(NPC.Center, new Vector2(1f * RedeConfigClient.Instance.ShakeIntensity * NPC.spriteDirection, 0), 20f, 3f, 40, 1600f, "ChurchAutomaton");
                                    Main.instance.CameraModifiers.Add(camPunch);

                                    for (int i = 0; i < 20; i++)
                                    {
                                        int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<SlateRubbleDust>(), -NPC.oldVelocity.X * .7f, -Main.rand.NextFloat(3, 5), Scale: 2);
                                        Main.dust[d].fadeIn = 120;
                                    }
                                }


                                NPC.position.X -= 20 * NPC.spriteDirection;

                                NPC.velocity += new Vector2(-2 * NPC.spriteDirection, -4);

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.velocity.X = 20 * NPC.spriteDirection;
                                //check if it overshoot
                                if (MathF.Abs(NPC.Center.X - attacker.Center.X) < 20)
                                {
                                    AITimer = 0;
                                    TimerRand = 3;
                                    NPC.netUpdate = true;
                                }
                            }
                            BaseAI.WalkupHalfBricks(NPC);
                            break;
                        case 3:
                            afterimageOpacity += 0.1f;
                            if (NPC.velocity.X == 0)
                            {
                                SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.2f), NPC.position);

                                PunchCameraModifier camPunch = new(NPC.Center, new Vector2(1f * RedeConfigClient.Instance.ShakeIntensity * NPC.spriteDirection, 0), 20f, 3f, 40, 1600f, "ChurchAutomaton");
                                Main.instance.CameraModifiers.Add(camPunch);

                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<SlateRubbleDust>(), -NPC.oldVelocity.X * .7f, -Main.rand.NextFloat(3, 5), Scale: 2);
                                    Main.dust[d].fadeIn = 120;
                                }

                                NPC.position.X -= NPC.velocity.X * NPC.spriteDirection;

                                NPC.velocity += new Vector2(-2 * NPC.spriteDirection, -4);

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                //slow down
                                NPC.velocity.X *= 0.96f;
                                Dust.NewDustPerfect(NPC.Bottom, DustID.TreasureSparkle, new Vector2(-Main.rand.NextFloat(0, 1) * NPC.spriteDirection, -Main.rand.NextFloat(0, 1)), 0, new Color(255, 230, 60) * 0.8f, .5f);
                                if (AITimer++ > 60)
                                {
                                    AITimer = 0;
                                    TimerRand = 4;
                                    NPC.netUpdate = true;
                                }
                            }
                            BaseAI.WalkupHalfBricks(NPC);
                            break;
                        case 4:
                            afterimageOpacity -= 0.1f;
                            if (NPC.velocity.Y == 0 || AITimer++ >= 60)
                            {
                                SwapAnimation(IDLE);

                                NPC.velocity.X = 0;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Cast:
                    switch (TimerRand)
                    {
                        default:
                            if (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false))
                            {
                                NPC.velocity.X = 0;
                                SwapAnimation(CAST_PREP);
                                TimerRand = 1;
                            }
                            break;
                        case 1:
                            NPC.LookAtEntity(attacker);
                            NPC.velocity.X = 0;

                            if (AITimer++ >= 60)
                            {
                                SwapAnimation(CAST, true);
                                AITimer = 0;
                                TimerRand = 2;
                            }
                            break;
                        case 2:
                            NPC.velocity.X = 0;
                            if (AITimer == 20)
                            {
                                SoundEngine.PlaySound(CustomSounds.MagicReady.WithPitchOffset(-0.3f), NPC.position);
                                magicGlow = 1;

                                for (int i = -2; i < 3; i++)
                                {
                                    int numtries = 0;
                                    Vector2 origin = player.Center + Vector2.UnitX * (i * 500 + Main.rand.Next(-200, 201));
                                    int x = (int)(origin.X / 16);
                                    int y = (int)(origin.Y / 16);
                                    while (y < Main.maxTilesY - 10 && Main.tile[x, y] != null && !WorldGen.SolidTile2(x, y) && Main.tile[x - 1, y] != null && !WorldGen.SolidTile2(x - 1, y) && Main.tile[x + 1, y] != null && !WorldGen.SolidTile2(x + 1, y))
                                    {
                                        y++;
                                        origin.Y = y * 16;
                                    }
                                    while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 20)
                                    {
                                        numtries++;
                                        y--;
                                        origin.Y = y * 16;
                                    }
                                    if (numtries >= 20)
                                        break;

                                    Shoot(new Vector2(origin.X, origin.Y - 12), ProjectileType<LightPillar>(), NPC.damage, Vector2.Zero, SoundID.Item162);
                                }
                            }
                            if (AITimer++ >= 60)
                            {
                                if (aniType != IDLE)
                                    SwapAnimation(IDLE);

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.ShieldSlam:
                    switch (TimerRand)
                    {
                        default:
                            if (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false))
                            {
                                NPC.velocity.X = 0;
                                SwapAnimation(SLAM);
                                TimerRand = 1;
                            }
                            break;
                        case 1:
                            if (AITimer == 30)
                            {
                                NPC.velocity.X = 0;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 15;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;

                                PunchCameraModifier camPunch = new(NPC.Center, new Vector2(1f * RedeConfigClient.Instance.ShakeIntensity * NPC.spriteDirection, 0), 20f, 3f, 40, 1600f, "ChurchAutomaton");
                                Main.instance.CameraModifiers.Add(camPunch);

                                SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.2f), NPC.position);

                                bool lightPillarExist = false;
                                foreach (Projectile proj in Main.ActiveProjectiles)
                                {
                                    if (proj.type == ProjectileType<LightPillar>())
                                    {
                                        lightPillarExist = true;
                                        break;
                                    }
                                }
                                if (!lightPillarExist)
                                {
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, 0f), Vector2.Zero, ProjectileType<GravityZone>(), 0, 0f, Main.myPlayer, 60f, 2000f);
                                        Main.projectile[succ].extraUpdates = 1;

                                        GravityZone succModProj = (GravityZone)Main.projectile[succ].ModProjectile;
                                        succModProj.effectColor = new Color(201, 237, 138);

                                        succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, 0f), Vector2.Zero, ProjectileType<GravityZone>(), 0, 0f, Main.myPlayer, 120f, 4000f);
                                        Main.projectile[succ].extraUpdates = 2;

                                        succModProj = (GravityZone)Main.projectile[succ].ModProjectile;
                                        succModProj.effectColor = new Color(201, 237, 138);
                                        succModProj.strengthLeast = -30f;
                                        succModProj.strengthMost = -40f;
                                    }

                                    Shoot(NPC.Bottom + Vector2.UnitX * 40 * NPC.spriteDirection, ProjectileType<GroundShock_Spawner>(), NPC.damage, Vector2.Zero);
                                    AITimer = 0;
                                    TimerRand = 2;
                                    break;
                                }
                                else
                                {
                                    Shoot(NPC.Bottom + Vector2.UnitX * 40 * NPC.spriteDirection, ProjectileType<GroundShock_Spawner>(), NPC.damage, Vector2.Zero, 1);
                                }
                            }
                            if (AITimer++ >= 60)
                            {
                                if (aniType != IDLE)
                                    SwapAnimation(IDLE);

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (AITimer++ < 30)
                            {
                                foreach (Player nearPlayer in Main.ActivePlayers)
                                {
                                    if (nearPlayer.dead || nearPlayer.DistanceSQ(NPC.Center) >= 2000 * 2000)
                                        continue;

                                    if (AITimer < 20 && nearPlayer.DistanceSQ(NPC.Center) >= 80 * 80)
                                    {
                                        nearPlayer.velocity = NPC.Center.DirectionFrom(nearPlayer.Center) * (NPC.Center.Distance(nearPlayer.Center) / 16);
                                        nearPlayer.AddBuff(BuffType<StunnedDebuff>(), 10);
                                        nearPlayer.immune = true;
                                        nearPlayer.immuneTime = 10;
                                    }
                                    else
                                        nearPlayer.velocity.X *= .8f;
                                }
                                foreach (NPC nearNPC in Main.ActiveNPCs)
                                {
                                    if (!nearNPC.friendly || nearNPC.knockBackResist <= 0 || nearNPC.DistanceSQ(NPC.Center) >= 2000 * 2000)
                                        continue;

                                    if (AITimer < 20 && nearNPC.DistanceSQ(NPC.Center) >= 80 * 80)
                                    {
                                        nearNPC.velocity = NPC.Center.DirectionFrom(nearNPC.Center) * (NPC.Center.Distance(nearNPC.Center) / 16);
                                        nearNPC.AddBuff(BuffType<StunnedDebuff>(), 10);
                                    }
                                    else
                                        nearNPC.velocity.X *= .8f;
                                }
                            }
                            else
                            {
                                if (aniType != IDLE)
                                    SwapAnimation(IDLE);

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.EyeZap:
                    switch (TimerRand)
                    {
                        case 0:
                            NPC.velocity.X = 0;
                            Vector2 pos = new Vector2(NPC.Center.X + (6 * NPC.spriteDirection), NPC.Center.Y - 20);
                            if (AITimer == 4)
                            {
                                NPC.LookAtEntity(attacker);
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.NebSound2 with { Volume = .9f }, NPC.position);

                                shootVel = RedeHelper.PolarVector(24, (attacker.Center - pos).ToRotation());
                                RedeParticleManager.CreateSlashParticle(pos, Vector2.UnitX * 20, .5f, Color.LightGoldenrodYellow, 6);
                                RedeParticleManager.CreateSlashParticle(pos, Vector2.UnitX.RotatedBy(1.57f) * 20, .5f, Color.LightGoldenrodYellow, 6);
                                //warning
                                RedeParticleManager.CreateSlashParticle(attacker.Center, Vector2.UnitX * 30, 1, Color.LightGoldenrodYellow, 16);
                                RedeParticleManager.CreateSlashParticle(attacker.Center, Vector2.UnitX.RotatedBy(1.57f) * 30, 1, Color.LightGoldenrodYellow, 16);
                            }
                            if (AITimer > 32 && AITimer % 4 == 0)
                            {
                                Shoot(pos, ProjectileType<GoldZap_Proj>(), (int)(NPC.damage * .8f), shootVel, CustomSounds.Zap2);

                                RedeParticleManager.CreateSlashParticle(pos, Vector2.UnitX * 20, .5f, Color.LightGoldenrodYellow, 6);
                                RedeParticleManager.CreateSlashParticle(pos, Vector2.UnitX.RotatedBy(1.57f) * 20, .5f, Color.LightGoldenrodYellow, 6);
                            }
                            if (AITimer++ > 44)
                            {
                                TimerRand = 1;
                            }
                            break;
                        case 1:
                            AIState = ActionState.Idle;
                            TimerRand = 0;
                            AITimer = 0;
                            NPC.netUpdate = true;
                            break;
                    }
                    break;

            }

            eyeGlow -= .03f;
            eyeGlow = MathHelper.Max(eyeGlow, 0);
            magicGlow -= .02f;
            magicGlow = MathHelper.Max(magicGlow, 0);
            afterimageOpacity = MathHelper.Clamp(afterimageOpacity, 0, 1);
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = scarfChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = new Vector2(-18f * NPC.spriteDirection, -10f);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[1] = scarfChain1;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[1] = new Vector2(-18f * NPC.spriteDirection, -10f);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[1] = NPC.spriteDirection;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[2] = scarfChain2;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[2] = new Vector2(-18f * NPC.spriteDirection, -10f);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[2] = NPC.spriteDirection;

            NPCPhysChain chains = NPC.GetGlobalNPC<NPCPhysChain>();
            NPCPhysChain.ModifyChainPhysics(NPC, scarfChain, ref chains.bodyPhysChainPositions[0], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[0], NPC), new Vector2(-2 * NPC.spriteDirection, -4));
            NPCPhysChain.ModifyChainPhysics(NPC, scarfChain1, ref chains.bodyPhysChainPositions[1], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[1], NPC), new Vector2(0, 0));
            NPCPhysChain.ModifyChainPhysics(NPC, scarfChain2, ref chains.bodyPhysChainPositions[2], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[2], NPC), new Vector2(-2 * NPC.spriteDirection, -2));

            switch (aniType)
            {
                case IDLE:
                    if (NPC.velocity.Y == 0)
                    {
                        if (NPC.frameCounter++ >= 5)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y++;
                            if (NPC.frame.Y > 5)
                                NPC.frame.Y = 0;
                        }
                    }
                    else
                    {
                        NPC.frameCounter = 5;
                        NPC.frame.Y = 6;
                    }
                    break;
                case DASH_PREP:
                    if (NPC.frame.Y < 7)
                        NPC.frame.Y = 7;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 10)
                            NPC.frame.Y = 10;
                    }
                    break;
                case DASH:
                    if (NPC.frame.Y < 11)
                        NPC.frame.Y = 11;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 12)
                            NPC.frame.Y = 11;
                    }
                    break;
                case CAST_PREP:
                    if (NPC.frame.Y < 13)
                        NPC.frame.Y = 13;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 16)
                            NPC.frame.Y = 15;
                    }
                    break;
                case CAST:
                    if (NPC.frame.Y < 13)
                        NPC.frame.Y = 13;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 21)
                            SwapAnimation(IDLE);
                    }
                    break;
                case SLAM:
                    if (NPC.frame.Y < 22)
                        NPC.frame.Y = 22;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 28)
                            SwapAnimation(IDLE);
                    }
                    break;
            }
        }
        public int aniType;
        const short IDLE = 0, DASH_PREP = 1, DASH = 2, CAST_PREP = 3, CAST = 4, SLAM = 5;
        private void SwapAnimation(int type = 0, bool noResetFrame = false)
        {
            if (!noResetFrame)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = 0;
            }
            aniType = type;
        }

        Asset<Texture2D> glow;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> holyGlowAni = CommonTextures.HolyGlow2;
            Asset<Texture2D> bigFlareAni = CommonTextures.WhiteGlow;
            Vector2 origin2 = bigFlareAni.Size() / 2f;

            spriteBatch.Draw(bigFlareAni.Value, NPC.Center - new Vector2(0, 30) - screenPos, null, NPC.GetAlpha(new Color(255, 244, 163, 0)) * .6f, -Main.GlobalTimeWrappedHourly, origin2, NPC.scale * 1.2f, 0, 0);
            spriteBatch.Draw(bigFlareAni.Value, NPC.Center - new Vector2(0, 30) - screenPos, null, NPC.GetAlpha(new Color(255, 244, 163, 0)) * .2f, -Main.GlobalTimeWrappedHourly, origin2, NPC.scale * 4f, 0, 0);

            origin2 = holyGlowAni.Size() / 2f;
            spriteBatch.Draw(holyGlowAni.Value, NPC.Center - new Vector2(0, 30) - screenPos, null, NPC.GetAlpha(new Color(255, 255, 255, 0)) * .7f, -Main.GlobalTimeWrappedHourly, origin2, new Vector2(NPC.scale * .6f, NPC.scale) * 1.1f, 0, 0);
            spriteBatch.Draw(holyGlowAni.Value, NPC.Center - new Vector2(0, 30) - screenPos, null, NPC.GetAlpha(new Color(255, 255, 255, 0)) * .7f, Main.GlobalTimeWrappedHourly, origin2, new Vector2(NPC.scale * .6f, NPC.scale) * 1f, 0, 0);
            spriteBatch.Draw(holyGlowAni.Value, NPC.Center - new Vector2(0, 30) - screenPos, null, NPC.GetAlpha(new Color(255, 255, 255, 0)) * .7f, Main.GlobalTimeWrappedHourly + MathHelper.PiOver2, origin2, new Vector2(NPC.scale * .6f, NPC.scale) * 0.9f, 0, 0);

            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            glow ??= Request<Texture2D>(Texture + "_Glow");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center;

            Rectangle rect = TextureAssets.Npc[Type].Frame(2, Main.npcFrameCount[Type], 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2 + new Vector2(0, 10);
            if (NPC.frame.Y >= 22)
                rect = TextureAssets.Npc[Type].Frame(2, Main.npcFrameCount[Type], 1, NPC.frame.Y - 22);

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

            rect = glow.Frame(2, Main.npcFrameCount[Type], 0, NPC.frame.Y);
            if (NPC.frame.Y >= 22)
                rect = glow.Frame(2, Main.npcFrameCount[Type], 1, NPC.frame.Y - 22);

            spriteBatch.Draw(glow.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }
        private float eyeGlow;
        private float magicGlow;
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (magicGlow > 0)
            {
                Asset<Texture2D> holyGlowAni = CommonTextures.magic_04;
                Vector2 origin2 = holyGlowAni.Size() / 2f;

                spriteBatch.Draw(holyGlowAni.Value, NPC.Center - screenPos, null, NPC.GetAlpha(new Color(255, 244, 163, 0)) * magicGlow, Main.GlobalTimeWrappedHourly / 2f, origin2, NPC.scale * 0.5f, 0, 0);
                spriteBatch.Draw(holyGlowAni.Value, NPC.Center - screenPos, null, NPC.GetAlpha(new Color(255, 244, 163, 0)) * .5f * magicGlow, -Main.GlobalTimeWrappedHourly / 2f, origin2, NPC.scale * 1f, 0, 0);
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState == ActionState.ShieldDash && NPC.velocity.Length() > 10;
        public override bool CanHitNPC(NPC target) => AIState == ActionState.ShieldDash;
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (AIState == ActionState.ShieldDash && NPC.velocity.Length() > 10)
            {
                modifiers.Knockback += 3;
                modifiers.HitDirectionOverride = NPC.velocity.X < 0 ? -1 : 1;
            }
        }

    }
    internal class ChurchAutomatonScarfPhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Kingdom/ChurchAutomaton/ChurchAutomaton_Scarf").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 6;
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

        public Vector2 AnchorOffset => new(0, 0);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                1 => new Vector2(-2, 0),
                2 => new Vector2(-3, 0),
                3 => new Vector2(-4, 0),
                4 => new Vector2(-5, 0),
                5 => new Vector2(-6, 0),
                _ => new Vector2(-1, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                1 => 6,
                _ => 6,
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
                float windPower = 0.6f * dir * -10;

                // Wave in the wind
                force.X += windPower;
                force -= npc.velocity * 2;
                force.Y += MathF.Sin(time * .5f * windPower - index * MathF.Sign(force.X)) * 0.25f * windPower * gravDir;
            }
            return force;
        }
    }
}
