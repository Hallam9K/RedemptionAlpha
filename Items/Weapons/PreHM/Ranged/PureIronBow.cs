using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PreHM;
using Redemption.Particles;
using Redemption.Projectiles.Magic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ranged
{
    public class PureIronBow : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.IceS);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 22;
            Item.height = 54;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 20;
            Item.knockBack = 1;
            Item.DamageType = DamageClass.Ranged;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 14f;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.useAmmo = AmmoID.Arrow;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<PureChillDebuff>());
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<PureIronAlloy>(), 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-2, 0);
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (type == ProjectileID.WoodenArrowFriendly)
                type = ProjectileID.FrostburnArrow;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.IceMist with { Volume = .4f, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, player.position);
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            proj.GetGlobalProjectile<PureIronBow_GlobalArrow>().ShotFrom = true;
            proj.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Ice] = ElementID.AddElement;
            return false;
        }
    }
    public class PureIronBow_GlobalArrow : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool ShotFrom;
        public int mistTimer;
        public override void PostAI(Projectile projectile)
        {
            if (!ShotFrom)
                return;

            if (mistTimer++ % 3 == 0 && Main.rand.NextBool(2) && projectile.OwnedLocally)
                Projectile.NewProjectile(Entity.InheritSource(projectile), projectile.Center, new Vector2(Main.rand.NextFloat(-1, 1), 0), ProjectileType<Icefall_Mist>(), 0, 0, projectile.owner, 1, 1);

            if (mistTimer % 6 == 0)
                RedeParticleManager.CreateAdditiveGlowParticle(projectile.Center + projectile.velocity * Main.rand.NextFloat(), projectile.velocity.SafeNormalize(default), new(0.8f, 0.4f), new Color(150, 180, 240), 24, entity: projectile);
        }
        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (!ShotFrom)
                return;

            SoundEngine.PlaySound(CustomSounds.CrystalHit, projectile.position);
        }
    }
}