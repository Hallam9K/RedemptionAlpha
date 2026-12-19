using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.DemonYapper
{
    [AutoloadEquip(EquipType.Body)]
    public class DemonYapperRobes : ModItem
    {
        public override void Load()
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Legs}", EquipType.Legs, this);
        }
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 34;
            Item.vanity = true;
            Item.value = Item.buyPrice(0, 10, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
        {
            robes = true;
            equipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }
    }
}