using Redemption.Biomes;
using Redemption.Globals;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class Echo : ModNPC
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Echo");
            Main.npcFrameCount[NPC.type] = 10;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1f, };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;
            ElementID.NPCArcane[Type] = true;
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
            NPC.width = 16;
            NPC.height = 32;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.npcSlots = 0;
            NPC.chaseable = false;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
        }
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();

            NPC.LookByVelocity();
            NPC.Move(player.Center, 2, 40);
            if (NPC.Distance(player.Center) < 200)
                NPC.ai[0] = 1;

            if (NPC.ai[0] == 1)
            {
                NPC.alpha += 4;
                if (NPC.alpha >= 255)
                    NPC.active = false;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 9 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        public override bool? CanBeHitByItem(Player player, Item item) => RedeHelper.CanHitSpiritCheck(player, item);
        public override bool? CanBeHitByProjectile(Projectile projectile) => RedeHelper.CanHitSpiritCheck(projectile);
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Wraith);
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Echo"))
            });
        }
    }
}