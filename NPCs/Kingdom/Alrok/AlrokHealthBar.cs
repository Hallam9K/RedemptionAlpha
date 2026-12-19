using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.Alrok
{
    public class AlrokHealthBar : ModBossBar
    {
        private int bossHeadIndex = -1;

        public override Asset<Texture2D> GetIconTexture(ref Rectangle? iconFrame)
        {
            if (bossHeadIndex != -1)
            {
                return TextureAssets.NpcHeadBoss[bossHeadIndex];
            }
            return null;
        }
        public override bool? ModifyInfo(ref BigProgressBarInfo info, ref float life, ref float lifeMax, ref float shield, ref float shieldMax)
        {
            NPC npc = Main.npc[info.npcIndexToAimAt];
            if (!npc.active || npc.type != NPCType<EmeraldKnight>())
                return false;

            bossHeadIndex = npc.GetBossHeadTextureIndex();

            if (npc.ModNPC is EmeraldKnight)
            {
                int h = NPC.FindFirstNPC(NPCType<EmeraldKnight_Head>());
                if (h > -1)
                {
                    NPC head = Main.npc[h];
                    if (h > -1 && head.active && head.type == NPCType<EmeraldKnight_Head>())
                    {
                        shieldMax = head.lifeMax;
                        shield = Utils.Clamp(head.life, 0, shieldMax);
                    }
                }
                else
                    shield = 1f;
            }
            lifeMax = npc.lifeMax;
            life = Utils.Clamp(npc.life, 0, lifeMax);
            return true;
        }
    }
}