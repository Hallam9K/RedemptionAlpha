using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Projectiles.Hostile
{
    public class WarImpFireSickle_Proj : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[8];
        public float[] oldRot = new float[8];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;

            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 58;
            Projectile.height = 58;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 4;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool CanHitPlayer(Player target)
        {
            return !Main.npc[(int)Projectile.ai[2]].friendly;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1 * Projectile.Opacity, .7f * Projectile.Opacity, .4f * Projectile.Opacity);
            Projectile.LookByVelocity();
            Projectile.rotation += .3f * Projectile.spriteDirection;
            Projectile.velocity *= 1.01f;

            if (Projectile.timeLeft % 2 == 0)
            {
                RedeParticleManager.CreateEmberParticle(RedeHelper.RandAreaInEntity(Projectile), Projectile.velocity, Main.rand.NextFloat(.4f, 1f), Main.rand.Next(90, 121));
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, Projectile.position);
            for (int i = 0; i < 30; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch,
                    -Projectile.velocity.X * 0.1f, -Projectile.velocity.Y * 0.1f);
                Main.dust[d].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 drawPos = oldPos[i] - Main.screenPosition;
                Color color = new Color(235, 113, 67) * ((oldPos.Length - i) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, new Rectangle?(rect), Projectile.GetAlpha(color.WithAlpha(0)), oldRot[i], origin, Projectile.scale, spriteEffects, 0);
            }
            return false;
        }
    }
}