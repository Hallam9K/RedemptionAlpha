using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Items.Materials.PreHM;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class GraveSteelSecespita : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Grave Steel Secespita");
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 28;
            Item.height = 28;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 25);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.damage = 17;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<GraveSteelSecespita_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.6f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<GraveSteelAlloy>(), 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class GraveSteelSecespita_Slash : RitDaggerProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/WornDagger_Slash";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.scale = 1f;
            slashLength = 100;
            slicePitch = .1f;
            particleColor = Color.DimGray;
            particleScale = 1;
            dustType = 228;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            damageReduction += 0.1f;
            modifiers.FinalDamage *= (1 - damageReduction);
        }

    }
}
