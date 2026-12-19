using Redemption.BaseExtension;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class CrystalMagnolia : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 48;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.consumable = true;
            Item.rare = RarityType<KingdomRarity>();
        }

        public override bool CanUseItem(Player player)
        {
            return player.ConsumedManaCrystals == Player.ManaCrystalMax;
        }

        public override bool? UseItem(Player player)
        {
            player.Redemption().manaStyle = 1;
            if (player.Redemption().crystalMagnolia)
                return null;

            player.UseManaMaxIncreasingItem(100);

            player.Redemption().crystalMagnolia = true;
            SoundEngine.PlaySound(SoundID.Item43, player.position);
            return true;
        }
    }
}