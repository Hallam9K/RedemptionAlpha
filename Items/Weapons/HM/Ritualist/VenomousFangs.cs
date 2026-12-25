using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PreHM;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class VenomousFangs : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 52;
            Item.height = 44;
            Item.value = Item.sellPrice(0, 3, 60);
            Item.rare = ItemRarityID.LightRed;

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 22;
            Item.useTime = 22;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 70;
            Item.damage = 52;
            Item.crit = 12;
            Item.knockBack = 4;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<VenomousFangs_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool WeaponPrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<VenomousFangs_SelfStab>(), damage, knockback, player.whoAmI);
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1);
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1);
            }
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpiderFang, 8)
                .AddIngredient<LostSoul>(2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class VenomousFangs_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingDir => ref Projectile.ai[0];
        private ref float SwingType => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private float progress;

        private float startRotation;

        private float swingProgress;

        private Vector2 positionVector;

        private Vector2 hitboxPositionVector;

        private float offset = 130;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/VenomousFangs";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.MaxUpdates = 3;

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
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + Projectile.velocity.SafeNormalize(default) * -offset;

            if (Main.myPlayer == Projectile.owner)
            {
                switch (SwingType)
                {
                    case 0:
                        progress = Timer * 2 / (maxTime * Projectile.MaxUpdates);
                        if (Timer == 0)
                        {
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        else if (progress <= 1)
                        {
                            swingProgress = MathF.Pow(progress, 0.2f) * 0.35f;
                            float angle = -1 * swingProgress * MathHelper.TwoPi;
                            Vector2 ellipse = new(50 * MathF.Cos(angle * SwingDir), 50 * MathF.Sin(angle * SwingDir));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Projectile.spriteDirection;
                            positionVector = ellipse;
                        }
                        else
                        {
                            SoundEngine.PlaySound(SoundID.Item1, Projectile.position);

                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                            Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);
                            SwingType = 1;
                            Timer = -1;
                        }
                        break;
                    case 1:
                        progress = Timer / (Owner.HeldItem.useTime * Projectile.MaxUpdates);
                        if (Timer == 0)
                        {
                            Projectile.friendly = true;
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (progress <= 1)
                        {
                            swingProgress = MathF.Min(progress * 2, 1);
                            float angle = (-0.35f + swingProgress * 0.35f) * MathHelper.TwoPi;
                            Vector2 ellipse = new(220 * MathF.Cos(angle * SwingDir) + offset, 50 * MathF.Sin(angle * SwingDir));

                            float extraRotation = (1 - EaseFunction.EaseQuarticOut.Ease(swingProgress)) * -0.75f * SwingDir;
                            ellipse = ellipse.RotatedBy(startRotation + extraRotation);
                            ellipse.X *= Projectile.spriteDirection;
                            positionVector = ellipse;

                            Vector2 ellipse2 = new(220 + offset, 0);
                            ellipse2 = ellipse2.RotatedBy(startRotation + extraRotation);
                            ellipse2.X *= Projectile.spriteDirection;
                            hitboxPositionVector = ellipse2;
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        TrailSetUp();
                        Projectile.friendly = Timer != 0 && swingProgress < 1;
                        break;
                }
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + hitboxPositionVector;
            if (SwingDir is 1)
            {
                Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            }
            else
            {
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            }
            Timer++;
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
                Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1f);
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 30 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(CustomSounds.Slash2.WithVolumeScale(.5f), Projectile.position);
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffID.Venom, 90);

            Vector2 drawPos = target.Center;
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2f, new(20, 10, 10, 255), DustID.Venom, 2);

            Color c = new(50, 10, 30);
            Vector2 randVel = direction.RotatedBy(1.57f + Main.rand.NextFloat(-0.2f + 0.2f * SwingDir, 0.2f + 0.2f * SwingDir));
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 60, 1f, c, 6, c.A);

            for (int i = 0; i < 4; i++)
            {
                float dir = i >= 2 ? 1 : -1;
                float randRotation = Main.rand.NextFloat(-0.3f, 0.3f) + MathHelper.PiOver2;
                float randVelocity = Main.rand.Next(24, 48) * dir;
                Vector2 p = drawPos - direction.RotatedBy(randRotation) * 30 * dir;
                int duration = Main.rand.Next(14, 18);
                RedeParticleManager.CreateSharpParticle(p, direction.RotatedBy(randRotation) * randVelocity, 1, c, duration, 0.81f, 30);
            }
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            damageReduction += 0.05f;
            modifiers.FinalDamage *= (1 - damageReduction);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection * SwingDir == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 handleOffset = positionVector.SafeNormalize(default).RotatedBy(MathHelper.PiOver2 * Owner.direction) * 6;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 40;

            float rotation = Projectile.spriteDirection * SwingDir == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            Color alphaColor = Timer >= 1f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private List<Vector2> cache2 = new();
        private DanTrail trail2;
        private List<Vector2> cache3 = new();
        private DanTrail trail3;
        private int NumPoints = 40;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                ManageTrail();
            }
        }
        public void ManageCache()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true) + Projectile.velocity.SafeNormalize(default) * -offset;

            float xLength = 220;
            float yLength = 50;
            float rotationRatio = 0.325f;
            float startOffset = -0.3f;

            cache = new List<Vector2>();
            cache2 = new List<Vector2>();
            cache3 = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float angleRatio = startOffset + internalDiv * rotationRatio;
                float x = xLength * MathF.Cos(angleRatio * MathHelper.TwoPi * SwingDir);
                float y = yLength * MathF.Sin(angleRatio * MathHelper.TwoPi * SwingDir);
                Vector2 ellipse = new(x + offset, y);

                float extraRotation = (1 - EaseFunction.EaseQuarticOut.Ease(MathF.Min(progress * 2, 1))) * -0.75f * SwingDir;
                ellipse = ellipse.RotatedBy(startRotation + extraRotation);
                ellipse.X *= Projectile.spriteDirection;

                cache.Add(playerCenter + ellipse);
                cache2.Add(playerCenter + ellipse * 0.85f);
                cache3.Add(playerCenter + ellipse * 0.7f);
            }
        }

        public void InitializeTrail()
        {
            Color color1 = new(20, 5, 20);
            Color color2 = new(50, 10, 10, 0);
            float thickness = 40;

            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = EaseFunction.EaseQuadOut.Ease(factor);
                float widthFunction = 6 * mult * (1 - mult);
                return widthFunction * thickness;
            },
            factor =>
            {
                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);
                return lerpColor;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = EaseFunction.EaseQuadOut.Ease(factor);
                float widthFunction = 6 * mult * (1 - mult);
                return widthFunction * thickness;
            },
            factor =>
            {
                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);
                return lerpColor;
            });
            trail3 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = EaseFunction.EaseQuadOut.Ease(factor);
                float widthFunction = 6 * mult * (1 - mult);
                return widthFunction * thickness;
            },
            factor =>
            {
                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, lerpProgress);
                return lerpColor;
            });
        }

        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);
            trail.SetPositions(cache.ToArray(), playerCenter);
            trail2.SetPositions(cache2.ToArray(), playerCenter);
            trail3.SetPositions(cache3.ToArray(), playerCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/TrailNoisyFadeInOut").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_2").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Projectile.spriteDirection * SwingDir);

            Vector2 p = new(MathHelper.Clamp(progress * 2f, 0, 1), MathHelper.Clamp(-0.25f + progress * 1.25f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(2);
            effect.Parameters["outlineWidth"]?.SetValue(0.5f);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail3?.Render(effect);
            trail2?.Render(effect);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class VenomousFangs_SelfStab : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private float progress;

        private float startRotation;

        private float swingProgress;

        private Vector2 positionVector;

        private bool stabbed;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/VenomousFangs";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;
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
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
            Projectile.spriteDirection = Owner.direction;
        }
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + positionVector;
            Projectile.spriteDirection = Owner.direction;
            progress = Timer / (maxTime * Projectile.MaxUpdates);

            if (Main.myPlayer == Projectile.owner)
            {
                switch (SwingType)
                {
                    case 0:
                        if (Timer == 0)
                        {
                            startRotation = MathHelper.ToRadians(0);
                        }
                        else if (progress <= 1)
                        {
                            swingProgress = MathF.Pow(progress, 0.2f) * 0.25f;
                            float angle = -1 * swingProgress * MathHelper.TwoPi;
                            Vector2 ellipse = new(50 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Projectile.spriteDirection;
                            positionVector = ellipse;
                        }
                        else
                        {
                            SwingType = 1;
                            Timer = -1;
                        }
                        break;
                    case 1:
                        if (Timer == 0)
                        {
                        }
                        if (progress <= 1)
                        {
                            swingProgress = MathF.Min(progress * 4, 1);
                            float angle = (-0.25f + swingProgress * 0.25f) * MathHelper.TwoPi;
                            Vector2 ellipse = new(50 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Projectile.spriteDirection;
                            positionVector = ellipse;
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        if (swingProgress >= 1 && !stabbed)
                        {
                            stabbed = true;
                            SelfStab();
                        }
                        break;
                }
            }
            Projectile.rotation = positionVector.ToRotation();
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Timer++;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 handleOffset = positionVector.SafeNormalize(default).RotatedBy(MathHelper.PiOver2 * Owner.direction) * 6;

            float length = SwingType == 0 ? 20 : 5 + 15 * (1 - swingProgress);
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * length;

            float dir = SwingType == 0 ? 4 * MathHelper.PiOver4 : 5 * MathHelper.PiOver4;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + dir : Projectile.rotation + MathHelper.Pi - dir;
            Color alphaColor = Timer >= 1f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale * 0.75f, spriteEffects, 0);
            return false;
        }
        public void SelfStab()
        {
            Vector2 direction = positionVector.SafeNormalize(default);
            Vector2 drawPos = Owner.RotatedRelativePoint(Owner.MountedCenter);
            for (int i = 0; i < 8; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(2f, 4f);
                Vector2 pos = drawPos - direction.RotatedBy(randomRotation) * 10;
                Vector2 vel = direction.RotatedBy(randomRotation) * randomVel * 24;
                RedeParticleManager.CreateSpeedParticle(pos, vel, 1, new(50, 10, 20, 255), 0.81f, 14);
            }
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(drawPos, DustID.Blood, Scale: 2f);
                d.velocity = direction.RotateRandom(1) * Main.rand.NextFloat(1, 6);
            }
            SoundEngine.PlaySound(SoundID.NPCDeath19, Projectile.position);

            int duration = (Owner.GetModPlayer<RitualistPlayer>().SpiritLevel + 1) * 120;
            Owner.AddBuff(BuffType<SpiritVenom>(), duration);
            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(1f);
            Owner.GetModPlayer<RitualistPlayer>().SpiritGaugeCD += .1f;
        }
    }
}
