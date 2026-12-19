using Redemption.Globals;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Melee
{
    public class CavalryLance : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToSpear(ProjectileType<CavalryLance_Proj>(), 1f, 19);
            Item.Size = new(54);
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.SetWeaponValues(8, 7f, 0);
            Item.SetShopValues(ItemRarityColor.Blue1, Item.buyPrice(0, 0, 35));
            Item.channel = true;
            Item.StopAnimationOnHurt = true;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.mount.Type == -1)
                return true;
            float speed = MathHelper.Max(player.mount.DashSpeed, player.mount.RunSpeed);
            Vector2 MyVelocity = (Main.MouseWorld - player.Center).SafeNormalize(-Vector2.UnitY) * speed;
            if (Math.Abs(player.velocity.X) < Math.Abs(MyVelocity.X))
                player.velocity.X = MyVelocity.X;

            return true;
        }
        public override bool MeleePrefix() => true;
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RedeRecipe.SilverRecipeGroup, 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            if (player.mount.Type != -1)
                damage.Flat += 8;
        }
    }
}
