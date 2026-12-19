using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using System.IO;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Redemption.Dusts;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class HikariteDagger : ModItem
    {
        public bool alt;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 50;
            Item.height = 50;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 15);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 16;
            Item.useTime = 16;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 390;
            Item.crit = 12;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 250;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<HikariteDagger_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<HolyFireDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1);
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1);
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.2f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(10)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
    }
    public class HikariteDagger_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SlashType => ref Projectile.ai[0];
        public ref float AttackState => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;

        private int origDamage;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/HikariteDagger";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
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

            Projectile.penetrate = 7;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 7;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            trailVector = new Vector2[trailLength];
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
                origDamage = Projectile.damage;
            }

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            switch (AttackState)
            {
                case 0:
                    if (progress == 0)
                    {
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        swingProgress = 0;
                        float initialRotation = 0.5f;
                        float angle = (swingProgress + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(150 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;
                    }
                    if (progress >= 1f)
                    {
                        Timer = -1;
                        AttackState = 1;
                    }
                    break;
                case 1:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Owner.position);
                        SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, Owner.position);
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        if (SlashType is -1)
                        {
                            float initialRotation = 0.325f;
                            float angle = (swingProgress * -0.65f + initialRotation) * MathHelper.TwoPi;

                            Vector2 ellipse = new(400 * MathF.Cos(angle), 150 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation + 0.2f);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse;
                        }
                        else
                        {
                            float initialRotation = -0.325f;
                            float angle = (swingProgress * 0.65f + initialRotation) * MathHelper.TwoPi;

                            Vector2 ellipse = new(400 * MathF.Cos(angle), 150 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation - 0.2f);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse;
                        }
                        if (Timer != 0 && swingProgress < 0.98f)
                        {
                            DrawDust();
                        }
                    }
                    else
                    {
                        //if each projectile spawns new projectile, somehow the latter spawns 1 frame late. So both need to be spawned on the same projectile
                        if (SlashType is -1)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<HikariteDagger_Slash>(), origDamage, Projectile.knockBack, Owner.whoAmI, -1, 2);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<HikariteDagger_Slash>(), origDamage, Projectile.knockBack, Owner.whoAmI, 1, 2);
                        }
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 0.98f;
                    TrailSetUp();
                    break;
                case 2:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Owner.position);
                        SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, Owner.position);

                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                            Projectile.netUpdate = true;
                        }

                        Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        trailVector = new Vector2[trailLength];
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float initialRotation = SlashType == -1 ? 0.15f : 0.65f;
                        float angle = (swingProgress * 0.95f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(300 * MathF.Cos(angle), 300 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;
                        if (Timer != 0 && swingProgress < 0.98f)
                        {
                            DrawDust();
                        }
                    }
                    else
                    {
                        Projectile.Kill();
                    }

                    Projectile.friendly = swingProgress < 0.98f;
                    TrailSetUp();
                    break;
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
            if (SlashType is 1)
            {
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            }
            else
            {
                Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            }
            if (Timer++ > 1)
                Projectile.alpha = 0;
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
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            target.AddBuff(BuffType<HolyFireDebuff>(), 90);
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Keybrand, settings, Projectile.owner);

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 160, 2.5f, new(220, 150, 50, 255), 8);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawDagger(lightColor);
            return false;
        }
        private void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == SlashType ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (AttackState == 2)
                spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 50;

            float rotation = Projectile.spriteDirection * SlashType == -1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            if (AttackState == 2)
                rotation = Projectile.spriteDirection == -1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        private void DrawDust()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 unitVel = positionVector.SafeNormalize(default);

            Vector2 drawPos = playerCenter + Main.rand.NextFloat(0.4f) * positionVector + unitVel * 50;
            float rot = MathHelper.PiOver2 * Projectile.spriteDirection * (AttackState == 2 ? 1 : SlashType);
            Dust dust = Dust.NewDustPerfect(drawPos, DustType<DustSpark2>(), unitVel.RotatedBy(rot) * 2, 100, Color.LightGoldenrodYellow, 1);
            dust.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
            dust.noGravity = true;

            drawPos = playerCenter + Main.rand.NextFloat(0.4f, 0.85f) * positionVector + unitVel * 50;
            Dust dust2 = Dust.NewDustPerfect(drawPos, DustType<DustSpark2>(), unitVel.RotatedBy(rot) * 3, 100, Color.BlueViolet, 1);
            dust2.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
            dust2.noGravity = true;
        }
        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Ellipse trail2;
        private List<Vector2> trailCache2 = new();
        private Vector2[] trailVector;
        private int trailLength = 20;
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
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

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
                    trailCache2.Add(playerCenter + trailVector[i] * 0.65f);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new Color(233, 233, 255, 255);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 0.5f);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);

            trail2 = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new Color(120, 80, 50, 255);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 0.5f);
                return color * opacity;
            });
            trail2.SetPositions(trailCache2.ToArray(), playerCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/HikariteDaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(1);
            effect.Parameters["squishToEdgeFactor"].SetValue(0.5f);
            effect.Parameters["squishPowerInverse"].SetValue(2);
            effect.Parameters["tipColor"].SetValue(new Vector4(2, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.5f);
            effect.Parameters["interpolantEnd"].SetValue(1);
            effect.Parameters["intensity"].SetValue(5);
            trail2?.Render(effect);

            texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(1);
            effect.Parameters["squishToEdgeFactor"].SetValue(1);
            effect.Parameters["squishPowerInverse"].SetValue(3);
            effect.Parameters["tipColor"].SetValue(new Vector4(2, 1.5f, 2, 1));
            effect.Parameters["interpolantStart"].SetValue(0.5f);
            effect.Parameters["interpolantEnd"].SetValue(1);
            effect.Parameters["intensity"].SetValue(1);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }

}
