using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.Wisp
{
    [AutoloadEquip(EquipType.Head)]
    public class WispHead : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 36;
            Item.value = Item.sellPrice(gold: 7);
            Item.rare = ItemRarityID.Yellow;
            Item.defense = 19;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<WispChestplate>() && legs.type == ItemType<WispLeggings>();
        }
        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = true;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .1f;
            player.GetCritChance<RitualistClass>() += 5;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Wisp", ElementID.ArcaneS);
            player.RedemptionPlayerBuff().statSpiritScale += .1f;
            player.GetModPlayer<RitualistPlayer>().wispBonus = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Arcane] += 0.2f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Arcane] -= 0.15f;
            Item.GetGlobalItem<RedeExtraTooltip>().ArmorBonusEffect.Add(BuffType<Spooked>());
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 8)
                .AddIngredient<LostSoul>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
