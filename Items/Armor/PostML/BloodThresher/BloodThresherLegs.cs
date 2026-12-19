using Redemption.DamageClasses;
using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.BloodThresher
{
    [AutoloadEquip(EquipType.Legs)]
    public class BloodThresherLegs : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<KingdomRarity>();
            Item.defense = 23;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .12f;
            player.GetCritChance<RitualistClass>() += 15;
        }
    }
}
