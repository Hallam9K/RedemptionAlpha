using Redemption.Globals;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class EmeraldOpus : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<KingsEmeraldGreatblade>();
        }
        public override void SetDefaults()
        {
            Item.damage = 500;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 10;
            Item.width = 32;
            Item.height = 38;
            Item.useTime = 6;
            Item.useAnimation = 6;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.knockBack = 5;
            Item.value = Item.buyPrice(0, 30, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.shootSpeed = 20;
            Item.shoot = ProjectileType<EmeraldOpus_Proj1>();
            Item.UseSound = CustomSounds.Teleport1 with { Pitch = 0.4f };
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                type = ProjectileType<EmeraldOpus_Proj2>();
                if (player.ownedProjectileCounts[type] >= 1)
                {
                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile proj = Main.projectile[i];
                        if (!proj.active || proj.type != type || proj.owner != player.whoAmI || proj.ai[0] == 1)
                            continue;
                        proj.ai[0] = 1;
                        proj.netUpdate = true;
                    }
                }
                else
                    Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 1.2f), knockback, player.whoAmI);
                return false;
            }
            else
            {
                velocity = velocity.RotatedBy(Main.rand.NextFloat(-0.1f, 0.1f));
                type = ProjectileType<EmeraldOpus_Proj1>();
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            }
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = player.Center + RedeHelper.PolarVector(10, velocity.ToRotation());
        }
        public override float UseSpeedMultiplier(Player player)
        {
            return player.altFunctionUse == 2 ? 0.2f : 1;
        }
    }
}