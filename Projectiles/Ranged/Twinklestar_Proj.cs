using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ranged
{
    public class Twinklestar_TinyStar : ModProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.alpha = 5;
            Projectile.scale = Main.rand.NextFloat(.3f, .5f);

            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.timeLeft = 600;
            Projectile.penetrate = 1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.extraUpdates = 1;
        }
        public override void AI()
        {
            Projectile.rotation += 0.1f;
            Projectile.velocity *= 0.96f;
            if (Projectile.penetrate > 0)
            {
                if (Projectile.localAI[0] == 0)
                {
                    Projectile.localAI[0] = 1;
                    Projectile.ai[0] = Main.rand.NextFloat(0f, 360f);
                }
                if (Projectile.ai[1] == 1)
                {
                    Projectile.velocity = Projectile.velocity.RotateRandom(0.25f);
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 2000, Projectile.Center, true))
                        Projectile.Move(target.Center, 30, 20, speedMultiplier: 1.1f);
                }
            }
            else
            {
                Projectile.alpha += 25;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            float amount = MathHelper.Lerp(0f, 1f, Main.GlobalTimeWrappedHourly * 64f % 360 / 360);
            Color hsl = Main.hslToRgb(amount, 1f, 0.75f);
            Color color2 = Color.Multiply(new(hsl.R, hsl.G, hsl.B, 0), Projectile.Opacity);
            Main.spriteBatch.Draw(CommonTextures.RainbowParticle2.Value, Projectile.Center - Main.screenPosition, null, color2, Projectile.ai[0].InRadians().AngleLerp((Projectile.ai[0] + 90f).InRadians(), (120f - Projectile.timeLeft) / 120f), new Vector2(71, 21), 0.75f * Projectile.scale, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(CommonTextures.RainbowParticle2.Value, Projectile.Center - Main.screenPosition, null, color2, Projectile.ai[0].InRadians().AngleLerp((Projectile.ai[0] + 90f).InRadians(), (120f - Projectile.timeLeft) / 120f) + MathHelper.PiOver2, new Vector2(71, 21), 0.75f * Projectile.scale, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(tex, Projectile.Center - Main.screenPosition, null, color2 * .5f, Projectile.ai[0].InRadians().AngleLerp((Projectile.ai[0] + 90f).InRadians(), (120f - Projectile.timeLeft) / 120f), new Vector2(114 / 2, 114 / 2), Projectile.scale + 1f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(CommonTextures.GlowParticle.Value, Projectile.Center - Main.screenPosition, null, color2, Projectile.rotation, new Vector2(64, 64), Projectile.scale * .3f, SpriteEffects.None, 0f);
            return false;
        }
    }
    public class Twinklestar_ShootingStar : ModProjectile
    {
        public ref float Size => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.localAI[2];

        public float vectorOffset = 0f;

        public bool offsetLeft = false;

        public Vector2 originalVelocity = Vector2.Zero;

        public float Timer2;

        public float flag;
        public override string Texture => "Redemption/NPCs/Bosses/Neb/PNebula1";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.alpha = 255;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            InitializeTrail();

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = Projectile.Center;
        }
        public override void AI()
        {
            Projectile.alpha += 2;
            Projectile.localAI[0]++;

            if (Main.rand.NextBool(3))
                RedeParticleManager.CreateRainbowParticle(Projectile.Center + Projectile.velocity, RedeHelper.Spread(1), Main.rand.NextFloat(.2f, .3f) * Projectile.Opacity, Projectile.Opacity, Main.rand.Next(20, 40));

            Color col = new(RedeColor.NebColour.R, RedeColor.NebColour.G, RedeColor.NebColour.B);
            for (int i = 0; i < 3; i++)
            {
                Dust dust = Main.dust[Dust.NewDust(Projectile.Center, 2, 2, DustType<GlowDust>(), Scale: 2 * Projectile.Opacity)];
                dust.noGravity = true;
                dust.noLight = true;
                Color dustColor = col with { A = 0 };
                dust.color = dustColor * .2f * Projectile.Opacity;
            }
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + 1.57f;

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;

            if (Timer++ == 10 && !Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.NebSound3 with { Pitch = .3f, Volume = .6f }, Projectile.position);

            if (Projectile.alpha > 0)
                Projectile.alpha -= 50;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (!proj.active || !(proj.type == ProjectileType<Twinklestar_TinyStar>()))
                    continue;

                if (MiscHelper.CheckCircularCollision(Projectile.Center + 60f * Vector2.Normalize(Projectile.velocity), (int)Size * 6, proj.Hitbox) && Timer >= 10)
                {
                    proj.friendly = true;
                    if (proj.ai[1] == 0)
                        proj.Move(Projectile.Center, 40, 10);
                    if (strike)
                        proj.ai[1] = 1;
                }
            }
            MakeDust(45, 0.25f);

            for (int i = -1; i < 2; i += 2)
            {
                Vector2 pos = Projectile.Center + Projectile.velocity * 2 + Projectile.velocity.RotatedBy(1.57f * i);
                Vector2 vel = Projectile.velocity.RotatedBy(i * 2.75f);
                RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(1.6f, 0.2f) * 1.1f, col, 12, 0.91f);
                RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(1.6f, 0.2f) * 1, Color.White, 12, 0.91f);
            }

            if (fakeTimer > 0)
                FakeKill();
        }
        bool strike;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            strike = true;
        }
        Vector2[] oldPos = new Vector2[10];
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail();
            }

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = texture.Frame().Size() / 2;
            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(new Color(255, 255, 255, 0)) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale * 2, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale * 2, SpriteEffects.None, 0);
            return false;
        }
        public void MakeDust(float pos, float spread)
        {
            Vector2 position = Projectile.Center + (Vector2.Normalize(Projectile.velocity) * pos);
            Dust dust = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GiantCursedSkullBolt)];
            dust.position = position;
            dust.velocity = (Projectile.velocity.RotatedBy(1.57) * spread) + (Projectile.velocity / 4f);
            dust.position += Projectile.velocity.RotatedBy(1.57) * spread;
            dust.fadeIn = 0.5f;
            dust.noGravity = true;
            dust = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GiantCursedSkullBolt)];
            dust.position = position;
            dust.velocity = (Projectile.velocity.RotatedBy(-1.57) * spread) + (Projectile.velocity / 4f);
            dust.position += Projectile.velocity.RotatedBy(-1.57) * spread;
            dust.fadeIn = 0.5f;
            dust.noGravity = true;
        }

        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer >= 60)
                Projectile.Kill();
        }
        private readonly int NUMPOINTS = 50;
        public Color baseColor = Color.Pink;
        public Color endColor = RedeColor.NebColour;
        public Color edgeColor = Color.Purple;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 4f;

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new TriangularTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 6 * mult * Projectile.Opacity;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 0.1f * factor.X * Projectile.Opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new TriangularTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 3 * mult * Projectile.Opacity;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center);
            trail2.SetPositions(cache2.ToArray(), Projectile.Center);
        }
    }
}
