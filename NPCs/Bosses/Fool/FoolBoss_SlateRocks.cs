using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_SlateRocks : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 300;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void AI()
        {
            Projectile.width = (int)Projectile.ai[0] switch
            {
                1 => Projectile.height = 22,
                2 => Projectile.height = 28,
                3 => Projectile.height = 36,
                _ => Projectile.height = 14,
            };
            if (Projectile.timeLeft < 290)
                Projectile.tileCollide = true;
            Projectile.rotation += Projectile.velocity.X / 60;
            Projectile.velocity.Y += 0.2f;
        }
        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[0] is 1 or 3)
            {
                for (int i = 0; i < 5 * (Projectile.ai[0] + 1); i++)
                {
                    int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SolarFlare,
                    Projectile.velocity.X * .4f, -Math.Abs(Projectile.velocity.Y), Scale: 1f);
                    Main.dust[dustIndex].noGravity = false;
                    dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.InfernoFork,
                    Projectile.velocity.X * .4f, -Math.Abs(Projectile.velocity.Y), Scale: 1.5f);
                    Main.dust[dustIndex].noGravity = false;
                }
            }
            for (int i = 0; i < 5 * (Projectile.ai[0] + 1); i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Scale: 2);
                Main.dust[dustIndex].noGravity = false;
            }
            if (Main.rand.NextBool(3))
                SoundEngine.PlaySound(CustomSounds.RockImpact, Projectile.position);

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
            for (int i = 0; i < 10 * (Projectile.ai[0] + 1); i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(),
                    Projectile.velocity.X * .4f, -Projectile.velocity.Y, Scale: 2);
                Main.dust[d].fadeIn = 300;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Texture2D glow2 = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            Rectangle rect = texture.Frame(5, 4, (int)Projectile.ai[0], (int)Projectile.ai[1]);
            Vector2 drawOrigin = new(rect.Width / 2, rect.Height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;


            Main.EntitySpriteDraw(glow2, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.Goldenrod with { A = 0 }) * .5f, Projectile.rotation, glow2.Size() / 2, Projectile.scale * .4f, effects, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(RedeColor.COLOR_WHITEFADE3), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            return true;
        }
    }
}