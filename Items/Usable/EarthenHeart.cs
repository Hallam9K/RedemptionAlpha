using Redemption.BaseExtension;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class EarthenHeart : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 22;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.consumable = true;
            Item.rare = RarityType<TurquoiseRarity>();
        }

        public override bool CanUseItem(Player player)
        {
            return player.ConsumedLifeCrystals == Player.LifeCrystalMax && player.ConsumedLifeFruit == Player.LifeFruitMax;
        }

        public override bool? UseItem(Player player)
        {
            player.Redemption().heartStyle = 4;
            if (player.Redemption().medKit || player.Redemption().blackHeart || player.Redemption().earthenHeart)
                return null;

            player.UseHealthMaxIncreasingItem(50);

            player.Redemption().earthenHeart = true;
            SoundEngine.PlaySound(SoundID.Item43, player.position);
            return true;
        }
    }
}