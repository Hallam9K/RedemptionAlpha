using Redemption.Buffs.Debuffs;
using Redemption.Buffs.Minions;
using Redemption.Buffs.Tooltips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Projectiles.Minions.MiniWitness;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class CinderGazerStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;

            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 175;
            Item.DamageType = DamageClass.Summon;
            Item.width = 70;
            Item.height = 66;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 1;
            Item.value = Item.sellPrice(0, 20, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.UseSound = SoundID.Item44;
            Item.autoReuse = false;
            Item.buffType = BuffType<MiniWitnessBuff>();
            Item.shoot = ProjectileType<MiniWitness>();
            if (Item.type == ItemType<CinderGazerStaff>())
                Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<AttunementBuff_CinderChorus>());
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DemonFlameDebuff>());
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

            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.PostML.Shinkite>(16)
                .AddCondition(RedeConditions.ForgedByHollowfire)
                .Register();
        }
    }
    public class CinderGazerStaff_Anrthre : CinderGazerStaff
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
        }
        public override void AddRecipes() { }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);

            var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer, 0, 1);
            projectile.originalDamage = Item.damage;

            return false;
        }
    }
    public class CinderGazerStaff_DemonSpirit : CinderGazerStaff
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.UseSound = SoundID.DD2_DefenseTowerSpawn;
            Item.sentry = true;
        }
        public override void AddRecipes() { }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);

            var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer, 0, 2);
            projectile.originalDamage = Item.damage;
            projectile.timeLeft = Projectile.SentryLifeTime;

            player.UpdateMaxTurrets();
            return false;
        }
    }
    public class CinderGazerStaff_Yapper : CinderGazerStaff
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
        }
        public override void AddRecipes() { }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);

            var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer, 0, 3);
            projectile.originalDamage = Item.damage;
            projectile.minionSlots = 1f;

            return false;
        }
    }
}