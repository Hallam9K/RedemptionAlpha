using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace Redemption.Dusts
{
    public class DustSpark : ModDust
    {
        public override string Texture => "Redemption/Dusts/DustSpark";
        public override Color? GetAlpha(Dust dust, Color lightColor) => dust.color;
        public override void OnSpawn(Dust dust)
        {
            dust.fadeIn = 0;
            dust.noLight = false;
            dust.frame = new Rectangle(0, 0, 5, 50);
            dust.shader = new ArmorShaderData(Request<Effect>("Redemption/Effects/ShrinkingDust", AssetRequestMode.AsyncLoad), "ShrinkingDustPass");
        }

        public override bool Update(Dust dust)
        {
            dust.frame.Y++;
            dust.frame.Height--;

            dust.rotation = dust.velocity.ToRotation() + 1.57f;
            dust.position += dust.velocity;

            dust.color.G -= 8;
            dust.color.A -= 5;

            dust.velocity.X *= 0.98f;
            dust.velocity.Y *= 0.95f;
            
            if(!dust.noGravity)
                dust.velocity.Y += 0.15f;

            float mult = 1;

            if (dust.fadeIn < 5)
                mult = dust.fadeIn / 5f;

            dust.shader.UseSecondaryColor(new Color((int)(255 * (1 - dust.fadeIn / 20f)), 0, 0) * mult);
            dust.shader.UseColor(dust.color * mult);
            dust.fadeIn++;

            Lighting.AddLight(dust.position, dust.color.ToVector3() * 0.02f);

            if (dust.fadeIn > 30)
                dust.active = false;
            return false;
        }
    }
    public class DustSpark2 : DustSpark
    {
        public override bool Update(Dust dust)
        {
            //dust.frame.Y++;
            //dust.frame.Height--;

            dust.rotation = dust.velocity.ToRotation() + 1.57f;
            dust.position += dust.velocity;

            //dust.color.G -= 8;
            if (dust.fadeIn < 15)
                dust.color.A -= 5;
            else
                dust.color *= 0.9f;

            dust.velocity.X *= 0.98f;
            dust.velocity.Y *= 0.98f;

            float mult = 1;

            if (dust.fadeIn < 5)
                mult = dust.fadeIn / 5f;

            dust.shader.UseSecondaryColor(new Color((int)(255 * (1 - dust.fadeIn / 20f)), 0, 0) * mult);
            dust.shader.UseColor(dust.color * mult);
            dust.fadeIn++;

            Lighting.AddLight(dust.position, dust.color.ToVector3() * 0.02f);

            if (dust.fadeIn > 30)
                dust.active = false;
            return false;
        }
    }
}