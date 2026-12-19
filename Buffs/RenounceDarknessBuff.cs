using Redemption.Buffs.Cooldowns;
using Redemption.Globals;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class RenounceDarknessBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<RenounceDarknessEnchantPlayer>().Active = true;
        }
    }
    public class RenounceDarknessEnchantPlayer : ModPlayer
    {
        public bool Active = false;

        public override void ResetEffects()
        {
            if (Active && !Player.HasBuff<RenounceDarknessBuff>())
                Player.AddBuff(BuffType<RenounceDarknessCooldown>(), 3600);

            Active = false;
        }

        public override void MeleeEffects(Item item, Rectangle hitbox)
        {
            if (Active && item.HasElement(ElementID.Holy) && !item.HasPureElement(ElementID.Holy) && !item.noMelee && !item.noUseGraphic)
            {
                if (Main.rand.NextBool(5))
                {
                    Dust dust = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.AncientLight);
                    dust.noGravity = true;
                    dust.noLight = true;
                    dust.velocity *= 0.5f;

                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                    {
                        PositionInWorld = RedeHelper.RandomPointInArea(hitbox),
                        MovementVector = Vector2.Zero
                    });
                }
                if (Main.rand.NextBool(3))
                {
                    Dust dust = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.Sandnado);
                    dust.noGravity = true;
                    dust.noLight = true;
                    dust.velocity *= 0.5f;
                }
            }
        }

        public override void EmitEnchantmentVisualsAt(Projectile projectile, Vector2 boxPosition, int boxWidth, int boxHeight)
        {
            if (Active && projectile.HasElement(ElementID.Holy) && !projectile.HasPureElement(ElementID.Holy) && !projectile.noEnchantments && projectile.owner == Player.whoAmI && projectile.friendly && !projectile.hostile && projectile.alpha < 255)
            {
                if (Main.rand.NextBool(8 * (projectile.extraUpdates + 1)))
                {
                    Dust dust = Dust.NewDustDirect(boxPosition, boxWidth, boxHeight, DustID.AncientLight);
                    dust.noGravity = true;
                    dust.noLight = true;
                    dust.velocity *= 0.5f;

                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                    {
                        PositionInWorld = RedeHelper.RandomPointInArea(boxPosition, boxPosition + new Vector2(boxWidth, boxHeight)),
                        MovementVector = Vector2.Zero
                    });
                }
                if (Main.rand.NextBool(3))
                {
                    Dust dust = Dust.NewDustDirect(boxPosition, boxWidth, boxHeight, DustID.Sandnado);
                    dust.noGravity = true;
                    dust.noLight = true;
                    dust.velocity *= 0.5f;
                }
            }
        }
    }
}