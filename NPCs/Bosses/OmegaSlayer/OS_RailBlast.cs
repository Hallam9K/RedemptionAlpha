using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using Terraria;
using Terraria.Audio;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_RailBlast : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.extraUpdates = 100;
            Projectile.timeLeft = 1400;
            timeLeftMax = Projectile.timeLeft;
            Projectile.penetrate = 8;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 2;
            Projectile.Redemption().friendlyHostile = true;
        }
        private int timeLeftMax;
        public override void AI()
        {
            Projectile.width = Projectile.height = 4 + ((int)Projectile.ai[0] / 2);

            if (Projectile.localAI[1] == 0)
            {
                DrawParticle();
                Projectile.localAI[1] = 1;
            }
            if (Projectile.localAI[0]++ >= 15f && Projectile.localAI[0] % 10 == 0)
            {
                Color bright = Color.Multiply(new(255, 146, 135, 0), 1);
                Color dark = Color.Multiply(new(223, 62, 55, 0), 1);

                Color emberColor = Color.Multiply(Color.Lerp(bright, dark, (float)(timeLeftMax - Projectile.timeLeft) / timeLeftMax), 1);
                float Scale = (1 + Projectile.ai[0] / 10);

                Vector2 drawPos = Projectile.Center + Projectile.velocity * Projectile.ai[0];
                RedeParticleManager.CreateLaserParticle(drawPos, Projectile.velocity, Scale * 3, emberColor, 30);
            }
            if (Projectile.localAI[0] % 10 == 0)
            {
                Color bright = Color.Multiply(new(255, 146, 135), 1);
                Color dark = Color.Multiply(new(223, 62, 55), 1);

                Color emberColor = Color.Multiply(Color.Lerp(bright, dark, (float)(timeLeftMax - Projectile.timeLeft) / timeLeftMax), 1);
                float Scale = (1 + Projectile.ai[0] / 10);

                Vector2 drawPos = Projectile.Center + Projectile.velocity + RedeHelper.Spread(20) - Projectile.velocity;
                RedeParticleManager.CreateAdditiveGlowParticle(drawPos, Projectile.velocity * (Projectile.localAI[0] / 20f), new Vector2(Scale * 3, .4f), dark, 120 - (int)(Projectile.localAI[0] / 5), .97f);
                RedeParticleManager.CreateAdditiveGlowParticle(drawPos, Projectile.velocity * (Projectile.localAI[0] / 20f), new Vector2(Scale * 3, .4f), dark, 120 - (int)(Projectile.localAI[0] / 5), .97f);
            }
        }
        public void DrawParticle()
        {
            Vector2 position = Projectile.Center;
            Color bright = Color.Multiply(new(255, 146, 135, 0), 1);
            int num1 = Projectile.ai[0] == 1 ? 2 : 8;
            int num2 = Projectile.ai[0] == 1 ? 2 : 4;
            for (int j = 0; j < num1; j++)
            {
                float randomRotation = Main.rand.NextFloat(-0.4f, 0.4f);
                float randomVel = Main.rand.NextFloat(1.5f, 3);
                RedeParticleManager.CreateSpeedParticle(position, Projectile.velocity.RotatedBy(randomRotation) * randomVel * 3 * num2, 1, bright.WithAlpha(0));
            }
        }
        public override void OnKill(int timeLeft)
        {
            RedeDraw.SpawnRing(Projectile.Center, Color.IndianRed);
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.PlasmaBlast with { Volume = 0.5f }, Projectile.position);
            if (Main.LocalPlayer.DistanceSQ(Projectile.Center) < 1200 * 1200)
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += Projectile.ai[0];
        }
    }
}
