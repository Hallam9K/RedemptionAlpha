using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Buffs.Debuffs;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class WickedGrimoire_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public int numPoint = 30;
        public float[] oldrot = new float[30];
        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 44;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;

            InitializeTrail();
        }
        private Player Owner => Main.player[Projectile.owner];
        public ref float Distance => ref Projectile.ai[0];
        public float Timer;
        public float progress;
        public float initialRot;
        public Vector2 rotationCenter;
        public Color color = Color.OrangeRed;
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
            initialRot = Projectile.velocity.ToRotation();
            Projectile.rotation = initialRot;
            rotationCenter = Owner.Center;
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
        }
        public override void AI()
        {
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Projectile.frameCounter++ > 3)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame > 4)
                    Projectile.frame = 0;
            }

            maxTime = (int)MathF.Min(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem), maxTime);
            progress = 10 * (30f / maxTime) * Timer / Distance;
            float angle = MathHelper.Lerp(-35, 35, progress);
            Projectile.rotation = initialRot + MathHelper.ToRadians(angle) * Owner.direction;
            Projectile.Center = rotationCenter + RedeHelper.PolarVector(Distance, Projectile.rotation);

            if (Timer % 10 == 0)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.PolarVector(Owner.direction, 0), .6f, Main.rand.Next(90, 121));

            if (progress >= 1)
            {
                FadeOut();
            }
            if (Timer++ == 4)
            {
                opacity = 1;
                for (int i = 0; i < oldrot.Length; i++)
                    oldrot.SetValue(Projectile.rotation, i);
            }

            for (int k = numPoint - 1; k > 0; k--)
            {
                oldrot[k] = oldrot[k - 1];
            }
            oldrot[0] = Projectile.rotation;

            if (Main.netMode != NetmodeID.Server)
            {
                TrailHelper.ManageSwordTrailPosition(Projectile, rotationCenter, oldrot, ref RotationCache, ref RotationCache2, ref RotationCacheLate, ref positionCache, ref positionCacheLate, Distance + 20, 1);
                ManageTrail();
            }
        }
        public void FadeOut()
        {
            float fadeout = Projectile.ai[1] / 10;
            opacity = MathHelper.Lerp(1, 0, fadeout);
            Projectile.alpha = (int)MathHelper.Lerp(0, 255, fadeout);
            if (Projectile.ai[1]++ > 10)
                Projectile.Kill();
        }
        #region slash trail property
        private List<float> RotationCache = new();
        private List<float> RotationCache2 = new();
        private List<float> RotationCacheLate = new();
        private List<Vector2> positionCache = new();
        private List<Vector2> positionCacheLate = new();
        private DanTrail trail;
        private DanTrail trail2;
        private Color baseColor = Color.OrangeRed;
        private Color endColor = Color.DarkRed;
        private float opacity;
        #endregion

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 24f * MathF.Pow(mult, 0.2f) * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity * opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 24f * MathF.Pow(mult, 0.2f) * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(positionCache.ToArray(), Projectile.Center);
            trail2.SetPositions(positionCacheLate.ToArray(), Projectile.Center);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrailShader").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_3").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;

            Effect effect2 = Request<Effect>("Redemption/Effects/GlowTrail").Value;
            effect2.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect2.Parameters["sampleTexture"]?.SetValue(texture);
            effect2.Parameters["uTime"]?.SetValue(1);
            effect2.Parameters["repeats"]?.SetValue(-Owner.direction);
            effect2.Parameters["verticalFlip"]?.SetValue(Owner.direction == -1);
            effect2.Parameters["horizontalFlip"]?.SetValue(Owner.direction == -1);

            trail?.Render(effect2);
            trail2?.Render(effect2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Owner.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rectangle = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 origin = rectangle.Size() / 2f;
            Vector2 v2 = Projectile.Center;
            for (int k = 0; k < 2; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + origin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(Color.White) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rectangle), color with { A = 0 }, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, v2 - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, new Rectangle?(rectangle), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, 1f, spriteEffects, 0);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 120);
        }
    }
    public class WickedGrimoire_Proj_Alt : ModProjectile
    {
        public override string Texture => "Redemption/Projectiles/Magic/WickedGrimoire_Proj";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public int numPoint = 30;
        public float[] oldrot = new float[30];
        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 44;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;

            InitializeTrail();
        }
        Player Owner => Main.player[Projectile.owner];
        public ref float Distance => ref Projectile.ai[0];
        public float Timer;
        public float progress;
        public float initialRot;
        public Vector2 rotationCenter;
        public Color color = Color.OrangeRed;
        public override void OnSpawn(IEntitySource source)
        {
            initialRot = Projectile.velocity.ToRotation();
            Projectile.rotation = initialRot;
            rotationCenter = Owner.Center;
        }
        public override void AI()
        {
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Projectile.frameCounter++ > 3)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame > 4)
                    Projectile.frame = 0;
            }

            progress = 10 * Owner.GetTotalAttackSpeed(DamageClass.Magic) * Timer / Distance;
            Projectile.rotation -= 0.15f * Owner.direction;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);
            Projectile.Center = playerCenter + RedeHelper.PolarVector(100, Projectile.rotation);

            if (Timer % 10 == 0)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.PolarVector(Owner.direction, 0), .6f, Main.rand.Next(90, 121));

            if (progress >= 1)
            {
                FadeOut();
            }
            for (int k = numPoint - 1; k > 0; k--)
            {
                oldrot[k] = oldrot[k - 1];
            }
            oldrot[0] = Projectile.rotation;

            if (Timer++ >= 1 && Main.netMode != NetmodeID.Server)
            {
                TrailHelper.ManageSwordTrailPosition(Projectile, playerCenter, oldrot, ref RotationCache, ref RotationCache2, ref RotationCacheLate, ref positionCache, ref positionCacheLate, 120, 1);
                ManageTrail();
            }
            if (Timer == 1)
            {
                opacity = 1;
                for (int i = 0; i < oldrot.Length; i++)
                    oldrot.SetValue(Projectile.rotation, i);
            }
        }
        public void FadeOut()
        {
            float fadeout = Projectile.ai[1] / 10;
            opacity = MathHelper.Lerp(1, 0, fadeout);
            Projectile.alpha = (int)MathHelper.Lerp(0, 255, fadeout);
            if (Projectile.ai[1]++ > 10)
                Projectile.Kill();
        }
        public override void OnKill(int timeLeft)
        {
        }
        #region slash trail property
        private List<float> RotationCache = new();
        private List<float> RotationCache2 = new();
        private List<float> RotationCacheLate = new();
        private List<Vector2> positionCache = new();
        private List<Vector2> positionCacheLate = new();
        private DanTrail trail;
        private DanTrail trail2;
        private Color baseColor = Color.OrangeRed;
        private Color endColor = Color.DarkRed;
        private float opacity;
        #endregion

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 12f * MathF.Pow(mult, 0.2f) * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity * opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 12f * MathF.Pow(mult, 0.2f) * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(positionCache.ToArray(), Projectile.Center);
            trail2.SetPositions(positionCacheLate.ToArray(), Projectile.Center);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrailShader").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_3").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;

            Effect effect2 = Request<Effect>("Redemption/Effects/GlowTrail").Value;
            effect2.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect2.Parameters["sampleTexture"]?.SetValue(texture);
            effect2.Parameters["uTime"]?.SetValue(1);
            effect2.Parameters["repeats"]?.SetValue(-Owner.direction);
            effect2.Parameters["verticalFlip"]?.SetValue(Owner.direction == -1);
            effect2.Parameters["horizontalFlip"]?.SetValue(Owner.direction == -1);

            trail?.Render(effect2);
            trail2?.Render(effect2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Owner.direction == -1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rectangle = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 origin = rectangle.Size() / 2f;
            Vector2 v2 = Projectile.Center;
            for (int k = 0; k < 2; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + origin;
                Color color = Projectile.GetAlpha(Color.White) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rectangle), color with { A = 0 }, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, v2 - Main.screenPosition, new Rectangle?(rectangle), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, 1f, spriteEffects, 0);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 120);
        }
    }
}