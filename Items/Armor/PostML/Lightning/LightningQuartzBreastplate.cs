using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Lightning
{
    [AutoloadEquip(EquipType.Body)]
    public class LightningQuartzBreastplate : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 28;
            Item.value = Item.sellPrice(0, 7, 50, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 32;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RangedDamageClass>() += .15f;
            player.GetCritChance<RangedDamageClass>() += 12;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
    }
}