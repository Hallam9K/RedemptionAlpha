using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class Mistilteinn : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 36;
            Item.height = 36;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4, 50);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 80;
            Item.damage = 48;
            Item.crit = 8;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<Mistilteinn_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public bool alt;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!alt)
            {
                alt = true;
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1);
            }
            else
            {
                alt = false;
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1);
            }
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
                .AddIngredient(ItemID.HallowedBar, 16)
                .AddTile(TileID.MythrilAnvil)
                .DisableDecraft()
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 3)
                .AddIngredient<SacredDagger>()
                .AddTile(TileID.MythrilAnvil)
                .DisableDecraft()
                .Register();
        }
    }
    public class Mistilteinn_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/Mistilteinn";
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

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 4;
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
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = .1f, MaxInstances = 0 }, Projectile.position);

                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float initialRotation = 0.4f;
                        float angle = (swingProgress * -0.7f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(180 * MathF.Cos(angle), 180 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;

                        if (swingProgress < 0.99f)
                        {
                            Vector2 velocity = positionVector.SafeNormalize(default);
                            Dust dust1 = Dust.NewDustPerfect(Projectile.Center + positionVector * -0.3f, DustID.TreasureSparkle, velocity * 2, 100, Color.White, 1.5f);
                            dust1.noGravity = true;

                            Dust dust2 = Dust.NewDustPerfect(Projectile.Center + positionVector * -0.05f, DustID.VenomStaff, velocity * 2, 100, Color.White, 1);
                            dust2.noGravity = true;
                        }
                    }
                    if (progress >= 1)
                    {
                        Projectile.Kill();
                    }
                    Projectile.friendly = progress * 1.9f < 1;
                    TrailSetUp();
                    break;
                case 1:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = .1f, MaxInstances = 0 }, Projectile.position);

                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float initialRotation = 0.6f;
                        float angle = (swingProgress * 0.75f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(270 * MathF.Cos(angle), 60 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;

                        if (swingProgress < 0.99f)
                        {
                            Vector2 velocity = positionVector.SafeNormalize(default);
                            Dust dust1 = Dust.NewDustPerfect(Projectile.Center + positionVector * -0.3f, DustID.TreasureSparkle, velocity * 2, 100, Color.White, 1.5f);
                            dust1.noGravity = true;

                            Dust dust2 = Dust.NewDustPerfect(Projectile.Center + positionVector * -0.05f, DustID.VenomStaff, velocity * 2, 100, Color.White, 1);
                            dust2.noGravity = true;
                        }
                    }
                    if (progress >= 1)
                    {
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 0.99f;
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
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            if (Owner.whoAmI == Main.myPlayer && Owner.GetModPlayer<RitualistPlayer>().daggerEffect > 0)
            {
                for (int i = 0; i < 6; i++)
                {
                    Vector2 spawnOffset = Vector2.UnitY.RotatedBy(i * 6.28 / 6f) * -120;
                    Vector2 spawnDirection = Vector2.UnitY.RotatedBy(i * 6.28 / 6f) * 15f;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center + spawnOffset, spawnDirection, ProjectileType<SacredDagger_Proj>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                }
                Owner.GetModPlayer<RitualistPlayer>().daggerEffect--;
            }

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f) + Main.rand.NextVector2Square(-10, 0);
            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f).RotatedByRandom(0.2f);

            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 60, 1f, Color.LightGoldenrodYellow, 12);
            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 60, 1f, Color.PaleVioletRed, 12);
            for (int i = 0; i < 4; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                float randomVel = Main.rand.NextFloat(2f, 3f) * 20;
                Vector2 direction = target.DirectionFrom(Owner.Center);
                Vector2 drawPos2 = drawPos - direction * 30;
                RedeParticleManager.CreateSpeedParticle(drawPos2, direction.RotatedBy(randomRotation) * randomVel, 0.4f, Color.LightGoldenrodYellow.WithAlpha(0));
                RedeParticleManager.CreateSpeedParticle(drawPos2, direction.RotatedBy(randomRotation) * randomVel, 0.4f, Color.PaleVioletRed.WithAlpha(0));
            }
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = drawPos;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TrueExcalibur, settings, Projectile.owner);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawDagger(lightColor);
            return false;
        }
        private void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == SwingType ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height - texture.Width / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset;
            Vector2 handleOffset = positionVector.SafeNormalize(default).RotatedBy(MathHelper.PiOver2 * Owner.direction) * 2;
            Vector2 drawPos = drawAnchor + dirOffset + handleOffset + positionVector.SafeNormalize(default) * 45;

            float rotation = Projectile.spriteDirection  *SwingType == -1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Color alphaColor = Timer >= 2f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, rect, alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }

        #region draw trail
        private Ellipse trail;
        private Ellipse trail2;
        private List<Vector2> trailCache = new();
        private List<Vector2> trailCache2 = new();
        private Vector2[] trailVector;
        private int trailLength = 16;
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
                    trailCache.Add(playerCenter + trailVector[i] * 0.8f);
                    trailCache2.Add(playerCenter + trailVector[i]);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);

            trail = new Ellipse(RedeGraphics.Instance.Primitives, factor => 1,
            factor =>
            {
                Color color = new(220, 220, 80, 255);
                float opacity = MathHelper.Clamp(2 - 2 * progress, 0, 1) * 0.75f;
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);

            trail2 = new Ellipse(RedeGraphics.Instance.Primitives, factor => 1,
            factor =>
            {
                Color color =  new(150, 40, 50, 150);
                float opacity = MathHelper.Clamp(2 - 2 * progress, 0, 1) * 0.15f;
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
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["minimumDistanceFromCenter"].SetValue(0.25f);
            effect.Parameters["squishPowerInverse"].SetValue(0.75f);

            effect.Parameters["squishToEdgeFactor"].SetValue(1.5f);
            effect.Parameters["interpolantStart"].SetValue(0.95f);
            effect.Parameters["interpolantEnd"].SetValue(0.95f);
            effect.Parameters["intensity"].SetValue(10);
            trail2?.Render(effect);

            effect.Parameters["squishToEdgeFactor"].SetValue(1.5f);
            effect.Parameters["interpolantStart"].SetValue(0.7f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(2);
            trail2?.Render(effect);

            effect.Parameters["squishToEdgeFactor"].SetValue(2);
            effect.Parameters["intensity"].SetValue(2);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}