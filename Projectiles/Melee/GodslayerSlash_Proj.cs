using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Globals;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Melee
{
    public class GodslayerSlash_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Textures/BladeSwing";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Wind Slice");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.alpha = 255;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        private ref float Timer => ref Projectile.ai[1];
        public override void AI()
        {
            Vector2 unitVel = Projectile.velocity.SafeNormalize(default) * Projectile.scale;
            Vector2 position = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
            Dust dust = Dust.NewDustPerfect(position, DustID.CorruptSpray, Projectile.velocity, Scale: 1);
            dust.noGravity = true;

            if(Projectile.timeLeft > 10)
            {
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha - 20, 0, 255);
            }
            else
            {
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha + 20, 0, 255);
            }
            Projectile.scale = Projectile.ai[0] * 0.8f;
            Projectile.rotation += 0.5f * Projectile.spriteDirection;

            NPC target = null;
            if (RedeHelper.ClosestNPC(ref target, 500, Projectile.Center, true))
            {
                Projectile.Move(target.Center, 16, 10);
            }
            else
            {
                Projectile.velocity *= 0.98f;
            }
        }
        public override bool? CanCutTiles() => false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Timer = 0;
            target.AddBuff(BuffID.ShadowFlame, 300);
            RedeParticleManager.CreateSlashParticle(target.Center, Vector2.UnitX.RotateRandom(6.28f) * 100, 1.5f, new Color(127, 0, 255), 8);
            SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .5f, Pitch = 1f }, Projectile.position);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 vel = RedeHelper.PolarVector(15, MathHelper.ToRadians(36f * i));
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel, ProjectileType<Godslayer_Fire>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 4);
            Vector2 drawOrigin = rect.Size() * 0.5f;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 0), Projectile.GetAlpha(new Color(170, 0, 155)) * 0.7f, Projectile.rotation - 1, drawOrigin, Projectile.scale * 1.5f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 0), Projectile.GetAlpha(new Color(187, 50, 175)) * 0.5f, Projectile.rotation - 1.7f, drawOrigin, Projectile.scale * 1.5f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 0), Projectile.GetAlpha(new Color(187, 50, 175)) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale * 1.5f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 1), Projectile.GetAlpha(new Color(187, 50, 175)) * 0.8f, Projectile.rotation, drawOrigin, Projectile.scale * 1.2f, SpriteEffects.FlipVertically, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 2), Projectile.GetAlpha(new Color(127, 0, 255)) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale * 0.9f, SpriteEffects.FlipVertically, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.4f, Projectile.rotation - 1, drawOrigin, Projectile.scale * 1.5f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.3f, Projectile.rotation, drawOrigin, Projectile.scale * 1.2f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.2f, Projectile.rotation, drawOrigin, Projectile.scale * 0.9f, 0, 0f);

            //Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 0), Projectile.GetAlpha(new Color(127, 0, 255)) * 0.8f, 2 * 6.28f / 6 + Projectile.rotation - 0.1f, drawOrigin, Projectile.scale * 1.5f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 1), Projectile.GetAlpha(new Color(127, 0, 255)) * 0.5f, 2 * 6.28f / 6 + Projectile.rotation + 0.1f, drawOrigin, Projectile.scale * 1.2f, SpriteEffects.FlipVertically, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 2), Projectile.GetAlpha(new Color(127, 0, 255)) * 0.3f, 2 * 6.28f / 6 + Projectile.rotation - 0.1f, drawOrigin, Projectile.scale * 0.9f, SpriteEffects.FlipVertically, 0f);
            //Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.4f, 2 * 6.28f / 6 + Projectile.rotation, drawOrigin, Projectile.scale * 1.5f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.2f, 2 * 6.28f / 6 + Projectile.rotation, drawOrigin, Projectile.scale * 1.2f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.2f, 2 * 6.28f / 6 + Projectile.rotation, drawOrigin, Projectile.scale * 0.9f, 0, 0f);

            //Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 0), Projectile.GetAlpha(new Color(127, 0, 255)) * 0.8f, 2 * 6.28f / 3 + Projectile.rotation - 0.1f, drawOrigin, Projectile.scale * 1.5f, 0, 0f);
            //Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 1), Projectile.GetAlpha(new Color(127, 0, 255)) * 0.7f, 2 * 6.28f / 3 + Projectile.rotation + 0.1f, drawOrigin, Projectile.scale * 1.2f, SpriteEffects.FlipVertically, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 2), Projectile.GetAlpha(new Color(127, 0, 255)) * 0.4f, 2 * 6.28f / 3 + Projectile.rotation - 0.1f, drawOrigin, Projectile.scale * 0.9f, SpriteEffects.FlipVertically, 0f);
            //Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.4f, 2 * 6.28f / 3 + Projectile.rotation, drawOrigin, Projectile.scale * 1.5f, 0, 0f);
            //Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.4f, 2 * 6.28f / 3 + Projectile.rotation, drawOrigin, Projectile.scale * 1.2f, 0, 0f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, 3), Projectile.GetAlpha(new Color(204, 223, 255)) * 0.2f, 2 * 6.28f / 3 + Projectile.rotation, drawOrigin, Projectile.scale * 0.9f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}