using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Gigapora;
using Redemption.Particles;
using Redemption.Tiles.Furniture.Kingdom;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.Alrok
{
    public class EmeraldKnight_Head : ModNPC
    {
        public enum ActionState
        {
            Start,
            Idle,
            ShootSide,
            ShootSweep,
            Fallen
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
            Main.npcFrameCount[NPC.type] = 3;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 400;
            NPC.damage = 0;
            NPC.defense = 800;
            NPC.knockBackResist = .01f;
            NPC.width = 28;
            NPC.height = 30;
            NPC.SpawnWithHigherTime(30);
            NPC.lavaImmune = true;
            NPC.immortal = true;
            NPC.noGravity = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.chaseable = false;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Bone);
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            modifiers.SetMaxDamage(1);
            modifiers.DisableCrit();
            modifiers.HideCombatText();
            CombatText.NewText(NPC.getRect(), Color.Orange, 0, true, true);
        }

        public readonly Vector2 defaultPos = new(1563 + SoullessArea.Offset.X, 865 + SoullessArea.Offset.Y);
        public Vector2 vector;
        public Vector2 offset;
        public Vector2 offset2;
        public int aniType;
        public bool swapDir;
        public override void AI()
        {
            NPC.spriteDirection = 1;
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();

            if (NPC.AnyNPCs(NPCType<EmeraldKnight_Corpse>()))
            {
                NPC.active = false;
                return;
            }
            if (NPC.DespawnHandler(1))
                return;

            if (AIState > ActionState.Start && AIState != ActionState.Fallen && !NPC.AnyNPCs(NPCType<EmeraldKnight_MagicChain>()))
            {
                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy with { Pitch = -.5f }, NPC.position);
                for (int i = 0; i < 20; i++)
                {
                    int d = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SightDust>(), Scale: Main.rand.NextFloat(1.8f, 2.4f));
                    Main.dust[d].velocity *= 2;
                    Main.dust[d].noGravity = true;
                }
                AITimer = 0;
                TimerRand = 0;
                AIState = ActionState.Fallen;
                NPC.netUpdate = true;
            }

            NPC.dontTakeDamage = true;

            switch (AIState)
            {
                case ActionState.Start:
                    if (AITimer++ == 90)
                        NPC.frame.Y = 32;
                    if (AITimer is 70 or 100 or 130 or 160)
                    {
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<EmeraldKnight_MagicChain>(), 0, 0, TimerRand, NPC.whoAmI);
                        TimerRand++;
                    }
                    if (AITimer >= 80)
                    {
                        offset.X = -4;
                        if (AITimer >= 110 && AITimer < 150)
                            offset.X = -2;
                        else if (AITimer >= 150)
                            offset.X = 0;
                        NPC.Move((defaultPos + offset) * 16, 9, 30);
                        NPC.rotation = -MathHelper.PiOver4;
                    }
                    if (AITimer > 200)
                        AIState = ActionState.Idle;
                    break;
                case ActionState.Idle:
                    NPC.Move((defaultPos + offset) * 16, 9, 30);
                    NPC alrok = Main.npc[(int)NPC.ai[3]];
                    if (alrok.ai[0] is 4)
                    {
                        offset2.Y = 0;
                        AIState = ActionState.ShootSide;
                        NPC.netUpdate = true;
                    }
                    else if (alrok.ai[0] is 5)
                    {
                        TimerRand = MathHelper.ToRadians(Main.rand.Next(5, 16));
                        offset2.Y = 0;
                        AIState = ActionState.ShootSweep;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.ShootSide:
                    NPC.Move((defaultPos + offset + offset2) * 16, 5, 10);
                    alrok = Main.npc[(int)NPC.ai[3]];
                    if (AITimer++ == 80)
                    {
                        Vector2 pos = new(5, 8);
                        NPC.Shoot(NPC.Center + pos, ProjectileType<AlrokEyeBolt>(), alrok.damage, new Vector2(20, 1), NPC.whoAmI, pos.X);
                        NPC.Shoot(NPC.Center + new Vector2(-pos.X, pos.Y), ProjectileType<AlrokEyeBolt>(), alrok.damage, new Vector2(-20, 1), NPC.whoAmI, -pos.X);
                    }
                    if (AITimer == 200 && Main.rand.NextBool())
                    {
                        offset2.Y = 4.5f;
                    }
                    if (AITimer == 240)
                    {
                        eyeGlow = 2;
                        SoundEngine.PlaySound(SoundID.Item104 with { Pitch = -.2f }, NPC.position);
                    }
                    if (AITimer >= 60 && alrok.ai[0] is not 4)
                    {
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.ShootSweep:
                    NPC.Move((defaultPos + offset) * 16, 5, 10);
                    alrok = Main.npc[(int)NPC.ai[3]];
                    if (AITimer == 30)
                    {
                        eyeGlow = 2;
                        SoundEngine.PlaySound(SoundID.Item104 with { Pitch = -.2f }, NPC.position);
                    }
                    if (AITimer++ % 6 == 0 && alrok.ai[2] > 1)
                    {
                        Vector2 pos = new(5, 8);
                        Vector2 vel = RedeHelper.PolarVector(20, TimerRand);
                        int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + pos, vel, ProjectileType<AlrokEyeBolt>(), NPCHelper.HostileProjDamage(alrok.damage), 0, Main.myPlayer, NPC.whoAmI, pos.X);
                        Main.projectile[p].timeLeft = 180;
                        p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(-pos.X, pos.Y), vel, ProjectileType<AlrokEyeBolt>(), NPCHelper.HostileProjDamage(alrok.damage), 0, Main.myPlayer, NPC.whoAmI, -pos.X);
                        Main.projectile[p].timeLeft = 180;

                        if (TimerRand >= MathHelper.ToRadians(180) || TimerRand <= 0)
                        {
                            if (TimerRand >= MathHelper.ToRadians(180))
                                TimerRand -= MathHelper.ToRadians(Main.rand.Next(0, 15));
                            else
                                TimerRand += MathHelper.ToRadians(Main.rand.Next(0, 15));
                            swapDir = !swapDir;
                        }
                        TimerRand += MathHelper.ToRadians(35) * (swapDir ? -1 : 1);
                    }
                    if (AITimer >= 60 && alrok.ai[0] is not 5)
                    {
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Fallen:
                    NPC.dontTakeDamage = false;
                    switch (TimerRand)
                    {
                        default:
                            NPC.noGravity = false;
                            NPC.knockBackResist = .5f;
                            NPC.rotation += NPC.velocity.X / 20;
                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X *= .95f;

                            for (int i = 0; i < Main.maxProjectiles; i++)
                            {
                                Projectile buzzsaw = Main.projectile[i];
                                if (!buzzsaw.active || (buzzsaw.ModProjectile is not BuzzsawBig_Proj && buzzsaw.ModProjectile is not BuzzsawSmall_Proj))
                                    continue;

                                if (!buzzsaw.Hitbox.Intersects(NPC.Hitbox))
                                    continue;

                                SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 1f, Volume = 2f }, NPC.position);
                                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -.5f }, NPC.position);
                                SoundEngine.PlaySound(SoundID.NPCHit1, NPC.position);
                                Vector2 directionTo = NPC.DirectionTo(buzzsaw.Center);
                                for (int k = 0; k < 5; k++)
                                    Dust.NewDustPerfect(NPC.Center + directionTo * 10 , DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 1.6f);
                                NPC.life -= 200;
                                if (NPC.life <= 0)
                                    NPC.life = 50;
                                NPC.velocity = RedeHelper.PolarVector(-10, (buzzsaw.Center - NPC.Center).ToRotation());
                                if (NPC.ai[3] >= 0 && Main.npc[(int)NPC.ai[3]].ai[0] != 6)
                                    BaseAI.DamageNPC(Main.npc[(int)NPC.ai[3]], Main.npc[(int)NPC.ai[3]].lifeMax, 0, player, false, true);

                                TimerRand = 1;
                            }
                            break;
                        case 1:
                            NPC.knockBackResist = .01f;
                            NPC.rotation += .3f;

                            if (NPC.ai[3] >= 0 && Main.npc[(int)NPC.ai[3]].ai[0] is 6)
                            {
                                Main.npc[(int)NPC.ai[3]].ai[1] = 120;
                                Main.npc[(int)NPC.ai[3]].netUpdate = true;
                            }

                            if (NPC.velocity.Y > 0)
                            {
                                NPC.noGravity = true;
                                NPC.rotation = 0;
                                if (NPC.life <= 50)
                                {
                                    SoundEngine.PlaySound(SoundID.Item90 with { Pitch = -.5f }, NPC.position);
                                    SoundEngine.PlaySound(SoundID.Item104 with { Pitch = -1f }, NPC.position);
                                    AITimer = 0;
                                    TimerRand = 2;
                                }
                                else
                                {
                                    TimerRand = 0;
                                    AITimer = 60;
                                    AIState = ActionState.Start;
                                }
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (NPC.ai[3] >= 0 && Main.npc[(int)NPC.ai[3]].ai[0] != 6)
                            {
                                Main.npc[(int)NPC.ai[3]].ai[0] = 6;
                                Main.npc[(int)NPC.ai[3]].ai[1] = 500;
                                Main.npc[(int)NPC.ai[3]].netUpdate = true;
                            }
                            NPC.velocity *= .8f;
                            godrayFade += 0.03f;
                            NPC.position += RedeHelper.Spread(2);
                            if (AITimer % 5 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.NPCDeath1, NPC.position);
                                RedeParticleManager.CreateEmeraldCutterParticle(RedeHelper.RandAreaInEntity(NPC), Vector2.Zero, 1.5f, Color.LightSeaGreen, 294);
                            }
                            if (AITimer++ >= 60)
                            {
                                for (int i = 0; i < 40; i++)
                                {
                                    int d = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SightDust>(), Scale: Main.rand.NextFloat(1.8f, 2.4f));
                                    Main.dust[d].velocity *= 3;
                                    Main.dust[d].noGravity = true;

                                    RedeParticleManager.CreateEmeraldCutterParticle(RedeHelper.RandAreaInEntity(NPC), Vector2.Zero, 20f, Color.LightSeaGreen, 294);
                                }
                                SoundEngine.PlaySound(SoundID.NPCDeath52, NPC.position);

                                player.RedemptionScreen().ScreenShakeIntensity += 10;
                                NPC.immortal = false;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    NPC.StrikeInstantKill();
                            }
                            break;
                    }
                    break;
            }
            eyeGlow -= .03f;
            eyeGlow = MathHelper.Max(eyeGlow, 0);
            glowRot += 0.03f;
        }
        public override bool CheckDead()
        {
            if (TimerRand >= 2 && AITimer >= 60)
                return true;
            NPC.life = 1;
            return false;
        }
        private float glowRot = 0;
        private float godrayFade;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (AIState is ActionState.Fallen)
            {
                Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
                Vector2 origin = glow.Size() / 2;

                spriteBatch.End();
                spriteBatch.BeginAdditive();

                spriteBatch.Draw(glow, NPC.Center - screenPos, new Rectangle(0, 0, glow.Width, glow.Height), Color.LightGreen, glowRot, origin, NPC.scale, 0, 0f);
                spriteBatch.Draw(glow, NPC.Center - screenPos, new Rectangle(0, 0, glow.Width, glow.Height), Color.LightGreen, -glowRot, origin, NPC.scale, 0, 0f);

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return true;
        }
        private float eyeGlow;
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                float modifiedScale = NPC.scale * (1 + fluctuate);

                RedeDraw.DrawBossrays(Main.spriteBatch, NPC.Center - Main.screenPosition, Color.LightGreen with { A = 0 } * godrayFade, 160 * modifiedScale * godrayFade, 17 * modifiedScale * godrayFade, 17);
            }
            if (eyeGlow > 0)
            {
                Vector2 pos = new(5, 8);
                Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
                spriteBatch.Draw(glow, NPC.Center + pos - screenPos, null, Color.LightGreen with { A = 0 } * (2 - eyeGlow) * .5f, 0, glow.Size() / 2, NPC.scale * eyeGlow, 0, 0);
                spriteBatch.Draw(glow, NPC.Center + new Vector2(-pos.X, pos.Y) - screenPos, null, Color.LightGreen with { A = 0 } * (2 - eyeGlow) * .5f, 0, glow.Size() / 2, NPC.scale * eyeGlow, 0, 0);
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
}