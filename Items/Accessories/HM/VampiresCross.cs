using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.HM
{
    public class VampiresCross : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.BloodS, ElementID.HolyS);
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 44;
            Item.value = Item.sellPrice(0, 3);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 4;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.longInvince = true;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Blood] += 0.12f;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Holy] += 0.05f;
            if (player.GetModPlayer<BloodBagPlayer>().hit >= 5)
            {
                for (int i = 0; i < 10; i++)
                {
                    int dustIndex4 = Dust.NewDust(new Vector2(player.position.X, player.position.Y), player.width, player.height, DustID.Blood, Scale: 3f);
                    Main.dust[dustIndex4].velocity *= 5f;
                }
                SoundEngine.PlaySound(SoundID.NPCDeath19);
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(1);
                player.GetModPlayer<BloodBagPlayer>().hit = 0;
                player.Heal(50);
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CrossNecklace)
                .AddIngredient<BloodBag>()
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}