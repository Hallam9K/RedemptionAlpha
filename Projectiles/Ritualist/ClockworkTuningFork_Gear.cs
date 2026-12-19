using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Helpers;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class ClockworkTuningFork_Gear : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;

            Projectile.width = 68;
            Projectile.height = 68;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
        }
        public override void AI()
        {
            if (Projectile.timeLeft == 600)
                Projectile.velocity *= 12;

            for (int j = 0; j < Main.maxProjectiles; j++)
            {
                Projectile proj = Main.projectile[j];
                if (!proj.active || proj.type != ProjectileType<ClockworkTuningFork_Slash>() || proj.ai[2] != 0)
                    continue;

                if (!MiscHelper.CheckCircularCollision(Projectile.Center, 60, proj.Hitbox))
                    continue;

                if (Projectile.timeLeft > 580)
                    continue;

                SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact with { Volume = 1f, Pitch = -1f }, Projectile.position);

                Vector2 directionTo = Owner.DirectionTo(proj.Center);
                Vector2 drawPos = Vector2.Lerp(proj.Center, Projectile.Center, 1f) + Main.rand.NextVector2Square(0, 10);
                for (int i = 0; i < 5; i++)
                {
                    Dust.NewDustPerfect(drawPos, DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 2f);
                }
                RedeParticleManager.CreateDaggerSlashParticle(drawPos, Vector2.Zero, 1.5f, new Color(200, 150, 100, 255), 307);
                Projectile.velocity = directionTo * 16;

                Projectile.ai[0] = 0;
                Projectile.ai[1] = 0;

                proj.ai[2] = Projectile.ai[2];
                Projectile.timeLeft = 500;

                if (Projectile.ai[2] >= 3)
                {
                    Projectile.ai[2] = 0;
                    Projectile.Center = proj.Center;
                }
            }
            BaseAI.AIBoomerang(Projectile, ref Projectile.ai, Owner.position, Owner.width, Owner.height, true, 30, 30, 15, 3f, true);
        }
    }
}
