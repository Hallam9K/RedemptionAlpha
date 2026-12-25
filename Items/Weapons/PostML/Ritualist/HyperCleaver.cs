using Microsoft.Xna.Framework.Graphics;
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
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class HyperCleaver : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<OmegaMagnetDrone>();
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 46;
            Item.height = 46;
            Item.value = Item.sellPrice(0, 30, 0, 0);
            Item.rare = RarityType<GirusRarity>();

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 6;
            Item.useTime = 6;
            Item.UseSound = SoundID.Item15;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 150;
            Item.damage = 550;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 1f;
            Item.shoot = ProjectileType<HyperCleaver_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<HyperCleaver_Spin>(), damage * 2, knockback, player.whoAmI);
            }
            else
                Projectile.NewProjectile(source, position, velocity.RotateRandom(.1f), type, damage, knockback, player.whoAmI, Main.rand.NextBool() ? 1 : -1);
            return false;
        }
    }
    public class HyperCleaver_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SlashType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 anchorVector;

        private Vector2 positionVector;

        private float swingProgress;

        private float progress;

        private float startRotation;

        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/HyperCleaver";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 150;
            Projectile.height = 150;

            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.extraUpdates = 1;
            Projectile.penetrate = -1;
            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime * 3;
                Projectile.spriteDirection = Owner.direction;
                anchorVector = Owner.RotatedRelativePoint(Owner.MountedCenter);
            }
            Projectile.width = 50 + (int)(100 * swingProgress);
            Projectile.height = 50 + (int)(100 * swingProgress);
            Projectile.Opacity = 2 - 2 * progress;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (progress == 0)
            {
                //SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
            }
            if (progress <= 1)
            {
                swingProgress = EaseFunction.EaseCubicOut.Ease(progress);
                float angle = (-0.4f + 0.8f * swingProgress) * SlashType * MathHelper.TwoPi;
                Vector2 ellipse = new(50 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Owner.direction;
                positionVector = ellipse;

                if (swingProgress > 0.1f && swingProgress < 0.85f)
                {
                    Dust dust = Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), DustID.ArgonMoss, Projectile.velocity * 10, Scale: 1.25f);
                    dust.noGravity = true;
                    Dust dust2 = Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), DustID.XenonMoss, Projectile.velocity * 10, Scale: 1.25f);
                    dust2.noGravity = true;
                }
            }
            if (progress > 1)
            {
                Projectile.Kill();
            }
            Projectile.friendly = swingProgress < 0.98f;
            TrailSetUp();

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = anchorVector + Projectile.velocity * (500 * swingProgress);
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(0));
            Timer++;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            /*
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(anchorVector, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(anchorVector, Projectile.Center, 1.45f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 200, ref point))
                return true;
            */
            return projHitbox.Intersects(targetHitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + RedeHelper.Spread(5);
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.LightCyan, Color.Red);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 120, 1f, c);
            for (int i = 0; i < 3; i++)
            {
                float dir = 1;
                float randomRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                float randomVel = Main.rand.NextFloat(2f, 4f) * dir * 15;
                RedeParticleManager.CreateSharpParticle(drawPos - direction.RotatedBy(randomRotation) * 60 * dir, direction.RotatedBy(randomRotation) * randomVel, 1f, c.WithAlpha(0), 14, 0.91f, 20);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection * SlashType == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset - Main.screenPosition;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 30;

            float rotation = Projectile.spriteDirection * SlashType == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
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
            Vector2 anchor = Projectile.Center + Projectile.velocity * -50 * Projectile.scale;
            float swingDir = SlashType;

            cache = new List<Vector2>();
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv + EaseFunction.EaseQuinticOut.Ease(progress) * 0 - 0;
                float angle = (-0.4f + modifiedProgress * 0.8f) * MathHelper.TwoPi * swingDir;

                Vector2 ellipse = new(150 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Owner.direction;

                cache.Add(anchor + ellipse * (0.25f + 0.5f * swingProgress));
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
                float p = EaseFunction.EaseCubicInOut.Ease(mult);
                float widthFunction = p * (1 - p);
                float thickness = 150;
                return widthFunction * thickness;
            },
            factor =>
            {
                Color color1 = new(100, 200, 255, 255);
                Color color2 = new(255, 100, 100, 255);

                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);

                float cp = 1 - factor.X;
                float tp = BaseUtility.MultiLerp(swingProgress, 0, 2, 2);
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
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            float swingDir = 1;
            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Projectile.spriteDirection * SlashType);

            Vector2 p = new(1, MathHelper.Clamp(progress * 1.5f - 0.5f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(3);
            effect.Parameters["outlineWidth"]?.SetValue(0.65f);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion

    }
    public class HyperCleaver_Spin : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.localAI[0];
        private Vector2 baseVector;
        private Vector2 positionVector;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().SpiritScaleMult = 2;

            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.alpha = 255;

            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }
        public override bool ShouldUpdatePosition() => false;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(baseVector);
            writer.WriteVector2(positionVector);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            baseVector = reader.ReadVector2();
            positionVector = reader.ReadVector2();
        }

        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            if (Timer < 10)
            {
                if (Projectile.OwnedLocally)
                {
                    Owner.direction = Main.MouseWorld.X > Owner.Center.X ? 1 : -1;
                    baseVector = playerCenter.DirectionTo(Main.MouseWorld);
                    positionVector = baseVector.RotatedBy(EaseFunction.EaseQuadOut.Ease(Timer / 10f) * 2 * -Owner.direction);
                    Projectile.rotation = positionVector.ToRotation();

                    Owner.SyncControls();
                    Projectile.netUpdate = true;
                }
            }
            if ((int)Timer == 10)
            {
                SoundEngine.PlaySound(CustomSounds.SparkPierce, Projectile.position);
                Projectile.friendly = true;
                Projectile.alpha = 0;
            }
            if (Timer >= 10 && Timer < 30)
            {
                Owner.immune = true;
                Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 10);

                Owner.GetModPlayer<PlatformPlayer>().fallSpeedIncrease += 50;
                Owner.fullRotation += Owner.direction * 0.5f;
                Owner.fullRotationOrigin = new Vector2(10, 20);

                if (Projectile.OwnedLocally)
                    Owner.AdjustedMove(Main.MouseWorld, Timer == 10, 50, 10, 3);

                Owner.SyncControls();

                Projectile.rotation += Owner.direction * 0.5f;
                positionVector = Projectile.rotation.ToRotationVector2();

                for (var i = 0; i < 10; i++)
                {
                    var randRot = RedeHelper.RandomRotation();
                    Dust.NewDustPerfect(Owner.Center + Owner.velocity + RedeHelper.PolarVector(80, randRot), DustType<DustSpark2>(), RedeHelper.PolarVector(4, randRot + MathHelper.PiOver2 * Owner.direction), 0, new Color(193, 255, 219) * 0.8f, 1.6f);
                    Dust.NewDustPerfect(Owner.Center + Owner.velocity + RedeHelper.PolarVector(-80, randRot), DustType<DustSpark>(), RedeHelper.PolarVector(-4, randRot + MathHelper.PiOver2 * Owner.direction), 0, new Color(255, 159, 124) * 0.8f, 1.6f);
                }
            }
            if ((int)Timer == 30)
            {
                Owner.velocity *= 0.1f;
                if (Projectile.OwnedLocally)
                    Owner.SyncControls();
                Owner.fullRotation = 0f;
                Projectile.Kill();
            }
            Timer++;

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;

            Projectile.Center = Owner.Center;
            Projectile.spriteDirection = Owner.direction;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - MathHelper.PiOver2);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 1f, Volume = 2f }, Projectile.position);
            SoundEngine.PlaySound(SoundID.Item22, Projectile.position);

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + RedeHelper.Spread(5);
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.LightCyan, Color.Red);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 120, 1f, c);
            for (int i = 0; i < 3; i++)
            {
                float dir = 1;
                float randomRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                float randomVel = Main.rand.NextFloat(2f, 4f) * dir * 15;
                RedeParticleManager.CreateSharpParticle(drawPos - direction.RotatedBy(randomRotation) * 60 * dir, direction.RotatedBy(randomRotation) * randomVel, 1f, c.WithAlpha(0), 14, 0.91f, 20);
            }
        }
        public Vector2[] oldPos = new Vector2[10];
        public float[] oldRot = new float[10];
        public override bool PreDraw(ref Color lightColor)
        {
            DrawDagger(lightColor);

            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() / 2f;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Color c = BaseUtility.MultiLerpColor(0.5f, Color.LightCyan, Color.Red);
            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 v = oldPos[k];
                float rot = oldRot[k];
                Color col = Projectile.GetAlpha(c) * (1 - k / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, v - Main.screenPosition, rect, col, rot, origin, Projectile.scale, spriteEffects, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.LightCyan), Projectile.rotation - 0.87f, origin, Projectile.scale, spriteEffects, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
            return false;
        }
        private void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/PostML/Ritualist/HyperCleaver").Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset - Main.screenPosition;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 50;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Color alphaColor = Timer > 2 ? lightColor : Color.Transparent;

            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }
    }
}
