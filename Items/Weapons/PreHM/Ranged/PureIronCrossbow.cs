using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Projectiles.Ranged;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ranged
{
    public class PureIronCrossbow : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Pure-Iron Crossbow");
            /* Tooltip.SetDefault("Replaces arrows with frigid bolts that stick to enemies and eventually cause a frosty eruption\n" +
                "The eruption's damage increases for each bolt stuck to the target and can freeze most enemies" +
                "\nEnemies with knockback immunity cannot be frozen"); */
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 72;
            Item.height = 26;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 44;
            Item.useAnimation = 44;
            Item.UseSound = SoundID.Item89;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 45;
            Item.knockBack = 2;
            Item.DamageType = DamageClass.Ranged;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 7;
            Item.shoot = ProjectileType<FrigidBolt>();
            Item.useAmmo = AmmoID.Arrow;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<PureChillDebuff>());
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<IceFrozen>());
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = Item.shoot;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-4, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ElderWoodCrossbow>()
                .AddCondition(RedeConditions.ForgedByCalavia)
                .Register();
        }
    }
}