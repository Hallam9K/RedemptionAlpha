using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Items.Weapons.HM.Ritualist;
using Redemption.Particles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class HoloWrench_Sentry : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[0];
        public ref float ShootRate => ref Projectile.ai[1];
        public ref float BoostTime => ref Projectile.ai[2];

        public float boostCooldown;

        public NPC target;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 0;
            Projectile.timeLeft = 1200 * Projectile.MaxUpdates;
            Projectile.noEnchantments = true;
     
            randomInstanceTimerOffset = Main.rand.Next(120);
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            if (Owner.dead || !Owner.active)
                Projectile.Kill();

            if (++Projectile.frameCounter >= 5 * Projectile.MaxUpdates)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }

            Projectile.AI_GetMyGroupIndexAndFillBlackList(null, out int index, out int total);
            Vector2 pos = Owner.RotatedRelativePoint(Owner.MountedCenter) + RedeHelper.PolarVector(200, 6.28f * (index / (float)total + Main.GameUpdateCount % 600 / 600f));
            Projectile.Move(pos, 40, 0);
            if (Projectile.Distance(Owner.Center) > 2000)
                Projectile.Center = Owner.MountedCenter;

            CheckBoost();
            if (Timer++ % ShootRate == 20 * Projectile.MaxUpdates)
            {
                if (RedeHelper.ClosestNPC(ref target, 3000, Projectile.Center, false))
                {
                    SoundEngine.PlaySound(CustomSounds.Gun1KS, Projectile.position);

                    Projectile.LookAtEntity(target);
                    Vector2 diff = target.Center - Projectile.Center;
                    Projectile.rotation = diff.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.Pi : 0);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(15, diff.ToRotation()), ProjectileType<HoloWrench_Laser>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 4; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 1, 1, Scale: 1);
                Main.dust[dust].velocity *= 2;
            }
        }

        Asset<Texture2D> glow;
        private int randomInstanceTimerOffset = 0;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            Rectangle rect = texture.Frame(1, 2, 0, 1);
            Vector2 drawOrigin = rect.Size() / 2;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float idleFloat = (float)Math.Sin((Main.GlobalTimeWrappedHourly + randomInstanceTimerOffset) * 1f);
            Vector2 pos = Projectile.Center + new Vector2(0f, 10f * idleFloat) - Main.screenPosition;

            float opacity = boostCooldown / 240f;
            Main.EntitySpriteDraw(texture.Value, pos, rect, Projectile.GetAlpha(Color.White with { A = 0 }) * opacity, 0, drawOrigin, Projectile.scale * 1.25f, spriteEffects, 0);
            rect = texture.Frame(1, 2);
            Main.EntitySpriteDraw(texture.Value, pos, rect, Projectile.GetAlpha(Color.White with { A = 0 }) * opacity, Projectile.rotation, drawOrigin, Projectile.scale * 1.25f, spriteEffects, 0);
            rect = texture.Frame(1, 2, 0, 1);
            Main.EntitySpriteDraw(texture.Value, pos, rect, Projectile.GetAlpha(lightColor), 0, drawOrigin, Projectile.scale, spriteEffects, 0);
            rect = texture.Frame(1, 2);
            Main.EntitySpriteDraw(texture.Value, pos, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);

            rect = glow.Frame(1, 3, 0, Projectile.frame);
            drawOrigin = rect.Size() / 2;
            Main.EntitySpriteDraw(glow.Value, pos, rect, Projectile.GetAlpha(Color.White), 0, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void CheckBoost()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (!proj.active || !proj.friendly || !(proj.type == ProjectileType<HoloWrench_Slash>()) || boostCooldown > 110 * Projectile.MaxUpdates)
                    continue;

                float point = 0f;
                Vector2 lineStart = Vector2.Lerp(Owner.Center, proj.Center, 0f);
                Vector2 lineEnd = Vector2.Lerp(Owner.Center, proj.Center, 1);
                Rectangle targetHitbox = Projectile.getRect();

                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 60 * proj.scale, ref point))
                {
                    Vector2 intersect = Vector2.Lerp(proj.Center, Projectile.Center, 0.9f);
                    for (int j = 0; j < 4; j++)
                    {
                        Vector2 vel = Vector2.UnitX.RotateRandom(3.14f) * -4;
                        Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, vel.X, vel.Y, Scale: 1);
                    }
                    ShootRate = 30 * Projectile.MaxUpdates;
                    boostCooldown = 120 * Projectile.MaxUpdates;
                    SoundEngine.PlaySound(SoundID.NPCHit42, Projectile.position);
                }
            }

            if (boostCooldown-- > 0 && boostCooldown % 20 == 0)
            {
                Vector2 pointA1 = new Vector2(Projectile.position.X, Projectile.position.Y + Main.rand.Next(0, Projectile.height));
                Vector2 pointB1 = new Vector2(Projectile.TopRight.X, Projectile.TopRight.Y + Main.rand.Next(0, Projectile.height));
                Vector2 pointA2 = new Vector2(Projectile.TopRight.X, Projectile.TopRight.Y + Main.rand.Next(0, Projectile.height));
                Vector2 pointB2 = new Vector2(Projectile.position.X, Projectile.position.Y + Main.rand.Next(0, Projectile.height));
                DustHelper.DrawParticleElectricity(pointA1, pointB1, .5f, 10, 0.2f, 0);
                DustHelper.DrawParticleElectricity(pointA2, pointB2, .5f, 10, 0.2f, 0);
            }

            if (boostCooldown < 0)
                ShootRate = 60 * Projectile.MaxUpdates;
        }
    }
    public class HoloWrench_Laser : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
        }
        public override void AI()
        {
            if (Projectile.timeLeft < 298)
            {
                Vector2 pos = Projectile.Center;
                Vector2 vel = Projectile.velocity;
                Color c = new Color(200, 200, 255);
                RedeParticleManager.CreateLaserParticle(pos, vel, 2, c);

                float maxLength = Main.rand.Next(20, 40);
                int maxTime = Main.rand.Next(16, 24);
                ParticleSystem.NewParticle(pos, -vel.SafeNormalize(default) * maxLength, new ElectricParticle(maxTime, 30, 1), Color.LightCyan, 1);
            }
        }
    }
}
