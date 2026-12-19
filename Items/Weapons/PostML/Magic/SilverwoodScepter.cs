using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class SilverwoodScepter : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 60;
            Item.useTime = 60;
            Item.reuseDelay = 40;
            Item.shootSpeed = 0f;
            Item.knockBack = 2f;
            Item.width = 64;
            Item.height = 60;
            Item.damage = 350;
            Item.UseSound = CustomSounds.WorldTree;
            Item.mana = 50;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 10);
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.autoReuse = true;
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ProjectileType<SilverwoodScepter_Tree>();

            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BrokenArmorDebuff>());
        }
        public override bool CanUseItem(Player player)
        {
            Tile tile = Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY);
            if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileCut[tile.TileType])
                return false;

            return player.ownedProjectileCounts[ProjectileType<SilverwoodScepter_HoldOut>()] <= 0;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = Main.MouseWorld;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, ProjectileType<SilverwoodScepter_HoldOut>(), damage, knockback, player.whoAmI);
            return true;
        }
    }
    public class SilverwoodScepter_HoldOut : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Magic/SilverwoodScepter";
        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 60;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.noItems || player.CCed || !player.channel || player.dead || !player.active)
                Projectile.Kill();
            if (Projectile.ai[0]++ > 0 && player.ownedProjectileCounts[ProjectileType<SilverwoodScepter_Tree>()] == 0)
                Projectile.Kill();

            float num = MathHelper.ToRadians(0f);
            Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, true);
            if (Projectile.spriteDirection == -1)
                num = MathHelper.ToRadians(90f);

            Vector2 focus = default;
            int tree = -1;
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (proj.owner != player.whoAmI || proj.type != ProjectileType<SilverwoodScepter_Tree>())
                    continue;

                tree = proj.whoAmI;
                break;
            }
            if (tree >= 0)
                focus = Main.projectile[tree].Center;

            ProjHelper.HoldOutProjBasics(Projectile, player, vector, focus);
            Projectile.position = player.RotatedRelativePoint(player.MountedCenter + RedeHelper.PolarVector(30, Projectile.velocity.ToRotation()), true) - Projectile.Size / 2f;
            Projectile.rotation = Projectile.velocity.ToRotation() + num + MathHelper.PiOver4;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            player.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);
        }
    }
}