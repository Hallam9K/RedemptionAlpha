using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    [AutoloadEquip(EquipType.Back)]
    public class FireExtinguisher : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS, ElementID.WindS);

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 32;
            Item.value = Item.buyPrice(0, 12, 0, 0);
            Item.rare = ItemRarityID.Green;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            player.GetModPlayer<FireExtinguisherEnchantPlayer>().Active = true;
            modPlayer.ElementalResistance[ElementID.Fire] += 0.08f;
        }
    }
    public class FireExtinguisherEnchantPlayer : ModPlayer
    {
        public bool Active = false;
        public override void ResetEffects()
        {
            Active = false;
        }

        public override void MeleeEffects(Item item, Rectangle hitbox)
        {
            if (Active && item.HasElement(ElementID.Wind) && !item.HasPureElement(ElementID.Wind) && !item.noMelee && !item.noUseGraphic)
            {
                if (Main.rand.NextBool(3))
                {
                    for (int i = 0; i < 6; i++)
                    {
                        Vector2 glowPos = RedeHelper.RandomPointInArea(hitbox);
                        Color col = new Color(100, 100, 100, 255);
                        float scale = Main.rand.NextFloat(0.2f, 0.4f);
                        int duration = Main.rand.Next(24, 32) * 2;
                        RedeParticleManager.CreateAdditiveGlowParticle(glowPos, Vector2.Zero, new Vector2(1f, 1f) * scale, col, duration, 0.8f);
                    }
                }
                if (Main.rand.NextBool(2))
                {
                    Dust dust = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.Smoke);
                    dust.noGravity = true;
                    dust.noLight = true;
                    dust.velocity *= 0.5f;
                }
            }
        }

        public override void EmitEnchantmentVisualsAt(Projectile projectile, Vector2 boxPosition, int boxWidth, int boxHeight)
        {
            if (Active && projectile.HasElement(ElementID.Wind) && !projectile.HasPureElement(ElementID.Wind) && !projectile.noEnchantments && projectile.owner == Player.whoAmI && projectile.friendly && !projectile.hostile && projectile.alpha < 255)
            {
                if (Main.rand.NextBool(3 * projectile.MaxUpdates))
                {
                    for (int i = 0; i < 6; i++)
                    {
                        Vector2 pos = boxPosition + new Vector2(boxWidth / 2, boxHeight / 2);
                        Vector2 vel = projectile.velocity + RedeHelper.Spread(2);
                        float minimum = MathF.Min(boxWidth / 2, boxHeight / 2);
                        Vector2 glowPos = pos + Main.rand.NextVector2Square(-minimum, minimum);
                        Color col = new Color(100, 100, 100, 255);
                        float scale = Main.rand.NextFloat(0.2f, 0.4f) * MathF.Max(1, minimum / 8f);
                        int duration = Main.rand.Next(24, 32) * 2;
                        RedeParticleManager.CreateAdditiveGlowParticle(glowPos, vel, new Vector2(1f, 1f) * scale, col, duration, 0.8f);
                    }
                }
                if (Main.rand.NextBool(2))
                {
                    Dust dust = Dust.NewDustDirect(boxPosition, boxWidth, boxHeight, DustID.Smoke);
                    dust.noGravity = true;
                    dust.noLight = true;
                    dust.velocity *= 0.5f;
                }
            }
        }
    }
}
