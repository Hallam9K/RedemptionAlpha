using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class JudgementCross : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 370;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 40;
            Item.width = 32;
            Item.height = 36;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.knockBack = 3;
            Item.value = Item.sellPrice(0, 30);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.shootSpeed = 0;
            Item.shoot = ProjectileType<JudgementCross_Proj>();
            Item.UseSound = CustomSounds.JudgmentCross.WithVolumeScale(.4f);
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = Main.MouseWorld;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, i);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Divinity>())
                .AddIngredient(ItemType<HikariteAlloy>(), 20)
                .AddTile(TileID.Bookcases)
                .Register();
        }
    }
}