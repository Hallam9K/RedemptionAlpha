using Terraria;
using Terraria.ModLoader;

namespace Redemption.Dusts
{
    public class TimeDistortionDust : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.fadeIn = 10;
            dust.noGravity = true;
            dust.frame = new Rectangle(0, 0, 2, 2);
        }
        public override Color? GetAlpha(Dust dust, Color lightColor)
        {
            return Color.Transparent;
        }
        public override bool Update(Dust dust)
        {
            dust.alpha += (int)dust.fadeIn;

            if (dust.alpha >= 255)
                dust.active = false;

            return false;
        }
    }
}