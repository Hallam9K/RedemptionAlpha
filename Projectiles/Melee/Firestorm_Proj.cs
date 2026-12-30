using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Melee
{
    public class Firestorm_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Ophos' Firestorm");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjWind[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = 124;
            Projectile.height = 210;
            Projectile.scale = 1.6f;
            Projectile.alpha = 255;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }
        private int Frame1;
        private int Frame2 = 1;
        private int Frame3 = 2;
        private int Frame4 = 3;
        private float squish;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.ai[1] == 0)
            {
                Projectile.ai[1] = 1;
                Projectile.scale *= player.GetAdjustedItemScale(player.HeldItem);
                Projectile.width = (int)(124 * Projectile.scale);
                Projectile.height = (int)(210 * Projectile.scale);
                Projectile.netUpdate = true;
            }
            if (player.noItems || player.CCed || player.dead || !player.active)
                Projectile.Kill();

            if (player.channel && Projectile.frameCounter++ % 4 == 0)
            {
                if (++Frame1 > 4)
                    Frame1 = 0;
                if (++Frame2 > 4)
                    Frame2 = 0;
                if (++Frame3 > 4)
                    Frame3 = 0;
                if (++Frame4 > 4)
                    Frame4 = 0;
            }
            Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);

            if (player.channel && Projectile.ai[1] == 1)
                Projectile.alpha -= 3;
            else
                Projectile.alpha += 10;

            if (Projectile.alpha < 50 && !player.channel && Projectile.ai[1] == 1)
            {
                RedeHelper.NPCRadiusDamage(Projectile.Center, (int)(300 * Projectile.scale), Projectile, Projectile.damage * 2, 20, Projectile.CritChance);
                SoundEngine.PlaySound(SoundID.DD2_BetsyFlameBreath, Projectile.position);
                Projectile.ai[1] = 2;
                Projectile.netUpdate = true;
            }
            if (Projectile.ai[1] > 1)
            {
                squish += 0.1f;
                squish *= 0.95f;
            }

            if (Projectile.ai[2]++ >= 20 && Projectile.alpha >= 255)
                Projectile.Kill();

            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.Center = playerCenter + Vector2.UnitY * -100 * Projectile.scale;

            if (Projectile.alpha < 20 && Main.rand.NextBool(3))
                RedeParticleManager.CreateEmberParticle(RedeHelper.RandAreaInEntity(Projectile), new Vector2(Main.rand.Next(-4, 5), 0), 2, Main.rand.Next(90, 121));
        }
        public override bool? CanHitNPC(NPC target) => Projectile.alpha <= 150 ? null : false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 300);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int width = texture.Width / 6;
            int x = width * Frame1;
            int x2 = width * Frame2;
            int x3 = width * Frame3;
            int x4 = width * Frame3;
            Rectangle rect = new(x, 0, width, texture.Height);
            Rectangle rect2 = new(x2, 0, width, texture.Height);
            Rectangle rect3 = new(x3, 0, width, texture.Height);
            Rectangle rect4 = new(x4, 0, width, texture.Height);
            Vector2 drawOrigin = new(width / 2, texture.Height / 2 + 96);
            Vector2 scale = new(Projectile.scale + squish, Projectile.scale - (squish / 5));

            if (Projectile.alpha <= 0)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.LivingFlameDye);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            else
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();
            }
            Vector2 pos = Projectile.Center + Vector2.UnitY * 100 * Projectile.scale;
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, pos - Main.screenPosition, new Rectangle?(rect), RedeColor.COLOR_GLOWPULSE * Projectile.Opacity * 0.3f, Projectile.rotation, drawOrigin, scale, 0);
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, pos - Main.screenPosition, new Rectangle?(rect2), RedeColor.COLOR_GLOWPULSE * Projectile.Opacity * 0.3f, Projectile.rotation, drawOrigin, scale, 0);
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, pos - Main.screenPosition, new Rectangle?(rect3), RedeColor.COLOR_GLOWPULSE * Projectile.Opacity * 0.3f, Projectile.rotation, drawOrigin, scale, 0);
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, pos - Main.screenPosition, new Rectangle?(rect4), RedeColor.COLOR_GLOWPULSE * Projectile.Opacity * 0.3f, Projectile.rotation, drawOrigin, scale, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}