using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Shade
{
    [AutoloadEquip(EquipType.Head)]
    public class ShadeHead : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<SoullessRarity>();
            Item.defense = 24;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<ShadeBody>() && legs.type == ItemType<ShadeLeggings>();
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .10f;
            player.GetCritChance<RitualistClass>() += 15;
        }

        public override void UpdateArmorSet(Player player)
        {
            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Shade", keybind, ElementID.ShadowS);
            }
            player.RedemptionPlayerBuff().statSpiritScale += .12f;
            player.GetModPlayer<RitualistPlayer>().shadeBonus = true;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Shadow] += 0.20f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<Shadesoul>(3)
            .AddIngredient<VesselFragment>(20)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
        }
    }
}
