using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles.Misc;
using Redemption.Rarities;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class CrackedDrillHead : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.EarthS);
        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.width = 28;
            Item.height = 42;
            Item.value = Item.sellPrice(0, 15);
            Item.rare = RarityType<KingdomRarity>();
            Item.accessory = true;
            Item.shoot = ProjectileType<SpiritDrillHead>();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().crackedDrillHead = true;
            player.GetArmorPenetration(DamageClass.Generic) += 50;
        }
    }
}