using Microsoft.Build.Construction;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class Shadeburst_Tele : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 180;
            Projectile.height = 288;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = 180;
        }
        public override void AI()
        {
            if (Projectile.timeLeft > 150)
                squishScale.X = MathHelper.Lerp(.5f, -.5f, EaseFunction.EaseCubicIn.Ease((Projectile.timeLeft - 150) / 30f));
            else
                squishScale.X = MathHelper.Lerp(-.5f, .5f, EaseFunction.EaseCubicOut.Ease(Projectile.timeLeft / 150f));

            if (Projectile.timeLeft < 60)
                Projectile.alpha = (int)MathHelper.Lerp(255, 80, Projectile.timeLeft / 60);
            else
            {
                if (Projectile.ai[0] < 1)
                    Projectile.ai[0] += 0.1f;
                Projectile.alpha = (int)MathHelper.Lerp(255, 80, Projectile.ai[0]);
            }
        }
        public override Color? GetAlpha(Color lightColor) => Color.White with { A = 0 } * Projectile.Opacity;
        protected Vector2 squishScale;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            float scaleWide = 0;
            if (Projectile.type == ProjectileType<Shadeburst_Tele>())
                scaleWide = 1.4f;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Color.White with { A = 0 } * Projectile.Opacity, 0, texture.Size() / 2, new Vector2(Projectile.scale, Projectile.scale + scaleWide) + squishScale, 0);
            return false;
        }
    }
    public class Shadeburst_Tele2 : Shadeburst_Tele
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 992;
            Projectile.height = 300;
        }
        public override bool PreAI()
        {
            if (Projectile.timeLeft > 120)
                squishScale.Y = MathHelper.Lerp(.8f, -.8f, EaseFunction.EaseCubicIn.Ease((Projectile.timeLeft - 120) / 60f));
            else
                squishScale.Y = MathHelper.Lerp(-.8f, .8f, EaseFunction.EaseCubicOut.Ease(Projectile.timeLeft / 120f));

            if (Projectile.timeLeft < 60)
                Projectile.alpha = (int)MathHelper.Lerp(255, 80, Projectile.timeLeft / 60);
            else
            {
                if (Projectile.ai[0] < 1)
                    Projectile.ai[0] += 0.1f;
                Projectile.alpha = (int)MathHelper.Lerp(255, 80, Projectile.ai[0]);
            }
            return false;
        }
    }
}