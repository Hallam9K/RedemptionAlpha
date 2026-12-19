using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class Stethoscope : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 36;
            Item.value = Item.buyPrice(0, 4, 50, 0);
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;
        }
        public override void UpdateInfoAccessory(Player player)
        {
            player.GetModPlayer<RedeInfoPlayer>().showLifeRegen = true;
        }
    }
}