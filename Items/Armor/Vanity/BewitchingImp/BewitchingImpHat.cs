using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.BewitchingImp
{
    [AutoloadEquip(EquipType.Head)]
    public class BewitchingImpHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            ArmorIDs.Head.Sets.DrawHatHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 24;
            Item.vanity = true;
            Item.value = Item.buyPrice(0, 10, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}