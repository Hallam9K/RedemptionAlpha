using Terraria;
using Terraria.ModLoader;

namespace Redemption.Dusts.Tiles
{
    public class ShadowMatterDust : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.scale *= 2f;
            dust.fadeIn = 140;
        }
        public override bool MidUpdate(Dust dust)
        {
            dust.rotation = 0;

            if (Collision.SolidCollision(dust.position + new Vector2(4, 4), 2, 2))
            {
                dust.fadeIn = 0;
                dust.scale *= 0.9f;
                dust.velocity *= 0.10f;
            }
            return false;
        }
    }
}