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
    public class WarImpFireball_Proj : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[8];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;

            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            Projectile.timeLeft = 2;
        }
        public override bool CanHitPlayer(Player target)
        {
            return !Main.npc[(int)Projectile.ai[2]].friendly;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1 * Projectile.Opacity, .7f * Projectile.Opacity, .4f * Projectile.Opacity);
            Projectile.LookByVelocity();
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.velocity.Y += .2f;

            if (Projectile.timeLeft % 2 == 0)
            {
                RedeParticleManager.CreateEmberParticle(RedeHelper.RandAreaInEntity(Projectile), Projectile.velocity, Main.rand.NextFloat(.4f, 1f), Main.rand.Next(90, 121));
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, Projectile.position);
            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode with { Pitch = -0.7f }, Projectile.position);

            RedeDraw.SpawnExplosion(Projectile.Center, Color.OrangeRed, DustID.Torch, 10, scale: 1, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
            RedeHelper.PlayerRadiusDamage(70, Projectile, NPCHelper.HostileProjDamageInc(Projectile.damage), Projectile.knockBack);
            RedeHelper.NPCRadiusDamage(Host(), 70, Projectile, Projectile.damage, Projectile.knockBack);

            for (int i = 0; i < 30; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.FlameBurst,
                    -Projectile.velocity.X * 0.1f, -Projectile.velocity.Y * 0.1f);
                Main.dust[d].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = texture.Size() / 2;

            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 drawPos = oldPos[i] - Main.screenPosition;
                Color color = new Color(235, 113, 67) * ((oldPos.Length - i) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, null, Projectile.GetAlpha(color.WithAlpha(0)), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            }
            return false;
        }
    }
}