using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class Chernobyl_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = 16f;
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 310f;
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 17f;

            ElementID.ProjFire[Type] = true;
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            if (Main.rand.NextBool(5))
            {
                for (int i = 0; i < 2; i++)
                {
                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    float length = Main.rand.Next(50, 81);
                    Vector2 vel = Vector2.One.RotatedBy(angle);
                    Vector2 pos = Projectile.Center + vel * length;
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(Main.rand.NextFloat(2, 6), 0.05f), Color.GreenYellow, 60, 1);
                }
            }
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.active || npc.friendly || (player.dontHurtCritters && npc.lifeMax <= 5))
                    continue;

                if (Projectile.DistanceSQ(npc.Center) > 200 * 200)
                    continue;

                npc.AddBuff(BuffType<BileDebuff>(), 180);
            }
            return true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            RedeHelper.NPCRadiusDamage(Projectile.Center, 50, Projectile, Projectile.damage, Projectile.knockBack, Projectile.CritChance, Projectile.localNPCHitCooldown, false);
            SoundEngine.PlaySound(SoundID.Item14, target.position);
            for (int i = 0; i < 4; i++)
            {
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 1.5f, Color.GreenYellow, 15, 0, ParticleBehaviors.ParticleFlags.Fading);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.One.RotateRandom(6.28f) * 2, Vector2.One * 1.5f, Color.GreenYellow, 20, 1, ParticleBehaviors.ParticleFlags.Basic);
            }
            for (int i = 0; i < 2; i++)
            {
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                float length = Main.rand.Next(50, 81);
                Vector2 vel = Vector2.One.RotatedBy(angle);
                Vector2 pos = Projectile.Center + vel * length;
                RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(Main.rand.NextFloat(2, 6), 0.05f), Color.GreenYellow, 60, 1);
            }
        }
    }
}