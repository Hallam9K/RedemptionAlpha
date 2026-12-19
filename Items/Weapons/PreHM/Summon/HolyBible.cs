using Redemption.Buffs.Tooltips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Projectiles.Minions;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Summon
{
    public class HolyBible : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<ErhanMagnifyingGlass>();

            ElementID.ItemHoly[Type] = true;
            ElementID.ItemArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.DamageType = DamageClass.Summon;
            Item.width = 30;
            Item.height = 36;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1f;
            Item.value = Item.sellPrice(0, 0, 54, 0);
            Item.UseSound = SoundID.Item19;
            Item.autoReuse = false;
            Item.useTurn = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Blue;
            Item.shoot = ProjectileType<HolyBible_Proj>();
            Item.shootSpeed = 10;
            if (Item.type == ItemType<HolyBible>())
                Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<AttunementBuff_Bible>());
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
    }
    public class HolyBible_Spirit : HolyBible
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.sentry = true;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.shoot = ProjectileType<HolyBible_Spirit_Proj>();
            Item.shootSpeed = 10;
        }
        public override bool CanUseItem(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.ownedProjectileCounts[type] < 2)
            {
                var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
                projectile.originalDamage = Item.damage;
            }
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.ownedProjectileCounts[type] > 0)
            {
                int preExist = -1;
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != type)
                        continue;

                    preExist = proj.whoAmI;
                }
                if (preExist > -1)
                    Main.projectile[preExist].ai[2] = 1;
            }
        }
    }
    public class HolyBible_Force : HolyBible
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 20;
            Item.knockBack = 7f;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.shoot = ProjectileType<HolyBible_Proj>();
            Item.shootSpeed = 10;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer, 0, 0, 1);
            return false;
        }
    }
}
