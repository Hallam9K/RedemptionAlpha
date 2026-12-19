using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.BewitchingImp
{
    [AutoloadEquip(EquipType.Body)]
    public class BewitchingImpDress : ModItem
    {
        public override void Load()
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Legs}", EquipType.Legs, this);
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.vanity = true;
            Item.value = Item.buyPrice(0, 10, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
        {
            robes = true;
            if (male) equipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
            if (!male) equipSlot = Redemption.bewitchingImpFemLegID;
        }
    }
}