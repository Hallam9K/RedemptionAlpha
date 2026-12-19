using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PostML
{
    public class EvergoldenBobber : ModProjectile
    {
        public static Color FishingLineColor => new(242, 245, 191);

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 20;
            Projectile.aiStyle = ProjAIStyleID.Bobber;
            Projectile.bobber = true;
            Projectile.penetrate = -1;
            Projectile.netImportant = true;

            DrawOriginOffsetY = 6; // Adjusts the draw position
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, FishingLineColor.ToVector3());
        }
    }
}