using Redemption.Buffs.Debuffs;
using Redemption.Globals.Items;
using Redemption.Items.Materials.HM;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Projectiles.Ranged;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ranged
{
    public class BileLauncher : ModItem
    {
        public override void SetStaticDefaults()
        {
            /* Tooltip.SetDefault("Charges up and releases a stream of radioactive gloop\n" +
                "Uses Toxic Grenades as ammo"); */
            ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 40;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 66;
            Item.height = 36;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 5;
            Item.value = Item.sellPrice(0, 6, 0, 0);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.NPCDeath13;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<BileLauncher_Gloop>();
            Item.shootSpeed = 5;
            Item.useAmmo = ItemID.Grenade;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<GreenRashesDebuff>());
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<GlowingPustulesDebuff>());
        }
        public override bool? CanChooseAmmo(Item ammo, Player player)
        {
            if (ammo.type != ItemType<ToxicGrenade>())
                return false;

            return null;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ProjectileType<BileLauncher_Proj>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Xenomite>(15)
                .AddIngredient<ToxicBile>(10)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
