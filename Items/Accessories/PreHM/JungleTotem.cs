using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class JungleTotem : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS, ElementID.PoisonS);

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 38;
            Item.value = Item.sellPrice(0, 0, 66, 0);
            Item.rare = ItemRarityID.Green;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<RitualistPlayer>().jungleTotem = true;
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            modPlayer.ElementalDamage[ElementID.Arcane] += 0.08f;
            modPlayer.ElementalDamage[ElementID.Poison] += 0.08f;
        }
    }
}