using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Rarities;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    [AutoloadEquip(EquipType.Face)]
    public class MaskOfGrief : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ShadowS);
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Mask of Grief");
            /* Tooltip.SetDefault("Decreases enemy aggro while in Soulless Caverns"
                + "\n10% increased damage while in the Soulless Cavern\n" +
                "Makes " + ElementID.ShadowS + " elemental weapons more effective against Soulless targets"); */
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 24;
            Item.value = Item.sellPrice(0, 7, 50, 0);
            Item.rare = RarityType<SoullessRarity>();
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (player.InModBiome<SoullessBiome>())
            {
                player.RedemptionPlayerBuff().Visibility *= .5f;
                player.aggro -= 30;
                player.GetCritChance(DamageClass.Generic) += 10f;
            }
            player.RedemptionPlayerBuff().maskOfGrief = true;
        }
    }
}
