using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Shinkite
{
    [AutoloadEquip(EquipType.Head)]
    public class ShinkiteHelmet : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 36;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 26;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeDamageClass>() += .30f;
            player.GetCritChance<MeleeDamageClass>() += 20;
            player.RedemptionPlayerBuff().shinkiteHead = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.PostML.Shinkite>(12)
                .AddCondition(RedeConditions.ForgedByHollowfire)
                .Register();
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<ShinkiteChestplate>() && legs.type == ItemType<ShinkiteLeggings>();
        }
        public override void UpdateArmorSet(Player player)
        {
            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Shinkite", keybind, ElementID.FireS, ElementID.HolyS);
            }
            player.RedemptionPlayerBuff().MetalSet = true;
            player.RedemptionPlayerBuff().shinkiteBonus = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Fire] += 0.1f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Holy] += 0.2f;
        }
    }
}
