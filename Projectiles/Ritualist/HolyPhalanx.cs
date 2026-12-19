using ParticleLibrary.Core;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class HolyPhalanx : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 60;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Vector2 drawPos = Projectile.Center;
            RedeParticleManager.CreateDaggerSlashParticle(drawPos + Main.rand.NextVector2Square(-5, 5), Vector2.Zero, 1.5f, Color.LightYellow, 158);
        }
        float damageRedcution;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);

            damageRedcution += 0.1f;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= (1 - damageRedcution);
        }
        public override void AI()
        {
            Projectile.rotation = 3 * MathHelper.PiOver4;
            if (Projectile.timeLeft <= 50)
            {
                Projectile.alpha += 10;
                Projectile.velocity *= 0.85f;
            }
            if(Projectile.alpha >= 200)
            {
                Projectile.Kill();
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 12; i++)
            {
                int dust2 = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.OrangeTorch, 0, 0, Scale: 1.5f);
                Main.dust[dust2].velocity *= 5f;
                Main.dust[dust2].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return true;
        }
    }
}