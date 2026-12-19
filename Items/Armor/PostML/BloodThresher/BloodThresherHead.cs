using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Rarities;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.BloodThresher
{
    [AutoloadEquip(EquipType.Head)]
    public class BloodThresherHead : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 26;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<KingdomRarity>();
            Item.defense = 38;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistDaggerClass>() += .4f;
            player.GetCritChance<RitualistClass>() += 15;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<BloodThresherBody>() && legs.type == ItemType<BloodThresherLegs>();
        }
        public override void UpdateArmorSet(Player player)
        {
            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.BloodThresher", keybind, ElementID.BloodS, ElementID.EarthS);
            }
            player.RedemptionRitualist().bloodThresherBonus = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Blood] += 0.10f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Blood] += 0.15f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Earth] += 0.15f;
        }
    }
}
