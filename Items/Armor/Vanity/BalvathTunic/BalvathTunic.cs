using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.BalvathTunic
{
    [AutoloadEquip(EquipType.Body)]
    public class BalvathTunic : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = Item.buyPrice(0, 0, 10, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.vanity = true;
        }
    }
    [AutoloadEquip(EquipType.Body)]
    public class BalvathTunic2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = Item.buyPrice(0, 0, 10, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.vanity = true;
        }
    }
}