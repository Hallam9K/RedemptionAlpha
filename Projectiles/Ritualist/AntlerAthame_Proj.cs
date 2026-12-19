using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class AntlerAthame_Ice : ModProjectile
    {
        private int maxTime;

        private int rotRight;

        private float randomScale;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjIce[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 70;
            Projectile.height = 70;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Main.rand.Next(80, 120);
            Projectile.rotation = RedeHelper.RandomRotation();

            Projectile.rotation = Main.rand.NextFloatDirection() * 2;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = Projectile.timeLeft;
            rotRight = Main.rand.NextBool() ? 1 : -1;
            randomScale = Main.rand.NextFloat(0.5f, 1.5f);
        }
        public override void AI()
        {
            float progress = Projectile.timeLeft / (float)maxTime;
            Projectile.alpha = (int)BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(progress), 255, 0, 255f);

            if (Projectile.alpha >= 200)
                Projectile.friendly = false;
            else
                Projectile.friendly = true;

            if (Main.rand.NextBool(60))
            {
                RedeParticleManager.CreateSimpleStarParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Vector2.Zero, randomScale * 0.2f, new Color(150, 180, 240, 0));
            }
            if(Projectile.timeLeft > 40)
            {
                Vector2 pos = Projectile.Center;
                ParticleSystem.NewParticle(pos, Vector2.One.RotateRandom(6.28f), new MistParticle(90, .5f), new Color(150, 180, 240) * 0.4f, 1.25f * randomScale);
            }

            float rotationSpeed = 0.0025f + Projectile.velocity.Length() / 80 * Projectile.spriteDirection;
            Projectile.rotation += rotationSpeed * rotRight;
            Projectile.velocity *= .96f;

            Lighting.AddLight(Projectile.Center, .3f, .6f, .6f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn2, 60);
        }
    }
}
