using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class ClockworkInfusionStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 800;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 40;
            Item.width = 60;
            Item.height = 60;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 30);
            Item.useTime = 20;
            Item.useAnimation = 60;
            Item.reuseDelay = 40;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 2;
            Item.UseSound = SoundID.Item149;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<CogworkFly_Proj>();
            Item.shootSpeed = 15f;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            SoundEngine.PlaySound(SoundID.Item149);
            position += RedeHelper.PolarVector(Main.rand.Next(100, 201), RedeHelper.RandomRotation());
            velocity *= 0;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(7)
                .AddIngredient<AncientAlloy>(13)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
}