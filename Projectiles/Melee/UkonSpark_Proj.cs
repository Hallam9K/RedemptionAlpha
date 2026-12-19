using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Projectiles.Melee;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Melee
{
    public class UkonSpark_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Ukon Spark");
            ElementID.ProjThunder[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 120;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 7;
        }
        public override void AI()
        {
            if (Main.rand.NextBool(6))
            {
                for (int i = 0; i < 2; i++)
                    DustHelper.DrawParticleElectricity(Projectile.Center, Projectile.Center + RedeHelper.PolarVector(Main.rand.Next(40, 81), RedeHelper.RandomRotation()), .5f, 10, 0.2f);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 300);
        }
    }
}

public class UkonSpark_Proj_Axe : UkonSpark_Proj
{
    public override LocalizedText DisplayName => GetInstance<UkonSpark_Proj>().DisplayName;

    public override void SetDefaults()
    {
        base.SetDefaults();

        Projectile.usesIDStaticNPCImmunity = false;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 5;
        Projectile.timeLeft = 60;
        Projectile.noEnchantmentVisuals = true;
    }
}