using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.FlockKeeper
{
    [AutoloadEquip(EquipType.Body)]
    public class FlockBody : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.IncludedCapeBack[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.flockCapeID;
            ArmorIDs.Body.Sets.IncludedCapeBackFemale[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.flockCapeID;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 22;
            Item.value = Item.sellPrice(0, 7, 50, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 22;
        }
        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 2;
            player.maxTurrets += 1;
            player.GetDamage(DamageClass.Summon) += .3f;
        }
    }
}