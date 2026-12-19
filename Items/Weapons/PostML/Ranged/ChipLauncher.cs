using Redemption.Items.Usable;
using Redemption.Projectiles.Ranged;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.GameContent.Generation.TrackGenerator;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class ChipLauncher : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 46;
            Item.height = 34;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 20);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 12;
            Item.useTime = 12;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 277;
            Item.knockBack = 2;
            Item.DamageType = DamageClass.Ranged;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 6;
            Item.shoot = ProjectileType<RuneChipBullet>();
            Item.useAmmo = ItemType<RuneChip>();
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int chipCount = player.CountItem(ItemType<RuneChip>(), 1000);
            int numberFrame = 0;
            if (chipCount >= 5)
                numberFrame++;
            if (chipCount >= 10)
                numberFrame++;
            if (chipCount >= 100)
                numberFrame++;
            if (chipCount >= 500)
                numberFrame++;
            if (chipCount >= 1000)
                numberFrame++;

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, numberFrame);
            return false;
        }
        public override float UseSpeedMultiplier(Player player)
        {
            int chipCount = player.CountItem(ItemType<RuneChip>(), 1000);
            float speedInc = 0;
            if (chipCount >= 5)
                speedInc += 0.1f;
            if (chipCount >= 10)
                speedInc += 0.1f;
            if (chipCount >= 100)
                speedInc += 0.4f;
            if (chipCount >= 500)
                speedInc += 0.4f;
            if (chipCount >= 1000)
                speedInc += 0.5f;

            return 1 + speedInc;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-4, 0);
        }
    }
}