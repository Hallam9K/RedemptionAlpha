using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Placeable.Banners;
using Redemption.Particles;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Soulless
{
    public class LaughingMaskBig : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Laughing Mask");
            Main.npcFrameCount[NPC.type] = 3;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BlackenedHeartDebuff>()] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;
            ElementID.NPCPsychic[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 2700;
            NPC.damage = 85;
            NPC.defense = 24;
            NPC.knockBackResist = 0;
            NPC.value = 0;
            NPC.width = 36;
            NPC.height = 48;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit48;
            NPC.DeathSound = SoundID.NPCDeath50;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            Banner = NPC.type;
            BannerItem = ItemType<LaughingMaskBanner>();
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 10; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 35; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<MaskDust>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 3f;
                }
            }
        }
        public override void OnKill()
        {
            Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<LaughingMaskMedium>()]);
            Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<LaughingMaskSmall>()]);
        }
        Vector2 vector;
        public override void AI()
        {
            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            if (SoullessArea.soullessInts[2] is 1 || (SoullessArea.soullessInts[1] is 6 && player.Hitbox.Intersects(SoullessArea.stalkerZone2)) || SoullessArea.InSilenceArea(player.Hitbox))
                NPC.ai[1] = 1;
            NPC.LookAtEntity(attacker);
            NPC.rotation = (attacker.Center - NPC.Center).ToRotation() + (NPC.spriteDirection == 1 ? 0 : MathHelper.Pi);

            if (NPC.ai[0]++ % 60 == 0)
            {
                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                vector.X = (float)(Math.Sin(angle) * 700);
                vector.Y = (float)(Math.Cos(angle) * 700);
            }
            if (NPC.ai[2] >= 60 && NPC.ai[1] == 0)
            {
                if (!Main.dedServ)
                {
                    SoundStyle sound = CustomSounds.MaskLaugh3;
                    if (NPC.type == NPCType<LaughingMaskMedium>())
                        sound = CustomSounds.MaskLaugh2;
                    else if (NPC.type == NPCType<LaughingMaskSmall>())
                        sound = CustomSounds.MaskLaugh1;
                    SoundEngine.PlaySound(sound, NPC.position);
                }

                Shoot(NPC.Center, ProjectileType<LaughingMask_Bolt>(), NPC.damage, RedeHelper.PolarVector(15, (attacker.Center - NPC.Center).ToRotation()));
                NPC.ai[1] = 1;
            }
            else if (NPC.ai[1] == 1)
            {
                NPC.velocity = -NPC.DirectionTo(attacker.Center) * 7;
                if (NPC.DistanceSQ(player.Center) > 2000 * 2000)
                    NPC.active = false;
            }
            else
            {
                if (NPC.Sight(attacker, 90, false, true))
                    NPC.ai[2]++;

                float speed = 14;
                if (NPC.DistanceSQ(attacker.Center) < 1000 * 1000)
                    speed = 2;

                NPC.Move(attacker.Center + vector, speed, 40);
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[1] == 1)
            {
                NPC.frameCounter++;
                if (NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 2 * frameHeight)
                        NPC.frame.Y = frameHeight;
                }
            }
            else
                NPC.frame.Y = 0;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.LaughingMask"))
            });
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
    public class LaughingMask_Bolt : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.LostSoulHostile);
            Projectile.aiStyle = ProjAIStyleID.LostSoul;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool? CanCutTiles() => false;
    }
}