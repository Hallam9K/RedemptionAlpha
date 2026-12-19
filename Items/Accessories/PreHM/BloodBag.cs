using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.HM.Melee;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class BloodBag : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.BloodS);
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 46;
            Item.value = Item.sellPrice(0, 1);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 4;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Blood] += 0.08f;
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
            }
        }
    }
    public class BloodBagPlayer : ModPlayer
    {
        public bool bloodBand;
        public override void ResetEffects()
        {
            bloodBand = false;
        }

        public int hit;
        public override void OnHurt(Player.HurtInfo info)
        {
            if (bloodBand)
                Player.AddBuff(BuffID.Regeneration, 240);
        }
        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            hit++;
        }
        public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
        {
            hit++;
        }
        public override void OnRespawn()
        {
            hit = 0;
        }
    }
}
