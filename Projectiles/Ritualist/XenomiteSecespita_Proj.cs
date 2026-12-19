using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class XenomiteSecespita_Proj : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.width = 42;
            Projectile.height = 42;
            Projectile.scale = 1.25f;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.rotation = RedeHelper.RandomRotation();

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public override void AI()
        {
            if (Projectile.frameCounter++ >= 2)
            {
                Projectile.frameCounter = 0;
                if (Projectile.frame++ >= 4)
                    Projectile.frame = 0;
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            Projectile.velocity *= .96f;

            if (Projectile.timeLeft % 3 == 0)
                RedeParticleManager.CreateChargeParticle(Projectile.Center + RedeHelper.Spread(10, 11), Projectile.Center, 2, Color.Cyan, 30, Projectile, 15);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
            for (int i = 0; i < 5; ++i)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Clentaminator_Green);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity = Projectile.velocity;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 5);
            Vector2 drawOrigin = rect.Size() / 2;
            float scale = Projectile.scale;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 5, 0, Projectile.frame), Projectile.GetAlpha(Color.BlueViolet with { A = 0 } * 0.5f), Projectile.rotation, drawOrigin, scale * 1.2f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 5, 0, Projectile.frame), Projectile.GetAlpha(Color.LightBlue with { A = 0 }), Projectile.rotation, drawOrigin, scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
