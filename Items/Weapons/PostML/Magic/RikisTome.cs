using Redemption.Globals;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class RikisTome : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.DamageType = DamageClass.MagicSummonHybrid;
            Item.mana = 50;
            Item.width = 30;
            Item.height = 36;
            Item.useTime = 50;
            Item.useAnimation = 50;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = false;
            Item.channel = true;
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.shootSpeed = 30;
            Item.shoot = ProjectileType<ArcaneBarrier_Proj>();
            Item.UseSound = CustomSounds.Magic2;
        }
    }
}