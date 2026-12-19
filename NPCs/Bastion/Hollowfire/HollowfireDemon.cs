using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Helpers;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Particles;
using Redemption.Tiles.Tiles;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ModLoader.Utilities;
using static Redemption.NPCs.DHN.NPCWeaponManager;

namespace Redemption.NPCs.Bastion.Hollowfire
{
    public class HollowfireDemon : DynamicNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            SpellOrb,
            HeatJab,
            SpellFlame,
            Hired = 20,
            EymenVictim = 21,
            ReturnPortal
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];

        protected short ArmorType;
        protected short FaceType;

        public int FrontWeaponType = -1;
        public int BackWeaponType = -1;

        public float[] oldRot = new float[6];
        public Vector2[] oldPos = new Vector2[6];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 16;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.DangerDetectRange[Type] = 500;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                Position = new Vector2(0, 24),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<IceFrozen>()] = true;

            ElementID.NPCArcane[Type] = true;
            ElementID.NPCFire[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 44;
            NPC.height = 80;
            NPC.damage = 160;
            NPC.defense = 150;
            NPC.lifeMax = 10200;
            NPC.knockBackResist = 0.1f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath51;
            NPC.lavaImmune = true;
            Banner = NPC.type;
            BannerItem = ItemType<HollowfireDemonBanner>();
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            NPC.Redemption().visionRange = 1600;
            NPC.Redemption().EvEDamageScale = 6;

            ArmorType = ChooseArmor();
            FaceType = ChooseFace(ArmorType);

            SetFrameCounts(14, 0, 3, 3);
            SetOrigins(new(0, 17), new(0, 13), new(0, -17), new(1, -23));
            ChooseWeapon();

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Fire] *= .5f;
            if (IsPurple)
            {
                NPC.damage += 20;
                NPC.lifeMax *= 2;
                NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Shadow] *= .5f;
                NPC.GetGlobalNPC<ElementalNPC>().OverrideElement[ElementID.Shadow] = 1;
            }


            DialogueBoxStyle = DEMON;

            if (RedeQuest.DemonHireable || RedeQuest.BastionDefend)
            {
                NPC.friendly = true;
                NPC.dontTakeDamage = true;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (Hired)
                modifiers.FinalDamage *= .5f;

            if (AIState is ActionState.HeatJab or ActionState.SpellOrb)
                modifiers.DisableKnockback();
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (IsPurple)
                typeName = Mod.GetLocalization("NPCs.HollowfireDemon.YamiName").Value;
        }

        // Hiring
        public bool Hired;
        public override bool CheckActive() => !Hired;
        public override bool CanChat() => (RedeQuest.DemonHireable || (Hired && RedeQuest.nozaVar == 7)) && AIState is not ActionState.Alert and not ActionState.SpellOrb and not ActionState.HeatJab and not ActionState.SpellFlame;
        public override string GetChat() => "...";
        public override bool NeedSaving() => Hired;
        public override void LoadData(TagCompound tag)
        {
            ArmorType = tag.GetShort("ArmorType");
            FaceType = tag.GetShort("FaceType");
            FrontWeaponType = tag.GetInt("FWeapon");
            BackWeaponType = tag.GetInt("BWeapon");
            Hired = tag.GetBool("Hired");
        }
        public override void SaveData(TagCompound tag)
        {
            tag["ArmorType"] = ArmorType;
            tag["FaceType"] = FaceType;
            tag["FWeapon"] = FrontWeaponType;
            tag["BWeapon"] = BackWeaponType;
            tag["Hired"] = Hired;
        }
        //

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }

        bool IsPurple => ArmorType == 3;
        protected static short ChooseArmor()
        {
            if (Main.rand.NextBool(100))
                return 3;
            return (short)Main.rand.Next(3);
        }
        protected static short ChooseFace(int armorType)
        {
            if (armorType == 3)
            {
                return 0;
            }
            return (short)Main.rand.Next(6);
        }
        protected void ChooseWeapon()
        {
            if (Redemption.Instance.IsModLoading)
                return;

            if (FrontWeaponType >= 0 && BackWeaponType >= 0)
            {
                AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 30));
                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 30));
                return;
            }

            AddWeaponToBackHand(CreateWeapon(WeaponType<Empty_DNW>(), true), new(0, 30));
            AddWeaponToFrontHand(CreateWeapon(WeaponType<Empty_DNW>(), true), new(0, 30));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    if (IsPurple)
                    {
                        for (int i = 0; i < 4; i++)
                            Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/HollowfireDemonGore" + (i + 1)).Type, 1);

                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/HollowfireDemonGore1").Type, 1);
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/HollowfireDemonGore2").Type, 1);
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/HollowfireDemonGore4").Type, 1);
                    }
                    else
                    {
                        for (int i = 0; i < 4; i++)
                            Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/HollowfireDemonGore" + (i + 1)).Type, 1);

                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/HollowfireDemonGore1").Type, 1);
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/HollowfireDemonGore2").Type, 1);
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/HollowfireDemonGore4").Type, 1);
                    }
                }

                for (int i = 0; i < 60; i++)
                {
                    RedeParticleManager.CreateEmberBurstParticle(RedeHelper.RandAreaInEntity(NPC), RedeHelper.Spread(10), 1.4f, IsPurple ? RedeParticleManager.purpleEmberColors : RedeParticleManager.emberColors, Main.rand.Next(40, 90), 0.9f);

                    int d = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, IsPurple ? DustID.Shadowflame : DustID.Torch, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 1.5f);
                    Main.dust[d].velocity *= 10f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, IsPurple ? DustID.Shadowflame : DustID.Torch);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        private int runCooldown;
        private int phaseCooldown;
        public override void SafeAI()
        {
            if (IsPurple)
                Lighting.AddLight(NPC.Center - new Vector2(0, 16), .6f * NPC.Opacity, 0, 1f * NPC.Opacity);
            else
                Lighting.AddLight(NPC.Center - new Vector2(0, 16), 1 * NPC.Opacity, .6f * NPC.Opacity, .3f * NPC.Opacity);

            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            ArmsFlipped[0] = false;
            ArmsFlipped[1] = false;
            HeadRotation = 0;
            BodyFrame = 1;
            NewArmRot[0] = 0;
            NewArmRot[1] = 0;
            ArmsFrame[0] = 0;
            ArmsFrame[1] = 0;
            BodyRotation = 0;

            NPC.LookByVelocity();

            if (Hired && RedeQuest.nozaVar is 5 or 6 or 9)
            {
                AITimer = 0;
                AIState = ActionState.ReturnPortal;
                Hired = false;
                NPC.netUpdate = true;
            }

            switch (AIState)
            {
                case ActionState.Idle:
                    if (Hired)
                    {
                        AIState = ActionState.Hired;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.7f;
                    if (NPC.velocity.X > -0.1f && NPC.velocity.X < 0.1f)
                        NPC.velocity.X = 0f;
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
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, .9f * GetMoveSpeed(), 12, 8, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    if (RedeQuest.BastionDefendEvent)
                        NPC.dontTakeDamage = false;

                    backArmGlow = 0;
                    frontArmGlow = 0;

                    SightCheck(true);

                    int deAggro = 1400;
                    if (Hired || (RedeQuest.eymenVar == 8 && NPC.Center.X > Main.worldSurface * 16))
                        deAggro = 9999;

                    if (NPC.ThreatenedCheck(ref runCooldown, 300, deaggroDist: deAggro))
                    {
                        runCooldown = 0;
                        TimerRand = Main.rand.Next(120, 240);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 2;

                    if (Hired || (RedeQuest.eymenVar == 8 && NPC.Center.X > Main.worldSurface * 16))
                    {
                        if (NPC.velocity.X == 0 || NPC.DistanceSQ(attacker.Center) >= 800 * 800)
                            phaseCooldown++;

                        // Swag through tiles
                        if (phaseCooldown >= 10)
                        {
                            if (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false) || Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                            {
                                NPC.noTileCollide = true;
                                NPC.velocity = NPC.GetArcVel(attacker.Center, .3f, 20, 300, 10);
                            }

                            if (!Collision.SolidCollision(NPC.position - new Vector2(16), NPC.width + 8, NPC.height + 8))
                                phaseCooldown = 0;
                        }
                        else
                            NPC.noTileCollide = false;
                    }

                    AITimer++;

                    if (!NPC.noTileCollide)
                    {
                        if (MiscHelper.CheckCircularCollision(NPC.Center, 300, attacker.Hitbox))
                        {
                            if (AITimer >= 60)
                            {
                                NPC.noTileCollide = false;

                                moveTo = NPC.Center;
                                AIState = ActionState.HeatJab;

                                AITimer = 0;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                                break;
                            }
                        }
                        else
                        {
                            if (AITimer >= 10)
                            {
                                NPC.noTileCollide = false;

                                moveTo = NPC.Center;
                                AIState = ActionState.SpellOrb;

                                AITimer = 0;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                                break;
                            }
                        }
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);

                    float dist = 70;

                    Vector2 targetPos = attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0);
                    if (NPC.Center.X > targetPos.X - 20 && NPC.Center.X < targetPos.X + 20)
                        NPC.velocity.X *= .5f;
                    else
                        NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0), 0.1f, 2f * GetMoveSpeed(), 16, 30, NPC.Center.Y > attacker.Center.Y, attacker);

                    break;
                case ActionState.SpellOrb:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        NPC.Redemption().ignoreNewTargeting = false;
                        if (!SightCheck())
                        {
                            AITimer = 0;
                            runCooldown = 0;
                            AIState = ActionState.Wander;
                            NPC.netUpdate = true;
                            break;
                        }
                    }
                    NPC.LookAtEntity(attacker);

                    ArmsFlipped[0] = true;
                    ArmsFlipped[1] = true;

                    switch (TimerRand)
                    {
                        default:
                            NewArmRot[0] = MathHelper.Lerp(0, -MathHelper.Pi * NPC.spriteDirection, EaseFunction.EaseCircularOut.Ease(AITimer / 40));
                            NewArmRot[1] = MathHelper.Lerp(0, MathHelper.Pi * NPC.spriteDirection, EaseFunction.EaseCircularOut.Ease(AITimer / 40));

                            HeadRotation = MathHelper.Lerp(0, -0.4f * NPC.spriteDirection, EaseFunction.EaseCircularOut.Ease(AITimer / 40));

                            if (AITimer++ >= 40)
                            {
                                Shoot(NPC.Center - new Vector2(0, 70), ProjectileType<HollowfireSun_Proj>(), NPC.damage, Vector2.Zero, IsPurple ? 1 : 0);

                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NewArmRot[0] = MathHelper.Pi * NPC.spriteDirection;
                            NewArmRot[1] = -MathHelper.Pi * NPC.spriteDirection;

                            HeadRotation = -0.4f * NPC.spriteDirection;

                            if ((AITimer++ >= 120 && Main.rand.NextBool(600)) || AITimer >= 600)
                            {
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            float armRot = MathHelper.Pi * NPC.spriteDirection;
                            float armRot2 = -MathHelper.Pi * NPC.spriteDirection;
                            NewArmRot[0] = MathHelper.Lerp(armRot, armRot - (MathHelper.PiOver4 * NPC.spriteDirection), EaseFunction.EaseCircularOut.Ease(AITimer / 40));
                            NewArmRot[1] = MathHelper.Lerp(armRot2, armRot2 - (MathHelper.PiOver4 * NPC.spriteDirection), EaseFunction.EaseCircularOut.Ease(AITimer / 40));

                            HeadRotation = MathHelper.Lerp(-0.4f * NPC.spriteDirection, 0, EaseFunction.EaseCircularOut.Ease(AITimer / 40));
                            BodyFrame = 2;

                            if (AITimer++ >= 40)
                            {
                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            ArmsFlipped[0] = false;
                            ArmsFlipped[1] = false;

                            if (AITimer <= 20)
                            {
                                armRot = MathHelper.Pi * NPC.spriteDirection - (MathHelper.PiOver4 * NPC.spriteDirection);
                                armRot2 = -MathHelper.Pi * NPC.spriteDirection - (MathHelper.PiOver4 * NPC.spriteDirection);
                                NewArmRot[0] = Utils.AngleLerp(armRot, armRot + ((MathHelper.Pi - .01f) * NPC.spriteDirection), EaseFunction.EaseCircularOut.Ease(AITimer / 20));
                                NewArmRot[1] = Utils.AngleLerp(armRot2, -armRot2 + ((MathHelper.PiOver2 + .2f) * NPC.spriteDirection), EaseFunction.EaseCircularOut.Ease(AITimer / 20));

                                BodyFrame = 0;
                            }
                            else
                            {
                                BodyFrame = 1;

                                NewArmRot[0] = 0;
                                NewArmRot[1] = 0;
                            }

                            HeadRotation = 0;

                            if (AITimer++ >= 120)
                            {
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                            }
                            break;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);

                    dist = 200;

                    targetPos = attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0);
                    if (NPC.Center.X > targetPos.X - 20 && NPC.Center.X < targetPos.X + 20)
                        NPC.velocity.X *= .5f;
                    else
                        NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0), 0.03f, 0.5f * GetMoveSpeed(), 4, 4, false, attacker, false);
                    break;
                case ActionState.HeatJab:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        NPC.Redemption().ignoreNewTargeting = false;
                        if (!SightCheck())
                        {
                            AITimer = 0;
                            runCooldown = 0;
                            AIState = ActionState.Wander;
                            NPC.netUpdate = true;
                            break;
                        }
                    }
                    NPC.LookAtEntity(attacker);

                    float moveSpeed = 4f;

                    switch (TimerRand)
                    {
                        default:
                            ArmsFrame[0] = 2;
                            ArmsFrame[1] = 2;

                            if (AITimer++ >= 20)
                            {
                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            ArmsFrame[0] = 2;
                            ArmsFrame[1] = 2;

                            if (backArmGlow < 1)
                            {
                                backArmGlow += .01f;
                                frontArmGlow += .01f;
                            }

                            if (AITimer++ >= 80)
                            {
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            Color blastColor = IsPurple ? Color.Purple : Color.Orange;

                            ArmsFrame[0] = 2;
                            ArmsFrame[1] = 2;
                            BodyFrame = 2;

                            moveSpeed = 5f;

                            AITimer++;
                            if (AITimer >= 10 && AITimer <= 25)
                            {
                                BodyFrame = 0;
                                BodyRotation = .2f * NPC.spriteDirection;
                                NewArmRot[0] = -(MathHelper.PiOver2 - .1f) * NPC.spriteDirection;
                                ArmsFrame[0] = 1;
                            }
                            if (AITimer == 10)
                            {
                                AfterimageOpacity = 1;

                                SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(.4f), NPC.position);

                                Vector2 blastPos = NPC.Center + ArmsPos[0] + RedeHelper.OffsetWithRotation(NewArmRot[0], 0, 60);

                                backArmGlow -= 0.33f;
                                RedeParticleManager.CreatePulseParticle(blastPos, new Vector2(NPC.velocity.X * 1.1f, 0), 0, new Vector2(.2f, .4f), blastColor * .75f, 1, 0.05f, 20);
                                RedeParticleManager.CreatePulseParticle(blastPos, new Vector2(NPC.velocity.X, 0), 0, new Vector2(.3f, .5f), blastColor * .5f, 1, 0.05f, 20);

                                Shoot(blastPos, ProjectileType<HollowfireBlast_Proj>(), NPC.damage, Vector2.Zero, SoundID.DD2_ExplosiveTrapExplode, 0, IsPurple ? 1 : 0);

                                NPC.velocity.X += 6 * NPC.spriteDirection;
                                NPC.velocity.Y -= 1 * NPC.spriteDirection;
                            }
                            if (AITimer >= 25 && AITimer <= 35)
                            {
                                BodyFrame = 0;
                                BodyRotation = .2f * NPC.spriteDirection;
                                NewArmRot[1] = -(MathHelper.PiOver2 - .1f) * NPC.spriteDirection;
                                ArmsFrame[1] = 0;
                            }
                            if (AITimer == 25)
                            {
                                AfterimageOpacity = 1;

                                SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(.5f), NPC.position);

                                Vector2 blastPos = NPC.Center + ArmsPos[1] + RedeHelper.OffsetWithRotation(NewArmRot[1], 0, 30);

                                frontArmGlow -= 0.33f;
                                RedeParticleManager.CreatePulseParticle(blastPos, new Vector2(NPC.velocity.X * 1.1f, 0), 0, new Vector2(.2f, .4f), blastColor * .75f, 1, 0.05f, 20);
                                RedeParticleManager.CreatePulseParticle(blastPos, new Vector2(NPC.velocity.X, 0), 0, new Vector2(.3f, .5f), blastColor * .5f, 1, 0.05f, 20);

                                Shoot(blastPos, ProjectileType<HollowfireBlast_Proj>(), NPC.damage, Vector2.Zero, SoundID.DD2_ExplosiveTrapExplode, 1, IsPurple ? 1 : 0);

                                NPC.velocity.X += 8 * NPC.spriteDirection;
                                NPC.velocity.Y -= 1 * NPC.spriteDirection;
                            }
                            if (AITimer >= 35)
                            {
                                AITimer = 0;

                                if (frontArmGlow <= 0.1f)
                                {
                                    NewArmRot[0] = 0;
                                    NewArmRot[1] = 0;

                                    ArmsFrame[0] = 0;
                                    ArmsFrame[1] = 0;

                                    backArmGlow = 0;
                                    frontArmGlow = 0;

                                    TimerRand = 0;
                                    AIState = ActionState.Alert;
                                    NPC.netUpdate = true;
                                }

                                NPC.netUpdate = true;
                            }
                            break;
                    }

                    if (AfterimageOpacity > 0)
                        AfterimageOpacity -= .05f;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);

                    dist = 70;

                    targetPos = attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0);
                    NPCHelper.HorizontallyMove(NPC, targetPos, 0.1f, moveSpeed * GetMoveSpeed(), 16, 30, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;

                case ActionState.Hired:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.7f;
                    if (NPC.velocity.X > -0.1f && NPC.velocity.X < 0.1f)
                        NPC.velocity.X = 0f;

                    float overlapVelocity = 0.1f;
                    foreach (NPC other in Main.ActiveNPCs)
                    {
                        if (other.whoAmI != NPC.whoAmI && NPCLists.Demon.Contains(other.type) && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width + 40)
                        {
                            if (NPC.position.X < other.position.X)
                                NPC.velocity.X -= overlapVelocity;
                            else
                                NPC.velocity.X += overlapVelocity;
                        }
                    }

                    SightCheck();
                    break;

                case ActionState.EymenVictim:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.7f;
                    if (NPC.velocity.X > -0.1f && NPC.velocity.X < 0.1f)
                        NPC.velocity.X = 0f;

                    Eymen.DemonIntroAI(NPC);
                    break;

                case ActionState.ReturnPortal:
                    NPC.velocity *= 0f;

                    if (AITimer++ == 5)
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<DemonPortal>(), 0, 1500, 0, NPC.whoAmI);

                    if (AITimer >= 60)
                        NPC.alpha += 2;

                    if (NPC.alpha >= 255)
                        NPC.active = false;
                    break;
            }

            Color[] emberColors = IsPurple ? RedeParticleManager.purpleEmberColors : RedeParticleManager.emberColors;
            if (Main.rand.NextBool(3))
            {
                RedeParticleManager.CreateEmberBurstParticle(NPC.Center + new Vector2(Main.rand.Next(-8, 9), -24 + Main.rand.Next(21)), new Vector2(Main.rand.Next(-2, 3), -Main.rand.Next(0, 4)), 1f, emberColors, Main.rand.Next(20, 60), 0.9f, layer: Layer.BeforeNPCs);
            }
            if (Main.rand.NextBool(30))
            {
                RedeParticleManager.CreateEmberParticle(NPC.Center + new Vector2(Main.rand.Next(-14, 15), -24 + Main.rand.Next(21)), new Vector2(Main.rand.Next(-1, 2), -Main.rand.Next(1, 3)), Main.rand.NextFloat(.4f, 1f), emberColors, Main.rand.Next(90, 121), layer: Layer.BeforeNPCs);
                RedeParticleManager.CreateEmberParticle(NPC.Center + new Vector2(Main.rand.Next(-14, 15), -24 + Main.rand.Next(21)), new Vector2(Main.rand.Next(-1, 2), -Main.rand.Next(1, 3)), Main.rand.NextFloat(.4f, 1f), emberColors, Main.rand.Next(90, 121));
            }

            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
            {
                oldRot[k] = oldRot[k - 1];
                oldPos[k] = oldPos[k - 1];
            }
            oldRot[0] = NPC.rotation;
            oldPos[0] = NPC.Center;

            FindFrame();
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        private bool SightCheck(bool focused = false)
        {
            if (RedeQuest.DemonHireable || RedeQuest.BastionDefend)
            {
                int gotNPC2 = SSBase.GetNearestNPC(NPC, 10);
                if (gotNPC2 != -1 && NPC.Sight(Main.npc[gotNPC2], NPC.GetVisionRange() / (focused ? 10 : .5f), false, false))
                {
                    if (NPC.TranslatedTargetIndex != gotNPC2)
                    {
                        if (!focused)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                        }
                        moveTo = NPC.FindGround(20);
                        AIState = ActionState.Alert;
                    }
                    NPC.target = Main.npc[gotNPC2].WhoAmIToTargettingIndex;
                    NPC.netUpdate = true;
                    return true;
                }
                return false;
            }
            if (RedeQuest.nozaVar <= 0)
            {
                int gotPlayer = NPC.FindClosestPlayer();
                if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange() / (focused ? 10 : 1), false, true))
                {
                    if (NPC.target != gotPlayer)
                    {
                        if (!focused)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                        }
                        moveTo = NPC.FindGround(20);
                        AIState = ActionState.Alert;
                    }
                    NPC.target = gotPlayer;
                    NPC.netUpdate = true;
                    return true;
                }
            }
            bool lineOfSight = RedeQuest.eymenVar != 8 && !RedeQuest.BastionRaidEvent;

            int gotNPC = SSBase.GetNearestNPC(NPC, 8, !NPC.friendly);
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), false, lineOfSight))
            {
                if (NPC.TranslatedTargetIndex != gotNPC)
                {
                    if (!focused)
                    {
                        AITimer = 0;
                        TimerRand = 0;
                    }
                    moveTo = NPC.FindGround(20);
                    AIState = ActionState.Alert;
                }
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                NPC.netUpdate = true;
                return true;
            }
            return false;
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                if (++HeadFrameCounter >= 5)
                {
                    HeadFrameCounter = 0;
                    if (++HeadFrame >= 7)
                        HeadFrame = 0;
                }

                BodyFrame = 1;
                NPC.frameCounter += NPC.velocity.X * 0.5f;

                if (NPC.frameCounter >= 3 || NPC.frameCounter <= -3)
                {
                    LegsFrame++;
                    NPC.frameCounter = 0;

                    ArmsRotation[0] = (float)(Math.Sin(swayTimer / 20) / 6);
                    ArmsRotation[1] = -(float)(Math.Sin(swayTimer / 20) / 6);

                    if (LegsFrame > _walkingLegFrameCount)
                        LegsFrame = 2;
                    if (LegsFrame < 2)
                        LegsFrame = (sbyte)_walkingLegFrameCount;
                }
                Weapon[0]?.Rotation = Weapon[0].DefaultHeldRotation * NPC.spriteDirection;
                Weapon[1]?.Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;
            }
        }
        float swayTimer;
        float HeadFrameCounter;
        int FaceFrame;
        public readonly float[] NewArmRot = new float[2];
        protected void FindFrame()
        {
            if (++HeadFrameCounter >= 5)
            {
                HeadFrameCounter = 0;
                if (++HeadFrame >= 7)
                    HeadFrame = 0;

                if (FaceFrame == 0 && Main.rand.NextBool(40))
                    FaceFrame = 1;
                else
                    FaceFrame = 0;
            }

            if (NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    ArmsRotation[0] = 0;
                    ArmsRotation[1] = 0;

                    LegsFrame = 0;
                }
                else
                {
                    swayTimer += NPC.velocity.X * 1.5f;
                    if (LegsFrame < 2)
                        LegsFrame = 2;

                    if ((NPC.velocity.X <= -5 && NPC.spriteDirection == -1) || (NPC.velocity.X >= 5 && NPC.spriteDirection == 1))
                        BodyFrame = 0;
                    else if ((NPC.velocity.X <= -5 && NPC.spriteDirection == 1) || (NPC.velocity.X >= 5 && NPC.spriteDirection == -1))
                        BodyFrame = 2;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter >= 3 || NPC.frameCounter <= -3)
                    {
                        if ((NPC.frameCounter < 0 && NPC.spriteDirection == -1) || (NPC.frameCounter >= 0 && NPC.spriteDirection == 1))
                            LegsFrame++;
                        else
                            LegsFrame--;

                        NPC.frameCounter = 0;

                        ArmsRotation[0] = (float)(Math.Sin(swayTimer / 20) / 6);
                        ArmsRotation[1] = -(float)(Math.Sin(swayTimer / 20) / 6);

                        if (LegsFrame > _walkingLegFrameCount)
                            LegsFrame = 2;
                        if (LegsFrame < 2)
                            LegsFrame = (sbyte)_walkingLegFrameCount;

                        if (LegsFrame is 2 or 9)
                            SoundEngine.PlaySound(CustomSounds.MetalHit.WithPitchOffset(-0.5f).WithVolumeScale(0.3f), NPC.position);
                    }
                }
            }
            else
            {
                ArmsRotation[0] = 0;
                ArmsRotation[1] = 0;

                NPC.rotation = NPC.velocity.X * 0.01f;
                LegsFrame = 1;
                if (NPC.velocity.Y > 0)
                {
                    ArmsRotation[0] += -NPC.velocity.Y * 0.05f * NPC.spriteDirection;
                    ArmsRotation[1] += -NPC.velocity.Y * 0.05f * -NPC.spriteDirection;
                }
            }


            if (NewArmRot[0] != 0)
                ArmsRotation[0] = NewArmRot[0];
            if (NewArmRot[1] != 0)
                ArmsRotation[1] = NewArmRot[1];

            Weapon[1]?.Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;
            Weapon[0]?.Rotation = Weapon[0].DefaultHeldRotation * NPC.spriteDirection;
        }

        protected override void SetHeldOffset()
        {
            HeldOffset[0] = ArmsFrame[0] switch
            {
                1 => new(4, 0),
                2 => new(13, -8),
                _ => Vector2.Zero,
            };
            HeldOffset[1] = ArmsFrame[1] switch
            {
                1 => new(4, 0),
                2 => new(9, -8),
                _ => Vector2.Zero,
            };
        }
        protected override void SetHeldRotationOffset()
        {
            HeldRotationOffset[0] = ArmsFrame[0] switch
            {
                2 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
            HeldRotationOffset[1] = ArmsFrame[1] switch
            {
                2 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
        }
        protected override void SetTiltedBodyOffset()
        {
            _tiltedBodyOffset = BodyFrame switch
            {
                0 => 4,
                2 => -2,
                _ => 0,
            };
        }

        Asset<Texture2D> glow;
        Asset<Texture2D> purpleTex;
        float backArmGlow;
        float frontArmGlow;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            if (IsPurple)
            {
                purpleTex ??= Request<Texture2D>(Texture + "_Yami");
                texture = purpleTex;
                glow ??= Request<Texture2D>(Texture + "_Yami_Glow");
            }
            else
                glow ??= Request<Texture2D>(Texture + "_Glow");

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            int bobOffset = LegsFrame switch
            {
                1 or 2 or 3 or 4 or 9 or 10 or 11 => -2,
                _ => 0,
            };
            int bobOffset2 = LegsFrame switch
            {
                5 or 12 => -2,
                2 or 9 => 2,
                _ => 0,
            };

            int armorType = IsPurple ? 0 : ArmorType;

            SetTiltedBodyOffset();
            SetHeldRotationOffset();
            SetHeldOffset();
            SetBodyParams(new Vector2(2, 12 + bobOffset), new Rectangle(armorType * 68, BodyFrame * 30, 68, 30));
            SetHeadParams(new Vector2(0, -20 + bobOffset2), new Rectangle(0, (HeadFrame * 46) + 228, 68, 46));
            SetLegsParams(new Rectangle(216, LegsFrame * 38, 46, 38));
            SetArmsParams(
                new Vector2(13, -24 + bobOffset2), new Rectangle(armorType * 72, (ArmsFrame[0] * 46) + 90, 38, 46),
                new Vector2(-17, -24 + bobOffset2), new Rectangle((armorType * 72) + 38, (ArmsFrame[1] * 46) + 90, 34, 46));

            if (AfterimageOpacity > 0)
            {
                Color color = IsPurple ? Color.Purple.WithAlpha(0) : Color.Orange.WithAlpha(0);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, texture, screenPos, NPC.GetAlpha(color) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i], true);
                }
            }

            DrawDynamicNPC(spriteBatch, texture, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation, true);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, ShieldHitbox.TopLeft() - Main.screenPosition, ShieldHitbox, Color.Red * .5f);
            return false;
        }
        protected override void PostDrawHead(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            if (IsPurple)
            {
                purpleTex ??= Request<Texture2D>(Texture + "_Yami");
                texture = purpleTex;
            }

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            DrawDynamicNPCPart(HEAD, glow, spriteBatch, screenPos, NPC.ColorTintedAndOpacity(Color.White), pos, NPC.rotation, NPC.scale);

            int faceType = FaceType;
            Rectangle faceFrame = new((faceType * 22) + 68, (18 * FaceFrame) + 228, 22, 18);
            Vector2 faceOrigin = faceFrame.Size() / 2 + new Vector2(1 * NPC.spriteDirection, 3);

            spriteBatch.Draw(texture.Value, pos + HeadPos, faceFrame, Color.White, NPC.rotation + HeadRotation, faceOrigin, NPC.scale, effects, 0);
        }
        protected override void PostDrawBackArm(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (backArmGlow <= 0)
                return;
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            if (IsPurple)
            {
                purpleTex ??= Request<Texture2D>(Texture + "_Yami");
                texture = purpleTex;
            }

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;
            Color color = IsPurple ? Color.Purple.WithAlpha(0) : Color.Orange.WithAlpha(0);

            for (int i = 0; i < 4; i++)
                DrawDynamicNPCPart(ARM, texture, spriteBatch, screenPos, NPC.GetAlpha(color) * backArmGlow, pos + RedeHelper.Spread(4), NPC.rotation, NPC.scale, 0, ArmsFlipped[0]);
        }
        protected override void PostDrawFrontArm(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (frontArmGlow <= 0)
                return;
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            if (IsPurple)
            {
                purpleTex ??= Request<Texture2D>(Texture + "_Yami");
                texture = purpleTex;
            }

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;
            Color color = IsPurple ? Color.Purple.WithAlpha(0) : Color.Orange.WithAlpha(0);

            for (int i = 0; i < 4; i++)
                DrawDynamicNPCPart(ARM, texture, spriteBatch, screenPos, NPC.GetAlpha(color) * frontArmGlow, pos + RedeHelper.Spread(4), NPC.rotation, NPC.scale, 1, ArmsFlipped[1]);
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Food(ItemType<DevilCake>(), 150));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CustomCollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], false, 25);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.HollowfireDemon"))
            });
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!RedeBossDowned.GoldenGateway)
                return 0;
            float baseChance = SpawnCondition.Underworld.Chance;
            float multiplier = Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY + 1).TileType == TileType<ShinkiteBrickTile>() ? .03f : 0;

            if (multiplier < .03f && CrossMod.CrossMod.Calamity.Enabled && CrossMod.CrossMod.Calamity.TryFind("BrimstoneSlab", out ModTile brimstoneSlab))
            {
                multiplier = Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY).TileType == brimstoneSlab.Type ? .03f : 0;
            }

            float questMulti = RedeQuest.DemonHireable ? 100 : 1;

            return baseChance * multiplier * questMulti;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(FaceType);
            writer.Write(ArmorType);
            writer.Write(Hired);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            FaceType = reader.ReadInt16();
            ArmorType = reader.ReadInt16();
            Hired = reader.ReadBoolean();
        }
    }
}