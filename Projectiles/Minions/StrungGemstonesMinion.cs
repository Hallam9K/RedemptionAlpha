using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class StrungGemstonesMinion : ModProjectile
    {
        public ref float Timer => ref Projectile.ai[0];
        public ref float GemType => ref Projectile.ai[2];
        public Player Owner => Main.player[Projectile.owner];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Hologram");
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
            Main.projFrames[Projectile.type] = 4;
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;

            Projectile.DamageType = DamageClass.Summon;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;

            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1800;

            InitializeTrail();
        }
        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => GemType == 2;
        public override void AI()
        {
            ColorChoosing(GemType);

            if (!CheckActive(Owner))
                return;

            MinionAI();

            if (Projectile.localAI[0]++ > 1800)
                FadeOut();

            if (Projectile.ai[2] >= 4)
                Projectile.Kill();
        }
        private float adjustment;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);

            if (lockOn && GemType == 2)
            {
                Color c = new Color(150, 255, 150);
                Vector2 vel = Projectile.velocity;
                Vector2 pos = Projectile.Center + vel;
                float rot = vel.RotatedBy(1.57f).ToRotation();
                RedeParticleManager.CreatePulseParticle(pos, vel * 0, rot, new Vector2(3, 1) * 0.3f, c, 5, 0.75f, 12);
                RedeParticleManager.CreateImpactParticle(pos, vel * 0.01f, 0.5f, c);

                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.Slam2, Projectile.position);
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 2;
                Projectile.velocity = Projectile.DirectionFrom(target.Center) * 60;
            }
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);

            for (int i = 0; i < 6; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].color = baseColor;
                int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                Main.dust[dust2].noGravity = true;
                Main.dust[dust2].color = baseColor;
            }
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail();
            }
            DrawTrail();
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rectangle = texture.Frame(1, 4);
            Vector2 origin = rectangle.Size() / 2f;
            int gemType = (int)GemType;
            float rotation = !lockOn ? MathHelper.Pi : -MathHelper.PiOver2;
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, texture.Frame(1, 4, 0, gemType), Projectile.GetAlpha(lightColor), Projectile.rotation + rotation, origin, Projectile.scale * 0.9f, SpriteEffects.None);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 4, 0, gemType), Projectile.GetAlpha(lightColor), Projectile.rotation + rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
        private int fadeOutTimer;
        private void FadeOut()
        {
            Projectile.timeLeft = 2;
            Projectile.scale = Utils.GetLerpValue(30, 0, fadeOutTimer, true);
            if (fadeOutTimer++ > 30)
                Projectile.Kill();
        }
        private bool lockOn;
        private NPC locked;
        private void MinionAI()
        {
            if (fadeOutTimer > 0)
            {
                FadeOut();
                return;
            }
            if (RedeHelper.ClosestNPC(ref locked, 900, Projectile.Center, false, Owner.MinionAttackTargetNPC))
                lockOn = true;
            else
                lockOn = false;

            if (lockOn)
            {
                Projectile.alpha = 0;
                switch (GemType)
                {
                    case 0://diamond
                        if (Projectile.DistanceSQ(locked.Center) >= 100 * 100)
                            Projectile.Move(locked.Center, 50, 20);
                        else
                            Projectile.velocity *= 0.96f;

                        Projectile.rotation = 1.57f;

                        if (++Timer % 120 == 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
                            if (Projectile.OwnedLocally)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<DiamondExplosion>(), Projectile.damage * 2, Projectile.knockBack, Projectile.owner);
                        }
                        break;
                    case 1://ruby
                        if (Projectile.DistanceSQ(locked.Center) >= 400 * 400)
                            Projectile.Move(locked.Center, 40, 20);
                        else
                            Projectile.velocity *= 0.98f;

                        Vector2 dir = Projectile.Center.DirectionTo(locked.Center);
                        Vector2 currentDir = Projectile.rotation.ToRotationVector2();
                        Vector2 vel = Vector2.Lerp(dir, currentDir, 0.08f);
                        Projectile.rotation = vel.ToRotation();

                        if (++Timer % 80 == 40 && Projectile.OwnedLocally)
                        {
                            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, Projectile.Center);
                            RedeDraw.SpawnRing(Projectile.Center, baseColor);
                            if (Owner.ownedProjectileCounts[ProjectileType<RubyRay>()] < 1)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.DirectionTo(locked.Center) * 4, ProjectileType<RubyRay>(), Projectile.damage / 8, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
                        }
                        break;
                    case 2://emerald
                        Projectile.Move(locked.Center, 70, 30);
                        Projectile.velocity *= 0.96f;
                        Projectile.rotation = Projectile.velocity.ToRotation();
                        break;
                    case 3://sappaire
                        if (Projectile.DistanceSQ(locked.Center) >= 200 * 200)
                            Projectile.Move(locked.Center, 30, 20);
                        else
                            Projectile.velocity *= 0.96f;

                        Projectile.scale = (Timer + 79) % 80 / 80f + 0.2f;

                        if (++Timer % 80 == 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
                            RedeDraw.SpawnRing(Projectile.Center, baseColor);
                            float randomRot = Main.rand.NextFloatDirection();
                            if (Projectile.OwnedLocally)
                            {
                                for (int i = 0; i < 8; i++)
                                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(10, MathHelper.ToRadians(i * 45)).RotatedBy(randomRot), ProjectileType<SapphireShard>(), Projectile.damage / 4, Projectile.knockBack, Projectile.owner);
                            }
                        }
                        break;
                }
            }
            else
            {
                Projectile.scale = 1;
                Projectile.alpha = 2;
                var index = GemType;
                var totalIndexesInGroup = 4;
                float angle = (float)Math.PI * 2f / (float)totalIndexesInGroup;
                float radial = (float)totalIndexesInGroup * 0.5f;
                Vector2 vector2 = new Vector2(60f, 20f) / 5f * (totalIndexesInGroup - 1);
                Vector2 vector3 = Vector2.UnitY.RotatedBy(angle * (float)index + Main.GlobalTimeWrappedHourly % radial / radial * ((float)Math.PI * 2f));
                Vector2 OrbitingCenter = Owner.Top + new Vector2(0f, -30f);
                OrbitingCenter += vector3 * vector2;
                OrbitingCenter.Y += Owner.gfxOffY;
                OrbitingCenter = OrbitingCenter.Floor();
                Vector2 vector4 = OrbitingCenter - Projectile.Center;
                float num4 = 30f;
                float lerpValue = Utils.GetLerpValue(200f, 600f, vector4.Length(), clamped: true);
                num4 += lerpValue * 30f;
                if (vector4.Length() >= 3000f)
                {
                    Projectile.Center = OrbitingCenter;
                }
                Projectile.velocity = vector4;
                if (Projectile.velocity.Length() > num4)
                {
                    Projectile.velocity *= num4 / Projectile.velocity.Length();
                }
                float targetAngle = Projectile.velocity.SafeNormalize(Vector2.UnitY).ToRotation() + (float)Math.PI / 2f;
                if (vector4.Length() < 40f)
                {
                    targetAngle = Vector2.UnitY.ToRotation() + (float)Math.PI / 2f;
                }
                Projectile.rotation = Projectile.rotation.AngleLerp(targetAngle, 0.2f);
                return;
            }
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<GemstonesMinionBuff>());
                return false;
            }
            if (owner.HasBuff(BuffType<GemstonesMinionBuff>()))
                Projectile.timeLeft = 2;
            return true;
        }
        private readonly int NUMPOINTS = 8;
        private Color baseColor = Color.LightSeaGreen;
        private Color endColor = Color.LightSeaGreen;
        private Color edgeColor = Color.LightSeaGreen;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private readonly float thickness = 2f;
        private void DrawTrail()
        {
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(CommonTextures.Trail_4.Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);

            Main.spriteBatch.BeginDefault();
        }
        private void ColorChoosing(float type)
        {
            switch (type)
            {
                case 0:
                    baseColor = Color.White;
                    endColor = Color.GhostWhite;
                    edgeColor = Color.WhiteSmoke;
                    break;
                case 1:
                    baseColor = Color.Red;
                    endColor = Color.MediumVioletRed;
                    edgeColor = Color.IndianRed;
                    break;
                case 2:
                    baseColor = Color.ForestGreen;
                    endColor = Color.LightSeaGreen;
                    edgeColor = Color.LightGreen;
                    break;
                case 3:
                    baseColor = Color.CornflowerBlue;
                    endColor = Color.Navy;
                    edgeColor = Color.LightBlue;
                    break;
            }
        }
        private void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }
                if (lockOn && (GemType == 0 || GemType == 2))
                    return thickness * 5 * mult * Projectile.Opacity;
                else
                    return 0;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 1 * factor.X * Projectile.Opacity;
            });
        }
        private void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
    }
    public class SapphireShard : ModProjectile
    {
        public override string Texture => "Redemption/Projectiles/Ranged/SpiritArrow_Shard";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ElementID.ProjWater[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;

            Projectile.DamageType = DamageClass.Summon;
            Projectile.friendly = false;

            Projectile.tileCollide = false;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 300;

            InitializeTrail();
        }
        public float Timer;
        public override void AI()
        {
            if (!Main.dedServ)
                TrailSetUp();

            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            float randomSlowdown = Main.rand.NextFloat(20, 24);
            if (Timer++ >= randomSlowdown)
            {
                Projectile.friendly = true;
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                {
                    Projectile.timeLeft = 200;
                    Projectile.Move(target.Center, 40, 20);
                }
                else
                    Projectile.velocity *= 0.8f;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FakeKill();
        }
        private int fakeTimer;
        private void FakeKill()
        {
            Projectile.alpha += 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer++ >= 30)
                Projectile.Kill();
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;
        }
        public Color baseColor = Color.LightBlue;
        public Color endColor = Color.LightBlue;
        private List<Vector2> cache = new();
        private DanTrail trail;
        private readonly float thickness = 8f;
        public void TrailSetUp()
        {
            ManageCache();

            if (cache.Count > 3)
                ManageTrail();
        }
        public void ManageCache()
        {
            cache.Add(Projectile.Center + Projectile.velocity);
            while (cache.Count > 16)
                cache.RemoveAt(0);
        }
        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(12),
            factor =>
            {
                float widthFunc = 1; //EaseFunction.EaseQuinticOut.Ease(1 - factor);
                return widthFunc * thickness;
            },
            factor =>
            {
                Color color1 = Color.LightSkyBlue;
                Color color2 = Color.LightBlue;
                Color color3 = Color.White;

                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);
                lerpColor = Color.Lerp(Color.Transparent, lerpColor, EaseFunction.EaseQuadIn.Ease(lp));
                float opacity = Projectile.Opacity;
                return lerpColor * opacity;
            });
        }
        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity * 2);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //Trail_6
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["uTime"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(1);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            return false;
        }
    }
    public class RubyRay : LaserProjectile
    {
        public override string Texture => "Redemption/Projectiles/Magic/HeatRay";

        public override void SetSafeStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }

        public override void SetSafeDefaults()
        {
            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Summon;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 2;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;

            NewCollision = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(3))
                target.AddBuff(BuffID.OnFire3, 60);
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile host = Main.projectile[(int)Projectile.ai[0]];
            Projectile.rotation = host.rotation;
            Projectile.velocity = Projectile.rotation.ToRotationVector2();

            if (host.alpha > 1 || !host.active)
            {
                Projectile.Kill();
            }

            if (AITimer % 4 == 0)
            {
                RedeParticleManager.CreateEmberParticle(Projectile.position + new Vector2(Main.rand.Next(0, Projectile.width), Main.rand.Next(0, Projectile.height)), RedeHelper.PolarVector(5, Projectile.rotation), 1, RedeParticleManager.redColors, Main.rand.Next(90, 121));
                int num5 = Dust.NewDust(Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * (LaserLength + 10) - new Vector2(4, 4), 8, 8, DustType<GlowDust>());
                Color dustColor = new(255, 151, 101) { A = 0 };
                if (Main.rand.NextBool())
                    dustColor = new(249, 71, 3) { A = 0 };
                Main.dust[num5].velocity = -Projectile.velocity * Main.rand.NextFloat(.1f, .3f);
                Main.dust[num5].color = dustColor * Projectile.Opacity;
                Main.dust[num5].noGravity = true;
            }

            #region Beginning And End Effects
            if (AITimer == 0)
                LaserScale = 0.1f;
            else
                Projectile.Center = host.Center - Projectile.velocity * 10;

            if (AITimer <= 10)
            {
                LaserScale += 0.18f;
            }
            else if (Projectile.timeLeft < 10 || !player.active)
            {
                if (Projectile.timeLeft > 10)
                {
                    Projectile.timeLeft = 10;
                }
                LaserScale -= 0.1f;
            }
            #endregion

            #region length
            LaserLength = LengthSetting(host, Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * MaxLaserLength);
            #endregion

            ++AITimer;
            if (Main.myPlayer != player.whoAmI)
                CheckHits();
        }
        #region Drawcode
        // The core function of drawing a Laser, you shouldn't need to touch this
        public void DrawLaser(Texture2D texture, Vector2 start, Vector2 unit, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default, int transDist = 1)
        {
            float r = unit.ToRotation() + rotation;
            // Draws the Laser 'body'
            for (float i = transDist; i <= (maxDist * (1 / LaserScale)); i += LaserSegmentLength)
            {
                var origin = start + i * unit;
                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle((int)(LaserWidth * Frame), LaserEndSegmentLength, LaserWidth, LaserSegmentLength), color, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            }
            // Draws the Laser 'base'
            Main.EntitySpriteDraw(texture, start + unit * (transDist - LaserEndSegmentLength) - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), 0, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            // Draws the Laser 'end'
            Main.EntitySpriteDraw(texture, start + maxDist * (1 / scale) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), LaserSegmentLength + LaserEndSegmentLength, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.rotation) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.rotation) * LaserScale, -1.57f, LaserScale, LaserLength - LaserSegmentLength * 2, Color.White * .6f, (int)FirstSegmentDrawDist);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #endregion
    }
    public class DiamondExplosion : ModProjectile
    {
        public ref float GlowTimer => ref Projectile.ai[0];

        public float glowScale = 2.5f;

        public Vector2 origCenter;

        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;

            Projectile.DamageType = DamageClass.Summon;
            Projectile.hostile = false;
            Projectile.friendly = true;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            if(GlowTimer == 0)
            {
                SoundEngine.PlaySound(CustomSounds.GuardBreak, Projectile.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
                for (int i = 0; i < 14; i++)
                {
                    if (i % 2 == 0)
                        RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(25, 25), 1f, Color.White * 0.25f);

                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(40)).RotatedBy(angle), new Vector2(Main.rand.NextFloat(20)).RotatedBy(angle), new Vector2(1, 0.1f), Color.White, 60);
                }
            }
            Lighting.AddLight(Projectile.Center, 0.1f, 0.1f, 0.1f);
            GlowTimer += 2;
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
            Color edge = Color.LightSkyBlue * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (GlowTimer + 1)) * opacity;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < 5; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, glowScale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * glowScale * 0.25f;
            for (int i = 0; i < 5; i++)
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge, 0, origin, shockwaveScale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }

}
