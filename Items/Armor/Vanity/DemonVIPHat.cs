using Redemption.Rarities;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity
{
    [AutoloadEquip(EquipType.Head)]
    public class DemonVIPHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            ArmorIDs.Head.Sets.DrawHatHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 18;
            Item.vanity = true;
            Item.value = Item.buyPrice(0, 40, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}