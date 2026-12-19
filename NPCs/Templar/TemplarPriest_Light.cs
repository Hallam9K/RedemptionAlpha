using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Globals;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.NPCs.Templar
{
    public class TemplarPriest_Light : ModProjectile, ITrailProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Dancing Light");
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 254;
            Projectile.timeLeft = 3000;
            Projectile.noEnchantments = true;
        }
        public void DoTrailCreation(TrailManager tManager)
        {
            tManager.CreateTrail(Projectile, new GradientTrail(new Color(250, 246, 230, 0), new Color(239, 210, 103, 0)), new RoundCap(), new DefaultTrailPosition(), 30f, 50f, new ImageShader(CommonTextures.Trail_4.Value, 0.01f, 1f, 1f));
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * .7f, Projectile.Opacity * 0.4f, Projectile.Opacity * 0.2f);

            switch (Projectile.ai[0])
            {
                default:
                    Projectile.velocity *= 0.98f;
                    break;
                case 0:
                    Vector2 p = new Vector2(560 + 100, 221 + 80) * 16;
                    if (Projectile.DistanceSQ(p) < 2 * 2)
                        Projectile.ai[0] = -1;
                    else
                        Projectile.Move(p, .7f, 20);
                    break;
                case 1:
                    p = new Vector2(560 - 20 + 100, 222 + 15 + 80) * 16;
                    if (Projectile.DistanceSQ(p) < 2 * 2)
                        Projectile.ai[0] = -1;
                    else
                        Projectile.Move(p, .4f, 20);
                    break;
                case 2:
                    p = new Vector2(560 + 20 + 100, 222 + 15 + 80) * 16;
                    if (Projectile.DistanceSQ(p) < 2 * 2)
                        Projectile.ai[0] = -1;
                    else
                        Projectile.Move(p, 1, 20);
                    break;
                case 3:
                    p = new Vector2(560 + 100, 222 + 20 + 80) * 16;
                    if (Projectile.DistanceSQ(p) < 2 * 2)
                        Projectile.ai[0] = -1;
                    else
                        Projectile.Move(p, 1, 20);
                    break;
            }

            Projectile.position.Y += (float)Math.Sin(Projectile.localAI[1]++ / 70) / 2;
            Projectile.position.X += (float)Math.Sin(Projectile.localAI[1]++ / 60) / 3;

            if (Projectile.localAI[0]++ <= 80)
                Projectile.alpha = (int)MathHelper.Lerp(255, 0, Projectile.localAI[0] / 80f);
            if (Projectile.timeLeft <= 80)
                Projectile.alpha = (int)MathHelper.Lerp(255, 0, Projectile.timeLeft / 80f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Asset<Texture2D> glow = CommonTextures.HolyGlow;

            Vector2 position = Projectile.Center - Main.screenPosition;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture.Value, position, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(glow.Value, position, null, Projectile.GetAlpha(lightColor) * 0.7f, Projectile.rotation, glow.Size() / 2, Projectile.scale * 0.5f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}