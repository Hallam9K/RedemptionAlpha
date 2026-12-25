using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class PhantasmalEye_Sphere : ModProjectile
    {
        private float shaderTimer;
        private float shaderProgress;
        private float noiseOffset;
        private Vector2 spawnPoint;
        private ref float Timer => ref Projectile.ai[0];
        public override string Texture => "Terraria/Images/Projectile_454";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.width = 62;
            Projectile.height = 62;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override void OnSpawn(IEntitySource source)
        {
            noiseOffset = Main.rand.NextFloat(0.25f, 0.75f);
            spawnPoint = Projectile.Center;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 8)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
            }

            if (Timer++ < 30)
            {
                FadeIn();
                Projectile.velocity *= 0.87f;
            }
            else
            {
                Projectile.friendly = true;
                if (Projectile.ai[1] == 0)
                {
                    if (Projectile.localAI[0] == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Zombie101 with { Pitch = 0.1f }, Projectile.position);
                        Projectile.velocity = (Main.MouseWorld - spawnPoint).SafeNormalize(Vector2.One) * 35;
                    }
                }
                else
                {
                    if (Projectile.localAI[0] < 30)
                    {
                        Projectile.velocity *= 0.87f;
                    }
                    else
                    {
                        SoundEngine.PlaySound(SoundID.Zombie101 with { Pitch = 0.1f }, Projectile.position);
                        Projectile.velocity = (Main.MouseWorld - spawnPoint).SafeNormalize(Vector2.One) * 35;
                    }
                }
                Projectile.localAI[0]++;

                Vector2 position = Projectile.Center + (Vector2.Normalize(Projectile.velocity) * 10f);
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Phantasmal);
                d.position = position;
                d.velocity = (Projectile.velocity.RotatedBy(MathHelper.PiOver2) * 0.1f) + (Projectile.velocity / 4f);
                d.position += Projectile.velocity.RotatedBy(MathHelper.PiOver2);
                d.fadeIn = 0.5f;
                d.noGravity = true;
                d.scale = 0.75f;
                d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Phantasmal);
                d.position = position;
                d.velocity = (Projectile.velocity.RotatedBy(-MathHelper.PiOver2) * 0.1f) + (Projectile.velocity / 4f);
                d.position += Projectile.velocity.RotatedBy(-MathHelper.PiOver2);
                d.fadeIn = 0.5f;
                d.noGravity = true;
                d.scale = 0.75f;
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 15; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Phantasmal, 0f, 0f, 100, default, 2f);
                d.velocity *= 1;
                d.noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            Effect effect = Request<Effect>("Redemption/Effects/NoisyFade").Value;

            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 2);
            Vector2 drawOrigin = rect.Size() / 2;

            Color outline = Color.Violet;
            effect.Parameters["outlineColor"]?.SetValue(outline.ToVector4());
            effect.Parameters["uImageSize0"]?.SetValue(rect.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["uImageSize1"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["progress"]?.SetValue(shaderProgress);
            effect.Parameters["noiseOffset"]?.SetValue(Vector2.One * noiseOffset);
            effect.Parameters["outlineWidth"]?.SetValue(0.2f);

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 2, 0, 0), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        private void FadeIn()
        {
            shaderProgress = shaderTimer / 25f;
            shaderTimer++;
        }
    }
    public class PhantasmalEye_Minion : ModProjectile
    {
        private float shaderTimer;
        private float shaderProgress;
        private float noiseOffset;

        private Vector2 sightline;
        private Vector2 targetPos;
        private Vector2 positionVector;
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        public override string Texture => "Terraria/Images/NPC_400";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.width = 78;
            Projectile.height = 120;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Zombie100, Projectile.position);
            noiseOffset = Main.rand.NextFloat(0.25f, 0.75f);
            positionVector = Projectile.velocity;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }

            float progress = MathHelper.Clamp(EaseFunction.EaseCubicOut.Ease(Timer / 60f), 0, 1);
            Projectile.Move(Owner.RotatedRelativePoint(Owner.MountedCenter) + positionVector * 20 * progress, 40, 0);

            if (Timer++ < 30)
            {
                FadeInOut(true);
            }
            else if (Timer < 360)
            {
                targetPos = Projectile.Center.DirectionTo(Main.MouseWorld);
                sightline = Vector2.Lerp(sightline, targetPos, 0.08f);

                Projectile.rotation = sightline.ToRotation();

                if (Timer is 60)
                {
                    int uuid = Projectile.GetByUUID(Projectile.owner, Projectile.whoAmI);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, sightline, ProjectileType<PhantasmalEye_Laser>(), Projectile.damage, Projectile.knockBack, Projectile.owner, uuid, 0, Projectile.ai[2]);
                }
            }
            else
            {
                Projectile.velocity *= 0.9f;

                targetPos = Vector2.Zero;
                sightline = Vector2.Lerp(sightline, targetPos, 0.1f);

                FadeInOut(false);
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
            {
                Timer = 360;
                FadeInOut(false);
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 15; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Phantasmal, 0f, 0f, 100, default, 2f);
                d.velocity *= 2;
                d.noGravity = true;
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            Effect effect = Request<Effect>("Redemption/Effects/NoisyFade").Value;

            //swirlnoiseharsh
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoise").Value;
            Texture2D body = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = body.Frame(1, 4);
            Vector2 drawOrigin = rect.Size() / 2;

            Color outline = Color.Violet;
            effect.Parameters["outlineColor"]?.SetValue(outline.ToVector4());
            effect.Parameters["uImageSize0"]?.SetValue(rect.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["uImageSize1"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["progress"]?.SetValue(shaderProgress);
            effect.Parameters["noiseOffset"]?.SetValue(Vector2.One * noiseOffset);
            effect.Parameters["outlineWidth"]?.SetValue(0.2f);

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            Main.EntitySpriteDraw(body, Projectile.Center - Main.screenPosition, body.Frame(1, 4, 0, Projectile.frame), Projectile.GetAlpha(lightColor), 0, drawOrigin, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            Texture2D eye = TextureAssets.Extra[ExtrasID.MoonLordEye].Value;
            Rectangle eyeRect = eye.Frame();
            Vector2 drawOrigin2 = eyeRect.Size() / 2;
            Vector2 position = Vector2.Lerp(Projectile.Center, Projectile.Top, 0.35f) + sightline * 15 - Main.screenPosition;

            effect.Parameters["uImageSize0"]?.SetValue(eye.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(eyeRect.X, eyeRect.Y, eyeRect.Width, eyeRect.Height));

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            Main.EntitySpriteDraw(eye, position, null, Projectile.GetAlpha(lightColor), 0, drawOrigin2, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        private void FadeInOut(bool fadeIn)
        {
            shaderProgress = MathF.Min(shaderProgress, 1);
            shaderProgress = shaderTimer / 30f;
            if (fadeIn)
            {
                shaderTimer++;
            }
            else
            {
                if (shaderTimer-- < 0)
                    Projectile.Kill();
            }
        }
    }
    public class PhantasmalEye_Laser : ModProjectile
    {
        private DanTrail trail;
        private List<Vector2> cache = new();
        private int NumPoints = 200;

        private float thickness = 40;
        private float length = 2000;
        private ref float HostIndex => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        private ref float DamageMult => ref Projectile.ai[2];
        public override string Texture => "Redemption/NPCs/Bosses/Erhan/ScorchingRay";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            InitializeTrail();
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Zombie104, Projectile.position);
        }
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            Projectile.velocity = Main.projectile[(int)HostIndex].rotation.ToRotationVector2();
            Projectile.Center = Vector2.Lerp(Main.projectile[(int)HostIndex].Center, Main.projectile[(int)HostIndex].Top, 0.35f);
            Projectile.timeLeft = 2;
            if (Timer > 270 || Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
            {
                FadeOut();
            }
            else
            {
                if (Timer % 5 == 0)
                {
                    Vector2 direction = Projectile.velocity.RotateRandom(0.5f);
                    RedeParticleManager.CreateSpeedParticle(Projectile.Center + direction * 60, direction * 10, 0.75f, Color.Cyan.WithAlpha(0), 0.99f, 30, 0, 30);
                }
                Projectile.alpha -= 20;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);

                if (Projectile.alpha <= 0)
                    Projectile.friendly = true;

                thickness = 20;
                Timer++;
            }
            if (Main.netMode != NetmodeID.Server)
            {
                TrailSetUp();
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            float mult = 1 + MathF.Min(DamageMult - 3, 3) * 0.2f;
            modifiers.FinalDamage *= mult;
        }
        public override void OnKill(int timeLeft)
        {
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = glow.Frame();
            Vector2 origin = new(glow.Width / 2, glow.Height / 2);
            Vector2 pos = Projectile.Center + Projectile.velocity * 25 - Main.screenPosition;
            Color c = Color.Cyan * Projectile.Opacity;
            Main.spriteBatch.Draw(glow, pos, new Rectangle?(rect), c with { A = 0 }, 0, origin, 1, SpriteEffects.None, 0);
            Main.spriteBatch.Draw(glow, pos, new Rectangle?(rect), c with { A = 0 }, 0, origin, 1, SpriteEffects.None, 0);

            DrawTrail();
            return false;
        }
        private void FadeOut()
        {
            Projectile.alpha += 15;
            if (Projectile.alpha >= 125)
                Projectile.friendly = false;

            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }
        #region draw trail
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 anchorPoint = Projectile.Center + Projectile.velocity * 10;
            cache = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv;
                Vector2 result = Projectile.velocity.SafeNormalize(default) * length * modifiedProgress;

                cache.Add(anchorPoint + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float x = factor;
                float border = 0.05f;
                float widthFunc = factor < border ? MathF.Sin(factor / border * MathHelper.PiOver2) * 0.8f + 0.2f : 1;
                return widthFunc * thickness;
            },
            factor =>
            {
                Color c = Color.Cyan;
                float fadeIn = MathF.Min(factor.X * 40, 1);
                float opacity = Projectile.Opacity * fadeIn;

                return c * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();

            Effect effect = Request<Effect>("Redemption/Effects/MoonLaser").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);

            //Trail_4 EnergyVertical FlameVertical Trail_2 Trails
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Noise/wnoise").Value;
            Texture2D tex1 = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTexture1"]?.SetValue(tex1);
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(2);

            trail?.Render(effect);

            Main.spriteBatch.BeginDefault();
        }

        #endregion
        #region Collisions
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = Projectile.velocity.SafeNormalize(default);
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + unit * length, thickness * 2, ref point))
                return true;
            else
                return false;
        }
        #endregion
    }
}
