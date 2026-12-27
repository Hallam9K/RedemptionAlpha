using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.GameContent.Animations.Actions.Sprites;

namespace Redemption.Projectiles.Melee
{
    public class MiniSpaceship : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Microship Mk.I");
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 34;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 900;
        }

        private readonly int NUMPOINTS = 20;
        public Color baseColor = Color.Cyan;
        public Color endColor = Color.White;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private float thickness = 1.4f;

        private Vector2 move;
        public override void AI()
        {
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }

            float soundVolume = Projectile.velocity.Length() / 50;
            if (soundVolume > 2f) { soundVolume = 2f; }
            if (Projectile.soundDelay == 0)
            {
                SoundEngine.PlaySound(SoundID.Item24 with { Volume = soundVolume }, Projectile.position);
                Projectile.soundDelay = 10;
            }

            Player player = Main.player[Projectile.owner];
            if (Projectile.localAI[0] == 0)
            {
                DustHelper.DrawCircle(Projectile.Center, DustID.Frost, 2, 2, 2, 1, 2, nogravity: true);
                Projectile.localAI[0] = 1;
            }
            int getNPC = RedeHelper.GetNearestNPC(Projectile.Center);
            if (getNPC != -1 && Projectile.OwnedLocally)
                Projectile.rotation = (Main.npc[getNPC].Center - Projectile.Center).ToRotation();
            else
                Projectile.rotation = (player.Center - Projectile.Center).ToRotation() - MathHelper.PiOver2;

            if (Projectile.timeLeft >= 120)
            {
                if (Projectile.OwnedLocally)
                {
                    Projectile.ai[1] += 4;
                    if (Projectile.ai[0] == 0)
                        move = player.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(Projectile.ai[1])) * 50;
                    else
                        move = player.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(Projectile.ai[1] + 180)) * 50;

                    Projectile.Move(move, 20, 10);
                }
            }
            else
            {
                Projectile.velocity.Y -= 0.4f;
                Projectile.velocity.X *= 0.9f;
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
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 15; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Frost, 0f, 0f, 100, default, 2f);
                Main.dust[dustIndex].velocity *= 4.4f;
            }
        }
    }
    public class MiniSpaceship_Player : ModPlayer
    {
        public override void OnHitNPCWithItem(Item item, Terraria.NPC target, Terraria.NPC.HitInfo hit, int damageDone)
        {
            if (Player.RedemptionPlayerBuff().hardlightBonus == 3 && item.DamageType == DamageClass.Melee)
            {
                foreach(Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.active && proj.owner == Player.whoAmI && proj.timeLeft >= 120 && proj.type == ProjectileType<MiniSpaceship>())
                    {
                        SoundEngine.PlaySound(SoundID.Item12, Player.position);
                        int num = 1 + (int)(proj.Center.Distance(target.Center) / 8);
                        for (int i = 0; i < num; i++)
                        {
                            Vector2 pos = Vector2.Lerp(proj.Center, target.Center, (float)i / num);
                            Vector2 vel = proj.rotation.ToRotationVector2() * 2;
                            Vector2 scale = new Vector2(4, 1);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, scale * 0.2f, Color.LightCyan, 8);
                        }
                        Vector2 flashVel = Vector2.UnitX.RotateRandom(6.28f);
                        RedeParticleManager.CreateSlashParticle(proj.Center, flashVel * 10, 0.5f, Color.LightCyan, 8);
                        RedeParticleManager.CreateSlashParticle(proj.Center, flashVel.RotatedBy(1.57f) * 10, 0.5f, Color.LightCyan, 8);

                        int hitDirection = target.RightOfDir(proj);
                        int damage = 1 + (int)(Player.GetTotalDamage(Player.HeldItem.DamageType).ApplyTo(Player.HeldItem.damage) * 0.25f);
                        BaseAI.DamageNPC(target, damage, 0, hitDirection, null);
                    }
                }
            }
        }
        public override void OnHitNPCWithProj(Projectile projectile, Terraria.NPC target, Terraria.NPC.HitInfo hit, int damageDone)
        {
            if (Player.RedemptionPlayerBuff().hardlightBonus == 3 && projectile.DamageType == DamageClass.Melee && projectile.owner == Player.whoAmI)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.active && proj.owner == Player.whoAmI && proj.timeLeft >= 120 && proj.type == ProjectileType<MiniSpaceship>())
                    {
                        SoundEngine.PlaySound(SoundID.Item12, Player.position);
                        int num = 1 + (int)(proj.Center.Distance(target.Center) / 8);
                        for (int i = 0; i < num; i++)
                        {
                            Vector2 pos = Vector2.Lerp(proj.Center, target.Center, (float)i / num);
                            Vector2 vel = proj.rotation.ToRotationVector2() * 2;
                            Vector2 scale = new Vector2(4, 1);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, scale * 0.2f, Color.LightCyan, 8);
                        }
                        Vector2 flashVel = Vector2.UnitX.RotateRandom(6.28f);
                        RedeParticleManager.CreateSlashParticle(proj.Center, flashVel * 10, 0.5f, Color.LightCyan, 8);
                        RedeParticleManager.CreateSlashParticle(proj.Center, flashVel.RotatedBy(1.57f) * 10, 0.5f, Color.LightCyan, 8);

                        int hitDirection = target.RightOfDir(proj);
                        int damage = 1 + (int)(Player.GetTotalDamage(Player.HeldItem.DamageType).ApplyTo(proj.damage) * 0.25f);
                        BaseAI.DamageNPC(target, damage, 0, hitDirection, null);
                    }
                }
            }
        }
    }
}