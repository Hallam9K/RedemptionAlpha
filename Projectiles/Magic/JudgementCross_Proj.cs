using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using System.Security.AccessControl;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Redemption.Projectiles.Magic
{
    public class JudgementCross_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Heat Ray");
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }

        Vector2 origin;
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.scale = .1f;
            Projectile.extraUpdates = 2;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            Rectangle hitbox = Projectile.Hitbox;
            hitbox.Inflate(50, 50);
            if (!target.Hitbox.Intersects(hitbox))
                modifiers.FinalDamage *= .4f;

            float half = 180 / 2;
            if (Projectile.ai[1] > half)
                modifiers.FinalDamage *= MathHelper.Lerp(1.5f, .1f, EaseFunction.EaseCubicOut.Ease((Projectile.ai[1] - half) / half));
            else
                modifiers.FinalDamage *= MathHelper.Lerp(.1f, 1.5f, EaseFunction.EaseCubicIn.Ease(Projectile.ai[1] / half));
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.StardustPunch, settings, Projectile.owner);

            Rectangle hitbox = Projectile.Hitbox;
            hitbox.Inflate(50, 50);
            if (target.Hitbox.Intersects(hitbox))
            {
                positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
                particleOrchestraSettings = default;
                particleOrchestraSettings.PositionInWorld = positionInWorld;
                settings = particleOrchestraSettings;
                ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings, Projectile.owner);
            }
        }

        public override void AI()
        {
            if (origin == default && Projectile.OwnedLocally)
            {
                origin = Main.MouseWorld;
            }
            Player player = Main.player[Projectile.owner];

            Projectile.ai[1]++;
            const float SWEEP_TIME = 180f;
            const float WIDTH = 140f;
            const float HEIGHT = 80f;
            float ease = EaseFunction.EaseCubicInOut.Ease(Projectile.ai[1] / SWEEP_TIME);

            if (Projectile.timeLeft > 40 && Projectile.ai[1] > 40)
            {
                float scale;
                float half = 180 / 2;
                if (Projectile.ai[1] > half)
                    scale = MathHelper.Lerp(1.5f, .1f, EaseFunction.EaseCubicOut.Ease((Projectile.ai[1] - half) / half));
                else
                    scale = MathHelper.Lerp(.1f, 1.5f, EaseFunction.EaseCubicIn.Ease(Projectile.ai[1] / half));

                RedeParticleManager.CreateGlowParticle(Projectile.Center, new Vector2(0, 0), Main.rand.NextFloat(.4f, .8f) * scale * Projectile.scale, new Color(43, 77, 145, 0), 40);
            }

            if (Projectile.timeLeft < 60)
            {
                if (Projectile.scale > 0)
                    Projectile.scale -= .02f;
            }
            else
            {
                if (Projectile.scale < 1f)
                    Projectile.scale += .03f;
            }
            switch (Projectile.ai[0])
            {
                default:
                    if (Projectile.ai[1] <= SWEEP_TIME)
                    {
                        Projectile.position.X = MathHelper.Lerp(origin.X - WIDTH, origin.X + WIDTH, ease);
                        Projectile.position.Y = MathHelper.Lerp(origin.Y - HEIGHT, origin.Y + HEIGHT, ease);
                    }
                    break;
                case 1:
                    if (Projectile.ai[1] <= SWEEP_TIME)
                    {
                        Projectile.position.X = MathHelper.Lerp(origin.X - WIDTH, origin.X + WIDTH, ease);
                        Projectile.position.Y = MathHelper.Lerp(origin.Y + HEIGHT, origin.Y - HEIGHT, ease);
                    }
                    break;
                case 2:
                    if (Projectile.ai[1] <= SWEEP_TIME)
                    {
                        Projectile.position.X = MathHelper.Lerp(origin.X + WIDTH, origin.X - WIDTH, ease);
                        Projectile.position.Y = MathHelper.Lerp(origin.Y - HEIGHT, origin.Y + HEIGHT, ease);
                    }
                    break;
                case 3:
                    if (Projectile.ai[1] <= SWEEP_TIME)
                    {
                        Projectile.position.X = MathHelper.Lerp(origin.X + WIDTH, origin.X - WIDTH, ease);
                        Projectile.position.Y = MathHelper.Lerp(origin.Y + HEIGHT, origin.Y - HEIGHT, ease);
                    }
                    break;
            }
            if (Projectile.ai[1] == SWEEP_TIME / 2)
            {
                RedeDraw.SpawnExplosion(Projectile.Center, new Color(179, 247, 255), 0, 0, noDust: true, scale: 1f, tex: "Redemption/Textures/WhiteEyeFlare");
                SoundEngine.PlaySound(SoundID.Item4.WithPitchOffset(1).WithVolumeScale(.5f), Projectile.Center);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) // code from slr
        {
            float point = 0f;
            // Run an AABB versus Line check to look for collisions
            if (Projectile.ai[1] > 5 && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                origin - new Vector2(0, 1200), Projectile.width, ref point))
                return true;
            return false;
        }

        #region Drawcode
        // The core function of drawing a Laser, you shouldn't need to touch this
        public void DrawLaser(Texture2D texture, Color drawColor, float scaleMulti = 1)
        {
            if (origin == default)
                return;
            Vector2 handleCenter = origin - new Vector2(0, 1200);
            Vector2 center = Projectile.Center;
            Vector2 directionToHandle = handleCenter - Projectile.Center;
            center += handleCenter.DirectionTo(center) * 10;
            float chainRotation = directionToHandle.ToRotation() - MathHelper.PiOver2;
            float distanceToHandle = directionToHandle.Length();

            while (distanceToHandle > 20f && !float.IsNaN(distanceToHandle))
            {
                directionToHandle /= distanceToHandle; //get unit vector
                directionToHandle *= texture.Height; //multiply by chain link length

                center += directionToHandle; //update draw position
                directionToHandle = handleCenter - center; //update distance
                distanceToHandle = directionToHandle.Length();

                //Draw chain
                Main.EntitySpriteDraw(texture, center - Main.screenPosition,
                    texture.Bounds, drawColor, chainRotation,
                    texture.Size() * 0.5f, new Vector2(Projectile.scale * scaleMulti, 1), SpriteEffects.None, 0);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Color.White);
            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Color.White * .5f, 2);
            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Color.White * .25f, 4);

            Asset<Texture2D> flare = CommonTextures.WhiteEyeFlare;
            Asset<Texture2D> flare2 = CommonTextures.BigFlare;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Color colour = new(179, 247, 255);

            Main.EntitySpriteDraw(flare.Value, position, null, Projectile.GetAlpha(colour) * Projectile.scale, Main.GlobalTimeWrappedHourly * 4, flare.Size() / 2, 1f * Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare.Value, position, null, Projectile.GetAlpha(colour) * Projectile.scale, -(Main.GlobalTimeWrappedHourly) * 4, flare.Size() / 2, 1f * Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare2.Value, position, null, Projectile.GetAlpha(colour) * Projectile.scale, 0, flare2.Size() / 2, .5f * Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare2.Value, position, null, Projectile.GetAlpha(colour) * Projectile.scale, 0, flare2.Size() / 2, .3f * Projectile.scale, SpriteEffects.None, 0);

            Main.EntitySpriteDraw(flare2.Value, origin - new Vector2(0, 1190) - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * Projectile.scale, 0, flare2.Size() / 2, .5f * Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare2.Value, origin - new Vector2(0, 1190) - Main.screenPosition, null, Projectile.GetAlpha(colour) * .5f * Projectile.scale, 0, flare2.Size() / 2, 1f * Projectile.scale, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #endregion
    }
}