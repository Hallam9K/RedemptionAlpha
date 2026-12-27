using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Utilities;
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
    public class StarryNight_Meteor : ModProjectile
    {
        private float collideHeight;

        private float starWidth;

        private Vector2 origVel;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();

            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.scale = 1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 280;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            InitializeTrail();
        }
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                collideHeight = Main.MouseWorld.Y;
            }
            TrailSetUp();
            if(fakeTimer == 0)
            {
                Vector2 pos = Projectile.Center;
                ParticleSystem.NewParticle(pos - origVel, origVel.RotateRandom(0.1f), new FlameParticle2(10, 0, 0), Color.OrangeRed, 0.1f);
                if (Projectile.timeLeft % 4 == 0)
                    ParticleSystem.NewParticle(pos - origVel * 1.5f, origVel.RotateRandom(0.1f), new FlameParticle3(Projectile, 10, 0.1f, 0), Color.OrangeRed, 0.1f);
            }
            if (fakeTimer < 8)
            {
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -origVel, 1.5f, Color.Orange.WithAlpha(0), 0.85f, 20, extension: 120);
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -origVel, 1f, Color.Orange.WithAlpha(0), 0.85f, 20, extension: 120);
            }
            if (Projectile.Center.Y > collideHeight)
                Projectile.tileCollide = true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FakeKill();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.position += Projectile.velocity;
            FakeKill();
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            return false;
        }
        public void SpawnDust(Vector2 originPos)
        {
            Vector2 normalize = new Vector2((int)(originPos.X / 16), (int)(originPos.Y / 16)) * 16;
            int max = 6;
            for (int i = -9; i <= 9; i += 1)
            {
                Vector2 origin = normalize;
                origin.X += 16 * i;
                int x = (int)(origin.X / 16);
                int y = (int)(origin.Y / 16);
                int numtries = 0;
                while (y < Main.maxTilesY - 10 && Main.tile[x, y] != null && !WorldGen.SolidTile2(x, y) && numtries < max * 10)
                {
                    y++;
                    origin.Y = y * 16;
                    numtries++;
                }
                numtries = 0;
                while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < max)
                {
                    numtries++;
                    y--;
                    origin.Y = y * 16;
                }
                if (numtries >= max)
                    break;

                int num = 16;
                for (int j = 0; j < num; j++)
                {
                    Dust dust = Dust.NewDustPerfect(origin + Vector2.UnitY * 16 + Vector2.UnitX * j, DustID.Torch, Scale: 1f);
                    dust.noGravity = true;
                    dust.velocity = new Vector2(0, -Main.rand.NextFloat());
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;
        }

        #region draw trail
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.StoneBlast, Projectile.position);

                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<StarryNight_Explosion>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Projectile.ai[0] * Projectile.ai[1]);
            }
            if (fakeTimer < 10)
                SpawnDust(Projectile.Top);
            if (fakeTimer >= 30)
                Projectile.Kill();

            Projectile.velocity *= 0f;
            Projectile.alpha = 255;
            Projectile.timeLeft = 2;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
        }
        private List<Vector2> cache = new();
        private DanTrail trail2;
        public void TrailSetUp()
        {
            origVel = fakeTimer is 0 ? Projectile.velocity * 2 : origVel * 0.85f;
            starWidth = Projectile.ai[0] is 1 ? 32 : 16;

            if (fakeTimer > 0)
                FakeKill();
            else
                ManageCache();

            if (cache.Count > 3)
                ManageTrail();
        }
        public void ManageCache()
        {
            int cacheLength = Projectile.ai[0] is 1 ? 10 : 7;
            cache.Add(Projectile.Center + Projectile.velocity);
            while (cache.Count > cacheLength)
            {
                cache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float x = factor;
                float t = MathF.Pow(x, 1f);
                float width = BaseUtility.MultiLerp(t, 1, 1);
                float thickness = width * starWidth * 6f;
                return thickness;
            },
            factor =>
            {
                Color color1 = Color.OrangeRed;
                Color color2 = Color.Yellow;
                Color color3 = Color.White;

                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);
                lerpColor = Color.Lerp(lerpColor, Color.Transparent, 1 - lp + fakeTimer / 15f);

                float opacity = BaseUtility.MultiLerp(factor.X, 1, 1, 1, 1, 1, 0);
                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail2.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //Trail_6

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(CommonTextures.Trail_4.Value);
            effect.Parameters["uTime"]?.SetValue(Main.GlobalTimeWrappedHourly * 1f);
            effect.Parameters["repeats"]?.SetValue(2);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class StarryNight_Shard : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;

            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();

            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.scale = 1;

            Projectile.penetrate = 1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Main.rand.Next(120, 180);

            Projectile.frame = Main.rand.Next(5);
        }
        public override void AI()
        {
            Projectile.velocity *= 0.94f;
            Projectile.rotation += Projectile.velocity.X;
            Vector2 pos = Projectile.Center;
            float scale = Utils.GetLerpValue(120, 10, Projectile.timeLeft, true);
            if (Projectile.timeLeft % 4 == 0)
                ParticleSystem.NewParticle(pos, Vector2.One.RotateRandom(6.28f), new FlameParticle3(Projectile, 10, 0, 0.2f), Color.OrangeRed, 0.05f * scale);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 5, 0, Projectile.frame), Color.White, Projectile.rotation, origin, Projectile.scale, 0, 0);

            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            Rectangle glowRect = glow.Frame();
            Vector2 glowOrigin = glowRect.Size() / 2f;

            float progress = MathF.Max(1 - Projectile.timeLeft / 80f, 0);
            Color c = Color.Lerp(Color.Transparent, Color.OrangeRed with { A = 0 }, MathF.Pow(progress * 1.1f, 2f));
            float pulse = BaseUtility.MultiLerp(Main.GameUpdateCount % 10 / 10f, 0.8f, 1.2f, 0.8f);
            float resultScale = Projectile.scale * pulse * 0.25f;

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, c, 0, glowOrigin, resultScale, 0, 0f);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, c, 0, glowOrigin, resultScale, 0, 0f);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<StarryNight_Explosion>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 0, 1);
        }
    }
    public class StarryNight_Explosion : ModProjectile
    {
        private float glowTimer;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 20;
        }
        public override void AI()
        {
            if (glowTimer == 0)
            {
                SoundEngine.PlaySound(CustomSounds.StoneBlast, Projectile.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += Projectile.ai[1] is 0 ? 4 : 1;

                if (Projectile.ai[0] >= 3)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        float radius = Main.rand.NextFloat(15, 25);
                        float theta = -Main.rand.NextFloat(MathHelper.TwoPi * i / 5, MathHelper.TwoPi * (i + 1) / 5);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(radius, theta), ProjectileType<StarryNight_Shard>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                    }
                }
                for (int i = 0; i < 5; i++)
                {
                    int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, Scale: 2);
                    Main.dust[dust].velocity *= 10;
                    Main.dust[dust].noGravity = true;
                }
                for (int i = 0; i < 5; i++)
                {
                    int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<NoitaBombDust>(), Scale: 2f);
                    Main.dust[dustIndex].noGravity = true;
                    Main.dust[dustIndex].velocity *= 5f;
                }
                if (Projectile.ai[1] != 1)
                {
                    for (int i = 0; i < 20; i++)
                    {
                        int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, Scale: 2);
                        Main.dust[dust].velocity *= 10;
                        Main.dust[dust].noGravity = true;
                    }
                    for (int i = 0; i < 20; i++)
                    {
                        int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<NoitaBombDust>(), Scale: 2f);
                        Main.dust[dustIndex].noGravity = true;
                        Main.dust[dustIndex].velocity *= 5f;
                    }
                }
            }
            Lighting.AddLight(Projectile.Center, 1, 0.5f, 0.95f);
            glowTimer += 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 20f;
            float scale = Projectile.ai[1] is 0 ? 3 : 2f;
            Color edge = Color.Orange * (4f / (glowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (glowTimer + 1)) * opacity;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge, 0, origin2, scale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, scale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuinticOut.Ease(1 - opacity) * scale * 0.15f;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge, 0, origin, shockwaveScale, 0, 0);
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), core, 0, origin, shockwaveScale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class StarryNight_Moonbeam : LaserProjectile, IDrawAdditive
    {
        public Player Player => Main.player[Projectile.owner];
        public override string Texture => "Redemption/NPCs/Bosses/Erhan/ScorchingRay";
        public override void SetSafeStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            LaserScale = 1;
            LaserSegmentLength = 120;
            LaserWidth = 40;
            LaserEndSegmentLength = 60;
            MaxLaserLength = 3800;
            StopsOnTiles = false;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }
        public override bool? CanHitNPC(NPC target) => !target.friendly && AITimer >= 10 ? null : false;
        private SlotId loop;
        private ActiveSound sound;
        public override void AI()
        {
            Projectile.rotation = MathHelper.PiOver2;
            Vector2 position = Main.MouseWorld;
            Projectile.Move(new Vector2(position.X, position.Y - 1500), 8, 20);
            Projectile.position.Y = MathHelper.Max(position.Y - 1500, 50);

            #region Beginning And End Effects
            if (AITimer == 15)
            {
                if (sound == null)
                    loop = SoundEngine.PlaySound(SoundID.Zombie104 with { Pitch = -1f }, new Vector2(Projectile.Center.X, Player.Center.Y));
            }
            if (AITimer >= 10)
            {
                if (AITimer <= Projectile.ai[0] * 0.75f)
                {
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = position;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(5, Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity);
                }
                Projectile.alpha -= 10;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);
                if (Projectile.timeLeft > 30)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        int num5 = Dust.NewDust(Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * MaxLaserLength - new Vector2(60, -40), 120, 40, DustType<GlowDust>(), 0, 0, Scale: 5);
                        Color dustColor = new(255, 255, 209) { A = 0 };
                        Main.dust[num5].velocity = -Projectile.velocity * Main.rand.NextFloat(1f, 2f);
                        Main.dust[num5].color = dustColor * Projectile.Opacity;
                        Main.dust[num5].noGravity = true;
                    }
                }
            }
            else
            {
                Projectile.alpha -= 10;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);
                LaserScale += .5f;
                LaserScale = MathHelper.Min(LaserScale, 6f);
            }
            if (AITimer >= Projectile.ai[0] * 0.75f)
            {
                Projectile.friendly = false;
                if (sound != null)
                {
                    float progress = (AITimer - Projectile.ai[0] * 0.75f) / (Projectile.ai[0] * 0.2f);
                    sound.Volume = MathHelper.Lerp(1, 0, progress);
                    if (sound.Volume <= 0)
                    {
                        sound.Stop();
                        loop = SlotId.Invalid;
                    }
                }
                Projectile.alpha += 25;
            }
            #endregion

            LaserLength = MaxLaserLength;

            ++AITimer;
            SoundEngine.TryGetActiveSound(loop, out sound);
            if (sound != null)
                sound.Position = new Vector2(Projectile.Center.X, Player.Center.Y);

            if (AITimer >= Projectile.ai[0])
                Projectile.Kill();
        }
        public void AdditiveCall(SpriteBatch sB, Vector2 screenPos)
        {
            DrawTether(Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * MaxLaserLength, screenPos, Color.Orange with { A = 0 }, Color.Orange with { A = 0 }, 300 * LaserScale, Projectile.Opacity);
        }
        public override void OnKill(int timeLeft)
        {
            if (sound != null)
            {
                sound.Stop();
                loop = SlotId.Invalid;
            }
        }
        public void DrawTether(Vector2 Target, Vector2 screenPos, Color color1, Color color2, float Size, float Strength)
        {
            Effect effect = Request<Effect>("Redemption/Effects/Beam2").Value;

            Texture2D TrailTex = Request<Texture2D>("Redemption/Textures/Trails/EnergyVertical").Value;
            Texture2D TrailTex2 = Request<Texture2D>("Redemption/Textures/Trails/FlameVertical").Value;
            effect.Parameters["uTexture"]?.SetValue(TrailTex);
            effect.Parameters["progress"]?.SetValue(Main.GlobalTimeWrappedHourly / 2);

            effect.Parameters["uColor"]?.SetValue(color1.ToVector4());
            effect.Parameters["uSecondaryColor"]?.SetValue(color2.ToVector4());

            effect.Parameters["uFadeHeight"]?.SetValue(Projectile.Opacity);
            effect.Parameters["TextureMod"]?.SetValue(1f);
            effect.Parameters["lerpCap"]?.SetValue(2f);
            effect.Parameters["strengthCap"]?.SetValue(2f);
            effect.Parameters["textureY"]?.SetValue(.003f);
            effect.Parameters["strengthScale"]?.SetValue(.001f);

            Effect effect2 = effect;
            effect.Parameters["uTexture"]?.SetValue(TrailTex2);
            effect.Parameters["progress"]?.SetValue(Main.GlobalTimeWrappedHourly / 2.5f);

            Vector2 dist = Target - Projectile.Center;
            Vector2 dist2 = Projectile.Center - Target;
            TrianglePrimitive tri = new()
            {
                TipPosition = Projectile.Center - screenPos,
                Rotation = dist.ToRotation(),
                Height = Size + 20 + dist.Length() * 2f,
                Color = Color.White * Strength,
                Width = (Size + Projectile.width) * Projectile.Opacity
            };
            PrimitiveRenderer.DrawPrimitiveShape(tri, effect);
            TrianglePrimitive tri2 = new()
            {
                TipPosition = Target - screenPos,
                Rotation = dist2.ToRotation(),
                Height = Size + 20 + dist2.Length() * 2f,
                Color = Color.White * Strength,
                Width = (Size + Projectile.width) * Projectile.Opacity
            };
            PrimitiveRenderer.DrawPrimitiveShape(tri2, effect2);
        }
        public override bool PreDraw(ref Color lightColor) => false;
        #region Collisions
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = new Vector2(1.5f, 0).RotatedBy(Projectile.rotation);
            float point = 0f;
            // Run an AABB versus Line check to look for collisions
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + unit * LaserLength, 60 * LaserScale, ref point))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion
    }
}
