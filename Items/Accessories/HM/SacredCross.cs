using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.HM
{
    [AutoloadEquip(EquipType.Neck)]
    public class SacredCross : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.HolyS, ElementID.ShadowS);
        public override void SetStaticDefaults()
        {
            ElementID.ItemHoly[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 46;
            Item.value = Item.sellPrice(0, 2, 80, 0);
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CrossNecklace)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddIngredient<LostSoul>(10)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            modPlayer.ElementalDamage[ElementID.Holy] += 0.05f;
            modPlayer.ElementalResistance[ElementID.Shadow] += 0.05f;
            player.longInvince = true;
            modPlayer.sacredCross = true;
        }
    }
}
