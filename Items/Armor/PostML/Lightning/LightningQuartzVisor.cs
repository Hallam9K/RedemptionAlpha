using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Rarities;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Lightning
{
    [AutoloadEquip(EquipType.Head)]
    public class LightningQuartzVisor : ModItem
    {
        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Head_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 18;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<LightningQuartzBreastplate>() && legs.type == ItemType<LightningQuartzLeggings>();
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RangedDamageClass>() += .2f;
            player.GetCritChance<RangedDamageClass>() += 10;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = player.HasBuff(BuffType<LightningChargedBuff>());
        }
        public override void UpdateArmorSet(Player player)
        {
            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.LightningQuartz", keybind, ElementID.EarthS, ElementID.ThunderS);
            }
            player.RedemptionPlayerBuff().lightningBonus = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Earth] += 0.10f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Thunder] += 0.15f;
            player.GetModPlayer<EnergyPlayer>().energyRegen += 20;

            if (player.HasBuff(BuffType<ThunderBoltChargedBuff>()))
                player.RedemptionPlayerBuff().ElementalResistance[ElementID.Thunder] += 0.85f;
        }
    }
}