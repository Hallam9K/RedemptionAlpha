using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Projectiles.Magic;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.PatientZero
{
    public class PZ_Kari : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float TimerRand2 => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Kari Johansson");
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Infected);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.width = 52;
            NPC.height = 66;
            NPC.friendly = false;
            NPC.damage = 140;
            NPC.defense = 10;
            NPC.lifeMax = 120000;
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath19;
            NPC.value = Item.buyPrice(0, 10, 0, 0);
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.alpha = 255;
            NPC.noGravity = true;
            NPC.boss = true;
            NPC.noTileCollide = false;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/LabBossMusic2");

            NPC.Redemption().EvEDamageScale = 4;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 40; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SludgeDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, 20, default, 4f);
                    Main.dust[dustIndex].velocity *= 1.9f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SludgeDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, 20, default, 1f);
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            //if (projectile.type == ProjectileID.LastPrismLaser)
            //    modifiers.FinalDamage /= 2;
            //if (projectile.type == ProjectileType<LightOrb_Proj>())
            //    modifiers.FinalDamage *= .6f;
            if (projectile.type == ProjectileID.RainbowCrystalExplosion)
                modifiers.FinalDamage /= 2;
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (RedeBossDowned.downedGGBossFirst > 1)
                modifiers.FinalDamage *= .6f;
        }
        public override bool CheckDead()
        {
            NPC.life = 1;
            NPC host = Main.npc[(int)NPC.ai[0]];
            if (host.ai[0] != 4)
            {
                host.ai[0] = 4;
                host.ai[1] = 0;
                host.ai[2] = 0;
                host.ai[3] = 0;
                host.netUpdate = true;
            }
            return false;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Exposed);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Exposed = reader.ReadBoolean();
        }
        private bool Exposed;
        public override void AI()
        {
            NPC host = Main.npc[(int)NPC.ai[0]];
            if (!host.active || host.type != NPCType<PZ>())
                NPC.active = false;

            NPC.target = host.target;
            Entity attacker = Attacker();
            SetPlayerTarget();
            Player player = GetPlayerTarget();

            if (host.ai[0] == 3)
            {
                if (!Exposed)
                {
                    Exposed = true;
                    NPC.dontTakeDamage = false;
                    NPC.netUpdate = true;
                    if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                        NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                }
                int hostPhase;
                if (host.life > host.lifeMax / 2)
                    hostPhase = 1;
                else if (host.life <= host.lifeMax / 2 && host.life > (int)(host.lifeMax * 0.35f))
                    hostPhase = 2;
                else if (host.life > (int)(host.lifeMax * 0.1f) && host.life <= (int)(host.lifeMax * 0.35f))
                    hostPhase = 3;
                else
                    hostPhase = 4;

                if (hostPhase <= 1 && NPC.life <= (int)(NPC.lifeMax * 0.75f))
                {
                    host.ai[1] = -1;
                    host.netUpdate = true;
                }
                else if (hostPhase == 2 && NPC.life <= NPC.lifeMax / 2)
                {
                    host.ai[1] = -1;
                    host.netUpdate = true;
                }
                else if (hostPhase == 3 && NPC.life <= (int)(NPC.lifeMax * 0.25f))
                {
                    host.ai[1] = -1;
                    host.netUpdate = true;
                }

                switch (TimerRand2)
                {
                    case 0:
                        if (++AITimer is 60)
                        {
                            SoundEngine.PlaySound(SoundID.NPCDeath13, NPC.position);
                            for (int k = 0; k < 20; k++)
                            {
                                Vector2 vector;
                                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                vector.X = (float)(Math.Sin(angle) * 100);
                                vector.Y = (float)(Math.Cos(angle) * 100);
                                Dust dust2 = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustID.GreenFairy, 0f, 0f, 100, default, 2f)];
                                dust2.noGravity = true;
                                dust2.velocity = -NPC.DirectionTo(dust2.position) * 10;
                            }
                        }
                        if (AITimer % 5 == 0 && AITimer >= 120)
                        {
                            switch (hostPhase)
                            {
                                case 1:
                                    Shoot(NPC.Center, ProjectileType<TearOfInfectionBall>(), (int)(NPC.damage * 0.9f), RedeHelper.PolarVector(12, (attacker.Center - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.06f, 0.06f)), SoundID.Item20);
                                    break;
                                case 2:
                                    Shoot(NPC.Center, ProjectileType<CausticTearBall>(), (int)(NPC.damage * 0.95f), RedeHelper.PolarVector(11, (attacker.Center - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.06f, 0.06f)), SoundID.Item20);
                                    break;
                                case 3:
                                    Shoot(NPC.Center, ProjectileType<TearOfPainBall>(), NPC.damage, RedeHelper.PolarVector(10, (attacker.Center - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.06f, 0.06f)), SoundID.Item20);
                                    break;
                                case 4:
                                    Shoot(NPC.Center, ProjectileType<TearOfPainBall>(), NPC.damage, RedeHelper.PolarVector(10, (attacker.Center - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.06f, 0.06f)), SoundID.Item20);
                                    break;
                            }
                        }
                        if (AITimer >= 138)
                        {
                            TimerRand2++;
                            AITimer = 0;
                            NPC.netUpdate = true;
                        }
                        break;
                    case 1:
                        AITimer++;
                        switch (hostPhase)
                        {
                            case 1:
                                if (AITimer % 100 == 0)
                                {
                                    for (int i = 0; i < 6; i++)
                                        Shoot(NPC.Center, ProjectileType<PoisonBeat>(), (int)(NPC.damage * 0.9f), new Vector2(Main.rand.Next(-5, 6), Main.rand.Next(-16, -4)), SoundID.Item72);
                                }
                                break;
                            case 2:
                                if (AITimer % 90 == 0)
                                {
                                    for (int i = 0; i < 6; i++)
                                        Shoot(NPC.Center, ProjectileType<PoisonBeat>(), (int)(NPC.damage * 0.9f), new Vector2(Main.rand.Next(-5, 6), Main.rand.Next(-16, -4)), SoundID.Item72);
                                    for (int i = 0; i < 4; i++)
                                        Shoot(NPC.Center, ProjectileType<InfectiousBeat>(), (int)(NPC.damage * 0.9f), new Vector2(Main.rand.Next(-5, 6), Main.rand.Next(-16, -4)), SoundID.Item72);
                                }
                                break;
                            case 3:
                                if (AITimer % 80 == 0)
                                {
                                    for (int i = 0; i < 8; i++)
                                        Shoot(NPC.Center, ProjectileType<PoisonBeat>(), (int)(NPC.damage * 0.9f), new Vector2(Main.rand.Next(-5, 6), Main.rand.Next(-16, -4)), SoundID.Item72);
                                    for (int i = 0; i < 4; i++)
                                        Shoot(NPC.Center, ProjectileType<InfectiousBeat>(), (int)(NPC.damage * 0.9f), new Vector2(Main.rand.Next(-5, 6), Main.rand.Next(-16, -4)), SoundID.Item72);
                                }
                                break;
                            case 4:
                                if (AITimer % 70 == 0)
                                {
                                    for (int i = 0; i < 8; i++)
                                        Shoot(NPC.Center, ProjectileType<PoisonBeat>(), (int)(NPC.damage * 0.9f), new Vector2(Main.rand.Next(-5, 6), Main.rand.Next(-16, -4)), SoundID.Item72);
                                    for (int i = 0; i < 4; i++)
                                        Shoot(NPC.Center, ProjectileType<InfectiousBeat>(), (int)(NPC.damage * 0.9f), new Vector2(Main.rand.Next(-5, 6), Main.rand.Next(-16, -4)), SoundID.Item72);
                                }
                                break;
                        }
                        if (AITimer >= 460)
                        {
                            TimerRand2++;
                            AITimer = 0;
                            NPC.netUpdate = true;
                        }
                        break;
                    case 2:
                        if (host.life > host.lifeMax / 2)
                        {
                            AITimer = 0;
                            TimerRand2 = 0;
                        }
                        else
                        {
                            if (++AITimer is 60)
                                SoundEngine.PlaySound(SoundID.NPCDeath13 with { Pitch = -.4f }, NPC.position);
                            if (AITimer >= 60 && AITimer < 120)
                            {
                                Vector2 vector;
                                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                vector.X = (float)(Math.Sin(angle) * 100);
                                vector.Y = (float)(Math.Cos(angle) * 100);
                                Dust dust = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustType<DustSpark2>(), newColor: new Color(100, 255, 100, 0), Scale: 1f)];
                                dust.noGravity = true;
                                dust.velocity = dust.position.DirectionTo(NPC.Center) * 3f;
                            }
                            if (AITimer % (hostPhase >= 3 ? 30 : 60) == 0 && AITimer >= 120)
                            {
                                Shoot(NPC.Center, ProjectileType<PZ_Kari_Laser>(), NPC.damage, RedeHelper.PolarVector(10, (attacker.Center - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.06f, 0.06f)), SoundID.Item103);
                            }
                            if (AITimer >= 340)
                            {
                                TimerRand2 = 0;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                        }
                        break;
                }
            }
            else
            {
                if (Exposed)
                {
                    AITimer = 0;
                    Exposed = false;
                    NPC.dontTakeDamage = true;
                    NPC.netUpdate = true;
                    if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                        NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                }
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance);
            NPC.damage = (int)(NPC.damage * 0.75f);
        }
    }
}