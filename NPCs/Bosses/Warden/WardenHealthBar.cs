using Microsoft.Xna.Framework.Graphics;
using Redemption.NPCs.Soulless.VV;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class WardenHealthBar : ModBossBar
    {
        public override Asset<Texture2D> GetIconTexture(ref Rectangle? iconFrame)
        {
            iconFrame = Rectangle.Empty;
            return null;
        }
        public override bool? ModifyInfo(ref BigProgressBarInfo info, ref float life, ref float lifeMax, ref float shield, ref float shieldMax)
        {
            NPC npc = Main.npc[info.npcIndexToAimAt];
            if (!npc.active || (npc.ModNPC is not Warden && npc.ModNPC is not VoidVentriloquist))
                return false;

            lifeMax = npc.lifeMax;
            life = Utils.Clamp(npc.life, 0, lifeMax);
            if ((npc.ModNPC is Warden warden && warden.finalPhase) || (npc.ModNPC is Warden_Echo wardenEcho && wardenEcho.finalPhase))
            {
                shieldMax = lifeMax;
                shield = life;
            }
            else
            {
                shieldMax = 0;
                shield = 0;
            }
            return true;
        }
    }
}