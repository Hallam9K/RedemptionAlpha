using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_PuppetCross : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Soulless/SoullessMarionette_Cross";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Marionette Cross");
            Main.npcFrameCount[NPC.type] = 4;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BlackenedHeartDebuff>()] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 3712;
            NPC.damage = 80;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 52;
            NPC.height = 32;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.alpha = 255;
            NPC.HitSound = SoundID.NPCHit48;
            NPC.DeathSound = SoundID.NPCDeath50;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 30; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 3f;
                }
            }
        }
        public override void OnKill()
        {
            Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ItemID.Heart);
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        Projectile puppet;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];
            NPC host = Main.npc[(int)NPC.ai[3]];
            if (!host.active || (host.type != NPCType<VoidVentriloquist>() && host.type != NPCType<VoidVentriloquist_Hand>()))
            {
                NPC.alpha += 5;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }

            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 60);

            if (!player.active || player.dead || NPC.ai[0] > 1)
            {
                NPC.alpha += 5;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }


            if (puppet == null || !puppet.active || puppet.type != ProjectileType<VV_AudiencePuppet>())
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int projPuppet = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, 100), Vector2.Zero, ProjectileType<VV_AudiencePuppet>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, NPC.whoAmI, 3, NPC.ai[3]);
                    puppet = Main.projectile[projPuppet];
                }
            }

            switch (NPC.ai[0])
            {
                default:
                    NPC.alpha -= 5;
                    NPC.velocity.X = 2;
                    if (NPC.alpha <= 0)
                    {
                        NPC.dontTakeDamage = false;
                        NPC.alpha = 0;
                        NPC.ai[0] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (NPC.ai[1]++ >= 500)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.ai[1] = 0;
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    NPC.dontTakeDamage = true;
                    break;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 7)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 3 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
    }
}