using Redemption.BaseExtension;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class SilverwoodHourglass : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 46;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.consumable = true;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void GrabRange(Player player, ref int grabRange)
        {
            grabRange += 1800;
        }
        public override bool? UseItem(Player player)
        {
            if (!player.Redemption().usedHourglass)
            {
                player.Redemption().usedHourglass = true;
                player.Redemption().passiveEffectsUISeen = false;
            }
            player.Redemption().hourglassReduce = true;
            SoundEngine.PlaySound(SoundID.Item43, player.position);
            return true;
        }
    }
}