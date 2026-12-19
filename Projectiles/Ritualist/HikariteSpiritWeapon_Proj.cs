using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class HikariteSpiritWeapon_Spear : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[10];

        public float[] oldRot = new float[10];

        public NPC stuck;

        public Vector2 locked;
        public ref float AttackStatus => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float SpiritLevel => ref Projectile.ai[2];
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/HikariteSpiritWeapon";
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 4;
            Projectile.penetrate = 3;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 16;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (SpiritLevel >= 4)
                Projectile.penetrate = 4;
        }
        public override void AI()
        {
            if (locked != default)
            {
                if (!stuck.active || stuck.dontTakeDamage || stuck.friendly || stuck.lifeMax <= 5 || stuck.Redemption().invisible || stuck.immortal)
                {
                    Projectile.Kill();
                    return;
                }
            }
            if (SpiritLevel >= 6)
            {
                if (++Timer % (40 * Projectile.MaxUpdates) == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item101, Projectile.Center);
                    Vector2 dir = Projectile.velocity.SafeNormalize(default);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, dir.RotateRandom(6.28f) * 16, ProjectileType<HikariteSpiritWeapon_Proj>(), (int)(Projectile.damage * .75f), Projectile.knockBack, Projectile.owner);
                }
            }
            if (AttackStatus is 0)
            {
                Vector2 vel = Projectile.velocity;
                Vector2 pos = Projectile.Center;
                Color c = new Color(255, 155, 100);

                if (Main.rand.NextBool(5))
                    RedeParticleManager.CreateSimpleStarParticle(pos, vel.RotateRandom(6.28f) * 0.4f, 0.2f, c.WithAlpha(0), 1, 0.9f, 30);

                for (int i = -1; i < 2; i += 2)
                {
                    pos = Projectile.Center + Projectile.velocity * 2 + Projectile.velocity.RotatedBy(1.57f * i);
                    vel = Projectile.velocity.RotatedBy(i * 2.85f);
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(1.6f, 0.2f) * 1, c, 12, 0.91f);
                }
            }
            if (AttackStatus is 1)
            {
                Projectile.timeLeft = 2;
                Projectile.tileCollide = false;
                Projectile.Center = stuck.Center + locked;
            }
            Projectile.rotation = MathHelper.PiOver4 + Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.3f, 0.3f, 0.1f);

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (AttackStatus == 1)
                return target == stuck ? null : false;
            return null;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (AttackStatus == 1)
                modifiers.Knockback *= 0;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (SpiritLevel >= 3)
                target.AddBuff(BuffType<HolyFireDebuff>(), 300);

            Projectile.localNPCImmunity[target.whoAmI] = (40 * Projectile.MaxUpdates);
            target.immune[Projectile.owner] = 0;

            Vector2 dir = Projectile.velocity.SafeNormalize(default);
            Vector2 pos = Projectile.Center + dir * 20;
            Color c = new Color(255, 155, 100);
            Color c2 = new(255, 255, 120, 255);

            if (AttackStatus is 0)
            {
                SoundEngine.PlaySound(CustomSounds.NimbleThrust.WithPitchVariance(.7f), Projectile.position);

                locked = Projectile.Center - target.Center - Projectile.velocity;
                stuck = target;
                AttackStatus = 1;

                RedeParticleManager.CreateImpactParticle(Projectile.Center + dir * 5, dir * 15, 0.45f, c, 6, 0f, 5);
                RedeParticleManager.CreatePulseParticle(Projectile.Center + dir * 5, dir * -5, dir.ToRotation(), new Vector2(0.2f, 0.6f), c, 10, 0.25f, 8);
                RedeParticleManager.CreatePulseParticle(Projectile.Center + dir * 20, dir * -5, dir.ToRotation(), new Vector2(0.2f, 0.6f) * 0.75f, c, 10, 0.25f, 8);

                for (int i = 0; i < 8; i++)
                {
                    int duration = Main.rand.Next(12, 18);
                    float randomRotation = Main.rand.NextFloat(-0.4f, 0.4f);
                    float randomVel = Main.rand.NextFloat(2f, 4f);
                    Vector2 vel = dir.RotatedBy(randomRotation) * randomVel * -9;
                    RedeParticleManager.CreateAdditiveGlowParticle(pos + vel, vel, new Vector2(5, 1), c, duration, 0.88f);
                }
            }
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(pos + RedeHelper.Spread(2), DustType<DustSpark2>());
                d.velocity = Vector2.Normalize(Projectile.velocity).RotateRandom(6.28f) * Main.rand.NextFloat(4, 6);
                d.color = new Color(255, 230, 60) * 0.8f;
            }

            Vector2 positionInWorld = pos;
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);
        }
        public override bool ShouldUpdatePosition() => AttackStatus != 2;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (AttackStatus is 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact.WithPitchOffset(.4f), Projectile.position);
                Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            }
            AttackStatus = 2;
            Projectile.velocity = oldVelocity;
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (SpiritLevel >= 5)
            {
                SoundEngine.PlaySound(CustomSounds.Saint9 with { Pitch = -0.5f, Volume = 0.25f }, Projectile.Center);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<HikariteSpiritWeapon_Laser>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
            Vector2 vel = Projectile.velocity;
            Color c = new Color(255, 155, 100);
            for (int i = -5; i <= 3; i++)
            {
                Vector2 pos = Projectile.Center + vel * i * .75f;
                RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(1.6f, 0.2f) * 1.2f, c, 14, 0.1f);
            }
            for (int i = -3; i <= 3; i++)
            {
                Vector2 vel2 = Projectile.velocity.RotatedBy(1.57f);
                Vector2 pos2 = Projectile.Center + vel + vel2 * i * .5f;
                RedeParticleManager.CreateAdditiveGlowParticle(pos2, vel2, new Vector2(1.6f, 0.2f) * 1.2f, c, 14, 0.1f);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;

            if (AttackStatus is 0)
            {
                for (int k = 0; k < oldPos.Length; k++)
                {
                    Vector2 drawPos2 = oldPos[k] - Main.screenPosition;
                    Color c1 = Projectile.GetAlpha(lightColor) * ((oldPos.Length - k) / (float)oldPos.Length);
                    Main.EntitySpriteDraw(texture, drawPos2, rect, c1.WithAlpha(0) * .7f, oldRot[k], drawOrigin, Projectile.scale * ((oldPos.Length - k) / (float)oldPos.Length), 0, 0);
                }
            }
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
    public class HikariteSpiritWeapon_Laser : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 100;
            Projectile.penetrate = -1;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            Vector2 pos = Projectile.Center;
            Vector2 vel = Projectile.velocity;
            Color c = new Color(255, 155, 100);
            RedeParticleManager.CreateLaserParticle(pos, vel, 3, c, 12, 6);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<HolyFireDebuff>(), 30);

            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);
        }
        public override void OnKill(int timeLeft)
        {

        }
    }
    public class HikariteSpiritWeapon_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 180;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
        }
        public override void AI()
        {
            if (Projectile.timeLeft > 150)
            {
                Projectile.velocity *= 0.98f;
                Projectile.rotation += 0.2f * Utils.GetLerpValue(180, 150, Projectile.timeLeft, true);
            }
            else if (Projectile.timeLeft > 120)
            {
                NPC target = null;
                Vector2 directionToTarget = Projectile.rotation.ToRotationVector2();
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                {
                    directionToTarget = Projectile.Center.DirectionTo(target.Center);
                }
                Projectile.rotation.SlowRotation(directionToTarget.ToRotation(), 0.2f);
                Projectile.velocity *= 0.91f;
            }
            else
            {
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                {
                    Projectile.Move(target.Center, 24);
                    Projectile.rotation = Projectile.velocity.ToRotation();
                }
                else
                    Projectile.velocity *= 0.91f;
            }
        }
        public override bool? CanHitNPC(NPC target) => !target.friendly && Projectile.timeLeft <= 120 ? null : false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Keybrand, settings, Projectile.owner);
        }
        public override void OnKill(int timeLeft)
        {
            Vector2 drawPos = Projectile.Center;
            Vector2 direction = Projectile.rotation.ToRotationVector2().SafeNormalize(default);
            RedeParticleManager.CreateSlashParticle(drawPos, direction * 80, 1.5f, new(220, 150, 50, 255), 12);
            RedeParticleManager.CreateSlashParticle(drawPos + direction * 10, direction.RotatedBy(1.57f) * 40, 1.5f, new(220, 150, 50, 255), 12);

            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GoldFlame, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                Main.dust[dust].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(Color.White.WithAlpha(0)), MathHelper.PiOver2 + Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
}

