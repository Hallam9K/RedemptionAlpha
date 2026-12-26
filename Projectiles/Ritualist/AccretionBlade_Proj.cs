using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class AccretionBlade_Charge : ModProjectile
    {
        public ref float Flag => ref Projectile.ai[0];
        public ref float Target => ref Projectile.ai[1];
        public float Timer;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 2;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 1;

            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
            }
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * .2f, Projectile.Opacity * .2f, Projectile.Opacity * .1f);
            Projectile.alpha = (int)MathF.Max(0, Projectile.alpha - 10);

            NPC locked = Main.npc[(int)Target];
            if (!locked.active)
                Projectile.Kill();

            float radius = BaseUtility.MultiLerp(EaseFunction.EaseCubicIn.Ease(Timer / 300f), 120, 120, 120, 120, 120, 180, 240, 120, 0);
            Projectile.Center = locked.Center + RedeHelper.PolarVector(radius, MathHelper.ToRadians(Flag * 90 + Timer * 3));

            if (Timer == 0)
            {
                for (int k = oldPos.Length - 1; k >= 0; k--)
                {
                    oldPos[k] = Projectile.Center;
                    oldRot[k] = Projectile.rotation;
                }
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
            Timer++;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector2 vel = RedeHelper.Spread(8);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, vel, Vector2.One, Color.LightSalmon, 24);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, vel, Vector2.One, Color.LightSalmon, 24);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, vel, Vector2.One, Color.LightSalmon, 24);
            }
        }
        private float[] oldRot = new float[6];
        private Vector2[] oldPos = new Vector2[6];
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            Color c = Color.White;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < oldPos.Length; k += 1)
            {
                Color color2 = c * (1 - k / (float)oldPos.Length) * 1;
                Main.EntitySpriteDraw(texture, oldPos[k] - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color2), oldRot[k], drawOrigin, Projectile.scale, 0, 0);
            }
            Vector2 pos = Projectile.Center;
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(c), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }

    }
}
