using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class OnyxwoodBow : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 115;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 28;
            Item.height = 54;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3;
            Item.value = Item.sellPrice(0, 0, 2, 0);
            Item.rare = RarityType<SoullessRarity>();
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 13f;
            Item.useAmmo = AmmoID.Arrow;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity.RotatedByRandom(.03f) * .9f, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(source, position, velocity.RotatedByRandom(.03f) * .8f, type, damage, knockback, player.whoAmI);
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Onyxwood>(), 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}