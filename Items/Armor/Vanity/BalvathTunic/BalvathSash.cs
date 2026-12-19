using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.BalvathTunic
{
    [AutoloadEquip(EquipType.Body)]
    public class BalvathSash : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 16;
            Item.value = Item.buyPrice(0, 0, 10, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.vanity = true;
        }
    }
    [AutoloadEquip(EquipType.Body)]
    public class BalvathSash2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 16;
            Item.value = Item.buyPrice(0, 0, 10, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.vanity = true;
        }
    }
}