using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Particles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Soulless
{
    public class Shadebug : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            Hop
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
            // DisplayName.SetDefault("Shadebug");
            Main.npcFrameCount[NPC.type] = 9;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BlackenedHeartDebuff>()] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;

            ThoriumHelper.AddInsectRepellentNPCID(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 22;
            NPC.height = 14;
            NPC.damage = 60;
            NPC.defense = 30;
            NPC.lifeMax = 450;
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath32;
            NPC.value = 0f;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            NPC.Redemption().visionRange = 140;
        }
        private int runCooldown;
        private int hopCooldown;
        public override void OnSpawn(IEntitySource source)
        {
            TimerRand = Main.rand.Next(80, 180);
        }
        public override void AI()
        {
            Entity attacker = Attacker();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            if (SoullessArea.soullessInts[1] is 6 && player.Hitbox.Intersects(SoullessArea.stalkerZone2))
                NPC.ai[0] = 10;
            if (NPC.ai[0] is 10)
            {
                NPC.alpha += 5;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }
            NPC.LookByVelocity();

            if (hopCooldown > 0)
                hopCooldown--;

            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.5f;

                    AITimer++;
                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(15);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                    }
                    SightCheck();
                    break;
                case ActionState.Wander:
                    SightCheck();

                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Idle;
                    }

                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.2f, 1.4f, 6, 6, false);
                    break;

                case ActionState.Alert:
                    HopCheck();
                    if (Main.rand.NextBool(50))
                        SightCheck();

                    if (NPC.ThreatenedCheck(ref runCooldown))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }

                    if (!NPC.Sight(attacker, NPC.GetVisionRange() + 60, false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPCHelper.HorizontallyMove(NPC, new Vector2(attacker.Center.X < NPC.Center.X ? NPC.Center.X + 100 : NPC.Center.X - 100, NPC.Center.Y), 0.2f, 3f, 8, 8, NPC.Center.Y > attacker.Center.Y);
                    break;
                case ActionState.Hop:
                    NPC.DamageAttackers(0, 1);
                    if (BaseAI.HitTileOnSide(NPC, 3))
                    {
                        moveTo = NPC.FindGround(15);
                        hopCooldown = 60;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                    }
                    break;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                    NPC.frame.Y = 0;
                else
                {
                    if (NPC.frame.Y < 1 * frameHeight)
                        NPC.frame.Y = 1 * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.75f;
                    if (NPC.frameCounter is >= 5 or <= -5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 8 * frameHeight)
                            NPC.frame.Y = 1 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.1f;
                NPC.frame.Y = 1 * frameHeight;
            }
        }
        public void HopCheck()
        {
            Player player = Main.player[NPC.GetNearestAlivePlayer()];
            if (hopCooldown == 0 && player.active && !player.dead && NPC.Sight(player, 60, false, true) &&
                BaseAI.HitTileOnSide(NPC, 3))
            {
                NPC.velocity.X += player.Center.X < NPC.Center.X ? -7f : 7f;
                NPC.velocity.Y = Main.rand.NextFloat(-3f, -6f);
                AIState = ActionState.Hop;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || target.whoAmI == NPC.whoAmI)
                    continue;

                if (hopCooldown == 0 && Main.rand.NextBool(60) && NPC.Sight(target, 60, false, true) &&
                    BaseAI.HitTileOnSide(NPC, 3))
                {
                    NPC.velocity.X += target.Center.X < NPC.Center.X ? -5f : 5f;
                    NPC.velocity.Y = Main.rand.NextFloat(-2f, -5f);
                    AIState = ActionState.Hop;
                }
            }
        }
        public int GetNearestNPC()
        {
            float nearestNPCDist = -1;
            int nearestNPC = -1;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || target.whoAmI == NPC.whoAmI || target.dontTakeDamage || target.type == NPCID.OldMan)
                    continue;

                if (target.lifeMax <= 5)
                    continue;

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
            int gotNPC = GetNearestNPC();
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), true, true))
            {
                NPC.target = gotPlayer;
                AITimer = 0;
                if (AIState != ActionState.Alert)
                    AIState = ActionState.Alert;
            }
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), true, true))
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                AITimer = 0;
                if (AIState != ActionState.Alert)
                    AIState = ActionState.Alert;
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Shadebug"))
            });
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (AIState is not ActionState.Alert)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 2; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 0.5f, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 8; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 2);
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState == ActionState.Hop;
        public override bool CanHitNPC(NPC target) => target.whoAmI != NPC.whoAmI && AIState == ActionState.Hop;
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffType<BlackenedHeartDebuff>(), 10);
        public override void OnHitNPC(NPC target, NPC.HitInfo hit) => target.AddBuff(BuffType<BlackenedHeartDebuff>(), 10);
    }
}