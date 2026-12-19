using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Helpers;
using Redemption.Items.Armor.Vanity.Intruder;
using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.Bastion.Hollowfire;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Tiles.Tiles;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ModLoader.Utilities;
using Terraria.Utilities;
using static Redemption.NPCs.DHN.NPCWeaponManager;

namespace Redemption.NPCs.Bastion.Balvath
{
    public class Balvath_DHN : DynamicNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            SoulMove = 10,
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

        protected short HornType;
        protected short BeardType;
        protected short ClothType;
        protected bool OutsideArena;

        public int FrontWeaponType = -1;
        public int BackWeaponType = -1;

        public float[] oldRot = new float[6];
        public Vector2[] oldPos = new Vector2[6];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 7;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.DangerDetectRange[Type] = 500;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                Position = new Vector2(0, 34),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
            ElementID.NPCFire[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 74;
            NPC.damage = 160;
            NPC.defense = 140;
            NPC.lifeMax = 12500;
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.lavaImmune = true;
            Banner = NPC.type;
            BannerItem = ItemType<BalvathBanner>();
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            NPC.Redemption().visionRange = 1400;
            NPC.Redemption().EvEDamageScale = 6;

            HornType = ChooseHorn();
            BeardType = ChooseBeard();
            ClothType = ChooseClothing();

            SetFrameCounts(10, 0, 3, 3);
            SetOrigins(new(-3, 2), new(1, 13), new(-5, -12), new(-3, -19));
            ChooseWeapon();

            tailChain = new BalvathTailPhys();
            DialogueBoxStyle = DEMON;

            if (RedeQuest.DemonHireable || RedeQuest.BastionDefend)
            {
                NPC.friendly = true;
                NPC.dontTakeDamage = true;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        // Hiring
        public bool Hired;
        public override bool CheckActive() => !Hired;
        public override bool CanChat() => (RedeQuest.DemonHireable || (Hired && RedeQuest.nozaVar == 7)) && AIState != ActionState.Alert;
        public override string GetChat() => "...";
        public override bool NeedSaving() => Hired;
        public override void LoadData(TagCompound tag)
        {
            HornType = tag.GetShort("HornType");
            BeardType = tag.GetShort("BeardType");
            ClothType = tag.GetShort("ClothType");
            FrontWeaponType = tag.GetInt("FWeapon");
            BackWeaponType = tag.GetInt("BWeapon");
            Hired = tag.GetBool("Hired");
        }
        public override void SaveData(TagCompound tag)
        {
            tag["HornType"] = HornType;
            tag["BeardType"] = BeardType;
            tag["ClothType"] = ClothType;
            tag["FWeapon"] = FrontWeaponType;
            tag["BWeapon"] = BackWeaponType;
            tag["Hired"] = Hired;
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (Hired)
                modifiers.FinalDamage *= .5f;
        }
        //

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        private static IPhysChain tailChain;

        protected short ChooseHorn()
        {
            WeightedRandom<short> type = new(Main.rand);
            type.Add(0); // Spikey
            type.Add(1, .7); // Slick
            type.Add(2, .7); // Ram
            type.Add(3); // Devil
            type.Add(4, .5); // None

            if (OutsideArena)
                return type;

            type.Add(5, .6); // Sideguards w/ Rim
            type.Add(6); // Sideguards
            type.Add(7); // Sideguards w/ Horns
            type.Add(8, .6); // Sideguards w/ Ram Horns
            type.Add(9, .6); // Gladiator w/ Devil Horns
            type.Add(10, .4); // Gladiator w/ Slick Horns
            type.Add(11, .4); // Gladiator w/ Rim

            return type;
        }
        protected static short ChooseBeard()
        {
            WeightedRandom<short> type = new(Main.rand);
            type.Add(0); // 3 Spikes
            type.Add(1, .7); // Curved
            type.Add(2); // 2 Spikes
            type.Add(3, .5); // None

            return type;
        }
        protected static short ChooseClothing()
        {
            WeightedRandom<short> type = new(Main.rand);
            type.Add(0); // Banner
            type.Add(1); // Tunic
            type.Add(2); // Loose Tunic
            type.Add(3, .5); // None

            return type;
        }
        protected void ChooseWeapon()
        {
            if (Redemption.Instance.IsModLoading)
                return;

            if (FrontWeaponType >= 0 && BackWeaponType >= 0)
            {
                AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(-3, 23));
                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(-3, 23));
                return;
            }

            WeightedRandom<int> type = new(Main.rand);
            type.Add(WeaponType<BalvathSword_DNW>()); // Sword
            type.Add(WeaponType<BalvathClub_DNW>()); // Club
            type.Add(WeaponType<BalvathHatchet_DNW>()); // Hatchet
            type.Add(WeaponType<BalvathMace_DNW>()); // Mace
            type.Add(WeaponType<BalvathChainKnife_DNW>()); // Chain Knife
            type.Add(WeaponType<Empty_DNW>(), .05); // None

            type.Add(WeaponType<BalvathGreatsword_DNW>(), .2); // Greatsword
            type.Add(WeaponType<BalvathAxe_DNW>(), .2); // Axe
            type.Add(WeaponType<BalvathHammer_DNW>(), .2); // Hammer

            BackWeaponType = type;
            AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(-3, 23));

