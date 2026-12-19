using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Lightning
{
    [AutoloadEquip(EquipType.Legs)]
    public class LightningQuartzLeggings : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 26;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 25;
        }
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed *= 1.35f;
            player.GetCritChance<RangedDamageClass>() += 15;
        }
    }
}