using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class OuijaBoard_Proj : ModProjectile
    {
        private ref float AttackType => ref Projectile.ai[1];
        private ref float SpiritLevel => ref Projectile.ai[2];
        public Player Player => Main.player[Projectile.owner];

        private float moveSpeed;

        private float despawnDelay = 10;
        public override string Texture => "Terraria/Images/NPC_" + NPCID.DungeonSpirit;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 3;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.penetrate = 5;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
        }
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                if (AttackType == 1)
                    Projectile.timeLeft = 600;
            }
            Vector2 targetPos = Vector2.Zero;
            moveSpeed = MathF.Max(0.1f, moveSpeed -= 0.01f);
            if (AttackType == 0)
            {
                if(Projectile.OwnedLocally)
                    targetPos = Main.MouseWorld + Projectile.velocity.SafeNormalize(default).RotatedBy(0.2f) * 10;
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 300, Projectile.Center, true))
                {
                    targetPos = target.Center + Projectile.velocity.SafeNormalize(default).RotatedBy(0.2f) * target.Hitbox.Width * moveSpeed;
                }
                if (Projectile.Distance(targetPos) > 50)
                    Projectile.Move(targetPos, 25, 50);
                else
                    Projectile.velocity *= 1.02f;
            }
            else if (AttackType == 1)
            {
                Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
                targetPos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(0.2f) * 50;
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 300, Projectile.Center, true))
                {
                    targetPos = target.Center + Projectile.velocity.SafeNormalize(default).RotatedBy(0.2f) * target.Hitbox.Width * moveSpeed;
                }
                if (Projectile.Distance(targetPos) > 50)
                    Projectile.Move(targetPos, 25, 50);
                else
                    Projectile.velocity *= 1.02f;
            }
            else
            {
                Projectile.penetrate = 1;
                Projectile.timeLeft = 2;
                if (despawnDelay == 10)
                {
                    SoundEngine.PlaySound(SoundID.Zombie54.WithVolumeScale(1.5f), Player.position);
                }
                if (despawnDelay > 0)
                {
                    Projectile.velocity *= 1.1f;
                }
                else
                {
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 1500, Projectile.Center, true))
                    {
                        despawnDelay = 0;
                        if (!Projectile.reflected)
                        {
                            Projectile.Move(target.Center, 40, 10);
                        }
                    }
                    else if (despawnDelay < -20)
                        Projectile.Kill();
                }
                despawnDelay--;
            }
            if (Player.GetModPlayer<RitualistPlayer>().OuijaBoardSpecial)
                AttackType = 2;
            if (SpiritLevel >= 5 && Projectile.timeLeft <= 60)
                AttackType = 2;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Projectile.velocity.SafeNormalize(default), new Vector2(2, 1) * 0.75f, Color.LightBlue * 0.4f, 16);
            Vector2 spawnPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
            RedeParticleManager.CreateSpeedParticle(spawnPos, Projectile.velocity, 0.75f, Color.LightBlue.WithAlpha(0) * 0.4f, 0.95f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            moveSpeed = 1;
        }
        public override void OnKill(int timeLeft)
        {
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, new Vector2(1, 1) * 2f, Color.White, 20);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, new Vector2(1, 1) * 2f, Color.White, 20);
            if (SpiritLevel >= 4)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<OuijaBoard_Pulse>(), Projectile.damage / 3, Projectile.knockBack, Projectile.owner, SpiritLevel);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Color c = Projectile.GetAlpha(Color.GhostWhite).WithAlpha(0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), c * .8f, Projectile.rotation + 1.57f, drawOrigin, Projectile.scale * 0.8f, 0, 0);
            return false;
        }
    }
    public class OuijaBoard_Pulse : ModProjectile
    {
        public ref float Level => ref Projectile.ai[0];
        public ref float AttackType => ref Projectile.ai[1];

        public float progress;

        public float opacity;

        public float distance;
        public override string Texture => "Redemption/Textures/DreamsongLight_Visual";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.scale = 0;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.hostile = false;
            Projectile.friendly = true;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            float range = 100;
            Projectile.ai[1]++;
            progress = Projectile.ai[1] / 60;
            float bonus = Level >= 5 ? 2 : 1;
            distance = range * EaseFunction.EaseQuadOut.Ease(progress) * 1 * bonus;
            Projectile.scale = EaseFunction.EaseQuadOut.Ease(progress) * 0.5f * bonus;

            float fadeoutProgress = Projectile.ai[1] / 60;
            Projectile.Opacity = 1 - EaseFunction.EaseCubicOut.Ease(fadeoutProgress);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Color color = new(220, 220, 220);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(color * 0.5f), Projectile.rotation, origin, Projectile.scale * 0.9f, 0, 0);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(color * 0.5f), Projectile.rotation, origin, Projectile.scale * 0.9f, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, (int)(distance + 20), targetHitbox) && !MiscHelper.CheckCircularCollision(Projectile.Center, (int)(distance - 20), targetHitbox))
                return true;
            return null;
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, (int)(distance + 20), target.getRect()) && !MiscHelper.CheckCircularCollision(Projectile.Center, (int)(distance - 20), target.getRect()) && target.immune[Projectile.owner] == 0)
                return !target.friendly ? null : false;
            return false;
        }
    }
}