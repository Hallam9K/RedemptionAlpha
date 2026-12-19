using Redemption.Rarities;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.DemonYapper
{
    [AutoloadEquip(EquipType.Head)]
    public class DemonYapperHood : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            ArmorIDs.Head.Sets.DrawHatHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.vanity = true;
            Item.value = Item.buyPrice(0, 10, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}