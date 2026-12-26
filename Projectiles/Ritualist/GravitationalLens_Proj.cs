using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Items.Usable;
using Redemption.Particles;
using ReLogic.Content;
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
    public class GravitationalLens_Proj : ModProjectile
    {
        public Player Player => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[0];
        public ref float AccumulatedDamage => ref Projectile.ai[1];
        public ref float SpiritLevel => ref Projectile.ai[2];

        public bool detonate;

        public float scale;

        public float scaleIncrease;

        public float scaleDecrease;

        public float scaleMax;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();

            Projectile.width = 280;
            Projectile.height = 280;
            Projectile.penetrate = -1;

            Projectile.hostile = false;
            Projectile.friendly = false;

            Projectile.tileCollide = false;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            scale = 0.1f;
            scaleIncrease = 1.2f;
            scaleDecrease = 0.9f;
            scaleMax = 2.75f;

            detonate = true;
        }
        public override void AI()
        {
            if (Projectile.frameCounter++ >= 5)
            {
                Projectile.frameCounter = 0;
                if (Projectile.frame++ >= 3)
                {
                    Projectile.frame = 0;
                }
            }
            Projectile.rotation += 0.05f;

            if (scale > 0.56f)
                Projectile.friendly = true;
            else
                Projectile.friendly = false;

            NPC target = null;
            if (RedeHelper.ClosestNPC(ref target, Projectile.width * 3, Projectile.Center))
            {
                if (target.active && !target.friendly && !target.dontTakeDamage && target.knockBackResist > 0 && !target.boss)
                    target.Move(Projectile.Center, 30, 20);
            }

            if (Timer < 120)
            {
                ItemGrab();
                Expand();
            }
            else
                Shrink();

            if (scale > 0.56f && Timer <= 100)
            {
                ParticleSystem.NewParticle(Projectile.Center, Vector2.One.RotateRandom(6.28f), new FlameParticle(30, 0.95f, 0.91f), Color.OrangeRed, 0.35f, Layer.BeforeNPCs);

                if(SpiritLevel >= 4) 
                {
                    if (Timer % 10 == 0)
                    {
                        if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center))
                        {
                            Vector2 dir = Projectile.Center.DirectionTo(target.Center).RotateRandom(1.5f);
                            Vector2 pos = Projectile.Center + dir * 50;
                            Color c = new Color(255, 129, 50);
                            RedeParticleManager.CreateImpactParticle(pos, dir * 20, .75f, c, 8);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, dir * 5, ProjectileType<GravitationalLens_Jet>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                            SoundEngine.PlaySound(SoundID.Item73 with { Volume = 1f }, Projectile.Center);
                        }
                    }
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, Projectile.width / 2, targetHitbox))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            AccumulatedDamage += damageDone;
        }
        public override void OnKill(int timeLeft)
        {
            if (SpiritLevel >= 2)
            {
                int count = (int)MathHelper.Clamp(AccumulatedDamage / 500, 0, 10);
                for (int i = 0; i < count; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(8, MathHelper.ToRadians(i * 360 / count)), ProjectileType<GravitationalLens_Jet>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }
            }
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<GravitationalLens_Explosion>(), Projectile.damage * 3, Projectile.knockBack, Projectile.owner);
            SoundEngine.PlaySound(SoundID.Item100 with { Volume = 1, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest }, Projectile.position);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (Timer > 120)
            {
                DrawBlackhole();
                DrawBlackhole2();
                DrawGlowDisk();
            }
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
        }
        public void ItemGrab()
        {
            Rectangle windHitbox = Utils.CenteredRectangle(Projectile.Center, new Vector2(Projectile.width * 2));

            for (int i = 0; i < Main.maxItems; i++)
            {
                Item item = Main.item[i];
                if (item.ModItem is RitSpirit or ShadeSpirit)
                    continue;

                if (windHitbox.Intersects(item.getRect()))
                {
                    Vector2 moveTo = Projectile.Center;
                    Vector2 move = moveTo - item.Center;
                    float magnitude = MathF.Sqrt(move.X * move.X + move.Y * move.Y);
                    float speed = 20;
                    float turnResistance = 10;
                    if (magnitude > speed)
                    {
                        move *= speed / magnitude;
                    }
                    move = (item.velocity * turnResistance + move) / (turnResistance + 1f);
                    magnitude = MathF.Sqrt(move.X * move.X + move.Y * move.Y);
                    if (magnitude > speed)
                    {
                        move *= speed / magnitude;
                    }
                    item.velocity = move;
                }
            }
        }
        public void MakeDust()
        {
            float angle = Main.rand.NextFloat(0, 6.28f);
            Vector2 offset = RedeHelper.PolarVector(Projectile.width * 1.5f, angle);
            RedeParticleManager.CreateSharpParticle(Projectile.Center + offset, -offset * 0.1f, 1f, Color.OrangeRed.WithAlpha(0), 20, 0.92f);
        }
        public void Expand()
        {
            Timer++;
            scale *= scaleIncrease;
            scale = MathHelper.Clamp(scale, 0, scaleMax);

            if (scale >= scaleMax && Timer < 110)
                MakeDust();
        }
        public void Shrink()
        {
            if (scale > 0.5f)
            {
                scale *= scaleDecrease;
            }
            else
            {
                Timer++;
            }
            if (Timer > 140)
                Projectile.Kill();
        }
        public void DrawBlackhole()
        {
            Texture2D tex = Request<Texture2D>("Redemption/Textures/TransitionTex").Value;
            Rectangle rect = tex.Frame();
            Vector2 origin = rect.Size() / 2f;

            Color color = Timer < 120 ? Color.OrangeRed : Color.Lerp(Color.White with { A = 0 }, Color.Black, scale - 1);
            float pulse = BaseUtility.MultiLerp(Main.GameUpdateCount % 8 / 8f, 0.8f, 1.2f, 0.8f) * 0.75f;
            float resultScale = scale > 0.5f ? scale  : scale * pulse;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, color, 0, origin, resultScale * 0.4f, 0, 0f);
        }
        public void DrawBlackhole2()
        {
            Texture2D tex = Request<Texture2D>("Redemption/Textures/Circle2").Value;
            Rectangle rect = tex.Frame();
            Vector2 origin = rect.Size() / 2f;

            Color color = Timer < 120 ? Color.Black : Color.Lerp(Color.White with { A = 0 }, Color.Black, scale - 1);
            float pulse = BaseUtility.MultiLerp(Main.GameUpdateCount % 8 / 8f, 0.8f, 1.2f, 0.8f) * 0.75f;
            float resultScale = scale > 0.5f ? scale : scale * pulse;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, color, 0, origin, resultScale * 0.4f, 0, 0f);
        }
        public void DrawGlowDisk()
        {
            Texture2D tex = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = tex.Frame();
            Vector2 origin = rect.Size() / 2f;

            Color color = Timer < 120 ? new Color(255, 255, 100) : Color.Lerp(Color.Transparent, new Color(255, 255, 100), scale - 1f);
            float pulse = BaseUtility.MultiLerp(Main.GameUpdateCount % 60 / 60f, 0.95f, 1.05f, 0.95f) * 0.75f;
            float resultScale = scale > 1.5f ? scale : 0;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int i = 0; i < 64; i++)
            {
                Vector2 pos = Projectile.Center + RedeHelper.PolarVector(100 * scale / scaleMax, 6.28f / 64 * i);
                Main.EntitySpriteDraw(tex, pos - Main.screenPosition, null, color, 0, origin, resultScale * pulse * 0.5f, 0, 0f);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class GravitationalLens_Explosion : ModProjectile
    {
        private float GlowTimer;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjExplosive[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 500;
            Projectile.height = 500;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 20;
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item70 with { Volume = 1f, Pitch = 0.1f }, Projectile.Center);
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1, 245 / 255, 125 / 255);
            GlowTimer += 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float scale = 3;
            float opacity = Projectile.timeLeft / 20f;
            Color edge = Color.OrangeRed * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (GlowTimer + 1)) * opacity;

            Vector2 position = Projectile.Center - Main.screenPosition;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge, 0, origin2, scale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, scale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuinticOut.Ease(1 - opacity) * scale * 0.3f;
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
    public class GravitationalLens_Jet : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;

            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;

            Projectile.timeLeft = 200;
            Projectile.extraUpdates = 10;
        }
        public override void AI()
        {
            if (Projectile.timeLeft < 160)
            {
                NPC target = null;
                Projectile.friendly = true;
                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                {
                    Projectile.UniformMotion(target.Center, 5, Utils.GetLerpValue(160, 120, Projectile.timeLeft) * 0.08f);
                }
            }
            RedeParticleManager.CreateLaserParticle(Projectile.Center, Projectile.velocity, 1.5f, new Color(255, 129, 50), 8, 3, layer: Layer.BeforeProjectiles);
            RedeParticleManager.CreateShadowParticle(Projectile.Center, Projectile.velocity.SafeNormalize(default), new Vector2(0.15f), 12, .99f, .94f, Layer.BeforeProjectiles);
            Lighting.AddLight(Projectile.Center, .5f, .15f, .05f);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 vel = Projectile.velocity.SafeNormalize(Vector2.Zero).RotateRandom(6.28f) * Main.rand.NextFloat(12, 24);
                for (int j = 0; j < 5; j++)
                {
                    RedeParticleManager.CreateWhiteGlowParticle(Projectile.Center, vel, new Vector2(0.1f), Color.Black, 20);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, vel, new Vector2(0.6f), new Color(255, 129, 20), 20);
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
    public class GravitationalLens_BlackholeRenderer : ModSystem
    {
        private static RenderTarget2D drawTarget;
        public override void Load()
        {
            if (Main.dedServ)
                return;

            On_Main.DrawSuperSpecialProjectiles += DrawBlackHoles;
            On_Main.CheckMonoliths += DrawTargets;
            Main.OnResolutionChanged += (Vector2 obj) => CreateRenders();
            CreateRenders();
        }

        public override void Unload()
        {
            On_Main.DrawSuperSpecialProjectiles -= DrawBlackHoles;
            On_Main.CheckMonoliths -= DrawTargets;
            Main.OnResolutionChanged -= (Vector2 obj) => CreateRenders();
        }

        private static void CreateRenders()
        {
            if (Main.dedServ)
                return;

            Main.QueueMainThreadAction(() =>
            {
                if (drawTarget != null && !drawTarget.IsDisposed)
                    drawTarget.Dispose();
                drawTarget = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
            });
        }
        private void DrawBlackHoles(On_Main.orig_DrawSuperSpecialProjectiles orig, Main self, List<int> projCache, bool startSpriteBatch)
        {
            orig(self, projCache, startSpriteBatch);

            if (Main.gameMenu || Main.dedServ)
                return;

            bool exists = false;

            foreach (Projectile proj in Main.projectile)
            {
                if (proj.active && proj.ModProjectile is GravitationalLens_Proj)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
                return;

            Render();
        }
        Asset<Texture2D> tex;
        private void DrawTargets(On_Main.orig_CheckMonoliths orig)
        {
            orig();

            if (Main.dedServ)
                return;

            if (drawTarget == null || drawTarget.IsDisposed)
                return;

            SpriteBatch sb = Main.spriteBatch;
            GraphicsDevice gd = Main.graphics.GraphicsDevice;

            RenderTargetBinding[] oldtargets = gd.GetRenderTargets();
            gd.SetRenderTarget(drawTarget);
            gd.Clear(Color.Transparent);
            sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.ZoomMatrix);

            //SoftGlow TransitionTex
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/TransitionTex");

            foreach (Projectile proj in Main.projectile)
            {
                if (!proj.active || proj.ModProjectile is not GravitationalLens_Proj blackhole)
                    continue;

                float pulse = BaseUtility.MultiLerp(Main.GameUpdateCount % 8 / 8f, 0.8f, 1.2f, 0.8f) * 0.75f;
                float scale = blackhole.scale * 0.35f;
                float resultScale = scale > 0.5f ? scale : scale * pulse;
                sb.Draw(tex.Value, proj.Center  - Main.screenPosition, null, Color.White, 0, tex.Size() / 2, resultScale, 0, 0);
            }
            sb.End();
            gd.SetRenderTargets(oldtargets);
        }
        private void Render()
        {
            SpriteBatch sb = Main.spriteBatch;
            GraphicsDevice gd = Main.graphics.GraphicsDevice;

            if (drawTarget == null || drawTarget.IsDisposed)
                return;

            Effect effect = Request<Effect>("Redemption/Effects/Blackhole2", AssetRequestMode.ImmediateLoad).Value;
            if (effect != null)
            {
                Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
                Matrix view = Main.GameViewMatrix.ZoomMatrix;
                Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);
                Color col1 = Color.OrangeRed;
                Color col2 = new Color(255, 255, 100, 255);

                effect.Parameters["transformMatrix"]?.SetValue(projection);
                effect.Parameters["sampleTexture"]?.SetValue(drawTarget);
                //effect.Parameters["textureSize"]?.SetValue(new Vector2(1f / drawTarget.Width, 1f / drawTarget.Height));
                effect.Parameters["coreThreshold"]?.SetValue(0.65f);
                effect.Parameters["edgeSoftness"]?.SetValue(0.1f);

                effect.Parameters["glowIntensity"]?.SetValue(1f);
                effect.Parameters["glowColor"]?.SetValue(col1.ToVector4());

                effect.Parameters["ringIntensity"]?.SetValue(3);
                effect.Parameters["ringWidth"]?.SetValue(0.12f);
                effect.Parameters["ringColor"]?.SetValue(col2.ToVector4());

                sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, default, RasterizerState.CullNone, effect, Matrix.Identity);
                sb.Draw(drawTarget, Vector2.Zero, Color.White);
                sb.End();
            }
        }
    }
    public class GravitationalLens_Jet_old : ModProjectile
    {
        private ref float HostIndex => ref Projectile.ai[0];
        private ref float Rotation => ref Projectile.ai[1];
        private ref float Length => ref Projectile.ai[2];
        private bool shrink;
        private Vector2 spawnPoint;
        public override string Texture => "Redemption/Textures/Ray2";
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;

            InitializeTrail();
        }
        public override void OnSpawn(IEntitySource source)
        {
            spawnPoint = Projectile.Center;
        }
        public override void AI()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile host = Main.projectile[i];
                if (!host.active || host.ModProjectile is not GravitationalLens_Proj || HostIndex != i)
                    continue;

                shrink = host.ai[0] >= 120;
                Length = shrink ? MathHelper.Clamp(Length - 5, 0, 50) : MathHelper.Clamp(Length + 2, 0, 50);

                Projectile.Center = host.Center + RedeHelper.PolarVector(Length * 10, Rotation);
                Projectile.rotation = host.Center.DirectionTo(Projectile.Center).ToRotation();
            }

            if (!shrink)
            {
                NumPoints = (int)MathF.Min(200, NumPoints + 9);
            }
            else
                NumPoints -= 15;

            Rotation += 0.0025f;
            TrailSetUp();

            if (NumPoints <= 3 && shrink)
                Projectile.Kill();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckLinearCollision(spawnPoint, Projectile.Center, targetHitbox, out Vector2 _))
                return true;
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 1);
            Vector2 origin = new(texture.Width / 2f, texture.Height);
            Vector2 scale = new(Length / 16, Length / 12);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            //Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Color.OrangeRed * 0.5f, Projectile.rotation - MathHelper.PiOver2, origin, scale, spriteEffects, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            DrawTrail();
            return false;
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 3;
        public void TrailSetUp()
        {
            if (NumPoints > 0)
                ManageCache();
            if (cache.Count > 3)
                ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 Center = spawnPoint;

            cache = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                Vector2 result = Vector2.UnitX * -10 + Vector2.UnitX * i * 3f;
                result = result.RotatedBy(Projectile.rotation);
                cache.Add(Center + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float x = factor;
                float width = EaseFunction.EaseQuinticIn.Ease(factor) * MathF.Pow(NumPoints / 200f, 1);
                float thickness = 20 + width * 60;
                return thickness;
            },
            factor =>
            {
                Color c = new Color(255, 100, 30, 255);
                float opacity = EaseFunction.EaseQuarticOut.Ease(1 - factor.X) * (Length / 25f - 1);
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
            Main.spriteBatch.BeginDefault(true);

            Effect effect = Request<Effect>("Redemption/Effects/BlackholeJet").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //c Trail_3 Trail_2 StreakLightning
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_4").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * -0.01f);
            effect.Parameters["repeats"]?.SetValue(2);
            effect.Parameters["intensityBase"]?.SetValue(1.5f);
            effect.Parameters["intensityUnder"]?.SetValue(.5f);
            effect.Parameters["intensityLast"]?.SetValue(1);
            effect.Parameters["a"]?.SetValue(1);
            effect.Parameters["b"]?.SetValue(1);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
