using Terraria;
using Terraria.ID;
using System;
using Redemption.Projectiles;
using Terraria.Audio;
using Terraria.GameContent;
using Redemption.BaseExtension;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_ReboundShot : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Rebound Shot");
            ProjectileID.Sets.TrailCacheLength[Type] = 13;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = true;
        }

        public override void AI()
        {
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + 1.57f;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.BulletBounce with { Volume = .3f, PitchVariance = 0.1f }, Projectile.position);
            }
            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.velocity.X = -oldVelocity.X;
            }
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                Projectile.velocity.Y = -oldVelocity.Y;
            }
            return false;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawOrigin = new(TextureAssets.Projectile[Type].Width() * 0.5f, Projectile.height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                float scaleFade = (Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length;
                Color color = Projectile.GetAlpha(RedeColor.VlitchGlowColour) * scaleFade;
                Main.spriteBatch.Draw(TextureAssets.Projectile[Type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale * scaleFade, 0, 0f);
            }
            return true;
        }
    }
}