using Microsoft.Build.Execution;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Textures.Elements;
using System.Configuration;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static AssGen.Assets;

namespace Redemption.Items.Accessories.PreHM
{
    public class EldritchRoot : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.NatureS, ElementID.ShadowS);

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 42;
            Item.value = Item.buyPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            player.GetModPlayer<EldritchRootEnchantPlayer>().Active = true;
            modPlayer.ElementalResistance[ElementID.Shadow] += 0.12f;
        }
    }
    public class EldritchRootEnchantPlayer : ModPlayer
    {
        public bool Active = false;
        public override void ResetEffects()
        {
            Active = false;
        }

        public override void MeleeEffects(Item item, Rectangle hitbox)
        {
            if (Active && item.HasElement(ElementID.Nature) && !item.HasElement(ElementID.Holy) && !item.noMelee && !item.noUseGraphic)
            {
                if (Main.rand.NextBool(5))
                {
                    Dust dust = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.Shadowflame);
                    dust.velocity *= 0.5f;
                }
            }
        }

        public override void EmitEnchantmentVisualsAt(Projectile projectile, Vector2 boxPosition, int boxWidth, int boxHeight)
        {
            if (Active && projectile.HasElement(ElementID.Nature) && !projectile.HasElement(ElementID.Holy) && !projectile.noEnchantments && projectile.owner == Player.whoAmI && projectile.friendly && !projectile.hostile && projectile.alpha < 255)
            {
                if (Main.rand.NextBool(5))
                {
                    Dust dust = Dust.NewDustDirect(boxPosition, boxWidth, boxHeight, DustID.Shadowflame);
                    dust.velocity *= 0.5f;
                }
            }
        }
    }
}
