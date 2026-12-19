using Redemption.Globals;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class ScarletSkewer : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.Spears[Item.type] = true;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 54;
            Item.height = 72;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(gold: 10);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;

            // Weapon Properties
            Item.damage = 400;
            Item.knockBack = 7.2f;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;
            Item.channel = true;

            // Projectile Properties
            Item.shootSpeed = 3.7f;
            Item.shoot = ProjectileType<ScarletSkewer_Proj>();
        }
        public override bool MeleePrefix() => true;
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[ProjectileType<ScarletSkewer_Proj2>()] < 1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BloodstainedPike>()
                .AddIngredient<AncientSlate>(50)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}