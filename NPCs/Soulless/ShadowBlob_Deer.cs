using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Warden;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class ShadowBlob_Deer : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 15;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 1;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.width = 47;
            NPC.height = 61;
            NPC.lavaImmune = true;
            NPC.chaseable = false;
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
            NPC.scale = 2;
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            if (SoullessArea.soullessInts[3] >= 3)
                NPC.active = false;

            NPC.spriteDirection = 1;
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();
            Player player = Main.player[NPC.target];

            switch (NPC.ai[0])
            {
                case 0:
                    if (Main.LocalPlayer.position.X > (SoullessArea.Offset.X + 870) * 16 && Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                    {
                        RedeSystem.Silence = true;
                        Main.LocalPlayer.AddBuff(BuffType<StalkerDebuff>(), 120);
                    }
                    break;
                case 1:
                    NPC.spriteDirection = -1;
                    break;
            }
            if (NPC.ai[3] is 1)
            {
                Main.LocalPlayer.velocity.X *= .9f;
                bool touched = Main.LocalPlayer.Hitbox.Intersects(NPC.Hitbox);
                if (NPC.ai[1]++ >= 240 || touched)
                {
                    foreach (Projectile candle in Main.ActiveProjectiles)
                    {
                        if (candle.ModProjectile is not WardenCandle || candle.owner != Main.LocalPlayer.whoAmI)
                            continue;

                        SoundEngine.PlaySound(SoundID.Zombie82 with { Volume = 2 }, candle.position);
                        candle.localAI[0] = 50;
                        for (int i = 0; i < 3; i++)
                        {
                            Dust dust = Dust.NewDustDirect(candle.position, candle.width, candle.height, DustID.AncientLight, 0f, 0f, 100, default, 1);
                            dust.velocity = -candle.DirectionTo(dust.position);
                        }
                        if (touched)
                        {
                            if (candle.frame < 8)
                                candle.frame += 2;
                            if (candle.frame > 8)
                                candle.frame = 8;
                        }
                        else
                        {
                            if (candle.frame < 8)
                                candle.frame++;
                        }
                        Main.LocalPlayer.AddBuff(BuffID.Darkness, 120);
                    }
                    for (int i = 0; i < 20; i++)
                    {
                        int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShadowMatterDust>(), Main.rand.NextFloat(.5f, 1));
                        Main.dust[dust].velocity *= 0f;
                    }
                    SoundEngine.PlaySound(SoundID.NPCDeath21 with { Pitch = -1f }, NPC.position);

                    FadeEffect.StartFadeIn(.01, true);
                    if (!Main.dedServ)
                    {
                        SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .5f });
                        SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = .5f, Volume = .2f });
                    }

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        SoullessArea.forestDeerSeen = true;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }

                    NPC.active = false;
                }
            }
            else
            {
                if (Main.LocalPlayer.RedemptionSubworld().inShadowForest && Main.LocalPlayer.DistanceSQ(NPC.Center) < 400 * 400)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.MaskBreak, Main.LocalPlayer.position);
                    Main.LocalPlayer.velocity.X *= .4f;
                    NPC.ai[3] = 1;
                    NPC.netUpdate = true;
                }
            }
        }
        public override Color? GetAlpha(Color drawColor)
        {
            return Color.White * NPC.Opacity;
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[3] <= 0)
            {
                if (++NPC.frameCounter >= 20)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 2 * frameHeight)
                        NPC.frame.Y = 0;
                }
            }
            else
            {
                if (NPC.frame.Y < 2 * frameHeight)
                    NPC.frame.Y = 2 * frameHeight;
                if (++NPC.frameCounter >= 4)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 14 * frameHeight)
                        NPC.frame.Y = 12 * frameHeight;
                }
            }
        }
    }
}