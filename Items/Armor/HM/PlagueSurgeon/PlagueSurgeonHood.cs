using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.PlagueSurgeon
{
    [AutoloadEquip(EquipType.Head)]
    public class PlagueSurgeonHood : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            ArmorIDs.Head.Sets.DrawHatHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.value = Item.sellPrice(silver: 75);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 13;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<PlagueSurgeonVest>() && legs.type == ItemType<PlagueSurgeonLeggings>();
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .06f;
            player.GetCritChance<RitualistClass>() += 4;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.PlagueSurgeon");
            player.GetModPlayer<RitualistPlayer>().plagueSurgeonBonus = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.HM.Xenomite>(8)
                .AddIngredient<ToxicBile>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}