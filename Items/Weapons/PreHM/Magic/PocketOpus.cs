using Redemption.Globals;
using Redemption.Projectiles.Melee;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Magic
{
    public class PocketOpus : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemHoly[Type] = true;
            ElementID.ItemArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50, 0);

            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.UseSound = SoundID.Item101.WithVolumeScale(0.7f).WithPitchOffset(0.1f);
            Item.autoReuse = true;

            Item.DamageType = DamageClass.Magic;
            Item.damage = 10;
            Item.mana = 5;
            Item.knockBack = 3;
            Item.noMelee = true;

            Item.shootSpeed = 1;
            Item.shoot = ProjectileType<Lightmass>();
        }
        public override bool MagicPrefix() => true;
        public override void UpdateInventory(Player player)
        {
            if (!RedeWorld.pocketOpusGiven && player.whoAmI == Main.myPlayer && !Main.dedServ)
            {
                RedeWorld.pocketOpusGiven = true;
                RedeWorld.SyncData();
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            RedeDraw.SpawnExplosion(player.Center, Color.White, 6, 0, scale: 1, noDust: true, tex: "Redemption/Textures/HolyGlow3");

            int amount = Main.rand.Next(1, 3) + RedeWorld.GetAlignment();
            if (amount <= 0)
                amount = 1;

            for (int i = 0; i < amount; i++)
            {
                int p = Projectile.NewProjectile(source, position, new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-5, -3)), ProjectileType<Lightmass>(), damage, knockback, player.whoAmI);
                Main.projectile[p].DamageType = DamageClass.Magic;
                Main.projectile[p].tileCollide = true;
            }
            return false;
        }
    }
}