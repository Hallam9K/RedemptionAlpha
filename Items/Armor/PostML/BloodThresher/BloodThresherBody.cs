using Redemption.DamageClasses;
using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.BloodThresher
{
    [AutoloadEquip(EquipType.Body)]
    public class BloodThresherBody : ModItem
    {
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 24;
            Item.value = Item.sellPrice(0, 7, 95, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.defense = 48;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .15f;
        }
    }
}
