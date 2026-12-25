using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Effects;
using Redemption.Effects.Trails;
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

namespace Redemption.Projectiles.Minions.MiniWitness
{
    public class MiniWitnessBolt_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Projectiles/Hostile/CinderWitnessBolt_Proj";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.scale = .75f;
            Projectile.timeLeft = 300;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 60);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 60);
            Projectile.Kill();
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.Knockback *= .2f;
        }

        private readonly int NUMPOINTS = 30;
        public Color baseColor = new(255, 51, 0);
        public Color endColor = new(150, 51, 0);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private float thickness = 3f;
        private NPC target;

        public override void AI()
        {
            if (Projectile.localAI[1] == 0 && Projectile.ai[1] == MiniWitness.HEAVY)
            {
                thickness = 4f;
                Projectile.localAI[1] = 1;
            }

            Player owner = Main.player[Projectile.owner];
            if (!Projectile.tileCollide && Projectile.ai[0] >= 80 && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                Projectile.tileCollide = true;
            }

            Projectile.localAI[0] += 0.07f;

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (++Projectile.ai[0] >= 60)
            {
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true, owner.MinionAttackTargetNPC))
                {
                    if (Projectile.ai[1] != MiniWitness.SPIRIT)
                    {
                        if (Projectile.ai[0] < 63)
                            Projectile.velocity = Projectile.DirectionTo(target.Center + (target.velocity * 10)) * 10;
                    }
                    else
                    {
                        const float HOMING_SPEED = 6;
                        const float LERP_TIME = 60;

                        Vector2 desiredVelocity = Projectile.DirectionTo(target.Center) * HOMING_SPEED;
                        Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / LERP_TIME);
                    }
                }
            }
            else
            {
                Projectile.velocity *= 0.95f;
            }

        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact.WithPitchOffset(.5f).WithVolumeScale(.2f), Projectile.position);

            for (int i = 0; i < 15; i++)
            {
                Vector2 dustVelocity = new Vector2(0f, -1f * Main.rand.NextFloat()).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f)));

                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.FlameBurst,
                    dustVelocity.X, dustVelocity.Y);
                Main.dust[d].noGravity = true;

                RedeParticleManager.CreateEmberBurstParticle(RedeHelper.RandAreaInEntity(Projectile), dustVelocity, Main.rand.NextFloat(.3f, .8f), Main.rand.Next(20, 51));
            }

            if (Projectile.ai[1] == MiniWitness.HEAVY)
            {
                for (int i = 0; i < 5; i++)
                {
                    RedeParticleManager.CreateEmberBurstParticle(RedeHelper.RandAreaInEntity(Projectile), RedeHelper.Spread(4), Main.rand.NextFloat(.4f, 1f), Main.rand.Next(40, 81));
                }

                Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;

                SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode.WithPitchOffset(.3f).WithVolumeScale(.5f), Projectile.position);
                RedeDraw.SpawnExplosion(Projectile.Center, Color.OrangeRed, noDust: true, shakeAmount: 0, scale: .7f, tex: "Redemption/Textures/WhiteGlow", rot: RedeHelper.RandomRotation());
                RedeHelper.NPCRadiusDamage(Projectile.Center, 80, Projectile, Projectile.damage, 8, 0);
            }

        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, baseColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);

            Vector2 baseDrawPosition = Projectile.Center - Main.screenPosition;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/HolyGlow").Value;
            float glowMod = (float)Math.Sin(Main.GameUpdateCount / 5);
            float glowSize = 0.3f + 0.01f * glowMod * Projectile.scale;

            Color glowColor = new Color(255, 51, 0) * 0.3f;
            glowColor.A = 0;
            Main.EntitySpriteDraw(glow, baseDrawPosition, null, glowColor, 0f, new Vector2(glow.Width / 2, glow.Height / 2), glowSize, SpriteEffects.None, 0f);


            Asset<Texture2D> bloom = CommonTextures.WhiteOrb;
            float bloomMod = (float)Math.Sin(Main.GameUpdateCount / 10);
            float bloomSize = 1f + 0.2f * bloomMod * Projectile.scale;
            Color bloomColor = new Color(255, 255, 153) * 0.5f;
            bloomColor.A = 0;
            Main.EntitySpriteDraw(bloom.Value, baseDrawPosition, null, bloomColor, 0f, new Vector2(bloom.Width() / 2, bloom.Height() / 2), bloomSize, SpriteEffects.None, 0f);

            return false;
        }
    }
}