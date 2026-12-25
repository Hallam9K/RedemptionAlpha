using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Lab.MACE;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Net;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_MagmaPillar : ModRedeProjectile
    {
        private ref float Timer => ref Projectile.localAI[0];

        private ref float Thickness => ref Projectile.ai[0];

        private float length;

        private ref float MaxLength => ref Projectile.ai[1];

        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 160;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
            Projectile.timeLeft = 180 + 60;

            length = 100;

            Projectile.Redemption().friendlyHostile = true;
            Projectile.Redemption().ParryBlacklist = true;

            InitializeTrail();
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) => modifiers.Knockback *= 0;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];

            length = MathF.Min(100 * Timer, MaxLength);
            TrailSetUp();

            Timer++;
            if (Projectile.timeLeft - 51 <= 0 || !npc.active || npc.ModNPC == null || npc.ModNPC is not FoolBoss || npc.ai[0] == (int)FoolBoss.ActionState.Defeat)
            {
                FadeOut();
            }
            else
            {
                if (Timer < 80)
                {
                    flareIntensity = MathHelper.Lerp(0f, 1f * (Thickness / 60), Timer / 80f);
                    return;
                }

                if (Timer == 80)
                {
                    if (Projectile.DistanceSQ(Main.LocalPlayer.Center) < 3000 * 3000)
                    {
                        SoundEngine.PlaySound(CustomSounds.FlameRise2.WithVolumeScale(2f));
                        SoundEngine.PlaySound(CustomSounds.GigaFlame.WithPitchOffset(.6f).WithVolumeScale(.7f));

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += Thickness > 120 ? 50 : 12;
                    }

                    flareIntensity = 8 * (Thickness / 60);
                }

                if (Projectile.DistanceSQ(Main.LocalPlayer.Center) < 3000 * 3000)
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, Thickness > 120 ? 6 : 3);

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

                if (Thickness > 90)
                {
                    // Rain fire
                    if (Timer % 3 == 0)
                    {
                        //SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, Projectile.position);
                        Projectile.NewProjectile(npc.GetSource_FromAI(), Projectile.Center.X + Main.rand.Next(-120, 121), Projectile.Center.Y, Main.rand.Next(-16, 17), Main.rand.Next(-20, -10), ProjectileType<FoolBoss_SlateRocks>(), (int)(Projectile.damage * .9f), 3, Main.myPlayer, Main.rand.Next(4), Main.rand.Next(1, 3));
                    }
                }

                Projectile.alpha -= 20;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);
            }
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.alpha <= 100 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.alpha <= 100;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 600);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 600);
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
                Main.EntitySpriteDraw(tex.Value, pos - Main.screenPosition, null, Projectile.GetAlpha(Color.OrangeRed), 0, origin, 1, 0, 0f);
                Main.EntitySpriteDraw(tex.Value, pos - Main.screenPosition, null, Projectile.GetAlpha(Color.OrangeRed), 0, origin, 1, 0, 0f);
            }

            Asset<Texture2D> flare = CommonTextures.BigFlare;
            float opacity = MathHelper.Min(1, flareIntensity);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Color.Yellow * opacity, 0, flare.Size() / 2, flareIntensity * .4f * Main.rand.NextFloat(.8f, 1.2f), 0, 0f);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Color.OrangeRed * opacity, 0, flare.Size() / 2, flareIntensity * Main.rand.NextFloat(.8f, 1.2f), 0, 0f);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Color.DarkOrange * opacity * .2f, 0, flare.Size() / 2, flareIntensity * 3 * Main.rand.NextFloat(.8f, 1.2f), 0, 0f);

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
                Color color1 = Color.OrangeRed;
                Color color2 = Color.Yellow;
                Color color3 = Color.White;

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

            Color c = Color.LightYellow;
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
        #region Collisions
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 unit = Projectile.velocity.SafeNormalize(default);

            float thickness = (Thickness * 2) - 20;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + unit * length * 0.33f, thickness * 1.333f, ref point))
                return true;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + unit * length * 0.33f, Projectile.Center + unit * length * 0.66f, thickness, ref point))
                return true;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + unit * length * 0.66f, Projectile.Center + unit * length, thickness * 0.666f, ref point))
                return true;

            return false;
        }
        #endregion
    }
}