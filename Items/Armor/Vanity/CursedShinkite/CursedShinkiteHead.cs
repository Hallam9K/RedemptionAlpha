using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.CursedShinkite
{
    [AutoloadEquip(EquipType.Head)]
    public class CursedShinkiteHead : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 24;
            Item.value = Item.buyPrice(0, 5, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.vanity = true;
        }
    }
}