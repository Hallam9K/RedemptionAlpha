using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Donator.Sneaklone;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.HM.Ranged;
using Redemption.Projectiles.Hostile;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Lab
{
    public class BloatedScientist : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            Puke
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
            Main.npcFrameCount[NPC.type] = 22;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Infected);

            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCPoison[Type] = true;

            SpiritHelper.AddUndead(Type);
        }
        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 48;
            NPC.friendly = false;
            NPC.damage = 85;
            NPC.defense = 34;
            NPC.lifeMax = 1800;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.aiStyle = -1;
            NPC.value = 0f;
            NPC.knockBackResist = 0.01f;
            SpawnModBiomes = new int[1] { GetInstance<LabBiome>().Type };
            Banner = NPC.type;
            BannerItem = ItemType<BloatedScientistBanner>();
            NPC.Redemption().visionRange = 300;
        }
        private int runCooldown;
        public override void OnSpawn(IEntitySource source)
        {
            TimerRand = Main.rand.Next(80, 280);
        }

        public override bool SpecialNPCTargets(NPC target) => AIState is ActionState.Puke;

        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            if (player.InModBiome<LabBiome>())
                NPC.DiscourageDespawn(60);

            Entity attacker = Attacker();

            if (AIState is not ActionState.Puke)
                NPC.LookByVelocity();

            if (Main.rand.NextBool(4000) && !Main.dedServ)
                SoundEngine.PlaySound(new SoundStyle("Terraria/Sounds/Zombie_" + (Main.rand.NextBool() ? 1 : 3)), NPC.position);

            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    AITimer++;
                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(15);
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
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 0.7f, 6, 6, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 380))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }

                    if (!NPC.Sight(attacker, NPC.GetVisionRange() + 300, false, true, blind: true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    if (NPC.velocity.Y == 0 && Main.rand.NextBool(100) && NPC.DistanceSQ(attacker.Center) < 180 * 180)
                    {
                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        NPC.frameCounter = 0;
                        NPC.velocity.Y = 0;
                        NPC.velocity.X = 2 * NPC.spriteDirection;
                        AIState = ActionState.Puke;
                        NPC.netUpdate = true;
                    }
                    angle = 0;
                    NPC.DamageAttackers(0, 5);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.15f, 1.4f * GetMoveSpeed(), 6, 6, NPC.Center.Y > attacker.Center.Y, attacker, false);

                    break;
                case ActionState.Puke:
                    if (NPC.ThreatenedCheck(ref runCooldown, 380))
                    {
                        angle = 0;
                        runCooldown = 0;
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;
                    break;
            }
            CustomFrames(58);
        }
        private void CustomFrames(int frameHeight)
        {
            if (AIState is ActionState.Puke)
            {
                NPC.rotation = 0;
                if (NPC.frame.Y < 10 * frameHeight)
                    NPC.frame.Y = 10 * frameHeight;

                if (NPC.frameCounter++ >= 7)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y == 16 * frameHeight && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.VomitAttack, NPC.position);

                    if (NPC.frame.Y > 21 * frameHeight)
                    {
                        NPC.frame.Y = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                }
                if (NPC.frame.Y >= 16 * frameHeight && NPC.frame.Y <= 19 * frameHeight && NPC.frameCounter % 3 == 0)
                {
                    Shoot(NPC.Center + RedeHelper.PolarVector(10, -MathHelper.PiOver2 + (angle * NPC.spriteDirection)), ProjectileType<OozeBall_Proj>(), NPC.damage, RedeHelper.PolarVector(11, -MathHelper.PiOver2 + (angle * NPC.spriteDirection)));
                    angle += 0.12f;
                }
                return;
            }
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        float angle;
        public override void FindFrame(int frameHeight)
        {
            if (AIState is ActionState.Puke)
                return;
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    if (NPC.frameCounter++ >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 3 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                }
                else
                {
                    if (NPC.frame.Y < 4 * frameHeight)
                        NPC.frame.Y = 4 * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 3 or <= -3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 9 * frameHeight)
                            NPC.frame.Y = 4 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 4 * frameHeight;
            }
        }

        public int GetNearestNPC(bool grr = false)
        {
            float nearestNPCDist = -1;
            int nearestNPC = -1;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || target.whoAmI == NPC.whoAmI || target.dontTakeDamage || target.type == NPCID.OldMan || target.type == NPCID.TargetDummy)
                    continue;

                if (grr)
                {
                    if (target.lifeMax <= 5 || target.boss)
                        continue;
                }
                else
                {
                    if (target.lifeMax <= 5 || (!target.friendly && !NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[target.type]))
                        continue;
                }

                if (nearestNPCDist != -1 && !(target.Distance(NPC.Center) < nearestNPCDist))
                    continue;

                nearestNPCDist = target.Distance(NPC.Center);
                nearestNPC = target.whoAmI;
            }

            return nearestNPC;
        }
        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            int gotNPC = GetNearestNPC(true);
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), false, true, blind: true))
            {
                SoundEngine.PlaySound(SoundID.Zombie2, NPC.position);
                NPC.target = gotPlayer;
                moveTo = NPC.FindGround(15);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
            if (Main.rand.NextBool(600) && gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, true, blind: true))
            {
                SoundEngine.PlaySound(SoundID.Zombie3, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(15);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
            gotNPC = GetNearestNPC();
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, true, blind: true))
            {
                SoundEngine.PlaySound(SoundID.Zombie3, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(15);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }

        public override bool CanHitNPC(NPC target) => AIState == ActionState.Alert;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState == ActionState.Alert;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemType<XenomiteShard>(), 4, 8, 16));
            npcLoot.Add(ItemDropRule.Common(ItemType<EnergyCell>(), 20));
            npcLoot.Add(ItemDropRule.Food(ItemType<StarliteDonut>(), 150));
            npcLoot.Add(ItemDropRule.OneFromOptions(50, ItemType<SneakloneHelmet1>(), ItemType<SneakloneHelmet2>(), ItemType<SneakloneSuit>(), ItemType<SneakloneLegs>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<LegoPistol>(), 200));
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Main.rand.NextBool(2) || Main.expertMode)
                target.AddBuff(BuffType<GreenRashesDebuff>(), Main.rand.Next(800, 3000));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 30; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GreenBlood, Scale: 1.2f);
                    Main.dust[dustIndex].velocity *= 2f;
                }
                for (int i = 0; i < 2; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BlisterScientistGore" + (i + 1)).Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/SludgeScientistGore1").Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.GreenBlood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                SoundEngine.PlaySound(SoundID.Zombie2, NPC.position);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.BloatedScientist"))
            });
        }
    }
}