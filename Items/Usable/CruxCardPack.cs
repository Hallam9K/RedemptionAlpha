using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class CruxCardPack : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 42;
            Item.maxStack = 1;
            Item.value = Item.buyPrice(0, 15, 0, 0);
            Item.rare = ItemRarityID.LightRed;
            Item.useAnimation = 45;
            Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item92;
            Item.consumable = true;
        }
        public override bool? UseItem(Player player)
        {
            if (player.Redemption().cruxPack)
                return null;

            if (!player.Redemption().usedCruxPack)
            {
                player.Redemption().usedCruxPack = true;
                player.Redemption().passiveEffectsUISeen = false;
            }
            player.Redemption().cruxPack = true;
            return true;
        }
    }
}