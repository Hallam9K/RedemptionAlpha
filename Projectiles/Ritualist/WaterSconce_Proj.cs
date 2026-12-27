using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Items.Weapons.PreHM.Ritualist;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class WaterSconce_Proj : TrueMeleeProjectile
    {
        private ref float Timer => ref Projectile.ai[0];
        private Player Owner => Main.player[Projectile.owner];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 6;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjWater[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 30;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.ignoreWater = true;
        }
        private int maxTime;
        public override void AI()
        {
            maxTime = Owner.TotalUseTime;
            if (Timer < 0)
            {
                if (++Projectile.frameCounter >= (maxTime / 6))
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= 6)
                    {
                        Projectile.frame = 0;
                    }
                }
            }
            else
            {
                Projectile.frameCounter = 0;
                Projectile.frame = 0;
            }

            Projectile.timeLeft = 2;
            if (!Owner.active || Owner.dead || Owner.HeldItem.type != ItemType<WaterSconce>())
                Projectile.Kill();

            if (Owner.controlUseItem && Main.myPlayer == Owner.whoAmI)
            {
                if (Timer >= 0)
                {
                    SoundEngine.PlaySound(SoundID.Item86, Projectile.position);
                    Vector2 direction = Vector2.One.RotatedByRandom(3.14f);
                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.025f);
                    int level = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
                    switch (level)
                    {
                        case 0:
                            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.015f);

                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction * 4, ProjectileType<WaterSconce_Homing>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, level);
                            break;
                        case 1:
                            for (int i = 0; i < 2; i++)
                            {
                                Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.015f);

                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction.RotatedBy(MathHelper.TwoPi / 2 * i) * 4, ProjectileType<WaterSconce_Homing>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, level);
                            }
                            break;
                        case 2:
                            for (int i = 0; i < 2; i++)
                            {
                                Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.02f);

                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction.RotatedBy(MathHelper.TwoPi / 2 * i) * 4, ProjectileType<WaterSconce_Homing>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, level);
                            }
                            break;
                        case 3 or 4 or 5 or 6:
                            for (int i = 0; i < 3; i++)
                            {
                                Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.03f);

                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction.RotatedBy(MathHelper.TwoPi / 3 * i) * 4, ProjectileType<WaterSconce_Homing>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, level);
                            }
                            break;
                    }
                    Timer = -maxTime;
                }
            }

            Timer++;

            Vector2 offset = new Vector2(0 * Owner.direction, -80);
            float followSpeed = MathHelper.Clamp(Projectile.Center.Distance(Owner.Center), 10, 50);
            Projectile.Move(Owner.Center + offset, followSpeed, 2);

            if (Main.myPlayer == Owner.whoAmI && Projectile.DistanceSQ(Owner.Center) > 2000 * 2000)
            {
                Projectile.position = Owner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }

        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 6, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale * 0.9f, SpriteEffects.None);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class WaterSconce_Homing : ModProjectile
    {
        private ref float Level => ref Projectile.ai[0];

        private float speed;

        private int pierceCap;

        private float opacity;

        private NPC target;

        private int fakeTimer;

        private float despawnDelay = 10;
        
        public override string Texture => "Redemption/Projectiles/Ritualist/WaterSconce_Proj";

        private int homingDelay;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ElementID.ProjWater[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                speed = 10;
                pierceCap = 1;

                if (Level >= 2)
                {
                    Projectile.velocity *= 2;
                    speed = 15;
                    pierceCap = 3;
                }
            }
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 6)
                    Projectile.frame = 0;
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
            if (fakeTimer > 0 || Projectile.timeLeft <= 2)
            {
                opacity = 0;
                FakeKill();
            }
            else
                opacity = 1;

            baseColor *= opacity;
            endColor *= opacity;

            if (fakeTimer == 0 && despawnDelay-- <= 0)
            {
                homingDelay--;
                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                {
                    despawnDelay = 0;
                    if (!Projectile.reflected)
                    {
                        Projectile.UniformMotion(target.Center, speed, 0.02f + Utils.GetLerpValue(30, 0, homingDelay, true) * 0.3f);
                    }
                }
                else if (despawnDelay < -20)
                    FakeKill();
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            homingDelay = 30;
            if (pierceCap-- <= 1)
                FakeKill();
        }
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 0);
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;

            SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.5f }, Projectile.position);
            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GemSapphire, 0, 0, Scale: 3);
                Main.dust[dust].velocity *= 2f;
                Main.dust[dust].noGravity = true;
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

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 6, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (fakeTimer == 0)
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, rect, Projectile.GetAlpha(lightColor), Projectile.rotation + MathHelper.PiOver2, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }

        private readonly int NUMPOINTS = 30;
        public Color baseColor = new(95, 220, 214);
        public Color endColor = new(34, 78, 146);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 6f;

        private void FakeKill()
        {
            opacity = 0;
            if (fakeTimer++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.5f }, Projectile.position);
                for (int i = 0; i < 20; i++)
                {
                    int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GemSapphire, 0, 0, Scale: 3);
                    Main.dust[dust].velocity *= 2f;
                    Main.dust[dust].noGravity = true;
                }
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
    }
    public class WaterSconce_Pulse : ModProjectile
    {
        public override string Texture => "Redemption/Projectiles/Magic/WaterOrb";
        public override void SetStaticDefaults()
        {
            ElementID.ProjWater[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 80;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;

            InitializeTrail();
        }
        public ref float Level => ref Projectile.ai[0];
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Wet, 300);
        }

        public Color baseColor = new(95, 220, 214);
        public Color endColor = new(34, 78, 146);
        private List<Vector2> cache;
        private DanTrail trail;

        public float progress;
        public float opacity;
        public float distance;
        public override void AI()
        {
            float range = 100;
            Projectile.ai[1]++;
            progress = Projectile.ai[1] / 40;
            distance = range * progress;

            float fadeoutProgress = Projectile.ai[1] / 80;
            opacity = MathHelper.Lerp(1, 0, fadeoutProgress);

            if (Main.netMode != NetmodeID.Server)
            {
                ManageCaches();
                ManageTrail();
            }
        }
        public void ManageCaches()
        {
            if (cache == null)
            {
                cache = new List<Vector2>();

                for (int i = 0; i < 120; i++)
                {
                    cache.Add(Projectile.Center);
                }
            }
            for (int i = 0; i < 120; i++)
            {
                cache.Add(Projectile.Center + RedeHelper.PolarVector(distance, i * MathHelper.TwoPi / 119f));
            }
            while (cache.Count > 120)
            {
                cache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 12f * MathF.Pow(mult, 0f) * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, 1) * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_2").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.01f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);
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
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 0);
    }
}
