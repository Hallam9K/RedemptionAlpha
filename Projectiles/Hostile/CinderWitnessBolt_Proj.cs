using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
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

namespace Redemption.Projectiles.Hostile
{
    public class CinderWitnessBolt_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Redemption().friendlyHostile = true;
        }

        public override bool CanHitPlayer(Player target)
        {
            return !Main.npc[(int)Projectile.ai[2]].friendly;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 60);
            if (target.Redemption().spiritSummon)
                target.Redemption().spiritSummonHitCD = (int)MathHelper.Min(target.Redemption().spiritSummonHitCD, 5);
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

        private readonly int NUMPOINTS = 36;
        public Color baseColor = new(255, 51, 0);
        public Color endColor = new(150, 51, 0);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 4f;

        public override void AI()
        {
            if (!Projectile.tileCollide && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                Projectile.tileCollide = true;
            }

            Projectile.localAI[0] += 0.07f;

            Entity target = HostAttacker();
            if (target == null || !target.active || Projectile.Hitbox.Intersects(target.Hitbox))
            {
                Projectile.Kill();
                return;
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            //if (Main.rand.NextBool(4))
            //{
            //             RedeParticleManager.CreateEmberParticle(RedeHelper.RandAreaInEntity(Projectile), Projectile.velocity, Main.rand.NextFloat(.4f, 1f), Main.rand.Next(90, 121));
            //         }

            if (++Projectile.ai[1] >= 60)
            {
                const float HOMING_SPEED = 6;
                const float LERP_TIME = 60;

                Vector2 desiredVelocity = Projectile.DirectionTo(target.Center) * HOMING_SPEED;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / LERP_TIME);
            }
            else
            {
                Projectile.velocity *= 0.95f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            //RedeDraw.SpawnExplosion(Projectile.Center, new Color(255, 51, 0), DustID.Torch, 0, dustAmount: 5, scale: 1, tex: "Redemption/Textures/Star", rot: RedeHelper.RandomRotation());

            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact.WithPitchOffset(.5f).WithVolumeScale(.5f), Projectile.position);

            for (int i = 0; i < 20; i++)
            {
                Vector2 dustVelocity = new Vector2(0f, -1f * Main.rand.NextFloat()).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f)));

                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.FlameBurst,
                    dustVelocity.X, dustVelocity.Y);
                Main.dust[d].noGravity = true;

                RedeParticleManager.CreateEmberBurstParticle(RedeHelper.RandAreaInEntity(Projectile), dustVelocity, Main.rand.NextFloat(.4f, 1f), Main.rand.Next(40, 81));
            }


        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return base.OnTileCollide(oldVelocity);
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
            float glowSize = 0.3f + 0.01f * glowMod;

            Color glowColor = new Color(255, 51, 0) * 0.3f;
            glowColor.A = 0;
            Main.EntitySpriteDraw(glow, baseDrawPosition, null, glowColor, 0f, new Vector2(glow.Width / 2, glow.Height / 2), glowSize, SpriteEffects.None, 0f);


            Asset<Texture2D> bloom = CommonTextures.WhiteOrb;
            float bloomMod = (float)Math.Sin(Main.GameUpdateCount / 10);
            float bloomSize = 1f + 0.2f * bloomMod;
            Color bloomColor = new Color(255, 255, 153) * 0.5f;
            bloomColor.A = 0;
            Main.EntitySpriteDraw(bloom.Value, baseDrawPosition, null, bloomColor, 0f, new Vector2(bloom.Width() / 2, bloom.Height() / 2), bloomSize, SpriteEffects.None, 0f);

            return false;
        }
    }
    public class ImmunityPlayer_CinderWitnessBolt : ModPlayer
    {
        public override void PostHurt(Player.HurtInfo info)
        {
            if (Player.immuneTime > 5 && (info.DamageSource?.SourceProjectileType == ProjectileType<CinderWitnessBolt_Proj>()))
            {
                int newImmuneTime = 5 - Player.immuneTime;
                Player.AddImmuneTime(info.CooldownCounter, newImmuneTime);
            }
        }
    }
}