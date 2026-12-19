using Redemption.BaseExtension;
using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class PotOfAshes : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 42;
            Item.value = Item.sellPrice(0, 15);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().potOfAshes = true;
            player.Redemption().cruxSpiritCDMultiplier *= .5f;
            player.maxMinions -= 3;
        }
    }
}