using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Rarities;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class SkullOfBloodstone : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.BloodS);
        public override void SetDefaults()
        {
            Item.damage = 500;
            Item.width = 32;
            Item.height = 34;
            Item.value = Item.sellPrice(0, 25);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.accessory = true;
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 5;
            return true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().skullOfBloodstone = true;
            if (player.ownedProjectileCounts[ProjectileType<SkullOfBloodstone_Proj>()] == 0)
                Projectile.NewProjectile(Item.GetSource_FromThis(), player.Center, Vector2.Zero, ProjectileType<SkullOfBloodstone_Proj>(), 500, 0, player.whoAmI);
        }
    }
    public class SkullOfBloodstone_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
        }
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            Projectile.timeLeft = 2;
            if (Owner.dead || !Owner.active || !Owner.RedemptionPlayerBuff().skullOfBloodstone)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter;

            foreach (NPC target in Main.ActiveNPCs)
            {
                if (!target.active || target.dontTakeDamage || target.friendly || target.lifeMax <= 5 || target.Redemption().invisible || target.immortal)
                    continue;

                if (Collision.CanHitLine(playerCenter, 0, 0, target.Center, 0, 0) && MiscHelper.OnScreen(target.Center - Main.screenPosition))
                {
                    if (Projectile.localNPCImmunity[target.whoAmI] <= 0)
                    {
                        BaseAI.DamageNPC(target, Projectile.damage, 0, Projectile);
                        target.immune[Projectile.owner] = 0;
                    }
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.localNPCImmunity[target.whoAmI] = 30;

            float direction = Owner.Center.X < target.Center.X ? 1 : -1;
            Vector2 dir = Vector2.UnitX.RotatedBy(-0.5f * direction) * direction;
            for (int i = 0; i < 8; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 4f) * 4;
                Vector2 position = target.Center - dir * 6;
                RedeParticleManager.CreateSharpParticle(position, dir.RotatedBy(randomRotation) * randomVel, 1, new Color(85, 20, 20), 12, 0.98f, gravity: 1);
            }
            RedeParticleManager.CreateSlashParticle(target.Center + dir.RotatedBy(0.35f) * 5, dir.RotatedBy(0.35f) * 15, .75f, new Color(85, 20, 20), 12, 255, target);
            RedeParticleManager.CreateSlashParticle(target.Center + dir.RotatedBy(0) * 5, dir.RotatedBy(0) * 25, .75f, new Color(85, 20, 20), 12, 255, target);
            RedeParticleManager.CreateSlashParticle(target.Center + dir.RotatedBy(-0.35f) * 5, dir.RotatedBy(-0.35f) * 15, .75f, new Color(85, 20, 20), 12, 255, target);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            List<float> classList =
            [
                Owner.GetTotalDamage(DamageClass.Melee).Additive * Owner.GetTotalDamage(DamageClass.Melee).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Ranged).Additive * Owner.GetTotalDamage(DamageClass.Ranged).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Magic).Additive * Owner.GetTotalDamage(DamageClass.Magic).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Summon).Additive * Owner.GetTotalDamage(DamageClass.Summon).Multiplicative,
                Owner.GetTotalDamage(GetInstance<RitualistClass>()).Additive * Owner.GetTotalDamage(GetInstance<RitualistClass>()).Multiplicative
            ];
            float maxBonus = classList.Max();
            modifiers.FinalDamage.Base *= maxBonus;
        }
    }
}