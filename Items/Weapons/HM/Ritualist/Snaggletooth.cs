using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class Snaggletooth : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 50;
            Item.height = 50;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(0, 15);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 70;
            Item.crit = 12;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<Snaggletooth_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 75;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
    }
    public class Snaggletooth_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[1];

        private float progress;

        private float startRotation;

        private int directionLock;

        private Vector2 positionVectorDraw;

        private Vector2 spawnPoint;

        private Vector2 anchorPoint;

        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/Snaggletooth";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjWater[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().IsSpear = true;

            Projectile.tileCollide = false;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 2;

            InitializeTrail();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                directionLock = Owner.direction;
                spawnPoint = Owner.Center;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.direction = directionLock;

            float extraUpdate = Projectile.extraUpdates + 1;

            Projectile.spriteDirection = Owner.direction;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            if (Projectile.OwnedLocally)
            {
                switch (Projectile.ai[0])
                {
                    case 0: //windup
                        progress = Timer / (maxTime * extraUpdate / 2);
                        if (Timer++ == 0)
                        {
                            startRotation = MathHelper.ToRadians(70);
                        }
                        else if (progress <= 1)
                        {
                            float modifiedProgress = MathF.Pow(progress, 0.2f) * 0.6f * MathHelper.TwoPi;
                            float x = MathF.Cos(modifiedProgress * -1);
                            float y = MathF.Sin(modifiedProgress * -1);
                            Vector2 ellipse = new(x, y);
                            Vector2 result = ellipse.RotatedBy(startRotation);
                            result.X *= Owner.direction;
                            positionVectorDraw = result * 45;
                        }
                        else
                        {
                            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.2f }, Projectile.position);
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.5f, Pitch = -.1f, MaxInstances = 0 }, Projectile.position);

                            Projectile.ai[0] = 1;
                            startRotation = MathHelper.ToRadians(210);
                            Timer = 0;

                            directionLock = Owner.Center.X - Main.MouseWorld.X < 0 ? 1 : -1;
                            Owner.ChangeDir(directionLock);
                        }
                        if (Timer == 4)
                        {
                            Projectile.alpha = 0;
                        }
                        break;
                    case 1: //slash down
                        TrailSetUp();
                        progress = Timer / (maxTime * extraUpdate);
                        if (Timer++ == 0)
                        {
                            Vector2 dir = playerCenter.DirectionTo(Main.MouseWorld);
                            spawnPoint = playerCenter + dir.RotatedBy(MathHelper.PiOver2 * -Owner.direction) * 50;
                            Projectile.velocity = spawnPoint.DirectionTo(Main.MouseWorld);
                            DrawParticle(spawnPoint + Projectile.velocity * -150);
                        }

                        if (progress <= 1)
                        {
                            float projectileProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                            anchorPoint = spawnPoint + Projectile.velocity * 150 * (projectileProgress - 1);
                            Projectile.Center = anchorPoint + Projectile.velocity * 330 * projectileProgress;

                            float modifiedProgress = MathF.Min(1, progress * 3f);
                            float angle = projectileProgress * 0.6f * MathHelper.TwoPi;
                            float x = MathF.Cos(angle);
                            float y = MathF.Sin(angle);
                            Vector2 ellipse = new(x, y);
                            Vector2 result = ellipse.RotatedBy(startRotation);
                            result.X *= Owner.direction;
                            positionVectorDraw = result * 45;

                        }
                        if (progress >= 0.05f && progress <= 0.98f)
                        {
                            Projectile.friendly = true;
                        }
                        else
                        {
                            Projectile.friendly = false;
                        }
                        if (progress >= 1.25f)
                        {
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Projectile.rotation = positionVectorDraw.ToRotation();
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVectorDraw.ToRotation() + MathHelper.ToRadians(90) * -1);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 2; i++)
            {
                float randRot = startRotation + Main.rand.NextFloat(MathHelper.ToRadians(120) * i, MathHelper.ToRadians(120) * (i + 1));
                Vector2 randVel = randRot.ToRotationVector2() * 1;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center + randVel, -randVel, ProjectileType<Snaggletooth_Clone>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, i, target.whoAmI);
            }
            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.5f) + Main.rand.NextVector2Square(0, 10);
            Vector2 direction = Projectile.velocity.SafeNormalize(default);

            RedeParticleManager.CreateSlashParticle(drawPos - Vector2.UnitX * 4, direction.RotatedBy(-0.025f) * 120, 1.5f, Color.SeaGreen);
            RedeParticleManager.CreateSlashParticle(drawPos + Vector2.UnitX * 4, direction.RotatedBy(0.025f) * 120, 1.5f, Color.SeaGreen);

            for (int i = 0; i < 6; i++)
            {
                float reversal = i >= 2 ? -1 : 1;
                float randomRotation = Main.rand.NextFloat(-0.025f, 0.025f);
                float randomVel = Main.rand.NextFloat(3f, 5f) * 20 * reversal * Owner.direction;
                RedeParticleManager.CreateSpeedParticle(drawPos, direction.RotatedBy(randomRotation) * randomVel, 1.1f, Color.SeaGreen.WithAlpha(0), 0.87f, 16, 12, 40);
            }
            float num = 12;
            for (int i = 0; i < num; i++)
            {
                Vector2 dustPos = drawPos + direction * 12 * (i - num / 2);
                Dust dust = Dust.NewDustPerfect(dustPos, DustID.Clentaminator_Green, direction * 0, 0, Scale: Main.rand.NextFloat(0.5f, 1f));
                dust.noGravity = true;
            }
            if (Owner.whoAmI == Main.myPlayer && Owner.GetModPlayer<RitualistPlayer>().daggerEffect > 0)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, Owner.Center.DirectionTo(Main.MouseWorld), ProjectileType<Snaggletooth_Jaw>(), Projectile.damage * 4, Projectile.knockBack, Main.myPlayer, -1);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, Owner.Center.DirectionTo(Main.MouseWorld), ProjectileType<Snaggletooth_Jaw>(), Projectile.damage * 4, Projectile.knockBack, Main.myPlayer, 1);
                Owner.GetModPlayer<RitualistPlayer>().daggerEffect--;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 basicOffset = centerToHand.RotatedBy(positionVectorDraw.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 dir = positionVectorDraw.SafeNormalize(default);
            Vector2 extraOffset = dir * 25 + dir.RotatedBy(1.57f * Projectile.spriteDirection) * 20;
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 drawPos = drawAnchor + basicOffset + extraOffset - Main.screenPosition;

            float projRotation = Projectile.rotation;
            float rotation = Projectile.spriteDirection == 1 ? projRotation + 3 * MathHelper.PiOver4 : projRotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(Color.White), rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void DrawParticle(Vector2 spawnPos)
        {
            Vector2 direction = Projectile.velocity.SafeNormalize(default);
            for (int i = -1; i < 2; i += 2)
            {
                for (int j = 0; j < 3; j++)
                {
                    float randomRotation = Main.rand.NextFloat(0, 0.5f) * i;
                    float randomVel = Main.rand.NextFloat(1f, 3f) * 30;
                    int time = Main.rand.Next(12, 15);
                    RedeParticleManager.CreateSpeedParticle(spawnPos + direction.RotatedBy(randomRotation) * 50, direction.RotatedBy(randomRotation) * randomVel, 1.225f, Color.LightGreen.WithAlpha(0), 0.88f, time, 10, 45);
                }
            }
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 40;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 dir = Projectile.velocity.SafeNormalize(default);

            if (Projectile.ai[0] == 1)
            {
                cache = new List<Vector2>();

                for (int i = 0; i < NumPoints; i++)
                {
                    cache.Add(anchorPoint);
                }
                for (float i = 0; i < NumPoints; i++)
                {
                    float internalDiv = i / (NumPoints - 1);
                    float modifiedProgress = EaseFunction.EaseCubicOut.Ease(internalDiv);
                    float widthFunction = 100 * modifiedProgress * (1 - modifiedProgress);
                    Vector2 offset = dir.RotatedBy(-0.87f * Projectile.spriteDirection) * widthFunction;
                    Vector2 result = dir * 350 * internalDiv + offset;

                    cache.Add(anchorPoint + result);
                }
                while (cache.Count > NumPoints)
                {
                    cache.RemoveAt(0);
                }
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float widthFunction = BaseUtility.MultiLerp(mult, 25, 0);
                float thickness = 1;
                return widthFunction * thickness;
            },
            factor =>
            {
                Color baseColor = new(10, 225, 120, 255);
                Color endColor = new(155, 255, 255, 255);

                float cp = 1 - factor.X;
                float lp = MathF.Min(2, progress * 2);
                Color lerpColor = BaseUtility.MultiLerpColor(lp + cp - 1, baseColor, endColor, baseColor);

                float opacity = 1;
                if (factor.X <= 0.1f)
                    opacity = factor.X * 10;

                return lerpColor * opacity;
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

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Owner.direction);

            Vector2 p = new(1, MathHelper.Clamp(-0 + progress * 1f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(3);
            effect.Parameters["outlineWidth"]?.SetValue(2);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);
           
            Vector2 p2 = new(1, MathHelper.Clamp(-0.25f + progress * 1.25f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p2);
            effect.Parameters["flip"]?.SetValue(-Owner.direction);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class Snaggletooth_Clone : ModProjectile
    {
        private Vector2 origVel;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjWater[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                origVel = Projectile.velocity;
                Projectile.velocity *= 0;
            }
            NPC host = Main.npc[(int)Projectile.ai[1]];
            if (!host.active)
                Projectile.Kill();

            Projectile.Center = host.Center;
            if (Projectile.ai[0] <= -1)
            {
                Projectile.velocity = origVel;
                Projectile.friendly = true;
            }
            if (Projectile.ai[0] < -1.5f)
                Projectile.Kill();

            Projectile.ai[0] -= 0.25f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            Projectile.friendly = false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}