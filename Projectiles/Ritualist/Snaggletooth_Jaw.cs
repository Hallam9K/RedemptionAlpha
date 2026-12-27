using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class Snaggletooth_Jaw : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private ref float SwingDir => ref Projectile.ai[0];
        private ref float Clash => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private float progress;

        private float startRotation;

        private float swingProgress;

        private Vector2 positionVector;

        private Vector2 hitboxPositionVector;

        private Vector2 spawnPoint;

        private float offset = 300;
        public override void SetStaticDefaults()
        {
            ElementID.ProjWater[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 140;
            Projectile.height = 140;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            if (Timer == 0)
            {
                Projectile.spriteDirection = Player.direction;
                spawnPoint = Player.RotatedRelativePoint(Player.MountedCenter) + Projectile.velocity.SafeNormalize(default) * (60 - offset);

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Slash2, Player.position);
            }
            Projectile.Center = spawnPoint + hitboxPositionVector;

            if (Projectile.OwnedLocally)
            {
                progress = Timer / (30 * Projectile.MaxUpdates);
                if (Timer == 0)
                {
                    Projectile.friendly = true;
                    startRotation = Player.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                }
                if (progress < 1)
                {
                    swingProgress = MathF.Min(progress * 2.5f, 1);
                    float angle = (-0.35f + swingProgress * 0.35f) * MathHelper.TwoPi;
                    Vector2 ellipse = new(320 * MathF.Cos(angle * SwingDir) + offset, 100 * MathF.Sin(angle * SwingDir));

                    float extraRotation = (1 - EaseFunction.EaseQuinticOut.Ease(swingProgress)) * -0.75f * SwingDir;
                    ellipse = ellipse.RotatedBy(startRotation + extraRotation);
                    ellipse.X *= Projectile.spriteDirection;
                    positionVector = ellipse;

                    Vector2 ellipse2 = new(320 + offset, 0);
                    ellipse2 = ellipse2.RotatedBy(startRotation + extraRotation);
                    ellipse2.X *= Projectile.spriteDirection;
                    hitboxPositionVector = ellipse2;

                    if(swingProgress >= 0.6f)
                    {
                        if (Clash is 0)
                        {
                            Clash = 1;
                            DrawParticle();
                        }
                    }
                }
                if (progress >= 1)
                {
                    Projectile.Kill();
                }
                TrailSetUp();
                Projectile.friendly = Timer != 0 && swingProgress < 1;
                Timer++;
            }
            Projectile.rotation = positionVector.ToRotation();
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Vector2.Lerp(Player.Center, Projectile.Center, 0.1f);
                Vector2 lineEnd = Vector2.Lerp(Player.Center, Projectile.Center, 1f);
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Player.Center, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Player.Center, Projectile.Center, 1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 30 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.GetLifeStats(out int statLife, out int statLifeMax);
            if (statLife <= statLifeMax * 15 / 100 && statLifeMax > 5 && !target.boss && RitualistPlayer.MortalOrDummyExceptBossActive(target))
            {
                CombatText.NewText(target.getRect(), Color.Orange, "Executed!");
                for (int i = 0; i < 10; i++)
                {
                    int dustIndex4 = Dust.NewDust(new Vector2(target.position.X, target.position.Y), target.width, target.height, DustID.Blood, Scale: 3f);
                    Main.dust[dustIndex4].velocity *= 5f;
                }
                RitualistPlayer.SpawnRitSpirit(Mod, target, Player, 5f);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    target.StrikeInstantKill();
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            return false;
        }
        private void DrawParticle()
        {
            Vector2 dir = hitboxPositionVector.SafeNormalize(default);
            Vector2 orthoDir = hitboxPositionVector.SafeNormalize(default).RotatedBy(1.57f);
            Vector2 pos = Projectile.Center;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 2; j ++)
                {
                    int d = j < 1 ? 1 : -1;
                    float randRotation = Main.rand.NextFloat(0.15f);
                    float randVelocity = Main.rand.Next(24, 48);
                    int duration = Main.rand.Next(18, 24);
                    Vector2 p = pos - orthoDir * d * 30 - dir * 80 - dir * i * 55;
                    RedeParticleManager.CreateSharpParticle(p, d * orthoDir.RotateRandom(randRotation) * randVelocity, 1f, Color.White, duration, 0.81f, 15);
                }
            }
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private List<Vector2> cache2 = new();
        private DanTrail trail2;
        private List<Vector2> cache3 = new();
        private DanTrail trail3;
        private List<Vector2> cache4 = new();
        private DanTrail trail4;
        private int NumPoints = 40;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                ManageTrail();
            }
        }
        public void ManageCache()
        {
            float xLength = 240;
            float yLength = 120;
            float rotationRatio = 0.325f;
            float startOffset = -0.3f;

            cache = new List<Vector2>();
            cache2 = new List<Vector2>();
            cache3 = new List<Vector2>();
            cache4 = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float angleRatio = startOffset + internalDiv * rotationRatio;
                float x = xLength * MathF.Cos(angleRatio * MathHelper.TwoPi * SwingDir);
                float y = yLength * MathF.Sin(angleRatio * MathHelper.TwoPi * SwingDir);
                Vector2 ellipse = new(x + offset, y);

                float extraRotation = (0.85f - EaseFunction.EaseQuinticOut.Ease(MathF.Min(progress * 2.5f, 1))) * -0.75f * SwingDir;
                ellipse = ellipse.RotatedBy(startRotation + extraRotation);
                ellipse.X *= Projectile.spriteDirection;

                cache.Add(spawnPoint + ellipse);
                cache2.Add(spawnPoint + ellipse * 0.9f);
                cache3.Add(spawnPoint + ellipse * 0.8f);
                cache4.Add(spawnPoint + ellipse * 0.7f);
            }
        }

        public void InitializeTrail()
        {
            Color color1 = new(200, 200, 200, 255);
            Color color2 = new(100, 100, 100, 0);
            float thickness = 40;

            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = EaseFunction.EaseQuadOut.Ease(factor);
                float widthFunction = 6 * mult * (1 - mult);
                return widthFunction * thickness;
            },
            factor =>
            {
                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);
                return lerpColor;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = EaseFunction.EaseQuadOut.Ease(factor);
                float widthFunction = 6 * mult * (1 - mult);
                return widthFunction * thickness;
            },
            factor =>
            {
                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);
                return lerpColor;
            });
            trail3 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = EaseFunction.EaseQuadOut.Ease(factor);
                float widthFunction = 6 * mult * (1 - mult);
                return widthFunction * thickness;
            },
            factor =>
            {
                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);
                return lerpColor;
            });
            trail4 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = EaseFunction.EaseQuadOut.Ease(factor);
                float widthFunction = 6 * mult * (1 - mult);
                return widthFunction * thickness;
            },
            factor =>
            {
                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);
                return lerpColor;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), spawnPoint);
            trail2.SetPositions(cache2.ToArray(), spawnPoint);
            trail3.SetPositions(cache3.ToArray(), spawnPoint);
            trail4.SetPositions(cache4.ToArray(), spawnPoint);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/TrailNoisyFadeInOut").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_2").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Projectile.spriteDirection * SwingDir);

            Vector2 p = new(MathHelper.Clamp(progress * 2f, 0, 0.5f), MathHelper.Clamp(-0.25f + progress * 1.25f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(2);
            effect.Parameters["outlineWidth"]?.SetValue(0.5f);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail4?.Render(effect);
            trail3?.Render(effect);
            trail2?.Render(effect);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion

    }
}
