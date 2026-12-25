using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Rarities;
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

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class DaggerOfOathkeeper : ModItem
    {
        public bool channeled;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ElementID.ItemShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 40;
            Item.height = 40;
            Item.rare = RarityType<SoullessRarity>();
            Item.value = Item.sellPrice(0, 11);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 80;
            Item.crit = 4;
            Item.knockBack = 2;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.channel = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<DaggerOfOathkeeper_Proj>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 200;
            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().TechnicallySkewer = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => !player.HasBuff(BuffType<OathkeeperDaggerBuff>());
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2 && !player.HasBuff(BuffType<OathkeeperDaggerBuff>()))
            {
                player.itemAnimationMax = Item.useTime * 10;
                player.itemTime = Item.useTime * 10;
                player.itemAnimation = Item.useTime * 10;
                Projectile.NewProjectile(source, position, velocity, ProjectileType<DaggerOfOathkeeper_SelfStab>(), damage, knockback, player.whoAmI);
            }
            else
            {
                if (!channeled)
                {
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1);
                }
                else
                {
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<DaggerOfOathkeeper_Proj2>(), damage, knockback, player.whoAmI);
                    channeled = false;
                }
            }
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<ArtifactFragment3>())
                .AddIngredient(ItemType<VesselFragment>(), 4)
                .AddCondition(RedeConditions.RepairedByFallen)
                .DisableDecraft()
                .Register();
        }
    }
    public class DaggerOfOathkeeper_Proj : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;

        private int origDamage;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/DaggerOfOathkeeper";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.penetrate = 7;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.tileCollide = false;

            Projectile.extraUpdates = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            trailVector = new Vector2[trailLength];
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            writer.Write(startRotation);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            startRotation = reader.ReadSingle();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
                origDamage = Projectile.damage;
            }
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);

            switch (SwingType)
            {
                case -1:
                    if (progress == 0)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, Projectile.position);

                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float angle = (0.6f * swingProgress + 0.7f) * MathHelper.TwoPi * -SwingType;

                        Vector2 realPos = new(350 * MathF.Cos(angle), 80 * MathF.Sin(angle));
                        realPos = realPos.RotatedBy(startRotation - 0.15f * SwingType);
                        realPos.X *= Projectile.spriteDirection;
                        positionVector = realPos;

                        if (swingProgress < 0.98f)
                        {
                            Vector2 velocity = positionVector;
                            Vector2 drawPos = Projectile.Center + positionVector * -0.1f;

                            Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.SnowSpray, velocity * 0.01f, 0, Color.White, 1);
                            dust1.noGravity = true;
                        }
                    }
                    if (progress > 1)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<DaggerOfOathkeeper_Proj>(), origDamage, Projectile.knockBack, Owner.whoAmI, 1);
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 1;
                    TrailSetUp();
                    break;
                case 1:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, Projectile.position);
                        trailVector = new Vector2[trailLength];

                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                            Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);

                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                            Owner.SyncControls();
                            Projectile.netUpdate = true;
                        }
                    }
                    if (progress < 1f)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float angle = (0.6f * swingProgress + 0.7f) * MathHelper.TwoPi * -SwingType;

                        Vector2 realPos = new(350 * MathF.Cos(angle), 80 * MathF.Sin(angle));
                        realPos = realPos.RotatedBy(startRotation - 0.15f * SwingType);
                        realPos.X *= Projectile.spriteDirection;
                        positionVector = realPos;

                        if (swingProgress < 0.98f)
                        {
                            Vector2 velocity = positionVector;
                            Vector2 drawPos = Projectile.Center + positionVector * -0.1f;

                            Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.SnowSpray, velocity * 0.01f, 0, Color.White, 1);
                            dust1.noGravity = true;
                        }
                    }
                    if (progress > 1)
                    {
                        if (Owner.channel && Owner.HeldItem.ModItem is DaggerOfOathkeeper weapon)
                        {
                            weapon.channeled = true;
                        }
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 1;
                    TrailSetUp();
                    break;
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(0));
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
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);

            float rotation = Owner.direction == 1 ? MathHelper.ToRadians(25) : MathHelper.ToRadians(-25);
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Color c = Color.GhostWhite with { A = 0 };
            for (int i = 0; i < 6; i++)
            {
                float dir = i >= 3 ? 1 : -1;
                float randRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                float randVelocity = Main.rand.Next(20, 40) * dir * 1.5f;
                Vector2 p = drawPos - direction.RotatedBy(-rotation + randRotation) * 60 * dir;
                int duration = Main.rand.Next(12, 16);
                RedeParticleManager.CreateSharpParticle(p, direction.RotatedBy(-rotation + randRotation) * randVelocity, 1f, c, duration, 0.88f, 10);
            }
            RedeParticleManager.CreateDevilsPactParticle(drawPos + Main.rand.NextVector2Square(-5, 5), Vector2.Zero, 2f, Color.Black, DustType<VoidFlame>());


            Vector2 randVel = direction.RotatedBy(rotation + Main.rand.NextFloat(-0.2f, 0.2f));
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 160, 1.5f, Color.Black, 8, 255);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 160, 2f, Color.GhostWhite, 8);
            int num = 3;
            for (int i = 0; i < num; i++)
            {
                RedeParticleManager.CreateDevilsPactParticle(drawPos + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5)), Vector2.Zero, 1.2f, Color.White.WithAlpha(0), 306);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawDagger(lightColor);
            return false;
        }
        private void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset - Main.screenPosition;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 50;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Color alphaColor = progress >= 0 ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }

        #region draw trail
        private Ellipse trail;
        private Ellipse trail2;
        private List<Vector2> trailCache = new();
        private List<Vector2> trailCache2 = new();
        private Vector2[] trailVector;
        private int trailLength = 60;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                if (trailCache.Count > 3)
                    ManageTrail();
            }
        }
        public void ManageCache()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);

            for (int i = trailVector.Length - 1; i > 0; i--)
            {
                trailVector[i] = trailVector[i - 1];
            }
            trailVector[0] = positionVector;

            trailCache = new List<Vector2>();
            trailCache2 = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(playerCenter + trailVector[i]);
                    trailCache2.Add(playerCenter + trailVector[i] * 0.8f);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);

            trail = new Ellipse(RedeGraphics.Instance.Primitives, factor => 1,
            factor =>
            {
                Color color = new(255, 255, 255, 255);
                float opacity = progress <= 0.1f ? 0 : MathHelper.Clamp(1 - 1 * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);

            trail2 = new Ellipse(RedeGraphics.Instance.Primitives, factor => 1,
            factor =>
            {
                Color color = new(0, 0, 0, 255);
                float opacity = progress <= 0.1f ? 0 : MathHelper.Clamp(1 - 1 * progress, 0, 1);
                return color * opacity;
            });
            trail2.SetPositions(trailCache2.ToArray(), playerCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/DaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["horizontalFlip"]?.SetValue(false);
            effect.Parameters["squishToEdge"]?.SetValue(1.5f);
            effect.Parameters["tipColor"]?.SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"]?.SetValue(0.8f);
            effect.Parameters["interpolantEnd"]?.SetValue(1f);
            effect.Parameters["intensity"]?.SetValue(1);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class DaggerOfOathkeeper_Proj2 : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[1];

        public Vector2 playerCenter;

        public Vector2 positionVector;

        public Vector2 startVector;

        public float startRotation;

        public float progress;

        public float maxLength = 60;

        public float maxRange = 350;

        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/DaggerOfOathkeeper";
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().IsSpear = true;
            Projectile.Redemption().SpiritScaleMult = 0.25f;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.alpha = 255;

            Projectile.penetrate = 4;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.usesLocalNPCImmunity = true;

            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            Utils.WriteVector2(writer, startVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            startVector = reader.ReadVector2();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
            }
            
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + positionVector;

            Projectile.localNPCHitCooldown = (maxTime * Projectile.MaxUpdates / 2);
            progress = Timer / (maxTime * Projectile.MaxUpdates / 2);

                if (Timer == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                    if (Projectile.OwnedLocally)
                    {
                        startVector = playerCenter.DirectionTo(Main.MouseWorld);
                        Owner.direction = Main.MouseWorld.X > Owner.Center.X ? 1 : -1;
                        Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);

                        Projectile.netUpdate = true;
                        Owner.SyncControls();
                    }
                }

                if ((int)Timer == 1 && Projectile.OwnedLocally)
                {
                    Vector2 pos = playerCenter + startVector.RotatedBy(startRotation);
                    Vector2 vel = startVector.SafeNormalize(Vector2.One) * (MathF.Abs(Owner.velocity.X) + 60);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<ShadeStab_Proj>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                }
                if (progress < 1)
                {
                    float x = EaseFunction.EaseQuadOut.Ease(progress);
                    float modifiedProgress = BaseUtility.MultiLerp(x, 1, 1, 0);
                    float Length = MathF.Max(30, maxLength * modifiedProgress);
                    positionVector = startVector.RotatedBy(startRotation) * Length;
                    Projectile.scale = MathHelper.Lerp(1, 1.5f, modifiedProgress);

                    float trailProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                    float trailLength = MathF.Max(15, maxLength * trailProgress);
                    trailPositionVector = startVector.RotatedBy(startRotation) * trailLength;

                    Projectile.friendly = x < 0.98f;
                }
                else
                {
                    if (Owner.channel)
                    {
                        Projectile.penetrate = 4;
                        Projectile.damage = Projectile.originalDamage;

                        Timer = -1;
                        Projectile.netUpdate = true;
                    }
                    else
                        Projectile.Kill();
                }
            Owner.itemRotation -= MathHelper.ToRadians(-15f * Owner.direction);

            TrailSetUp();

            if (Timer++ > 1)
                Projectile.alpha = 0;

            Projectile.rotation = positionVector.ToRotation();
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0f);
            Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DaggerDraw(ref lightColor);
            if (Timer > 2)
            {
                DrawTrail();
            }
            return false;
        }
        public void DaggerDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Item[ItemType<DaggerOfOathkeeper>()].Value;
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center;
            Color c = Projectile.GetAlpha(lightColor) * EaseFunction.EaseCubicOut.Ease(1 - progress);
            float rotation = Projectile.spriteDirection == -1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, null, c, rotation, origin, Projectile.scale, effects, 0);
        }
        #region draw trail
        public Vector2 trailPositionVector;

        public Vector2 trailAnchorPoint;

        private List<Vector2> trailCache = new();

        private DanTrail trail;

        private int NumPoints = 30;

        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                if (trailCache.Count > 3)
                    ManageTrail();
            }
        }
        public void ManageCache()
        {
            trailAnchorPoint = playerCenter + trailPositionVector;

            Vector2 dir = startVector.SafeNormalize(default).RotatedBy(startRotation);
            float width = maxRange - maxLength;

            trailCache = new List<Vector2>();

            for (int i = 0; i < NumPoints; i++)
            {
                trailCache.Add(trailAnchorPoint);
            }
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = EaseFunction.Linear.Ease(internalDiv);
                float widthFunction = 0 * MathF.Cos(modifiedProgress * MathHelper.Pi);
                Vector2 offset = dir.RotatedBy(-0.87f * Projectile.spriteDirection) * widthFunction;
                Vector2 result = dir * width * internalDiv + offset;

                trailCache.Add(trailAnchorPoint + result);
            }
            while (trailCache.Count > NumPoints)
            {
                trailCache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float widthFunction = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(mult), 18, 1);
                return widthFunction;
            },
            factor =>
            {
                Color baseColor = new(255, 255, 255, 255);
                Color endColor = new(2, 2, 2, 255);

                float cp = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                Color lerpColor = BaseUtility.MultiLerpColor(cp, baseColor * 2, baseColor, endColor);

                float opacity = 1;
                float fadeOut = 0.1f;
                if (factor.X <= fadeOut)
                    opacity = factor.X / fadeOut;

                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(trailCache.ToArray(), Projectile.Center);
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
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/waterNoise").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Owner.direction);

            Vector2 p = new(1, MathHelper.Clamp(-0f + progress, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(2);
            effect.Parameters["outlineWidth"]?.SetValue(1);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(0.5f, 0.5f));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["flip"]?.SetValue(-Owner.direction);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class ShadeStab_Proj : ModProjectile
    {
        private float squish;
        public override string Texture => "Redemption/Projectiles/Ritualist/ShadeStab_Proj";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;

            Projectile.width = 30;
            Projectile.height = 30;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;

            Projectile.penetrate = 6;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            squish += 0.03f;
            Projectile.velocity *= 0.85f;
            Projectile.alpha += 10;
            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffType<BlackenedHeartDebuff>(), 60);
        public override bool? CanCutTiles() => false;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return projHitbox.Intersects(targetHitbox);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            SpriteEffects effects2 = Projectile.ai[0] == 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Vector2 scale = new(Projectile.scale + squish, Projectile.scale - squish);
            Vector2 v = RedeHelper.PolarVector(20, (Projectile.Center - player.Center).ToRotation());

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY) - new Vector2(20, 0) - v;
                Color color = Color.White * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, scale, effects | effects2, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - v - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, scale, effects | effects2, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - v - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * 0.5f, Projectile.rotation, drawOrigin, scale + new Vector2(0.2f, 0.2f), effects | effects2, 0);
            return false;
        }
    }
    public class DaggerOfOathkeeper_SelfStab : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/DaggerOfOathkeeper";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Dagger of the Oathkeeper");
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public float newX = 40;
        public override void AI()
        {
            Player projOwner = Main.player[Projectile.owner];

            Projectile.localAI[0]++;
            if (Projectile.localAI[0] >= 40 && newX != 0 && Projectile.localAI[0] < 80)
                newX += -4f;
            if (newX == 0 || Projectile.localAI[0] >= 60)
            {
                newX = 0;
                Projectile.Kill();
            }
            Projectile.rotation = MathHelper.ToRadians(225) * projOwner.direction;
            Projectile.direction = projOwner.direction;
            Projectile.spriteDirection = projOwner.direction;
            projOwner.heldProj = Projectile.whoAmI;
            projOwner.itemTime = projOwner.itemAnimation;
            Projectile.position.X = projOwner.Center.X - (Projectile.width / 2) + (newX * projOwner.direction);
            Projectile.position.Y = projOwner.Center.Y - (Projectile.height / 2);
        }
        public override void OnKill(int timeLeft)
        {
            Player projOwner = Main.player[Projectile.owner];
            for (int i = 0; i < 10; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, 0f, 0f, 100, default, 2f);
                Main.dust[dustIndex].velocity.X *= -6f * projOwner.direction;
            }
            SoundEngine.PlaySound(SoundID.NPCDeath19, Projectile.position);
            projOwner.AddBuff(BuffType<OathkeeperDaggerBuff>(), 3600);
        }
    }
}
