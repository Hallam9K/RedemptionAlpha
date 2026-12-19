using Redemption.BaseExtension;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class SpiritBanjo : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 38;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.consumable = true;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override bool? UseItem(Player player)
        {
            if (!player.Redemption().usedSpiritBanjo)
            {
                player.Redemption().usedSpiritBanjo = true;
                player.Redemption().passiveEffectsUISeen = false;
            }
            player.Redemption().spiritBanjo = !player.Redemption().spiritBanjo;
            SoundEngine.PlaySound(SoundID.Item43, player.position);
            SoundEngine.PlaySound(CustomSounds.Banjo.WithPitchOffset(-0.5f), player.position);
            return true;
        }
    }
}