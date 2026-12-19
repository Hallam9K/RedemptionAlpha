using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_Wheelkick_Holo : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[5];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1400;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 72;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = true;
        }
        public float rot;
        public override void AI()
        {
            if (++Projectile.frameCounter % 5 == 0)
            {
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }

            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.5f, 0f, 0f);
            switch (Projectile.localAI[0])
            {
                case 0:
                    Projectile.alpha -= 5;
                    Projectile.velocity *= 0.96f;
                    dashTeleOpacity += 0.005f;
                    if (Projectile.velocity.Length() < 1 && Projectile.alpha <= 0)
                    {
                        Projectile.velocity *= 0;
                        Projectile.localAI[0] = 1;
                    }
                    break;
                case 1:
                    dashTeleOpacity -= 0.01f;
                    Projectile.hostile = true;
                    Projectile.friendly = true;
                    if (Projectile.localAI[1] == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
                        Projectile.velocity.Y = 20;
                        Projectile.localAI[1] = 1;
                    }
                    Projectile.alpha += 3;
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();
                    break;
            }
            dashTeleOpacity = MathHelper.Clamp(dashTeleOpacity, 0, 1);
            if (Projectile.timeLeft % 4 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                }
                oldPos[0] = Projectile.Center;
            }
        }

        float dashTeleOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(3, 3, (int)Projectile.ai[0], Projectile.frame);
            Vector2 origin = rect.Size() / 2;
            Vector2 bladeOrigin = OS.WheelkickBlade.Size() / 2 - new Vector2(25 * Projectile.spriteDirection, -5);
            float bladeOpacity = Projectile.velocity.Y / 20f;
            bladeOpacity = MathHelper.Clamp(bladeOpacity, 0f, 1f);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> bigFlare = CommonTextures.BigFlare;

            for (int i = 0; i < oldPos.Length; i++)
            {
                Color c = i % 2 == 0 ? new Color(255, 209, 184, 0) : new Color(193, 255, 219, 0);
                Color color = Projectile.GetAlpha(c * ((oldPos.Length - i) / (float)oldPos.Length));
                Main.EntitySpriteDraw(texture.Value, oldPos[i] - Main.screenPosition, rect, color * .5f, Projectile.rotation, origin, Projectile.scale, effects, 0f);

                Main.EntitySpriteDraw(OS.WheelkickBlade.Value, oldPos[i] - Main.screenPosition, null, color * bladeOpacity, Projectile.rotation, bladeOrigin, Projectile.scale, effects, 0f);

                Main.EntitySpriteDraw(bigFlare.Value, oldPos[i] + RedeHelper.OffsetWithRotation(Projectile, 70, 26) - Main.screenPosition, null, color * .4f * bladeOpacity, Projectile.rotation - (0.3f * Projectile.spriteDirection), bigFlare.Size() / 2, .5f, 0, 0);
            }
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White.WithAlpha(0)), Projectile.rotation, origin, Projectile.scale, effects, 0f);

            Main.EntitySpriteDraw(OS.WheelkickBlade.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * bladeOpacity, Projectile.rotation, bladeOrigin, Projectile.scale, effects, 0f);

            Main.EntitySpriteDraw(bigFlare.Value, Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 70, 26) - Main.screenPosition, null, Color.White.WithAlpha(0) * .6f * bladeOpacity, Projectile.rotation - (0.3f * Projectile.spriteDirection), bigFlare.Size() / 2, .5f, 0, 0);

            if (dashTeleOpacity > 0)
            {
                Asset<Texture2D> fadeTele = CommonTextures.FadeTelegraph;
                Asset<Texture2D> fadeTeleCap = CommonTextures.FadeTelegraphCap;

                float opacity = dashTeleOpacity * .6f;
                Main.EntitySpriteDraw(fadeTele.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), Color.Red.WithAlpha(0) * opacity, MathHelper.PiOver2, new Vector2(0, 64), new Vector2(20, 1), 0, 0f);
                Main.EntitySpriteDraw(fadeTeleCap.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), Color.Red.WithAlpha(0) * opacity, MathHelper.PiOver2 + MathHelper.Pi, new Vector2(0, 64), new Vector2(1, 1), 0, 0f);
            }
            return false;
        }
    }
}