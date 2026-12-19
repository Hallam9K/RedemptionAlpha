using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Gigapora
{
    public class CrossBomb_Beam : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.extraUpdates = 50;
            Projectile.timeLeft = 500;
            timeLeftMax = Projectile.timeLeft;
            Projectile.penetrate = 8;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.Redemption().EnergyBased = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        private int timeLeftMax;
        public override void AI()
        {
            if (Projectile.localAI[0] % 2 == 0)
            {
                Vector2 v = Projectile.position;
                Color bright = Color.Multiply(new(255, 146, 135, 0), 1);
                Color mid = Color.Multiply(new(255, 62, 55, 0), 1);
                Color dark = Color.Multiply(new(150, 20, 54, 0), 1);

                Color emberColor = Color.Multiply(Color.Lerp(bright, dark, (float)(timeLeftMax - Projectile.timeLeft) / timeLeftMax), 1);
                Color glowColor = Color.Multiply(Color.Lerp(mid, dark, (float)(timeLeftMax - Projectile.timeLeft) / timeLeftMax), 1f);
                RedeParticleManager.CreateQuadParticle(v, Vector2.Zero, new Vector2(.5f * ((float)Projectile.timeLeft / timeLeftMax)), emberColor, glowColor, 10);
            }
        }
    }
}
