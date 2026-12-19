using Redemption.Buffs.Minions;
using Redemption.Projectiles.Minions.BloodBeckoner;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class BloodBeckoner : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 4000;
            Item.DamageType = DamageClass.Summon;
            Item.width = 50;
            Item.height = 96;
            Item.useTime = 50;
            Item.useAnimation = 50;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 16;
            Item.value = Item.sellPrice(2, 0, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.UseSound = CustomSounds.ThrottlingGloom.WithPitchOffset(-0.5f).WithVolumeScale(0.6f);
            Item.autoReuse = false;
            Item.buffType = BuffType<BloodBeckonerBuff>();
            Item.shoot = ProjectileType<BloodBeckonerMinion>();
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] == 0 && player.maxMinions >= 10;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);

            var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
            projectile.originalDamage = Item.damage;

            return false;
        }
    }
}