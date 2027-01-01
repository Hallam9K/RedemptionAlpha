using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class FerrymansLantern : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 26;
            Item.height = 38;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 1, 38);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 100;
            Item.damage = 80;
            Item.crit = 12;
            Item.knockBack = 3;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 1;
            Item.shoot = ProjectileType<FerrymansLantern_Slash>();
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => count > 0;

        public float count = 0;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                if (Item.useStyle != ItemUseStyleID.RaiseLamp)
                {
                    Item.useStyle = ItemUseStyleID.RaiseLamp;
                    Item.NetStateChanged();
                }

                if (count > 10)
                    count = 10;

                if (player.ownedProjectileCounts[ProjectileType<FerrymansLantern_Held>()] < 1)
                {
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<FerrymansLantern_Held>(), damage, knockback, player.whoAmI, count);
                    count = 0;
                }
            }
            else
            {
                if (Item.useStyle != ItemUseStyleID.Shoot)
                {
                    Item.useStyle = ItemUseStyleID.Shoot;
                    Item.NetStateChanged();
                }
                Projectile.NewProjectile(source, position, velocity, ProjectileType<FerrymansLantern_Slash>(), damage, knockback, player.whoAmI);
            }
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Vector2 offset = new(30 * player.direction, 10);
                position = player.Center + offset;
            }
            else
            {
                velocity += velocity.RotatedByRandom(0.2f);
                Vector2 Offset = Vector2.Normalize(velocity) * 50f;
                position += Offset;
            }
        }
        public override float UseSpeedMultiplier(Player player)
        {
            return player.altFunctionUse == 2 ? 0.5f : 1f;
        }
        public override void NetSend(BinaryWriter writer)
        {
            writer.Write((byte)Item.useStyle);
        }
        public override void NetReceive(BinaryReader reader)
        {
            Item.useStyle = reader.ReadByte();
        }
    }
    public class FerrymansLantern_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SlashType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];
        private float startRotation;
        private Vector2 positionVector;
        private Vector2 anchorVector;
        private float swingProgress;
        private float progress;
        private int maxLength;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/FerrymansLantern";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;

            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ownerHitCheck = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.extraUpdates = 1;
            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(startRotation);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            startRotation = reader.ReadSingle();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                anchorVector = Owner.RotatedRelativePoint(Owner.MountedCenter);
                Projectile.spriteDirection = Owner.direction;
                maxLength = 150;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            switch (SlashType)
            {
                case 0:
                    if (Projectile.OwnedLocally)
                    {
                        Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                        Owner.ChangeDir(Projectile.velocity.X > 0 ? 1 : -1);
                        Projectile.netUpdate = true;
                    }
                    startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    if (progress <= .4f)
                    {
                        swingProgress = 0;
                        float initialRotation = 0.3f;
                        float angle = (swingProgress + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(150 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;
                    }
                    else
                    {
                        Timer = -1;
                        SlashType = 1;
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.6f }, Owner.position);
                        anchorVector = Owner.RotatedRelativePoint(Owner.MountedCenter);
                        Projectile.spriteDirection = Owner.direction;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    Projectile.friendly = swingProgress < 0.98f;
                    if (progress == 0)
                    {
                        if (Projectile.OwnedLocally)
                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                    
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        Projectile.netUpdate = true;
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float angle = (0.3f + -0.6f * swingProgress) * MathHelper.TwoPi;
                        Vector2 ellipse = new(100 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;

                        positionVector = ellipse;
                    }
                    if (progress > 1)
                    {
                        Projectile.Kill();
                    }
                    if (Timer == maxTime * Projectile.MaxUpdates / 5)
                    {
                        Vector2 pos = Projectile.Center;
                        Vector2 vel = Projectile.velocity * 8;
                        ParticleSystem.NewParticle(pos, vel, new FlameParticle(14, 0, 0.81f), Color.BlueViolet, 0.225f);
                    }
                    TrailSetUp();
                    break;
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = anchorVector + Projectile.velocity * (maxLength * swingProgress);
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(0));
            Timer++;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(anchorVector, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(anchorVector, Projectile.Center, 1.75f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 200, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Owner.HeldItem.ModItem is FerrymansLantern host)
            {
                host.count++;
                if (host.count == 10)
                {
                    SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                    DustHelper.DrawCircle(Owner.Center, 272, 2, 1, 1, 1, 1, nogravity: true);
                }
            }
            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 30, 1f, Color.BlueViolet);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel.RotatedBy(1.57f) * 30, 1f, Color.BlueViolet);
            for (int i = 0; i < 6; i++)
            {
                float dir = i >= 3 ? 1 : -1;
                float randomRotation = Main.rand.NextFloat(-0.4f, 0.4f);
                float randomVel = Main.rand.NextFloat(2f, 4f) * 6;
                RedeParticleManager.CreateSharpParticle(drawPos, direction.RotatedBy(randomRotation) * randomVel, 1f, Color.Violet.WithAlpha(0), 14, 0.91f, 20);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset - Main.screenPosition;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 40;

            float rotation = Projectile.rotation - 2 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(Color.White), rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 100;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 anchor = Projectile.Center + Projectile.velocity * -50;
            float swingDir = SlashType is 1 ? -1 : 1;

            cache = new List<Vector2>();
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv + EaseFunction.EaseQuinticOut.Ease(progress) * 0 - 0;
                float angle = (-0.4f + modifiedProgress * 0.8f) * MathHelper.TwoPi * swingDir;

                Vector2 ellipse = new(100 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Owner.direction;

                cache.Add(anchor + ellipse);
            }
            while (cache.Count > NumPoints)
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
                float p = EaseFunction.EaseQuadInOut.Ease(mult);
                float widthFunction = p * (1 - p);
                float thickness = 200;
                return widthFunction * thickness;
            },
            factor =>
            {
                Color color1 = new(138, 43, 226);
                Color color2 = new(138, 43, 226);

                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);

                float cp = 1 - factor.X;
                float tp = BaseUtility.MultiLerp(progress, 0, 2, 2, 2);
                Color resultColor = BaseUtility.MultiLerpColor(tp + cp - 1f, Color.Transparent, lerpColor);

                float opacity = BaseUtility.MultiLerp(factor.X, 0, 1, 1, 0);
                return resultColor * opacity;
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

            Effect effect = Request<Effect>("Redemption/Effects/TrailNoisyFadeInOut").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/noise").Value;

            float swingDir = SlashType is 1 ? -1 : 1;
            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Projectile.spriteDirection * swingDir);

            Vector2 p = new(1, MathHelper.Clamp(progress * 1, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(3);
            effect.Parameters["outlineWidth"]?.SetValue(1);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion

    }
    public class FerrymansLantern_Fire : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.timeLeft = 180;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }
        public override void AI()
        {
            if (Projectile.timeLeft == 180)
            {
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = 1.5f, Pitch = 0.1f }, Projectile.position);
                for (int i = 0; i < 4; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + Projectile.velocity - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 1);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 0;
                    Color dustColor = new(180, 99, 249) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
            }
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }
            if (Projectile.ai[0]++ % 2 == 0)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame);
                Main.dust[d].noGravity = true;
                d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.ShadowbeamStaff);
                Main.dust[d].noGravity = true;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.timeLeft > 160)
            {
                Projectile.velocity *= 0.95f;
            }
            else
            {
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                    Projectile.Move(target.Center, Projectile.timeLeft > 50 ? 30 : 60, 20);
                else
                    Projectile.velocity *= 0.95f;

                Projectile.friendly = true;
            }
        }
        public override bool? CanCutTiles() => false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 300);
            FakeKill();
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 3f;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
            if (fakeTimer >= 10)
                Projectile.Kill();
        }
        private readonly int NUMPOINTS = 10;
        public Color baseColor = new(180, 99, 249);
        public Color edgeColor = new(182, 27, 248);
        public Color endColor = new(123, 89, 234);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 6f;

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, edgeColor, thickness, 1, true);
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

            Main.spriteBatch.BeginDefault();
            return true;
        }
    }
    public class FerrymansLantern_Held : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/FerrymansLantern";
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.width = 26;
            Projectile.height = 38;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }
        private Player Owner => Main.player[Projectile.owner];
        public ref float HitCount => ref Projectile.ai[0];
        public override void AI()
        {
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.spriteDirection = -Projectile.direction;

            if (Projectile.ai[1] % 5 == 0 && Projectile.ai[1] < HitCount * 5)
            {
                Vector2 velocity = new(-Owner.direction * 5, -5);
                if (Projectile.OwnedLocally)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(Owner.direction * 20, 10), velocity.RotateRandom(0.5f), ProjectileType<FerrymansLantern_Fire>(), Projectile.damage, Projectile.knockBack, Projectile.owner);

                Vector2 v = new(-Owner.direction * 15, -10);
                RedeParticleManager.CreateEmberParticle(Projectile.Center - v + Main.rand.NextVector2Square(-10, 10), RedeHelper.PolarVector(0, Projectile.velocity.ToRotation()), 0.5f, RedeParticleManager.purpleEmberColors, Main.rand.Next(90, 121));
            }
            if (Projectile.ai[1]++ >= HitCount * 5 + 10)
                Projectile.Kill();
        }
        public override void OnKill(int timeLeft)
        {
            if (Owner.HeldItem.ModItem is FerrymansLantern host)
                host.count = 0;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = texture.Frame().Size() / 2;
            Vector2 v = new(-Owner.direction * 15, -5);
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - v - Main.screenPosition, null, Projectile.GetAlpha(Color.White), 0, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}