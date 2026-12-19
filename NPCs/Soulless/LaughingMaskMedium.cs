using ParticleLibrary.Core;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.Soulless
{
    public class LaughingMaskMedium : LaughingMaskBig
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.lifeMax = 2250;
            NPC.damage = 80;
            NPC.defense = 18;
            NPC.width = 24;
            NPC.height = 34;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 8; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 25; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<MaskDust>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 3f;
                }
            }
        }
        public override void OnKill()
        {
            Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<LaughingMaskBig>()]);
            Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<LaughingMaskSmall>()]);
        }
    }
}