using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Vorti
{
    [AutoloadEquip(EquipType.Head)]
    public class VortiHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = true;
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            ArmorIDs.Head.Sets.DrawHatHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 22;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 16;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MagicDamageClass>() += .1f;
            player.GetCritChance<MagicDamageClass>() += 10;
            player.statManaMax2 += 80;
            player.RedemptionPlayerBuff().vortiHead = true;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<VortiRobes>() && legs.type == ItemType<VortiPants>();
        }
        public override void UpdateArmorSet(Player player)
        {
            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Vorti", keybind, ElementID.CelestialS);
            }
            player.RedemptionPlayerBuff().vortiBonus = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Celestial] += 0.1f;
            for (int i = 1; i <= 14; i++)
                player.RedemptionPlayerBuff().ElementalResistance[i] += 0.1f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<GildedStar>(), 8)
                .AddIngredient(ItemID.Silk, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}