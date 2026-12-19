using Redemption.Globals;
using Redemption.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.ADD
{
    public class UkkoRainPoison : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Poison Rain");
            ElementID.ProjWater[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 30;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.5f;
            Projectile.alpha -= 10;
            for (int p = 0; p < Main.maxPlayers; p++)
            {
                Player player = Main.player[p];
                if (player.active && !player.dead && Projectile.Hitbox.Intersects(player.Hitbox))
                {
                    player.AddBuff(BuffID.Venom, 120);
                    player.AddBuff(BuffID.Wet, 600);
                }
            }
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.ModNPC is Akka or Ukko || !Projectile.Hitbox.Intersects(npc.Hitbox))
                    continue;
                npc.AddBuff(BuffID.Venom, 120);
                npc.AddBuff(BuffID.Wet, 600);
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Rain);
        }
    }
}