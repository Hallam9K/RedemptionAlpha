using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class MortalCoil_Proj : ModProjectile
    {
        public Player Player => Main.player[Projectile.owner];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.frame = Main.rand.Next(3);
            Projectile.rotation = Main.rand.NextFloatDirection() * 2;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = false;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 20;

            InitializeTrail();
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0, 0.4f, 0.7f);
            TrailSetUp();

            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            Projectile.rotation += 0.01f;
            Projectile.scale = 1 - EaseFunction.EaseQuadIn.Ease(Projectile.timeLeft / 30f);
            Projectile.Opacity = EaseFunction.EaseQuadIn.Ease(Projectile.timeLeft / 30f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(CustomSounds.SparkStrike.WithVolumeScale(1), Projectile.position);
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 30);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTeslaField();
            return false;
        }
        public void DrawTeslaField()
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 glowOrigin = rect2.Size() / 2;

            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.LightCyan, Color.Orange, Color.LightCyan);
            color *= Projectile.Opacity;
            float scale = 0.5f * Projectile.scale;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, rect2, color with { A = 200 }, Projectile.rotation, glowOrigin, scale * 0.25f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 200;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            cache = new List<Vector2>();
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float trailProgress = internalDiv;

                float angle = trailProgress * MathHelper.TwoPi;
                float x = 40 * MathF.Cos(angle);
                float y = 40 * MathF.Sin(angle);

                Vector2 result = new(x, y);

                cache.Add(Projectile.Center + Projectile.velocity + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float width = 10;
                return width;
            },
            factor =>
            {
                Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.LightCyan, Color.White, Color.LightCyan);
                float opacity = Projectile.Opacity;

                return color * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrailShader").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //Trail_7 StreakLightning
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/StreakLightning").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.025f);
            effect.Parameters["repeats"]?.SetValue(3);
            trail?.Render(effect);

            effect.Parameters["repeats"]?.SetValue(-3);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    /*
    public class MortalCoil_Proj : ModProjectile
    {
        public Player Player => Main.player[Projectile.owner];
        public ref float Charge => ref Projectile.ai[0];
        public ref float Duration => ref Projectile.ai[1];
        public ref float Cooldown => ref Projectile.ai[2];

        public Vector2 origPos;

        public float chargeCap;

        public float moveSpeed;

        public float durationCap;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/MortalCoil";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 40;
            Projectile.height = 40;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = false;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
        }
        public override void AI()
        {
            Projectile.timeLeft = 2;
            if (!Player.active || Player.dead || Player.HeldItem.type != ItemType<MortalCoil>())
                Projectile.Kill();

            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            Projectile.rotation += 0.01f;
            Projectile.CritChance = (int)Player.GetTotalCritChance(GetInstance<RitualistClass>());

            Player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.0001f);
            int level = Player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            LevelCheck(level);

            Cooldown--;
            if (Player.controlUseItem && Duration <= 0 && Charge >= 2 && Cooldown <= 0)
            {
                Cooldown = 10;
                origPos = Main.MouseWorld;
                Duration = durationCap;
                Charge -= 0.5f;
            }

            if (Duration <= 0)
                Move(level);
            else
                Dash(level);
            Projectile.netUpdate = true;

            Lighting.AddLight(Projectile.Center, 0, 0.4f, 0.7f);
            TrailSetUp();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Helper.CheckCircularCollision(Projectile.Center, (int)(65 * Charge), targetHitbox))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Zap2 with { Volume = .5f }, Projectile.position);

            for (int i = 0; i < 2; i++)
            {
                int dust = Dust.NewDust(Projectile.Top, 2, 2, DustID.Electric, 1, 1, Scale: 1);
                Main.dust[dust].velocity *= 1;
                Main.dust[dust].noGravity = true;
            }

            Vector2 dir = Projectile.Top.DirectionTo(target.Center);
            float dist = Projectile.Top.Distance(target.Center);
            ParticleSystem.NewParticle(Projectile.Top, dir * dist, new ElectricSparkParticle(14, 60), Color.LightCyan, 1);
            ParticleSystem.NewParticle(Projectile.Top, dir * dist, new ElectricSparkParticle(14, 60), Color.LightCyan, 1);
            ParticleSystem.NewParticle(Projectile.Top, dir * dist, new ElectricSparkParticle(14, 60), Color.LightCyan, 1);

            Vector2 intersect = Vector2.Lerp(target.Center, Projectile.Center, 0.1f);
            Color c = new(161, 255, 253, 0);
            RedeParticleManager.CreateDevilsPactParticle(intersect, Vector2.Zero, 3f, c);
            RedeParticleManager.CreateDevilsPactParticle(Projectile.Top, Vector2.Zero, 2f, c);

            target.AddBuff(BuffType<ElectrifiedDebuff>(), 360);
            Charge += 0.01f + damageDone * 0.001f;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 1, 1, Scale: 1);
                Main.dust[dust].velocity *= 2;
                Main.dust[dust].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = rect.Size() / 2;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), 0, drawOrigin, Projectile.scale, 0, 0);
            DrawTeslaField();
            DrawTrail();
            return false;
        }
        public void LevelCheck(int level)
        {
            switch (level)
            {
                case 0:
                    chargeCap = 2;
                    moveSpeed = 5;
                    durationCap = 30;
                    Projectile.localNPCHitCooldown = Player.HeldItem.useTime;
                    break;
                case 1:
                    chargeCap = 2;
                    moveSpeed = 10;
                    durationCap = 30;
                    Projectile.localNPCHitCooldown = Player.HeldItem.useTime;
                    break;
                case 2:
                    chargeCap = 2;
                    moveSpeed = 10;
                    durationCap = 30;
                    Projectile.localNPCHitCooldown = Player.HeldItem.useTime;
                    break;
                case 3:
                    chargeCap = 3;
                    moveSpeed = 10;
                    durationCap = 30;
                    Projectile.localNPCHitCooldown = Player.HeldItem.useTime * 3 / 4;
                    break;
                case 4 or 5 or 6:
                    chargeCap = 3;
                    moveSpeed = 10;
                    durationCap = 30;
                    Projectile.localNPCHitCooldown = Player.HeldItem.useTime * 3 / 4;
                    break;
            }
            Charge = MathHelper.Clamp(Charge, 1, chargeCap);
        }
        public void Dash(int level)
        {
            Projectile.Move(origPos, 40, 0);
            RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -Projectile.velocity * 1.5f, 1, Color.LightSeaGreen.WithAlpha(0));

            if (Duration-- == durationCap)
            {
                DustHelper.DrawCircle(Projectile.Center, DustID.Electric, 2, 2, 1, 1, 1, rotationAmount: Projectile.velocity.ToRotation() + MathHelper.PiOver2, nogravity: true);
                if (level >= 2)
                {
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center))
                    {
                        Vector2 direction = Projectile.Center.DirectionTo(target.Center);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction, ProjectileType<MortalCoil_Laser>(), Projectile.damage, Projectile.knockBack, Player.whoAmI, target.whoAmI, Projectile.whoAmI);
                    }
                }
            }

            if ((Projectile.Center - origPos).Length() < 30)
                Duration = 0;
        }
        public void Move(int level)
        {
            Charge -= 0.002f;
            Projectile.Move(Main.MouseWorld, moveSpeed, 0);

            if (level >= 4 && (Charge / chargeCap) >= 0.75f)
            {
                if (Projectile.localAI[0]++ % 50 == 0)
                {
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 300, Projectile.Center))
                    {
                        Vector2 direction = Projectile.Center.DirectionTo(target.Center);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction, ProjectileType<MortalCoil_Laser>(), Projectile.damage, Projectile.knockBack, Player.whoAmI, target.whoAmI, Projectile.whoAmI, 1);
                    }
                }
            }
        }
        public void DrawTeslaField()
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/StaticBall").Value;
            Rectangle rect = texture.Frame(1, 3);
            Vector2 drawOrigin = rect.Size() / 2;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/Shockwave").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 glowOrigin = rect2.Size() / 2;

            float scale = MathHelper.Clamp(Charge, 1, chargeCap);
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.LightCyan, Color.Orange, Color.LightCyan);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, rect2, color with { A = 200 }, 0, glowOrigin, scale * 0.65f, 0, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 3, 0, Projectile.frame), color with { A = 200 } * 0.75f, Projectile.rotation, drawOrigin, scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 200;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            cache = new List<Vector2>();
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float trailProgress = internalDiv;

                float angle = trailProgress * MathHelper.TwoPi;
                float scale = MathHelper.Clamp(Charge, 1, chargeCap);
                float x = 65 * scale * MathF.Cos(angle);
                float y = 65 * scale * MathF.Sin(angle);

                Vector2 result = new(x, y);

                cache.Add(Projectile.Center + Projectile.velocity + result);
            }
        }
        public void ManageTrail()
        {
            trail = new DanTrail(Main.instance.GraphicsDevice, cache.Count, new NoTip(),
            factor =>
            {
                float scale = MathHelper.Clamp(Charge, 1, chargeCap);
                float width = 10 * scale;
                return width;
            },
            factor =>
            {
                Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.LightCyan, Color.White, Color.LightCyan);
                float opacity = 1f;

                return color * opacity;
            });
            trail.Positions = cache.ToArray();
            trail.NextPosition = Projectile.Center;
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrailShader").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //Trail_7 StreakLightning
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/StreakLightning").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.025f);
            effect.Parameters["repeats"]?.SetValue(3);
            trail?.Render(effect);

            effect.Parameters["repeats"]?.SetValue(-3);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class MortalCoil_Laser : ModProjectile
    {
        private float progress;
        private Vector2 pos;
        private Vector2 direction;
        public override string Texture => "Terraria/Images/Projectile_536";
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 100;
            Projectile.scale = 0.5f;
            Projectile.DamageType = GetInstance<RitualistClass>();
        }
        public override void OnSpawn(IEntitySource source)
        {
            pos = Main.npc[(int)Projectile.ai[0]].Center;
            BaseAI.DamageNPC(Main.npc[(int)Projectile.ai[0]], Projectile.damage * 3, Projectile.knockBack, Projectile, crit: RedeHelper.HeldItemCrit(Projectile));
            SoundEngine.PlaySound(SoundID.Item115 with { Volume = .5f }, Projectile.position);
            MakeDust();
        }
        public override void AI()
        {
            Projectile proj = Main.projectile[(int)Projectile.ai[1]];
            Projectile.Center = proj.Center - Vector2.UnitY * 15;
            direction = pos - Projectile.Center;

            Projectile.alpha += 15;
            progress = 1 - Projectile.Opacity;

            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 10; i++)
            {
                float angle = (target.Center - Projectile.Center).ToRotation();
                float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                float randomVel = Main.rand.NextFloat(1f, 3f);
                Vector2 direction = Projectile.Center.DirectionTo(target.Center);
                Vector2 position = target.Center + RedeHelper.PolarVector(10, angle);
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 15, 1, Color.LightCyan.WithAlpha(0));
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            SpriteEffects dir = SpriteEffects.None;
            float angle = (float)Math.Atan2(direction.Y, direction.X) + MathHelper.PiOver4;
            angle -= (float)Math.PI / 2f;
            Vector2 startPos = Vector2.Lerp(Projectile.Center, pos, -0.05f + 0.2f * progress);
            Vector2 endPos = Vector2.Lerp(Projectile.Center, pos, 1f + 0.2f * progress);
            float num5 = Utils.Remap(progress, 0f, 0.2f, 0f, 1f) * Utils.Remap(progress, 0.2f, 1f, 1f, 0f);

            Texture2D value3 = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Vector2 origin = value3.Size() / 2f;
            Color color = Color.LightCyan with { A = 0 };
            float rotation = angle - (float)Math.PI / 4f * Projectile.spriteDirection;
            if (player.gravDir < 0f)
            {
                rotation -= (float)Math.PI / 2f * Projectile.spriteDirection;
            }
            float density = Projectile.ai[2] == 1 ? 0.04f : 0.02f;
            for (float num7 = 0f; num7 <= 1f; num7 += density)
            {
                Vector2 drawPos = Vector2.Lerp(startPos, endPos, num7);
                Main.EntitySpriteDraw(value3, drawPos - Main.screenPosition, null, color * num5 * 0.75f, rotation, origin, new Vector2(num5 * num5 * 1.5f, num5 * 2f) * Projectile.scale, dir);
            }
            return false;
        }
        public void MakeDust()
        {
            for (int i = 0; i < 10; i++)
            {
                int dust = Dust.NewDust(Projectile.position - Vector2.UnitY * 15, Projectile.width, Projectile.height, DustID.Electric, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f, Scale: 1);
                Main.dust[dust].velocity *= 10;
                Main.dust[dust].noGravity = true;
            }
        }
    }*/
}
