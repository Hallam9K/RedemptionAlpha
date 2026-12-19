using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.DemonDealer
{
    [AutoloadEquip(EquipType.Legs)]
    public class DemonDealerSkirt : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 30;
            Item.value = Item.buyPrice(0, 5, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.vanity = true;
        }
    }
}