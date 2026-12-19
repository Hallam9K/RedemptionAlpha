using Redemption.Buffs;
using Redemption.Buffs.Tooltips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.HM;
using Redemption.Items.Weapons.PreHM.Magic;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class WaterRelicWeapon : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ElementID.ItemWater[Type] = true;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 74;
            Item.height = 74;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 5, 50);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 24;
            Item.useTime = 24;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 68;
            Item.knockBack = 6;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;
            Item.channel = true;

            // Projectile Properties
            Item.shootSpeed = 3.7f;
            Item.shoot = ProjectileType<WaterRelicWeapon_Proj>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ParryTooltipBuff>());
            if (Item.type == ItemType<WaterRelicWeapon>())
                Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<AttunementBuff_Euri>());
        }
        public override bool MeleePrefix() => true;
        public override bool AltFunctionUse(Player player) => !player.immune && !player.HasBuff<EuriBuff>();
        private int swingType;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 3);
                return false;
            }
            switch (swingType)
            {
                default:
                    swingType = 0;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0);
                    break;
                case 0:
                    swingType++;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1);
                    break;
                case 1:
                    swingType++;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1);
                    break;
                case 2:
                    swingType++;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 2);
                    break;
            }
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<WaterRelicFragment1>())
                .AddIngredient(ItemType<WaterRelicFragment2>())
                .AddCondition(RedeConditions.RepairedByFallen)
                .Register();
        }
        private static readonly int[] unwantedPrefixes = new int[] { PrefixID.Terrible, PrefixID.Dull, PrefixID.Shameful, PrefixID.Annoying, PrefixID.Broken, PrefixID.Damaged, PrefixID.Shoddy, PrefixID.Weak, PrefixID.Slow, PrefixID.Sluggish, PrefixID.Lazy, PrefixID.Annoying, PrefixID.Tiny, PrefixID.Terrible, PrefixID.Small, PrefixID.Unhappy };
        public override bool AllowPrefix(int pre)
        {
            if (Array.IndexOf(unwantedPrefixes, pre) > -1)
                return false;
            return true;
        }
    }
    public class WaterRelicWeapon_Hydrophobic : WaterRelicWeapon
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = Item.height = 86;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.damage = 76;
            Item.knockBack = 7;
        }
        public override void AddRecipes() { }
        public override bool AltFunctionUse(Player player) => !player.immune;
        private int swingType;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 3, 0, 1);
                return false;
            }
            switch (swingType)
            {
                default:
                    swingType = 0;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, 0, 1);
                    break;
                case 0:
                    swingType++;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1, 0, 1);
                    break;
                case 1:
                    swingType++;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1, 0, 1);
                    break;
                case 2:
                    swingType++;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 2, 0, 1);
                    break;
            }
            return false;
        }
    }
}