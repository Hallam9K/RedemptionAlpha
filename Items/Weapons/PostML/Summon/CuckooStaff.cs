using Redemption.Buffs.Minions;
using Redemption.Items.Materials.PostML;
using Redemption.Projectiles.Minions;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class CuckooStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Cuckoo Staff");
            /*Tooltip.SetDefault("Summons a stationary clock that causes a shockwave every xx:00" +
                "\nEvery hour chime timestops enemies and hostile projectiles in the radius" +
                "\nHold the use button to charge up the clock" +
                "\nEach charge increases the speed the hands move" +
                "\nOnly one can be active at a time");*/
            Item.staff[Type] = true;
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 1000;
            Item.DamageType = DamageClass.Summon;
            Item.sentry = true;
            Item.width = 34;
            Item.height = 38;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 13;
            Item.value = Item.sellPrice(0, 30, 0, 0);
            Item.UseSound = SoundID.Item20;
            Item.noMelee = true;
            Item.autoReuse = false;
            Item.buffType = BuffType<ClockworkClockBuff>();
            Item.shoot = ProjectileType<ClockworkClock>();
            Item.shootSpeed = 0f;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = Main.MouseWorld;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);

            var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
            projectile.originalDamage = Item.damage;

            player.UpdateMaxTurrets();
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(6)
                .AddIngredient<AncientAlloy>(8)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
}
