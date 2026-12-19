using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    [AutoloadEquip(EquipType.Back)]
    public class ScarletRib : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.EarthS, ElementID.BloodS);
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 30;
            Item.value = Item.buyPrice(0, 35, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.accessory = true;
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 3;
            return true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<ScarletRibEnchantPlayer>().Active = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Blood] += 0.15f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Blood] += 0.15f;
        }
    }
    public class ScarletRibEnchantPlayer : ModPlayer
    {
        public bool Active = false;
        public override void ResetEffects()
        {
            Active = false;
        }

        public override void MeleeEffects(Item item, Rectangle hitbox)
        {
            if (Active && item.HasElement(ElementID.Earth) && !item.noMelee && !item.noUseGraphic)
            {
                if (Main.rand.NextBool(5))
                {
                    Dust dust = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.Blood);
                    dust.velocity *= 0.5f;
                }
            }
        }

        public override void EmitEnchantmentVisualsAt(Projectile projectile, Vector2 boxPosition, int boxWidth, int boxHeight)
        {
            if (Active && projectile.HasElement(ElementID.Earth) && !projectile.noEnchantments && projectile.owner == Player.whoAmI && projectile.friendly && !projectile.hostile && projectile.alpha < 255)
            {
                if (Main.rand.NextBool(5))
                {
                    Dust dust = Dust.NewDustDirect(boxPosition, boxWidth, boxHeight, DustID.Blood);
                    dust.velocity *= 0.5f;
                }
            }
        }
    }
}
