using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles.Ritualist;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class AntlerAthame : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 36;
            Item.height = 36;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 9);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 70;
            Item.damage = 55;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<AntlerAthame_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity = velocity.RotatedByRandom(0.2f);
        }
    }
    public class AntlerAthame_Slash : RitDaggerProjectile
    {
        private bool iceMist;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjIce[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.scale = 2f;
            squish = 0.4f;
            squishSpeed = 0.04f;
            slicePitch = .1f;
            slashLength = 260;
            particleColor = Color.SkyBlue;
            particleScale = 1;
            dustType = 158;
        }
        public override void DaggerAI()
        {
            if (Projectile.OwnedLocally && Projectile.frame == 2 && !iceMist)
            {
                iceMist = true;
                Vector2 vel = Projectile.velocity * 10;
                Vector2 pos = Projectile.Center - vel * 20;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel.RotatedByRandom(0.3f), ProjectileType<AntlerAthame_Ice>(), Projectile.damage / 2, 0, Main.myPlayer);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
    }
}
