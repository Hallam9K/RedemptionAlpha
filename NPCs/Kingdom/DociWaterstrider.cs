using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class DociWaterstrider : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            Dive
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float VisualType => ref NPC.ai[3];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 19;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1f
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 38;
            NPC.height = 14;
            NPC.lifeMax = 5;
            NPC.defense = 0;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 0;
            NPC.aiStyle = -1;
            NPC.Redemption().visionRange = 180;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        private int runCooldown;
        private bool waterWalking;
        private int waterWalkingCD;
        public override void OnSpawn(IEntitySource source)
        {
            if (Main.rand.NextBool(4))
                VisualType = 1;
        }
        public override void AI()
        {
            NPC.LookByVelocity();
            if (waterWalkingCD-- <= 0)
                waterWalking = false;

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
                        TimerRand = Main.rand.Next(120, 261);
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
                        TimerRand = Main.rand.Next(240, 361);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }

                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.2f, 1, 6, 6, false);
                    break;

                case ActionState.Alert:
                    if (Main.rand.NextBool(50))
                        SightCheck();

                    if (NPC.ThreatenedCheck(ref runCooldown, 180))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (!NPC.Sight(Attacker(), NPC.GetVisionRange() + 100, false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPCHelper.HorizontallyMove(NPC, NPCHelper.RunAwayVector(NPC, Attacker()), 0.3f, 9f, 18, 14, NPC.Center.Y > Attacker().Center.Y);

                    if (Math.Abs(NPC.velocity.X) > 3 && Collision.WetCollision(NPC.BottomLeft, NPC.width, 4) && !Collision.WetCollision(NPC.position, NPC.width, NPC.height - 4))
                    {
                        waterWalking = true;
                        waterWalkingCD = 3;
                        NPC.position.Y -= 1;
                        NPC.velocity.Y = 0;
                        if (runCooldown > 60)
                        {
                            NPC.velocity.X += 3 * NPC.spriteDirection;
                            NPC.velocity.Y += 6;
                            AIState = ActionState.Dive;
                            AITimer = 0;
                        }
                    }
                    break;

                case ActionState.Dive:
                    NPC.waterMovementSpeed = 1;
                    NPC.velocity *= 0.98f;
                    if (AITimer++ >= 60 || NPC.velocity.Length() < 2)
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }
                    break;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (Main.netMode != NetmodeID.Server)
                NPC.frame.Width = TextureAssets.Npc[NPC.type].Width() / 2;
            NPC.frame.X = (int)VisualType * NPC.frame.Width;

            switch (AIState)
            {
                default:
                    if (NPC.frame.Y > 5 * frameHeight)
                    {
                        if (NPC.frame.Y < 16 * frameHeight)
                            NPC.frame.Y = 16 * frameHeight;

                        if (NPC.frameCounter++ >= 5)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y += frameHeight;
                            if (NPC.frame.Y > 18 * frameHeight)
                                NPC.frame.Y = 0 * frameHeight;
                        }
                        break;
                    }
                    if (NPC.collideY || NPC.velocity.Y == 0)
                    {
                        NPC.rotation = 0;
                        if (NPC.velocity.X == 0)
                        {
                            NPC.frame.Y = 0;
                        }
                        else
                        {
                            if (NPC.frame.Y < 2 * frameHeight)
                                NPC.frame.Y = 2 * frameHeight;

                            if (NPC.frameCounter++ >= 5)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;
                                if (NPC.frame.Y > 5 * frameHeight)
                                    NPC.frame.Y = 2 * frameHeight;
                            }
                        }
                    }
                    else
                    {
                        NPC.rotation = NPC.velocity.X * 0.05f;
                        NPC.frame.Y = frameHeight;
                    }
                    break;

                case ActionState.Alert:
                    if (NPC.collideY || NPC.velocity.Y == 0 || waterWalking)
                    {
                        NPC.rotation = 0;
                        if (NPC.velocity.X == 0)
                        {
                            NPC.frame.Y = 14;
                        }
                        else
                        {
                            if (NPC.frame.Y < 8 * frameHeight)
                                NPC.frame.Y = 8 * frameHeight;

                            NPC.frameCounter += NPC.velocity.X * 0.5f;
                            if (NPC.frameCounter is >= 10 or <= -10)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;
                                if (NPC.frame.Y > 13 * frameHeight)
                                    NPC.frame.Y = 8 * frameHeight;
                            }
                        }
                    }
                    else
                    {
                        NPC.rotation = NPC.velocity.X * 0.05f;
                        if (NPC.velocity.Y > 0)
                            NPC.frame.Y = 7 * frameHeight;
                        else
                            NPC.frame.Y = 6 * frameHeight;
                    }
                    break;

                case ActionState.Dive:
                    NPC.rotation = NPC.velocity.X * 0.05f;
                    NPC.frame.Y = 15 * frameHeight;
                    break;
            }
        }

        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            int gotNPC = RedeHelper.GetNearestNPC(NPC.Center);
            if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), true, true) && !Main.player[gotPlayer].RedemptionPlayerBuff().devilScented)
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

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - new Vector2(0, 12) - screenPos, NPC.frame, NPC.IsABestiaryIconDummy ? drawColor : NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/DociWaterstriderGore1").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/DociWaterstriderGore2").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/DociWaterstriderGore3").Type, 1);
                }

                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<YellowBloodDust>(),
                        NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<YellowBloodDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is not ActionState.Alert)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.DociWaterstrider"))
            });
        }
    }
}