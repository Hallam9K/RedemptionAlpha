using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class SacredDagger_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 60;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity= true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            damageReduction += 0.1f;
            modifiers.FinalDamage *= (1 - damageReduction);
        }
        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                var drawPos = Projectile.Center;
                RedeParticleManager.CreateDaggerSlashParticle(drawPos + Main.rand.NextVector2Square(-5, 5), Vector2.Zero, 1.5f, Color.LightYellow, 158);

                Projectile.localAI[0] = 1;
            }
            
            Projectile.rotation = MathHelper.PiOver4 + Projectile.velocity.ToRotation();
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