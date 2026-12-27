using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class ShadowForm : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            Main.projPet[Projectile.type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 18;
            Projectile.tileCollide = false;
            Projectile.friendly = false;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => Projectile.friendly;
        NPC target;
        private Player Owner => Main.player[Projectile.owner];
        private ref float Hitcooldown => ref Projectile.ai[0];
        private ref float DetonationTimer => ref Projectile.ai[2];
        public bool detonated;
        public override void AI()
        {
            for (int i = 0; i < 4; i++)
                RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(Projectile) + Projectile.velocity, RedeHelper.Spread(2), 0.5f, 0, Layer.BeforeProjectiles);

            CheckActive(Owner);
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= frameAmt)
                    Projectile.frame = 0;
            }
            ProjHelper.OverlapCheck(Projectile);

            Projectile.rotation = Projectile.velocity.X * 0.05f;
            Projectile.LookByVelocity();

            if (!detonated)
            {
                if (RedeHelper.ClosestNPC(ref target, 900, Projectile.Center, true, Owner.MinionAttackTargetNPC))
                {
                    if (Projectile.DistanceSQ(target.Center) >= 50 * 50)
                        Projectile.Move(target.Center, 60, 20);
                    else
                        Projectile.velocity *= 0.98f;

                    if (Hitcooldown++ % 40 == 0 && Main.myPlayer == Owner.whoAmI)
                    {
                        Projectile.friendly = true;
                        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { MaxInstances = 3 }, Projectile.Center);
                        for (int k = 1; k < 101; k++)
                        {
                            Vector2 v;
                            float angle = MathF.Tau / 100 * k;
                            v.X = MathF.Cos(angle) * 100;
                            v.Y = MathF.Sin(angle) * 100;
                            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + v, v.RotatedBy(1.57f) / 300f, new Vector2(1f, 0.5f), new Color(125, 125, 125), 12, 0.1f, entity: Projectile);
                            RedeParticleManager.CreateWhiteGlowParticle(Projectile.Center + v, v.RotatedBy(1.57f) / 300f, new Vector2(0.2f, 0.1f), new Color(1, 1, 1), 12, 0.1f, entity: Projectile);
                            RedeParticleManager.CreateWhiteGlowParticle(Projectile.Center + v, -v / 10f, new Vector2(0.3f, 0.1f), new Color(1, 1, 1), 12, entity: Projectile);
                        }
                    }
                    else
                        Projectile.friendly = false;
                }
                else
                {
                    Projectile.friendly = false;
                    if (Projectile.DistanceSQ(Owner.Center) >= 120 * 120)
                        Projectile.Move(Owner.Center, Projectile.DistanceSQ(Owner.Center) > 700 * 700 ? 18 : 10, 40);
                    else
                        Projectile.velocity *= 0.98f;
                }
                if (Main.myPlayer == Owner.whoAmI && Projectile.DistanceSQ(Owner.Center) > 2000 * 2000)
                {
                    Projectile.position = Owner.Center;
                    Projectile.velocity *= 0.1f;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                if (RedeHelper.ClosestNPC(ref target, 2000, Projectile.Center, true, Owner.MinionAttackTargetNPC))
                {
                    if (DetonationTimer++ == 0)
                    {
                        int dir = Main.rand.NextBool() ? 1 : -1;
                        float rand = Main.rand.NextFloat(-0.2f, 0.2f);
                        Projectile.velocity = Projectile.Center.DirectionTo(target.Center).RotatedBy(dir + rand) * -40;
                    }
                    else
                    {
                        if (DetonationTimer > 20)
                        {
                            if (target.Hitbox.Intersects(Projectile.Hitbox))
                                Projectile.Kill();
                        }
                        Projectile.Move(target.Center, 40, MathF.Max(30 - DetonationTimer / 10f, 10f));
                        Projectile.rotation = Projectile.velocity.ToRotation();

                    }
                }
                else
                {
                    detonated = false;
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.friendly && !detonated)
            {
                if (MiscHelper.CheckCircularCollision(Projectile.Center, 100, targetHitbox))
                    return true;
            }
            return projHitbox.Intersects(targetHitbox);
        }
        private ref float Feed => ref Projectile.ai[1];
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Feed++;
            Feed = MathHelper.Clamp(Feed, 0, 25);
            if (Feed > 6 && Feed <= 16)
            {
                Projectile.width = 26;
                Projectile.height = 34;
            }
            else if (Feed > 16 && Feed <= 24)
            {
                Projectile.width = 30;
                Projectile.height = 44;
            }
            else if (Feed >= 25)
            {
                Projectile.width = 34;
                Projectile.height = 48;
            }
        }
        int frameAmt = 2;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            frameAmt = 2;
            if (Feed > 6 && Feed <= 16)
                texture = Request<Texture2D>(Texture + "2").Value;
            else if (Feed > 16 && Feed <= 24)
            {
                texture = Request<Texture2D>(Texture + "3").Value;
                frameAmt = 3;
            }
            else if (Feed >= 25)
            {
                if (detonated && Projectile.velocity.Length() > 9)
                {
                    texture = Request<Texture2D>(Texture + "4_Yeet").Value;
                    frameAmt = 1;
                }
                else
                {
                    texture = Request<Texture2D>(Texture + "4").Value;
                    frameAmt = 5;
                }
            }
            int height = texture.Height / frameAmt;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (detonated)
                effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), lightColor * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff(BuffType<ShadowFormBuff>()))
                Projectile.timeLeft = 2;
        }
        public override void OnKill(int timeLeft)
        {
            if (detonated)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                SoundEngine.PlaySound(SoundID.NPCHit48, Projectile.position);
                for (int i = 0; i < 14; i++)
                {
                    if (i % 2 == 0)
                        RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(25, 25), 1f, Color.White * 0.25f);

                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(40)).RotatedBy(angle), new Vector2(Main.rand.NextFloat(20)).RotatedBy(angle), new Vector2(1, 0.1f), Color.White, 60);
                }
                RedeHelper.NPCRadiusDamage(Projectile.Center, 200, Projectile, Projectile.damage * 5, Projectile.knockBack, 0, -1, false);
            }
        }
    }
    public class ShadowForm_Explosion : ModProjectile
    {
        public float glowTimer;

        public float glowScale = 3.5f;

        public Vector2 origCenter;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 0;
            Projectile.width = 300;
            Projectile.height = 300;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 30;
        }
        public override void AI()
        {
            if (glowTimer == 0)
            {
                SoundEngine.PlaySound(SoundID.Zombie53, Projectile.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;

                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 1);
                    Main.dust[dust].velocity *= 3;
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].color = Color.GhostWhite with { A = 0 };
                }
            }
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);
            glowTimer += 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 30f;
            Color edge = Color.GhostWhite * (4f / (glowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (glowTimer + 1)) * opacity;

            Vector2 position = Projectile.Center - Main.screenPosition;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * glowScale * 0.15f;
            Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge with { A = 0 }, 0, origin, shockwaveScale, 0, 0);
            return false;
        }
    }

    public class ShadowFormGlobalNPC : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public static int GetShadowFormCount() => Main.projectile.Count(p => p.active && p.type == ProjectileType<ShadowForm>() && p.ai[1] >= 25);
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ProjectileID.Sets.IsAWhip[projectile.type] && projectile.CountsAsClass(DamageClass.Summon))
            {
                int count = GetShadowFormCount();
                if (count > 0)
                {
                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile proj = Main.projectile[i];

                        if (proj.active && proj.ModProjectile is ShadowForm shadow && proj.ai[1] >= 25)
                            shadow.detonated = true;
                    }
                }
            }
        }
    }
}