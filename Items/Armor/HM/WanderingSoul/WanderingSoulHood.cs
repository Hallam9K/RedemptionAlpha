using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.WanderingSoul
{
    [AutoloadEquip(EquipType.Head)]
    public class WanderingSoulHood : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            ArmorIDs.Head.Sets.DrawHatHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 22;
            Item.value = Item.sellPrice(silver: 75);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 12;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<WanderingSoulTabard>() && legs.type == ItemType<WanderingSoulLeggings>();
        }
        public override void UpdateEquip(Player player)
        {
            player.RedemptionPlayerBuff().statSpiritScale += .03f;
            player.GetDamage<RitualistClass>() += .1f;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.WanderingSoul");
            player.GetModPlayer<RitualistPlayer>().wanderingSoulBonus = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LostSoul>(8)
                .AddIngredient(ItemID.SoulofLight, 2)
                .AddIngredient(ItemID.SoulofNight, 2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
