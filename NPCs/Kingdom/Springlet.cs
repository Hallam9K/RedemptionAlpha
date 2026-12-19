using MonoMod.Core.Platforms;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Items.Critters;
using Redemption.Items.Materials.PostML;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class Springlet : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander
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
            Main.npcFrameCount[Type] = 8;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 16;
            NPC.height = 16;
            NPC.defense = 0;
            NPC.lifeMax = 5;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 0;
            NPC.knockBackResist = 0.5f;
            NPC.npcSlots = 0.1f;
            NPC.catchItem = (short)ItemType<SpringletItem>();
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Springlet"))
            });
        }

        public override void AI()
        {
            NPC.TargetClosest();
            NPC.LookByVelocity();
            NPC npcTarget = null;

            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.5f;

                    AITimer++;

                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(20);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                    }

                    if (RedeHelper.ClosestNPC(ref npcTarget, 300, NPC.Center) && npcTarget.damage > 0)
                    {
                        moveTo = NPC.FindGround(10);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                    }
                    break;

                case ActionState.Wander:
                    AITimer++;

                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (RedeHelper.ClosestNPC(ref npcTarget, 300, NPC.Center) && npcTarget.damage > 0)
                    {
                        if (NPC.velocity.Y == 0)
                        {
                            float maxHeight = 6;
                            if (Main.rand.NextBool(8))
                                maxHeight = 12;
                            NPC.velocity.Y -= Main.rand.NextFloat(1, maxHeight);
                            if (npcTarget.Center.X < NPC.Center.X)
                                NPC.velocity.X += Main.rand.NextFloat(2, 5);
                            else
                                NPC.velocity.X -= Main.rand.NextFloat(2, 5);

                            NPC.velocity.X *= 1.1f;

                            NPC.ai[3] = NPC.velocity.X;
                            NPC.netUpdate = true;
                        }
                        else
                        {
                            if (NPC.collideX)
                            {
                                NPC.velocity.X *= -0.7f;
                                NPC.ai[3] = NPC.velocity.X;
                                NPC.netUpdate = true;
                            }

                            if (NPC.ai[3] < 0)
                                NPC.velocity.X = MathHelper.Min(NPC.velocity.X, NPC.ai[3]);
                            else
                                NPC.velocity.X = MathHelper.Max(NPC.velocity.X, NPC.ai[3]);
                        }
                        return;
                    }

                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Idle;
                    }

                    if (NPC.velocity.Y == 0)
                    {
                        float maxHeight = 6;
                        if (Main.rand.NextBool(8))
                            maxHeight = 12;
                        NPC.velocity.Y -= Main.rand.NextFloat(1, maxHeight);
                        if (moveTo.X * 16 > NPC.Center.X)
                            NPC.velocity.X += Main.rand.NextFloat(2, 5);
                        else
                            NPC.velocity.X -= Main.rand.NextFloat(2, 5);

                        NPC.velocity.X *= 1.1f;

                        NPC.ai[3] = NPC.velocity.X;
                        NPC.netUpdate = true;
                    }
                    else
                    {
                        if (NPC.collideX)
                        {
                            NPC.velocity.X *= -0.7f;
                            NPC.ai[3] = NPC.velocity.X;
                            NPC.netUpdate = true;
                        }

                        if (NPC.ai[3] < 0)
                            NPC.velocity.X = MathHelper.Min(NPC.velocity.X, NPC.ai[3]);
                        else
                            NPC.velocity.X = MathHelper.Max(NPC.velocity.X, NPC.ai[3]);
                    }
                    break;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 7 * frameHeight)
                        NPC.frame.Y = 4 * frameHeight;
                }
                return;
            }
            if (NPC.velocity.X == 0)
            {
                if (NPC.frame.Y > 3 * frameHeight)
                    NPC.frame.Y = 0;

                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 3 * frameHeight)
                        NPC.frame.Y = 0;
                }
            }
            else
            {
                if (NPC.velocity.Y < 0)
                {
                    NPC.frameCounter = 5;
                    NPC.frame.Y = 4 * frameHeight;
                    return;
                }
                if (NPC.frame.Y < 4 * frameHeight)
                    NPC.frame.Y = 4 * frameHeight;

                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 7 * frameHeight)
                        NPC.frame.Y = 7 * frameHeight;
                }
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/SpringletGore1").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/SpringletGore2").Type, 1);
            }
        }
    }
}