using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.HM
{
    public class PocketShieldGenerator : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ThunderS);
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Pocket-Shield Generator");
            /* Tooltip.SetDefault("Summons a bubble shield that can protect the user from a high amount of damage before breaking\n" +
                "However, on the impact that breaks the shield, the user will receive 2x the damage it took in said impact\n" +
                "Once broken, has a 1 minute cooldown\n" +
                "While an Energy Pack is in your inventory, the shield will restore 4% of its life at the cost of 1% Energy per second"); */
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(3, 9));
        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 18;
            Item.value = Item.sellPrice(0, 8, 0, 0);
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
            Item.accessory = true;
        }
        private int timer;
        public override void UpdateInventory(Player player)
        {
        }
        public override void HoldItem(Player player)
        {
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Thunder] += 0.1f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Thunder] += 0.1f;

            timer++;
            BuffPlayer bP = player.GetModPlayer<BuffPlayer>();
            EnergyPlayer eP = player.GetModPlayer<EnergyPlayer>();
            if (bP.shieldGeneratorCD <= 0)
            {
                if (bP.shieldGeneratorAlpha <= 0 && !Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.ShieldActivate, player.position);
                if (bP.shieldGeneratorAlpha < 0.6f)
                    bP.shieldGeneratorAlpha += 0.04f;
                bP.shieldGenerator = true;

                if (EnergyPlayer.HasEnergy(player, (int)(eP.energyMax * 0.01f)) && bP.shieldGeneratorLife < 250)
                {
                    if (timer % 60 == 0)
                    {
                        EnergyPlayer.ConsumeEnergy(player, (int)(eP.energyMax * 0.01f));
                        bP.shieldGeneratorLife += 10;
                    }
                }
            }
            else
            {
                bP.shieldGeneratorAlpha = 0;
                bP.shieldGeneratorCD--;
                if (EnergyPlayer.HasEnergy(player, (int)(eP.energyMax * 0.01f)))
                {
                    if (timer % 60 == 0)
                    {
                        EnergyPlayer.ConsumeEnergy(player, (int)(eP.energyMax * 0.01f));
                        bP.shieldGeneratorCD += -60;
                    }
                }
            }
        }
    }
}
