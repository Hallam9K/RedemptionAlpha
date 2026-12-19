using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_PhantomCleaver : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[10];
        public float[] oldRot = new float[10];

        public override string Texture => "Redemption/NPCs/Bosses/Cleaver/PhantomCleaver";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Phantom Cleaver");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 280;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.Redemption().friendlyHostile = true;
        }
        public float rot;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            Entity attacker = HostAttacker();

            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.5f, 0f, 0f);
            Projectile.alpha -= 5;

            switch (Projectile.localAI[0])
            {
                case 0:
                    Projectile.rotation = Projectile.velocity.ToRotation();
                    rot = Projectile.rotation;
                    Projectile.Center = host.Center + new Vector2(-4 + 4 * host.spriteDirection, -14) + Projectile.velocity * 6;
                    if (Projectile.localAI[1]++ >= 30)
                    {
                        Projectile.velocity = Projectile.velocity.RotatedBy(1.57f * MathF.Sign(Projectile.ai[0])) * MathF.Abs(Projectile.ai[0]);
                        Projectile.localAI[1] = 0;
                        Projectile.localAI[0] = 1;
                    }
                    break;
                case 1:
                    Projectile.velocity *= 0.92f;
                    if (Projectile.localAI[1]++ > 30)
                    {
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(1.3f), Projectile.position);
                        teleOpacity = 1;
                        Projectile.localAI[0] = 2;
                    }
                    break;
                case 2:
                    Projectile.velocity *= 0;
                    Projectile.position += rot.ToRotationVector2() * 8;
                    Projectile.rotation = MathHelper.Lerp(Projectile.rotation, rot + 3.14f, MathF.PI / 20f);

                    if (Projectile.ai[1]++ > 80)
                    {
                        SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch.WithPitchOffset(1f), Projectile.position);
                        Projectile.velocity = Projectile.rotation.ToRotationVector2() * 100;
                        Projectile.localAI[0] = 3;
                    }
                    break;
                case 3:
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + RedeHelper.Spread(50), Projectile.velocity, new(2, .15f), Color.Red, 50);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + RedeHelper.Spread(50), Projectile.velocity, new(2, .15f), Color.Red, 50);

                    Projectile.alpha += 10;
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();
                    break;
            }
            Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 0);
            teleOpacity -= .01f;
            teleOpacity = MathHelper.Clamp(teleOpacity, 0, 1);

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.localAI[0] == 3 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.localAI[0] == 3;
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = Projectile.velocity.SafeNormalize(default);
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - unit * 72,
                Projectile.Center + unit * 72, 66, ref point))
                return true;
            return false;
        }

        float teleOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            float rotation = Projectile.rotation + 1.57f;
            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(RedeColor.RedPulse) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color * .5f, oldRot[k] + 1.57f, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(RedeColor.RedPulse), rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);

            var fadeTele = CommonTextures.FadeTelegraph;
            var fadeTeleCap = CommonTextures.FadeTelegraphCap;
            var flare = CommonTextures.BigFlare;
            Vector2 flareOrigin = flare.Size() / 2;

            if (teleOpacity > 0)
            {
                var opacity = teleOpacity;
                Main.EntitySpriteDraw(fadeTele.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), Color.IndianRed * opacity, rot + 3.14f, new Vector2(0, 64), new Vector2(30, 1), 0, 0f);
                Main.EntitySpriteDraw(fadeTeleCap.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), Color.IndianRed * opacity, rot + 3.14f + MathHelper.Pi, new Vector2(0, 64), new Vector2(1, 1), 0, 0f);

                Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Color.Red * opacity, 0, flareOrigin, 4f, 0, 0);
                Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Color.IndianRed * opacity, 0, flareOrigin, 2f, 0, 0);
                Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Color.White * opacity, 0, flareOrigin, .7f, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}