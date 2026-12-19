using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class GrandMagnet : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 38;
            Item.maxStack = 1;
            Item.rare = RarityType<KingdomRarity>();
            Item.useAnimation = 45;
            Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item92;
            Item.consumable = true;
        }
        public override bool? UseItem(Player player)
        {
            if (player.Redemption().grandMagnet)
                return null;

            if (!player.Redemption().usedGrandMagnet)
            {
                player.Redemption().usedGrandMagnet = true;
                player.Redemption().passiveEffectsUISeen = false;
            }
            player.Redemption().grandMagnet = true;
            return true;
        }
    }
}