using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.DemonDealer
{
    [AutoloadEquip(EquipType.Body)]
    public class DemonDealerJacket : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 24;
            Item.value = Item.buyPrice(0, 5, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.vanity = true;
        }
    }
}