            type = new(Main.rand);
            type.Add(WeaponType<Empty_DNW>(), 5); // None

            if (Weapon[0] is BalvathGreatsword_DNW or BalvathAxe_DNW or BalvathHammer_DNW)
            {
                type.Add(WeaponType<BalvathSword_DNW>(), .05); // Sword
                type.Add(WeaponType<BalvathHatchet_DNW>(), .05); // Hatchet
                type.Add(WeaponType<BalvathMace_DNW>(), .03); // Mace
                type.Add(WeaponType<BalvathClub_DNW>(), .03); // Club
                type.Add(WeaponType<BalvathGreatsword_DNW>(), .01); // Greatsword
                type.Add(WeaponType<BalvathAxe_DNW>(), .01); // Axe

                FrontWeaponType = type;
                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(-3, 23));
                return;
            }

            type.Add(WeaponType<BalvathSword_DNW>(), Weapon[0] is BalvathSword_DNW ? 1 : .2); // Sword
            type.Add(WeaponType<BalvathClub_DNW>(), .2); // Club
            type.Add(WeaponType<BalvathHatchet_DNW>(), Weapon[0] is BalvathHatchet_DNW ? 1 : .2); // Hatchet
            type.Add(WeaponType<BalvathMace_DNW>(), .2); // Mace
            type.Add(WeaponType<BalvathChainKnife_DNW>(), Weapon[0] is BalvathChainKnife_DNW ? 10 : .1); // Chain Knife

            FrontWeaponType = type;
            AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(-3, 23));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < 5; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BalvathGore" + (i + 1)).Type, 1);
                    for (int i = 0; i < 4; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BalvathGore6").Type, 1);
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BalvathGore4").Type, 1);
                }
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);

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
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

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

                    if (MiscHelper.CheckCircularCollision(NPC.Center, NPCID.Sets.DangerDetectRange[Type], attacker.Hitbox))
                    {
                        NPC.LookAtEntity(attacker);
                        ChooseMoveForBackWeapon(attacker);
                        ChooseMoveForFrontWeapon(attacker);
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);

                    float dist = 0;
                    if (Weapon[0] != null)
                        dist = Weapon[0].AttackDistance;
                    NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0), 0.2f, 3f * GetMoveSpeed(), 16, 30, NPC.Center.Y > attacker.Center.Y, attacker);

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
        private void SightCheck(bool focused = false)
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
                }
                return;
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
                    return;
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
                return;
            }
        }
        public override bool PreUpdateMovesetEffects(DynamicNPCWeapon weapon, ref int timer)
        {
            int windUp = weapon.CurrentMove.attackWindUp;
            switch (weapon.CurrentMove)
            {
                case NormalSwing_DNM or DownUpSwing_DNM:
                    if (weapon.CurrentMove is DownUpSwing_DNM)
                    {
                        if (weapon.CurrentMove.State == 0)
                        {
                            if (timer >= windUp && timer < windUp + 15)
                            {
                                HeadFrame = 3;
                                BodyFrame = 0;
                            }
                        }
                        else
                        {
                            if (timer >= windUp && timer < windUp + 15)
                            {
                                HeadFrame = 2;
                                BodyFrame = 2;
                            }
                        }
                        break;
                    }

                    if (timer >= windUp && timer < windUp + 15)
                    {
                        HeadFrame = 3;
                        BodyFrame = 0;
                    }
                    break;
                case UpwardSwing_DNM:
                    if (timer >= windUp && timer < windUp + 15)
                    {
                        HeadFrame = 2;
                        BodyFrame = 2;
                    }
                    break;
            }
            return true;
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = tailChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = new Vector2(-3f * NPC.spriteDirection, 4f);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;

            if (NPC.IsABestiaryIconDummy)
            {
                if (Weapon[0] != null)
                {
                    ArmsRotation[0] = Weapon[0].DefaultHeldArmRotation * NPC.spriteDirection;
                    ArmsFrame[0] = Weapon[0].DefaultHeldArmFrame;
                }
                if (Weapon[1] != null)
                {
                    ArmsRotation[1] = Weapon[1].DefaultHeldArmRotation * NPC.spriteDirection;
                    ArmsFrame[1] = Weapon[1].DefaultHeldArmFrame;
                }
                BodyFrame = 1;
                NPC.frameCounter += NPC.velocity.X * 0.5f;

                if (NPC.frameCounter >= 3 || NPC.frameCounter <= -3)
                {
                    LegsFrame++;
                    NPC.frameCounter = 0;

                    //ArmsRotation[1] = -(float)(Math.Sin(swayTimer / 20) / 6);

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
        protected void FindFrame()
        {
            HeadFrame = 0;
            BodyFrame = 1;

            if (Weapon[0] != null)
            {
                ArmsRotation[0] = Weapon[0].DefaultHeldArmRotation * NPC.spriteDirection;
                ArmsFrame[0] = Weapon[0].DefaultHeldArmFrame;
            }
            if (Weapon[1] != null)
            {
                ArmsRotation[1] = Weapon[1].DefaultHeldArmRotation * NPC.spriteDirection;
                ArmsFrame[1] = Weapon[1].DefaultHeldArmFrame;
            }
            else
                ArmsRotation[1] = 0;

            if (NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    LegsFrame = 0;
                }
                else
                {
                    swayTimer += NPC.velocity.X * 1.5f;
                    if (LegsFrame < 2)
                        LegsFrame = 2;

                    if ((NPC.velocity.X <= 3 && NPC.spriteDirection == -1) || (NPC.velocity.X >= 3 && NPC.spriteDirection == 1))
                        BodyFrame = 0;
                    else
                        BodyFrame = 2;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    BodyRotation = NPC.velocity.X * 0.1f;
                    if (NPC.frameCounter >= 3 || NPC.frameCounter <= -3)
                    {
                        if ((NPC.frameCounter < 0 && NPC.spriteDirection == -1) || (NPC.frameCounter >= 0 && NPC.spriteDirection == 1))
                            LegsFrame++;
                        else
                            LegsFrame--;

                        NPC.frameCounter = 0;

                        //ArmsRotation[1] = -(float)(Math.Sin(swayTimer / 20) / 6);

                        if (LegsFrame > _walkingLegFrameCount)
                            LegsFrame = 2;
                        if (LegsFrame < 2)
                            LegsFrame = (sbyte)_walkingLegFrameCount;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                LegsFrame = 1;
                if (NPC.velocity.Y <= 0)
                {
                    ArmsFrame[1] = 2;
                }
                else
                {
                    ArmsRotation[1] += -NPC.velocity.Y * 0.05f * -NPC.spriteDirection;
                }
            }

            HeadRotation = 0;

            Weapon[1]?.Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;
            Weapon[0]?.Rotation = Weapon[0].DefaultHeldRotation * NPC.spriteDirection;
        }

        protected override void SetHeldOffset()
        {
            HeldOffset[0] = ArmsFrame[0] switch
            {
                1 => new(6, -2),
                2 => new(18, -16),
                _ => Vector2.Zero,
            };
            HeldOffset[1] = ArmsFrame[1] switch
            {
                1 => new(6, -2),
                2 => new(18, -16),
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
                0 => 2,
                2 => -2,
                _ => 0,
            };
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            int bobOffset = LegsFrame switch
            {
                1 or 3 or 4 or 8 or 9 => -2,
                _ => 0,
            };
            int bobOffset2 = LegsFrame switch
            {
                5 or 10 => -2,
                3 or 8 => 2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldRotationOffset();
            SetHeldOffset();
            SetBodyParams(new Vector2(4, 5 + bobOffset), new Rectangle(0, (BodyFrame * 42) + 112, 42, 42));
            SetHeadParams(new Vector2(-4, -28 + bobOffset2), new Rectangle(0, HeadFrame * 28, 42, 28));
            SetLegsParams(new Rectangle(68, LegsFrame * 40, 42, 40));
            SetArmsParams(
                new Vector2(4, -16 + bobOffset2), new Rectangle(0, (ArmsFrame[0] * 40) + 238, 34, 40),
                new Vector2(-16, -16 + bobOffset2), new Rectangle(34, (ArmsFrame[1] * 40) + 238, 34, 40));

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, screenPos, NPC.GetAlpha(drawColor) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i]);
                }
            }

            DrawDynamicNPC(spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, ShieldHitbox.TopLeft() - Main.screenPosition, ShieldHitbox, Color.Red * .5f);
            return false;
        }
        Asset<Texture2D> helm;
        protected override void PostDrawHead(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (BeardType <= 2)
            {
                int beardType = BeardType;
                if (HeadFrame == 3)
                    beardType += 3;
                Rectangle beardFrame = new(40, (beardType * 20) + 358, 26, 20);
                Vector2 beardOrigin = beardFrame.Size() / 2 + new Vector2(-9 * NPC.spriteDirection, -8);

                spriteBatch.Draw(texture.Value, pos + HeadPos, beardFrame, drawColor, NPC.rotation + HeadRotation, beardOrigin, NPC.scale, effects, 0);
            }
            if (HornType <= 3)
            {
                Rectangle hornFrame = new(0, (HornType * 34) + 358, 40, 34);
                Vector2 hornOrigin = hornFrame.Size() / 2 + new Vector2(0, 11);
                spriteBatch.Draw(texture.Value, pos + HeadPos, hornFrame, drawColor, NPC.rotation + HeadRotation, hornOrigin, NPC.scale, effects, 0);
            }
            else if (HornType != 4)
            {
                helm ??= Request<Texture2D>(Texture + "_Helms");
                Rectangle hornFrame = helm.Frame(1, 7, 0, HornType - 5);
                Vector2 hornOrigin = hornFrame.Size() / 2 + new Vector2(4 * NPC.spriteDirection, 10);
                spriteBatch.Draw(helm.Value, pos + HeadPos, hornFrame, drawColor, NPC.rotation + HeadRotation, hornOrigin, NPC.scale, effects, 0);
            }
        }
        Asset<Texture2D> cloth;
        protected override void PostDrawBody(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (ClothType > 2)
                return;

            cloth ??= Request<Texture2D>(Texture + "_Clothing");
            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle clothFrame = cloth.Frame(3, 3, ClothType, BodyFrame);
            Vector2 clothOrigin = clothFrame.Size() / 2 + new Vector2(1 * NPC.spriteDirection, 13);

            spriteBatch.Draw(cloth.Value, pos + BodyPos, clothFrame, drawColor, NPC.rotation + BodyRotation, clothOrigin, NPC.scale, effects, 0);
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

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Balvath"))
            });
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!RedeBossDowned.GoldenGateway)
                return 0;
            float baseChance = SpawnCondition.Underworld.Chance;
            float multiplier = Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY + 1).TileType == TileType<ShinkiteBrickTile>() ? .02f : 0;

            if (multiplier < .02f && CrossMod.CrossMod.Calamity.Enabled && CrossMod.CrossMod.Calamity.TryFind("BrimstoneSlab", out ModTile brimstoneSlab))
            {
                multiplier = Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY).TileType == brimstoneSlab.Type ? .02f : 0;
            }

            float questMulti = RedeQuest.DemonHireable ? 180 : 1;

            return baseChance * multiplier * questMulti;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(HornType);
            writer.Write(BeardType);
            writer.Write(ClothType);
            writer.Write(Hired);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            HornType = reader.ReadInt16();
            BeardType = reader.ReadInt16();
            ClothType = reader.ReadInt16();
            Hired = reader.ReadBoolean();
        }
    }
    internal class BalvathTailPhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Bastion/Balvath/Balvath_Tail").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 4;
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

        public Vector2 AnchorOffset => new(-10, -12);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                1 => new Vector2(-4, 0),
                2 => new Vector2(-6, 0),
                3 => new Vector2(-8, 0),
                _ => new Vector2(-2, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                1 => 12,
                _ => 14,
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
    public sealed class DefendBastionButton : ChatButton
    {
        public override double Priority => 50.0;
        public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.BeginDefense").Value;
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player) => (npc.type == NPCType<Balvath_DHN>() || npc.type == NPCType<ElderBalvath_DHN>() || npc.type == NPCType<HollowfireDemon>() || npc.type == NPCType<WarImp>() || npc.type == NPCType<CinderWitness>()) && RedeQuest.nozaVar == 7;
        public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;

        public override void OnClick(NPC npc, Player player)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            if (RedeQuest.nozaVar < 8)
                RedeQuest.nozaVar = 8;
            if (RedeQuest.balvathGatekeeperVar < 6)
                RedeQuest.balvathGatekeeperVar = 7;

            if (RedeQuest.nozaVar < 8 || RedeQuest.balvathGatekeeperVar < 7)
                RedeQuest.SyncData();

            Main.CloseNPCChatOrSign();
            npc.ai[0] = 1;
            npc.netUpdate = true;
        }
    }
    public class HireDemonButton : ChatButton
    {
        public const int HIRED_CAP = 5;
        public const int HIRED_PAID_CAP = 8;
        public static int CountHiredDemons
        {
            get
            {
                int count = 0;
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.type != NPCType<Balvath_DHN>() && npc.type != NPCType<ElderBalvath_DHN>() && npc.type != NPCType<HollowfireDemon>() && npc.type != NPCType<WarImp>() && npc.type != NPCType<CinderWitness>())
                        continue;

                    if (npc.ai[0] == 20)
                        count++;
                }
                return count;
            }
        }

        public override double Priority => 5.0;
        public override string Text(NPC npc, Player player)
        {
            if (npc.ai[0] == 20)
                return Mod.GetLocalization("DialogueBox.Hired").Value;
            if (CountHiredDemons >= HIRED_CAP)
            {
                int cap = HIRED_CAP;
                if (CountHiredDemons > HIRED_CAP)
                    cap = HIRED_PAID_CAP;
                return Mod.GetLocalization("DialogueBox.HireExtra").Value + Mod.GetLocalization("DialogueBox.Count").WithFormatArgs(CountHiredDemons, cap).Value;
            }
            return Mod.GetLocalization("DialogueBox.Hire").Value + Mod.GetLocalization("DialogueBox.Count").WithFormatArgs(CountHiredDemons, HIRED_CAP).Value;
        }
        public override string Description(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.HireDemonDesc").Value;
        public override bool IsActive(NPC npc, Player player) => (npc.type == NPCType<Balvath_DHN>() || npc.type == NPCType<ElderBalvath_DHN>() || npc.type == NPCType<HollowfireDemon>() || npc.type == NPCType<WarImp>() || npc.type == NPCType<CinderWitness>()) && RedeQuest.DemonHireable;
        public override Color? OverrideColor(NPC npc, Player player)
        {
            if (CountHiredDemons >= HIRED_PAID_CAP || npc.ai[0] == 20)
                return Color.Gray;
            if (CountHiredDemons >= HIRED_CAP)
            {
                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new Color((byte)(221f * mouseTextColorFactor), (byte)(57f * mouseTextColorFactor), (byte)(65f * mouseTextColorFactor), Main.mouseTextColor);
            }
            return RedeColor.QuestMarkerColour;
        }
        public override void OnClick(NPC npc, Player player)
        {
            if (CountHiredDemons >= HIRED_PAID_CAP || npc.ai[0] == 20)
                return;

            if (CountHiredDemons >= HIRED_CAP && !player.BuyItem(300, RedeCurrency.RuneChipCurrency))
                return;

            SoundEngine.PlaySound(SoundID.Chat);
            SoundEngine.PlaySound(SoundID.Research);

            if (npc.type == NPCType<Balvath_DHN>())
                Main.npcChatText = Mod.GetLocalization("Dialogue.Balvath.Hired0").Value;
            else if (npc.type == NPCType<ElderBalvath_DHN>())
                Main.npcChatText = Mod.GetLocalization("Dialogue.Balvath.Hired0").Value;
            else if (npc.type == NPCType<HollowfireDemon>())
            {
                Main.npcChatText = Main.rand.Next(4) switch
                {
                    1 => Mod.GetLocalization("Dialogue.HollowfireDemon.Hired1").Value,
                    2 => Mod.GetLocalization("Dialogue.HollowfireDemon.Hired2").Value,
                    3 => Mod.GetLocalization("Dialogue.HollowfireDemon.Hired3").Value,
                    _ => Mod.GetLocalization("Dialogue.HollowfireDemon.Hired0").Value,
                };
            }
            else if (npc.type == NPCType<WarImp>())
                Main.npcChatText = Mod.GetLocalization("Dialogue.WarImp.Hired0").Value;

            npc.ai[0] = 20;

            if (npc.ModNPC == null)
            {
                npc.netUpdate = true;
                return;
            }

            switch (npc.ModNPC)
            {
                case Balvath_DHN balvath:
                    balvath.Hired = true;
                    break;
                case ElderBalvath_DHN elderBalvath:
                    elderBalvath.Hired = true;
                    break;
                case HollowfireDemon hollowfire:
                    hollowfire.Hired = true;
                    break;
                case WarImp warImp:
                    warImp.Hired = true;
                    break;
                case CinderWitness cinderWitness:
                    cinderWitness.Hired = true;
                    break;
            }
            npc.netUpdate = true;
        }
    }
}