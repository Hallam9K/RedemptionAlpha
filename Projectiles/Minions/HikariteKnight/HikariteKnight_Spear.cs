using FullSerializer;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions.HikariteKnight
{
    public class HikariteKnight_Arrow : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[10];

        public float[] oldRot = new float[10];

        public ref float AttackStatus => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public override string Texture => "Redemption/NPCs/Templar/Eymen/Eymen_Spear_Proj";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;

            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 8;
            Projectile.penetrate = 7;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 16;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override void AI()
        {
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

            Projectile.rotation = MathHelper.PiOver2 + Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.3f, 0.3f, 0.1f);

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<HolyFireDebuff>(), 300);

            Vector2 dir = Projectile.velocity.SafeNormalize(default);
            Vector2 pos = Projectile.Center + dir * 20;
            Color c = new Color(255, 155, 100);
            Color c2 = new(255, 255, 120, 255);

            SoundEngine.PlaySound(CustomSounds.NimbleThrust.WithPitchVariance(.7f), Projectile.position);

            RedeParticleManager.CreateImpactParticle(Projectile.Center + dir * 5, dir * 15, 0.45f, c, 6, 0f, 5);
            RedeParticleManager.CreatePulseParticle(Projectile.Center + dir * 5, dir * -5, dir.ToRotation(), new Vector2(0.2f, 0.6f), c, 10, 0.25f, 8);
            RedeParticleManager.CreatePulseParticle(Projectile.Center + dir * 20, dir * -5, dir.ToRotation(), new Vector2(0.2f, 0.6f) * 0.75f, c, 10, 0.25f, 8);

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
                    Color c1 = Projectile.GetAlpha(Color.White) * ((oldPos.Length - k) / (float)oldPos.Length);
                    Main.EntitySpriteDraw(texture, drawPos2, rect, c1.WithAlpha(0) * .7f, oldRot[k], drawOrigin, Projectile.scale * ((oldPos.Length - k) / (float)oldPos.Length), 0, 0);
                }
            }
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
}