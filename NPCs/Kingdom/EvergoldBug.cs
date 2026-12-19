using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Items.Critters;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class EvergoldBug : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            FlyBegin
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
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.ShimmerTransformToNPC[NPC.type] = NPCID.Shimmerfly;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1f };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 20;
            NPC.height = 12;
            NPC.defense = 500;
            NPC.lifeMax = 5;
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath47;
            NPC.value = 0;
            NPC.knockBackResist = 0.4f;
            NPC.aiStyle = -1;
            NPC.npcSlots = 0.2f;
            NPC.lavaImmune = true;
            NPC.catchItem = (short)ItemType<EvergoldBugItem>();
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            NPC.Redemption().visionRange = 200;
        }
        bool flyingState;
        public NPC npcTarget;
        public override void AI()
        {
            NPC.TargetClosest();
            NPC.LookByVelocity();

            if (flyingState)
            {
                NPC.noGravity = true;
                NPC.aiStyle = NPCAIStyleID.Dragonfly;
                AIType = NPCID.GoldDragonfly;
                NPC.catchItem = (short)ItemType<EvergoldBugItem>();
            }
            else
            {
                switch (AIState)
                {
                    case ActionState.Idle:
                        SightCheck();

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

                        NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.2f, 1.5f, 6, 6, false);
                        break;
                }
            }
            NPC.GravityMultiplier *= .2f;
        }
        public void SightCheck()
        {
            if (flyingState)
                return;
            int gotPlayer = NPC.FindClosestPlayer();
            int gotNPC = RedeHelper.GetNearestNPC(NPC.Center);
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), true, true) && !Main.player[gotPlayer].RedemptionPlayerBuff().devilScented)
            {
                AITimer = 0;
                TimerRand = 0;
                flyingState = true;
                NPC.velocity.Y -= 3;
                NPC.netUpdate = true;
            }
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), true, true))
            {
                AITimer = 0;
                TimerRand = 0;
                flyingState = true;
                NPC.velocity.Y -= 3;
                NPC.netUpdate = true;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (flyingState)
            {
                if (NPC.frame.Y < 3 * frameHeight)
                    NPC.frame.Y = 3 * frameHeight;

                if (++NPC.frameCounter >= 4)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 5 * frameHeight)
                        NPC.frame.Y = 3 * frameHeight;
                }
            }
            else
            {
                if (NPC.velocity.Y != 0)
                {
                    if (NPC.frame.Y < 3 * frameHeight)
                        NPC.frame.Y = 3 * frameHeight;

                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 5 * frameHeight)
                            NPC.frame.Y = 3 * frameHeight;
                    }
                    return;
                }
                if (NPC.frame.Y > 2 * frameHeight)
                    NPC.frame.Y = 2 * frameHeight;

                if (NPC.velocity.X == 0)
                    NPC.frame.Y = 0;
                else
                {
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 2 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                }
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.EvergoldBug"))
            });
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/EvergoldBugGore").Type, 1);

                for (int i = 0; i < 10; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GoldCoin, Scale: 2f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.GoldCoin, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (!flyingState)
            {
                AITimer = 0;
                TimerRand = 0;
                flyingState = true;
                NPC.velocity.Y -= 3;
                NPC.netUpdate = true;
            }
        }
    }
}