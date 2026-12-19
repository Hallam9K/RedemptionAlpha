using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class ArchpriestBeam_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.extraUpdates = 100;
            Projectile.timeLeft = 700;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
        }
        public override void AI()
        {
            Vector2 pos = Projectile.position;
            Vector2 vel = Projectile.velocity;
            RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(0.5f), Color.White, 20, 0);
        }
        public override void OnKill(int timeLeft)
        {
            RedeDraw.SpawnExplosion(Projectile.Center, Color.White, DustID.AncientLight, 0, scale: 1, noDust: true, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
        }
    }
}
