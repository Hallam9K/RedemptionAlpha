using Redemption.BaseExtension;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class LuckyTalisman : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 48;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.consumable = true;
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override bool? UseItem(Player player)
        {
            if (player.Redemption().luckyTalisman)
                return null;

            if (!player.Redemption().usedLuckyTalisman)
            {
                player.Redemption().usedLuckyTalisman = true;
                player.Redemption().passiveEffectsUISeen = false;
            }

            player.Redemption().luckyTalisman = true;
            SoundEngine.PlaySound(SoundID.Item43, player.position);
            return true;
        }
    }
}