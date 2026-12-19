using Redemption.Rarities;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.ImpTailor
{
    [AutoloadEquip(EquipType.Head)]
    public class ImpTailorHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            ArmorIDs.Head.Sets.DrawHatHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 20;
            Item.vanity = true;
            Item.value = Item.buyPrice(0, 20, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}