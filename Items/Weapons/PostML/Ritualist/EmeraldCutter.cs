using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class EmeraldCutter : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<StrungGemstones>();
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 34;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 15);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 1400;
            Item.knockBack = 5;
            Item.noUseGraphic = true;
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().RitDaggerNoSpirit = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<EmeraldCutter_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.2f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
    }
    public class EmeraldCutter_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;

        private bool onHit;

        private NPC struck;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/EmeraldCutter";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDaggerNoSpirit = true;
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

            trailVector = new Vector2[trailLength];
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            writer.Write(onHit);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            onHit = reader.ReadBoolean();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
            }
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (onHit)
            {
                onHit = false;

                if (Owner.ownedProjectileCounts[ProjectileType<EmeraldCutter_Proj>()] <= 0)
                {
                    SoundEngine.PlaySound(CustomSounds.CrystalHit with { Volume = 2f, Pitch = 0f }, Projectile.position);

                    if (Projectile.OwnedLocally)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), struck.Center, new Vector2(Owner.direction * -2, -20), ProjectileType<EmeraldCutter_Proj>(), 0, 0, Main.myPlayer, Main.rand.Next(4));
                }
            }
            if (progress == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1, Owner.position);
                SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, Owner.position);
            }
            if (progress <= 1)
            {
                swingProgress = MathF.Min(progress * 1.5f, 1);
                float initialRotation = 0.325f;
                float angle = (swingProgress * -0.65f + initialRotation) * MathHelper.TwoPi;

                Vector2 ellipse = new(150 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Owner.direction;
                positionVector = ellipse;

                if (progress * 1.4f <= 1)
                {
                    Vector2 velocity = positionVector.SafeNormalize(default);
                    float opacity = 0.5f;
                    Dust.NewDustPerfect(Projectile.Center, DustID.Terra, velocity.RotatedBy(MathHelper.PiOver2 * -Projectile.spriteDirection), 100, Color.White * opacity, opacity);
                }
            }
            if (progress >= 1)
            {
                Projectile.Kill();
            }
            Projectile.friendly = swingProgress < 1;
            TrailSetUp();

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

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.1f) + Main.rand.NextVector2Square(0, 10);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2, Color.LightSeaGreen, 294);

            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);
            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 90, 1f, Color.LightSeaGreen, 8);

            for (int i = 0; i < 4; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(32f, 48f);
                Vector2 direction = orthoDir * (i > 1 ? 1 : -1);
                RedeParticleManager.CreateSpeedParticle(drawPos - direction * 20, direction.RotatedBy(randomRotation) * randomVel, 0.75f, Color.LightSeaGreen.WithAlpha(0), 0.91f, 14);
            }
            onHit = true;
            struck = target;

            Projectile.netUpdate = true;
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
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 36;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private int trailLength = 12;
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
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(playerCenter + trailVector[i]);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new(100, 200, 100, 255);
                float opacity = MathHelper.Clamp(1 - 1 * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);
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
            //CrystalTrail SlashTrail_5
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["squishToEdge"].SetValue(1.5f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.6f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(5);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }

    public class EmeraldCutter_Proj : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 28;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.timeLeft = 3600;
        }
        public override void AI()
        {
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }
            Projectile.velocity.Y += 1f;
            Projectile.rotation += Projectile.velocity.X / 40 * Projectile.direction;
            Projectile.timeLeft = 2;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile slash = Main.projectile[i];
                if (!slash.active || !(slash.type == ProjectileType<EmeraldCutter_Slash>()))
                    continue;

                if (CollisionCheck(slash, Projectile.Hitbox) && Projectile.velocity.Y > 0 && fakeTimer == 0)
                {
                    RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0, scale: .5f, noDust: true, rot: Main.rand.NextFloat(-MathHelper.PiOver4, MathHelper.PiOver4), tex: "Redemption/Textures/SwordClash");
                    MakeParticle();

                    Projectile.velocity = new Vector2(Main.rand.NextFloat(-1, 1), -20);
                    SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.3f, Pitch = -0.5f }, Projectile.position);
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.CrystalHit with { Volume = 2f, Pitch = 0f }, Projectile.position);

                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(7);
                    Owner.GetModPlayer<RitualistPlayer>().SpiritGaugeCD = Owner.GetModPlayer<RitualistPlayer>().SpiritGaugeCDMax;
                }
            }
        }
        public void MakeParticle()
        {
            Vector2 positionInWorld = Projectile.Center;
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TerraBlade, settings, Projectile.owner);
        }
        public float rotation;
        public bool CollisionCheck(Projectile slash, Rectangle targetHitbox)
        {
            float point = 0;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, slash.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, slash.Center, 1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, slash.height * slash.scale, ref point))
                return true;
            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            FakeKill();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;
            if (Main.netMode != NetmodeID.Server)
            {
                int d = Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY * -1, Find<ModGore>("Redemption/EmeraldCutterGore" + (1 + Projectile.ai[0])).Type);
                Main.gore[d].timeLeft = 30;
            }
        }

        float fakeTimer;
        public void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    int d = Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY * -1, Find<ModGore>("Redemption/EmeraldCutterGore" + (1 + Projectile.ai[0])).Type);
                    Main.gore[d].timeLeft = 30;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer >= 30)
                Projectile.Kill();
        }
        private readonly int NUMPOINTS = 10;
        public Color baseColor = new(171, 242, 217);
        public Color endColor = new(54, 161, 219);
        public Color edgeColor = new(54, 161, 219);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 6;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, edgeColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value);
            effect.Parameters["time"].SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"].SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int width = texture.Width / 4;
            int x = width * (int)Projectile.ai[0];
            Rectangle rect = new(x, 0, width, texture.Height);
            Vector2 drawOrigin = new(width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
}
