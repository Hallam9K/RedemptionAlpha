using Redemption.Tiles.Furniture.Kingdom;
using Terraria;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_Buzzsaw : BuzzsawBig_Proj
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
        }
        public override bool PreAI()
        {
            Projectile.rotation += MathHelper.ToRadians(6);

            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || (host.type != NPCType<VoidVentriloquist>() && host.type != NPCType<VoidVentriloquist_Hand>()))
            {
                Projectile.alpha += 20;
                if (Projectile.alpha >= 255)
                    Projectile.active = false;
                return false;
            }

            switch (Projectile.ai[0])
            {
                default:
                    Projectile.position.Y -= 1;
                    if (Projectile.Center.Y <= VoidVentriloquist.TheatreZone.Center.Y + 184)
                    {
                        Projectile.ai[1] = 0;
                        Projectile.ai[0] = 1;
                    }
                    break;
                case 1:
                    if (host.ai[0] != 7)
                    {
                        Projectile.ai[1] = 0;
                        Projectile.ai[0] = 2;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 2:
                    Projectile.position.Y += 1;
                    if (Projectile.ai[1]++ >= 80)
                        Projectile.Kill();
                    break;
            }
            Projectile.timeLeft = 10;
            return false;
        }
    }
}