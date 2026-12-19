using Redemption.Globals;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_Stalk : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 5;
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
            NPC.width = 34;
            NPC.height = 58;
            NPC.lavaImmune = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.dontTakeDamage = true;
            NPC.immortal = true;
            NPC.ShowNameOnHover = false;
        }
        public override void AI()
        {
            if (RedeBossDowned.downedFool)
                NPC.active = false;
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest(true);
            NPC.LookAtEntity(player);
            if (NPC.DistanceSQ(player.Center) < 300 * 300)
                NPC.ai[0] = 1;
            if (NPC.ai[0] > 0)
            {
                if (NPC.ai[0] == 1)
                    NPC.velocity.X = player.Center.X > NPC.Center.X ? -2 : 2;

                NPC.alpha += 10;
                if (NPC.alpha >= 255)
                    NPC.active = false;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[0] > 0)
                NPC.frame.Y = 4 * frameHeight;
            else
            {
                if (++NPC.frameCounter >= 10)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y >= 4 * frameHeight)
                        NPC.frame.Y = 0;
                }
            }
        }
        public override bool CheckActive() => false;
    }
}