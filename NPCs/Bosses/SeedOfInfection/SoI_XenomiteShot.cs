using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.SeedOfInfection
{
    public class SoI_XenomiteShot : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Xenomite Shot");
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.penetrate = 1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 400;
            Projectile.Redemption().friendlyHostile = true;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            Projectile.velocity.Y += 0.06f;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 4; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GreenFairy, 0f, 0f, 100, default, 1.2f);
                Main.dust[dustIndex].velocity *= 1.6f;
            }
        }
    }
}