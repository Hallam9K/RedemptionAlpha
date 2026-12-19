using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class WickedGrimoire : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 650;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 10;
            Item.width = 30;
            Item.height = 36;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.knockBack = 5;
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<WickedGrimoire_Proj>();
            Item.UseSound = SoundID.Item105;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DemonFlameDebuff>());
        }
        public float distance;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            distance = (Main.MouseWorld - player.Center).Length();
            distance = MathHelper.Max(distance, 180);
            float numberProjectiles = 3;
            float rotation = MathHelper.ToRadians(35);
            float closeRotation = MathHelper.ToRadians(120);
            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1)));
                Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI, distance);
                Vector2 closePerturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-closeRotation, closeRotation, i / (numberProjectiles - 1)));
                Projectile.NewProjectile(source, position, closePerturbedSpeed, ProjectileType<WickedGrimoire_Proj_Alt>(), damage, knockback, player.whoAmI, distance);
            }
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = player.Center + RedeHelper.PolarVector(distance, velocity.ToRotation());
        }
        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[ProjectileType<WickedGrimoire_Proj>()] <= 2;
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.PostML.Shinkite>(12)
                .AddCondition(RedeConditions.ForgedByHollowfire)
                .Register();
        }
    }
}