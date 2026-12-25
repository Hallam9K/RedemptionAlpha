using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion
{
    public class SacredEmber_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            Projectile.velocity.Y += 0.05f;
            if (Projectile.velocity.Y >= 1.4f)
                Projectile.velocity.Y = 1.4f;

            Projectile.position.X += (float)Math.Sin(Projectile.localAI[0]++ / 90) * 2;

            if (Projectile.timeLeft == 30)
                SoundEngine.PlaySound(CustomSounds.FireExplosion.WithPitchOffset(-0.5f), Projectile.position);

            int dust = Dust.NewDust(Projectile.Center + new Vector2(0, 10), 1, 1, DustType<GlowDust>(), Scale: 3f);
            Main.dust[dust].noGravity = true;
            Main.dust[dust].velocity *= .5f;
            Main.dust[dust].velocity.Y -= 2f;
            Main.dust[dust].color = new(0, 0, 0);

            dust = Dust.NewDust(Projectile.Center + new Vector2(0, 10), 1, 1, DustType<GlowDust>(), Scale: 2f);
            Main.dust[dust].noGravity = true;
            Main.dust[dust].velocity *= .5f;
            Main.dust[dust].velocity.Y -= 2f;
            Main.dust[dust].color = new(155, 6, 13) { A = 0 };

            dust = Dust.NewDust(Projectile.Center + new Vector2(0, 10), 1, 1, DustType<GlowDust>(), Scale: 1f);
            Main.dust[dust].noGravity = true;
            Main.dust[dust].velocity *= .5f;
            Main.dust[dust].velocity.Y -= 2.5f;
            Main.dust[dust].color = new(244, 75, 36) { A = 0 };

            dust = Dust.NewDust(Projectile.Center + new Vector2(0, 10), 1, 1, DustType<GlowDust>(), Scale: .6f);
            Main.dust[dust].noGravity = true;
            Main.dust[dust].velocity *= .5f;
            Main.dust[dust].velocity.Y -= 3f;
            Main.dust[dust].color = new(255, 253, 252) { A = 0 };

            RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.SpreadUp(3), 1, RedeParticleManager.sacredFlameColors, Main.rand.Next(90, 121));

            Main.LocalPlayer.RedemptionScreen().TimedZoom(new Vector2(1.6f, 1.6f), 200, 100);

            ScreenPlayer.CutsceneLock(Main.LocalPlayer, Projectile, ScreenPlayer.CutscenePriority.Max, 4000, 0, 0);
            if (Main.netMode != NetmodeID.Server)
            {
                VignettePlayer vignettePlayer = Main.LocalPlayer.GetModPlayer<VignettePlayer>();
                vignettePlayer.SetVignette(60f, 600, 0.6f, Color.Black, Projectile.Center);
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.MissileExplosion.WithPitchOffset(-.5f), Projectile.Center);
                SoundEngine.PlaySound(CustomSounds.MetalExplosion, Projectile.Center);
            }

            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 50;

            RedeDraw.SpawnExplosion(Projectile.Center, RedeParticleManager.sacredFlameColors[0].WithAlpha(1), DustID.RedTorch, 10, scale: 6, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
            RedeDraw.SpawnExplosion(Projectile.Center, RedeParticleManager.sacredFlameColors[1].WithAlpha(1), DustID.Torch, 10, scale: 4, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
            RedeDraw.SpawnExplosion(Projectile.Center, RedeParticleManager.sacredFlameColors[2].WithAlpha(1), DustID.WhiteTorch, 10, scale: 2, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());

            for (int i = 0; i < 20; i++)
                RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(20), 5, RedeParticleManager.sacredFlameColors, Main.rand.Next(90, 121), 0.9f);

            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(0, 100), new Vector2(0, -1), ProjectileType<SacredEmber_Eruption>(), 0, 0, Main.myPlayer, 180, 1400);
            }
        }
    }
    public class SacredEmber_Eruption : ModProjectile
    {
        private ref float Timer => ref Projectile.localAI[0];

        private ref float Thickness => ref Projectile.ai[0];

        private float length;

        private ref float MaxLength => ref Projectile.ai[1];

        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.width = 160;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
            Projectile.timeLeft = 180 + 60;

            length = 100;

            Projectile.Redemption().ParryBlacklist = true;

            InitializeTrail();
        }
        public override void AI()
        {
            length = MathF.Min(100 * Timer, MaxLength);
            TrailSetUp();

            Timer++;
            if (Projectile.timeLeft - 51 <= 0)
            {
                FadeOut();
            }
            else
            {
                ScreenPlayer.CutsceneLock(Main.LocalPlayer, Projectile.Center - new Vector2(0, 100), ScreenPlayer.CutscenePriority.Max, 4000, 0, 0);
                if (Main.netMode != NetmodeID.Server)
                {
                    VignettePlayer vignettePlayer = Main.LocalPlayer.GetModPlayer<VignettePlayer>();
                    vignettePlayer.SetVignette(60f, 600, 0.5f, Color.IndianRed, Projectile.Center);
                }

                if (Timer == 1)
                {
                    if (Projectile.DistanceSQ(Main.LocalPlayer.Center) < 3000 * 3000)
                    {
                        SoundEngine.PlaySound(CustomSounds.FlameRise2.WithVolumeScale(2f));
                        SoundEngine.PlaySound(CustomSounds.GigaFlame.WithPitchOffset(.6f).WithVolumeScale(.7f));

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 50;
                    }
                }

                flareIntensity = 4;

                if (Projectile.DistanceSQ(Main.LocalPlayer.Center) < 3000 * 3000)
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 6);

                flareIntensity *= .8f;
                float minFlare = 2 * (Thickness / 60);
                flareIntensity = MathHelper.Max(flareIntensity, minFlare);

                for (int i = 0; i < 3; i++)
                {
                    Vector2 spawnPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                    float distToRatio = 3 - 2f * MathF.Abs(spawnPos.X - Projectile.Center.X) / 80f;
                    Dust dust = Dust.NewDustPerfect(spawnPos, DustType<GlowDust>(), new Vector2(0, -15 * distToRatio), 0, Color.Salmon with { A = 0 }, 1.5f);
                    dust.noGravity = true;

                    Dust dust1 = Dust.NewDustPerfect(spawnPos, DustType<NoitaBombDust>(), new Vector2(0, -25 * distToRatio), 0, Color.Salmon with { A = 0 }, 1.5f);
                    dust1.noGravity = true;
                }

                Projectile.alpha -= 20;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);
            }
        }

        float flareIntensity;
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();

            Asset<Texture2D> tex = CommonTextures.SoftGlow;
            Vector2 origin = tex.Size() / 2f;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i <= 16; i++)
            {
                Vector2 pos = Projectile.Center + new Vector2(10 * i - 80, 0);
                Main.EntitySpriteDraw(tex.Value, pos - Main.screenPosition, null, Projectile.GetAlpha(RedeParticleManager.sacredFlameColors[0].WithAlpha(1)), 0, origin, 1, 0, 0f);
                Main.EntitySpriteDraw(tex.Value, pos - Main.screenPosition, null, Projectile.GetAlpha(RedeParticleManager.sacredFlameColors[1].WithAlpha(1)), 0, origin, 1, 0, 0f);
            }

            Asset<Texture2D> flare = CommonTextures.BigFlare;
            float opacity = MathHelper.Min(1, flareIntensity);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, RedeParticleManager.sacredFlameColors[2].WithAlpha(1) * opacity, 0, flare.Size() / 2, flareIntensity * .4f * Main.rand.NextFloat(.8f, 1.2f), 0, 0f);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, RedeParticleManager.sacredFlameColors[1].WithAlpha(1) * opacity, 0, flare.Size() / 2, flareIntensity * Main.rand.NextFloat(.8f, 1.2f), 0, 0f);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, RedeParticleManager.sacredFlameColors[0].WithAlpha(1) * opacity * .2f, 0, flare.Size() / 2, flareIntensity * 3 * Main.rand.NextFloat(.8f, 1.2f), 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        private void FadeOut()
        {
            Projectile.alpha += 5;
            float minFlare = 2 * (Thickness / 60);
            flareIntensity = MathHelper.Lerp(minFlare, 0f, Projectile.alpha / 255f);
            Thickness *= .98f;
            length *= .98f;

            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }
        #region draw trail
        private DanTrail trail;
        private List<Vector2> cache = new();
        private readonly int NumPoints = 100;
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
            Vector2 anchorPoint = Projectile.Center;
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
                float widthFunc = EaseFunction.EaseCubicIn.Ease(1 - factor) + 0.5f;
                return widthFunc * Thickness;
            },
            factor =>
            {
                Color color1 = RedeParticleManager.sacredFlameColors[0].WithAlpha(1);
                Color color2 = RedeParticleManager.sacredFlameColors[1].WithAlpha(1);
                Color color3 = RedeParticleManager.sacredFlameColors[2].WithAlpha(1);

                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);
                lerpColor = Color.Lerp(lerpColor, Color.Transparent, EaseFunction.EaseQuadIn.Ease(lp));
                float opacity = Projectile.Opacity;
                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/Laser").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);

            //Trail_4 EnergyVertical FlameVertical Trail_2 Trails
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_2").Value;
            Texture2D tex1 = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            Color c = RedeParticleManager.sacredFlameColors[2].WithAlpha(1);
            c *= Projectile.Opacity;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTexture1"]?.SetValue(tex1);
            effect.Parameters["uColor"]?.SetValue(c.ToVector4());
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.025f);
            effect.Parameters["strength"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(-2);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}