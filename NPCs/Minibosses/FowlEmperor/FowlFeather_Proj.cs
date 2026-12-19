using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Projectiles;
using Terraria;

namespace Redemption.NPCs.Minibosses.FowlEmperor
{
    public class FowlFeather_Proj : ModRedeProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 4; i++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType<ChickenFeatherDust1>(), -Projectile.velocity.X * 0.2f, -Projectile.velocity.Y * 0.2f);
            }
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.velocity.Y += 0.1f;
            if (Projectile.timeLeft < 560)
            {
                Projectile.tileCollide = true;
                Projectile.velocity.X *= 0.95f;
                Projectile.velocity.Y += 1f;
            }

            if (Main.rand.NextBool(16))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType<ChickenFeatherDust1>());
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            return true;
        }
    }
}