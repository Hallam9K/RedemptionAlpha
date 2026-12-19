using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.CursedShinkite
{
    [AutoloadEquip(EquipType.Body)]
    public class CursedShinkiteBody : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 26;
            Item.value = Item.buyPrice(0, 5, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.vanity = true;
        }
    }
}