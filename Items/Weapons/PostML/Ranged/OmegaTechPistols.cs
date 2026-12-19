using Redemption.Buffs.Debuffs;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Rarities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class OmegaTechPistols : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<HyperCleaver>();
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 580;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 48;
            Item.height = 30;
            Item.useTime = 7;
            Item.useAnimation = 7;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 3;
            Item.value = Item.sellPrice(0, 30, 0, 0);
            Item.rare = RarityType<GirusRarity>();
            Item.UseSound = SoundID.Item41;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 10;
            Item.useAmmo = AmmoID.Bullet;
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 2;
            return true;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanConsumeAmmo(Item ammo, Player player) => player.ItemUsesThisAnimation != 0 && player.altFunctionUse != 2;
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2 && (player.ownedProjectileCounts[ProjectileType<OmegaTechPistols_Proj>()] > 0 || player.HasBuff<OmegaPistolTossDebuff>()))
                return false;
            return true;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ProjectileType<OmegaTechPistols_Held>();
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2 && player.ownedProjectileCounts[ProjectileType<OmegaTechPistols_Proj>()] == 0)
            {
                SoundEngine.PlaySound(SoundID.Item7, player.Center);
                float dir = player.velocity.X > 0 ? 1 : -1;
                float speed = MathF.Abs(player.velocity.X);
                float velX = speed < 3 ? Main.rand.NextFloat(-3, 3) : Main.rand.NextFloat(3, 3 + speed * 0.2f) * dir;
                Projectile.NewProjectile(source, position, new Vector2(velX, -10), ProjectileType<OmegaTechPistols_Proj>(), 0, 0, player.whoAmI, -player.direction);
                return false;
            }
            if (player.ownedProjectileCounts[ProjectileType<OmegaTechPistols_Proj>()] == 0)
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1);
            return true;
        }
    }
}
