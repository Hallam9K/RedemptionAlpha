using ParticleLibrary.Utilities;
using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Dusts
{
    public class Eymen_FeatherDust : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.frame = new Rectangle(0, Main.rand.Next(3) * 18, 16, 18);
            dust.noLight = true;
            dust.noGravity = true;
            dust.fadeIn = 60;
            dust.rotation = RedeHelper.RandomRotation();
        }
        public override Color? GetAlpha(Dust dust, Color lightColor)
        {
            return Color.White.WithAlpha(0) * MathHelper.Lerp(1f, 0f, dust.alpha / 255f);
        }
        public override bool MidUpdate(Dust dust)
        {
            dust.velocity *= 0.99f;
            dust.scale *= 0.97f;
            dust.scale -= 0.05f;
            dust.velocity = dust.velocity.RotatedByRandom(.3f);

            if (dust.alpha >= 255)
                dust.active = false;
            if (Collision.SolidCollision(dust.position + dust.velocity, 10, 10) && dust.fadeIn == 0f)
            {
                dust.scale *= 0.9f;
                dust.velocity *= 0.10f;
            }
            return true;
        }
    }
}