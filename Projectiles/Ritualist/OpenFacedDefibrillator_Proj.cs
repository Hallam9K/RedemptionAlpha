using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class OpenFacedDefibrillator_Spark : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private ref float Magnitude => ref Projectile.ai[0]; // 0 is big, 1 is small
        private ref float Level => ref Projectile.ai[1];

        private int Length;

        private float Distance;

        private int strike;

        private float noiseOffset;

        private float glowTimer;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 20;
            Projectile.frame = Main.rand.Next(3);
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            noiseOffset = Main.rand.NextFloat(0.25f, 0.75f);
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            if (Projectile.timeLeft == 20)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.ElectricNoise with { Volume = 1.5f }, Player.position);

                if (Magnitude is 1 && Level < 3)
                    Projectile.Kill();

                Length = Magnitude == 0 ? 200 : 100;
                Distance = Magnitude == 0 ? 250 : 150;
                Projectile.width = Projectile.height = Length * 2;

                Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
                Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                Projectile.Center = playerCenter + Projectile.velocity * Distance;
            }
            glowTimer += 2;
            Lighting.AddLight(Projectile.Center, .5f, .5f, .5f);

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            if (Level >= 6 && strike == 1)
            {
                strike = 2;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<OpenFacedDefibrillator_Lightning>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner, Magnitude);
            }
            if (Projectile.timeLeft % 5 == 0 && Projectile.timeLeft > 5)
            {
                float num = 8;
                for (int i = 0; i < num; i++)
                {
                    Color col = Magnitude == 0 ? Color.LightCyan : Color.Salmon;
                    Vector2 vel = Vector2.UnitX.RotatedBy(i / num * 6.28f).RotateRandom(.5f) * (Length - 20);
                    ParticleSystem.NewParticle(Projectile.Center, vel, new ElectricParticle(Projectile.timeLeft, 60, 2), col.WithAlpha(0), 1);
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, Length, targetHitbox))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 600);

            if (strike == 0)
                strike = 1;

            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Zap2 with { Volume = .5f }, Projectile.position);

            for (int i = 0; i < 3; i++)
                Dust.NewDustDirect(target.Center, 2, 2, DustID.Electric, Scale: 1);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = CommonTextures.Circle.Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;

            float scale = Length * 0.035f;
            float opacity = EaseFunction.EaseQuinticOut.Ease(Projectile.timeLeft / 20f);
            Color c = Magnitude == 0 ? Color.LightCyan : Color.Salmon;
            c *= opacity;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);

            Effect effect = Request<Effect>("Redemption/Effects/ElectricBall").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/electricnoise").Value;

            effect.Parameters["noiseImageSize"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["baseRatio"]?.SetValue(0.5f);
            effect.Parameters["baseWidth"]?.SetValue(0.2f);
            effect.Parameters["baseContrast"]?.SetValue(4f);
            effect.Parameters["baseIntensity"]?.SetValue(1);
            effect.Parameters["peakRatio"]?.SetValue(0.5f);
            effect.Parameters["peakContrast"]?.SetValue(1);
            effect.Parameters["peakIntensity"]?.SetValue(1);
            effect.Parameters["progress"]?.SetValue(Main.GlobalTimeWrappedHourly * 0.1f + Magnitude * 0.2f);
            effect.Parameters["uColor"]?.SetValue(c.ToVector4());

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, c, Projectile.rotation, drawOrigin, scale, 0, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, c, Projectile.rotation, drawOrigin, scale, 0, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, c, Projectile.rotation, drawOrigin, scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            DrawFlash();
            return false;
        }
        public void DrawFlash()
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 20f;
            Color c = Magnitude == 0 ? Color.LightCyan : Color.Salmon;
            Color edge = c * (4f / (glowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (glowTimer + 1)) * opacity;

            Vector2 position = Projectile.Center - Main.screenPosition;
            float scale = Length / 30f;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, scale * 1.5f, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * scale * 0.2f;
            Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge with { A = 0 }, 0, origin, shockwaveScale, 0, 0);
        }
    }
    public class OpenFacedDefibrillator_Lightning : ModProjectile
    {
        private ref float Magnitude => ref Projectile.ai[0];

        private int chainLimit = 5;

        private Vector2 nextPos;

        private List<Vector2> cache = new();

        private List<Vector2> realCache = new();

        private DanTrail trail;

        private int NumPoints = 20;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.extraUpdates = 10;
            Projectile.timeLeft = 180;

            InitializeTrail();
        }
        public override void OnSpawn(IEntitySource source)
        {
            chainLimit = Magnitude == 0 ? 10 : 5;
            nextPos = Projectile.Center;
            cache = [];

            Projectile.rotation = Main.rand.NextFloat();
        }
        public override void AI()
        {
            NPC target = null;

            if (RedeHelper.ClosestNPC(ref target, 300, nextPos, true, -1, target => Projectile.localNPCImmunity[target.whoAmI] == 0))
            {
                if (chainLimit > 0)
                {
                    Vector2 rightLeft = Main.rand.NextBool() ? Vector2.Lerp(target.Center, target.Right, Main.rand.NextFloat()) : Vector2.Lerp(target.Center, target.Left, Main.rand.NextFloat());
                    Vector2 upDown = Main.rand.NextBool() ? Vector2.Lerp(target.Center, target.Top, Main.rand.NextFloat()) : Vector2.Lerp(target.Center, target.Bottom, Main.rand.NextFloat());
                    Vector2 rand = rightLeft + upDown - target.Center;
                    cache.Add(rand);
                    nextPos = rand;

                    Color c = new(161, 255, 253, 0);
                    RedeParticleManager.CreateDevilsPactParticle(nextPos, Vector2.Zero, 2f, c);

                    int hitDirection = target.RightOfDir(Projectile);
                    Projectile.localNPCImmunity[target.whoAmI] = -1;
                    BaseAI.DamageNPC(target, Projectile.damage, Projectile.knockBack, hitDirection, Projectile, crit: Projectile.CritChance >= Main.rand.Next(0, 101));

                    for (int i = 0; i < 3; i++)
                        Dust.NewDustDirect(rand, 2, 2, DustID.Electric, Scale: 1);
                }
                chainLimit--;
            }
            else
                chainLimit = 0;

            if (chainLimit is 0)
            {
                Projectile.friendly = false;
                TrailSetUp();
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 120);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            return false;
        }
        public void TrailSetUp()
        {
            ManageCache();
            if (realCache.Count >= 3)
                ManageTrail();
        }
        public void ManageCache()
        {
            realCache = new List<Vector2>();
            for (int i = 0; i < cache.Count - 1; i++)
            {
                for (int j = 0; j < NumPoints; j++)
                {
                    Vector2 step = Vector2.Lerp(cache[i], cache[i + 1], j / (float)NumPoints);
                    realCache.Add(step);
                }
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float progress = Projectile.timeLeft / 240f;
                return 60 * progress;
            },
            factor =>
            {
                return Color.White;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(realCache.ToArray(), Projectile.Center);
        }
        public void DrawTrail()
        {
            float progress = Projectile.timeLeft / 240f;
            float modifiedProgress = MathF.Pow(progress, 0.75f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Effect effect = Request<Effect>("Redemption/Effects/Electric").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value;
            Texture2D noise0 = Request<Texture2D>("Redemption/Textures/Noise/noise").Value;
            Texture2D noise1 = Request<Texture2D>("Redemption/Textures/Noise/electricnoise").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["tex0"]?.SetValue(texture);
            effect.Parameters["noiseTex0"]?.SetValue(noise0);
            effect.Parameters["noiseTex1"]?.SetValue(noise1);
            effect.Parameters["randomY"]?.SetValue(Projectile.rotation);
            effect.Parameters["progress"]?.SetValue(modifiedProgress);
            effect.Parameters["uColor"]?.SetValue(Color.LightCyan.ToVector4());
            effect.Parameters["noiseResolution"]?.SetValue(new Vector2(0.5f, 1));

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}
