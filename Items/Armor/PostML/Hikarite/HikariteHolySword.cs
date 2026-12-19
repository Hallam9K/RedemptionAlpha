using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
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

namespace Redemption.Items.Armor.PostML.Hikarite
{
    public class HikariteHolySword : TemporaryItem
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool VisibleInUI => false;
        public override void SetDefaults()
        {
            Item.DamageType = DamageClass.Melee;
            Item.damage = 900;
            Item.width = 114;
            Item.height = 114;
            Item.useTime = 36;
            Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.holdStyle = -1;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 4;
            Item.rare = ItemRarityID.Yellow;
            Item.autoReuse = true;
            Item.shootSpeed = 20;
            Item.shoot = ProjectileType<HikariteHolySword_Proj>();
            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player player)
        {
            return HikariteHelmet.Activate(player);
        }
        public override void HoldItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                if (!player.GetModPlayer<HolySword_Player>().holySwordOn)
                {
                    Item.type = ItemID.None;
                    Item.SetDefaults();
                    Item.stack = 0;
                    Main.mouseItem = new Item();
                }
            }
        }
        public bool alt;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.controlUp)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage * 5, knockback, player.whoAmI, 0);
            }
            else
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
            }
            return false;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips[0].OverrideColor = new Color(100, 255, 255);
        }
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            return true;
        }
    }
    public class HikariteHolySword_Proj : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];

        private Vector2 positionVector;

        private float progress;

        private float swordCharge;

        private float chargeProgress;

        private float startRotation;

        private bool shootProj;
        public override string Texture => "Redemption/Items/Armor/PostML/Hikarite/HikariteHolySword";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            trailVector = new Vector2[trailLength];
            swordHeight = 250;
            swordWidth = 20;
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
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
            Projectile.spriteDirection = Owner.direction;
        }
        public override void AI()
        {
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + positionVector;

            float extraUpdate = Projectile.extraUpdates + 1;

            switch (SwingType)
            {
                case -1:
                    progress = Timer / (maxTime * extraUpdate);
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.Saint3 with { Volume = 0.2f, Pitch = .1f, MaxInstances = 0 }, Projectile.position);

                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        float swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float initialRotation = -0.4f;
                        float angle = (swingProgress * 0.8f + initialRotation) * MathHelper.TwoPi;

                        Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                        v = v.RotatedBy(startRotation);
                        v.X *= Owner.direction;
                        positionVector = v;

                        if (swingProgress >= 0.5f && !shootProj)
                        {
                            shootProj = true;
                            Vector2 vel = Projectile.velocity.SafeNormalize(Vector2.Zero) * 15;
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel, ProjectileType<HikariteHolySword_Slash>(), Projectile.damage, Projectile.knockBack, Projectile.owner, -1);
                        }
                    }
                    if (progress >= 1)
                    {
                        Projectile.Kill();
                    }
                    Projectile.friendly = progress * 1.9f < 1;
                    TrailSetUp();
                    Timer++;
                    break;
                case 1:
                    progress = Timer / (maxTime * extraUpdate);
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.Saint3 with { Volume = 0.2f, Pitch = .1f, MaxInstances = 0 }, Projectile.position);

                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        float swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float initialRotation = 0.4f;
                        float angle = (swingProgress * -0.8f + initialRotation) * MathHelper.TwoPi;

                        Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                        v = v.RotatedBy(startRotation);
                        v.X *= Owner.direction;
                        positionVector = v;

                        if (swingProgress >= 0.5f && !shootProj)
                        {
                            shootProj = true;
                            Vector2 vel = Projectile.velocity.SafeNormalize(Vector2.Zero) * 15;
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel, ProjectileType<HikariteHolySword_Slash>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 1);
                        }
                    }
                    if (progress >= 1)
                    {
                        Projectile.Kill();
                    }
                    Projectile.friendly = progress * 1.9f < 1;
                    TrailSetUp();
                    Timer++;
                    break;
                case 0:
                    chargeProgress = swordCharge / (maxTime * extraUpdate * 2);
                    progress = Timer / (maxTime * extraUpdate);
                    Projectile.friendly = false;

                    if (chargeProgress <= 1)
                    {
                        swordHeight = 500;

                        if (chargeProgress == 0)
                        {
                            Projectile.velocity = Owner.Center.DirectionTo(Main.MouseWorld);
                            Owner.ChangeDir(Projectile.velocity.X < 0 ? -1 : 1);
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (chargeProgress <= 1)
                        {
                            float swingProgress = EaseFunction.EaseQuinticOut.Ease(chargeProgress);
                            float initialRotation = 0f;
                            float angle = (swingProgress * -0.4f + initialRotation) * MathHelper.TwoPi;

                            Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                            v = v.RotatedBy(startRotation);
                            v.X *= Owner.direction;
                            positionVector = v;
                        }
                        swordCharge++;
                    }
                    else
                    {
                        if (progress == 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                            SoundEngine.PlaySound(CustomSounds.Saint3 with { Volume = 0.25f, Pitch = -0.25f, MaxInstances = 0 }, Projectile.position);

                            Projectile.velocity = Owner.Center.DirectionTo(Main.MouseWorld);
                            Owner.ChangeDir(Projectile.velocity.X < 0 ? -1 : 1);
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (progress <= 1)
                        {
                            float swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                            float initialRotation = -0.4f;
                            float angle = (swingProgress * 0.8f + initialRotation) * MathHelper.TwoPi;

                            Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                            v = v.RotatedBy(startRotation);
                            v.X *= Owner.direction;
                            positionVector = v;

                            if (swingProgress >= 0.5f && !shootProj)
                            {
                                shootProj = true;
                                Vector2 vel = Projectile.velocity.SafeNormalize(Vector2.Zero) * 15;
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel, ProjectileType<HikariteHolySword_Slash>(), Projectile.damage, Projectile.knockBack, Projectile.owner, -1, 1);
                            }
                        }
                        if (progress >= 1)
                        {
                            HikariteHelmet.Deactivate(Owner);
                            Projectile.Kill();
                        }
                        Projectile.friendly = progress * 1.9f < 1;
                        Timer++;
                    }
                    TrailSetUp();
                    break;
            }
            Projectile.rotation = positionVector.ToRotation();
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(0));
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
            Vector2 lineStart = Owner.Center;
            Vector2 lineEnd = Owner.Center + positionVector * swordHeight * 1.15f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f) + Main.rand.NextVector2Square(-10, 0);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = drawPos;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.PaladinsHammer, settings, Projectile.owner);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawSwordShape();
            if (Timer > 1)
                DrawTrail();
            DrawBaseSword(lightColor);
            return false;
        }
        private void DrawBaseSword(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == SwingType ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 drawPos = armCenter + positionVector * 72 - Main.screenPosition;

            float rotation = Projectile.spriteDirection * SwingType == -1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            if (SwingType == 0)
                rotation = Projectile.rotation + 3 * MathHelper.PiOver4;
            Color alphaColor = Timer >= 2f || swordCharge > 2f ? Projectile.GetAlpha(Color.White) : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos, rect, alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }

        #region draw slash trail
        private Ellipse ellipse;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private int trailLength = 10;

        private DanTrail trail;
        private List<Vector2> cache = new();
        private int NumPoints = 100;
        private float swordHeight;
        private float swordWidth;

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float widthFunc = EaseFunction.EaseQuadOut.Ease(1 - factor);
                return widthFunc * swordWidth;
            },
            factor =>
            {
                Color color1 = Color.Lerp(Color.Lerp(new(220, 150, 100, 255), Color.White, 0.5f), Color.SkyBlue, chargeProgress);
                Color color2 = Color.Lerp(Color.Lerp(new(220, 150, 100, 255), Color.SkyBlue, 0.5f), Color.SkyBlue, chargeProgress);
                Color color3 = Color.Lerp(new(220, 150, 100, 255), Color.SkyBlue, chargeProgress);

                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);
                lerpColor = Color.Lerp(lerpColor, Color.Transparent, EaseFunction.Linear.Ease(lp));
                float opacity = MathHelper.Clamp(3 - 3f * progress, 0, 1);
                return lerpColor * opacity;
            });
        }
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
            trailVector[0] = positionVector * swordHeight * 1.15f;

            trailCache = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(playerCenter + trailVector[i]);
                }
            }

            Vector2 anchorPoint = playerCenter + positionVector * 34;
            cache = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv;
                Vector2 result = positionVector.SafeNormalize(default) * swordHeight * modifiedProgress;

                cache.Add(anchorPoint + result);
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);

            ellipse = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = Color.Lerp(new(220, 150, 100, 255), Color.SkyBlue, chargeProgress);
                float opacity = MathHelper.Clamp(1 - 1.5f * progress, 0, 1);
                return color * opacity;
            });
            ellipse.SetPositions(trailCache.ToArray(), playerCenter);

            Vector2 nextPos = Projectile.Center + Projectile.velocity;
            trail.SetPositions(cache.ToArray(), nextPos);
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
            effect.Parameters["minimumDistanceFromCenter"].SetValue(0.1f);
            effect.Parameters["squishToEdgeFactor"].SetValue(4);
            effect.Parameters["squishPowerInverse"].SetValue(0.75f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.25f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(4);

            ellipse?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        public void DrawSwordShape()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/Laser").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);

            //Trail_4 EnergyVertical FlameVertical Trail_2 Trails
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_2").Value;
            Texture2D tex1 = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            Color c = Color.Lerp(Color.Yellow, Color.SkyBlue, chargeProgress);
            float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
            c *= opacity;

            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["uTexture0"].SetValue(tex0);
            effect.Parameters["uTexture1"].SetValue(tex1);
            effect.Parameters["uColor"].SetValue(c.ToVector4());
            effect.Parameters["uTime"].SetValue(Main.GameUpdateCount * 0.1f);
            effect.Parameters["strength"].SetValue(1);
            effect.Parameters["repeats"].SetValue(-2);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        #endregion
    }
    public class HikariteHolySword_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.localAI[0];

        public float maxTime;

        public float opacityAlt;
        public override string Texture => "Redemption/Textures/BladeSwing";
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
            Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.localNPCHitCooldown = -1;

            Projectile.timeLeft = 60;
            maxTime = 60;
            Projectile.extraUpdates = 2;
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[1] == 1)
            {
                Projectile.scale = 2;
            }
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            float progress = Timer / maxTime;
            opacityAlt = MathF.Sin(MathHelper.Pi * progress);
            if (progress < 0.5f)
            {
                if (Main.rand.NextBool())
                {
                    Vector2 unitVel = Projectile.velocity.SafeNormalize(default) * Projectile.scale;
                    Vector2 position = Projectile.Center + unitVel * 200 * Main.rand.NextFloat() + unitVel.RotatedBy(1.57f) * 200f * Main.rand.NextFloat();
                    int dustId = Projectile.ai[1] == 0 ? DustID.Sandnado : DustID.MushroomSpray;
                    Dust dust = Dust.NewDustPerfect(position, dustId, Projectile.velocity * 2, Scale:2);
                    dust.noGravity = true;
                    position = Projectile.Center + unitVel * 200 * Main.rand.NextFloat() + unitVel.RotatedBy(-1.57f) * 200f * Main.rand.NextFloat();
                    dust = Dust.NewDustPerfect(position, dustId, Projectile.velocity * 2, Scale: 2);
                    dust.noGravity = true;
                }
            }
            if (progress > 0.5f)
            {
                Projectile.velocity *= 0.94f;
            }
            Timer++;
        }
        public override void CutTiles()
        {
            Vector2 vector2 = (Projectile.rotation - (float)Math.PI / 4f).ToRotationVector2() * 60f * Projectile.scale;
            Vector2 vector3 = (Projectile.rotation + (float)Math.PI / 4f).ToRotationVector2() * 60f * Projectile.scale;
            float num2 = 60f * Projectile.scale;
            Utils.PlotTileLine(Projectile.Center + vector2, Projectile.Center + vector3, num2, DelegateMethods.CutTiles);
        }
        public override bool? CanCutTiles() => true;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float coneLength = 300 * Projectile.scale;
            float maximumAngle = 2;
            if (targetHitbox.IntersectsConeSlowMoreAccurate(Projectile.Center, coneLength, Projectile.rotation, maximumAngle))
            {
                return true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f) + Main.rand.NextVector2Square(-10, 0);
            Vector2 dir = Projectile.velocity.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f).RotatedByRandom(0.2f);

            for (int i = 0; i < 4; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.4f, 0.4f);
                float randomVel = Main.rand.NextFloat(1f, 3f) * 30;
                Vector2 direction = dir;
                Vector2 drawPos2 = drawPos;
                RedeParticleManager.CreateSpeedParticle(drawPos2, direction.RotatedBy(randomRotation) * randomVel, 1, Color.LightGoldenrodYellow.WithAlpha(0), 0.91f, 12);
                RedeParticleManager.CreateSpeedParticle(drawPos2, direction.RotatedBy(randomRotation) * randomVel, 1, Color.SkyBlue.WithAlpha(0), 0.91f, 12);
            }
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = drawPos;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TrueExcalibur, settings, Projectile.owner);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawProj_Excalibur(Projectile);
            return false;
        }
        public void DrawProj_Excalibur(Projectile proj)
        {
            SpriteEffects effects = Owner.direction == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            Asset<Texture2D> asset = TextureAssets.Projectile[proj.type];
            Rectangle rectangle = asset.Frame(1, 4);
            Vector2 origin = rectangle.Size() / 2f;
            Vector2 pos = proj.Center - Main.screenPosition;
            float num = proj.scale * 3;
            float num2 = Timer / maxTime;
            float num3 = Utils.Remap(num2, 0f, 0.4f, 0f, 1f) * Utils.Remap(num2, 0.4f, 1f, 1f, 0f);
            float num4 = 0.975f;
            float fromValue = 0.5f;
            Color color = new(180, 160, 60); //dark color
            Color color2 = new(255, 240, 150); //mid color
            Color color3 = new(255, 253, 162); //main color
            if (Projectile.ai[1] == 1)
            {
                color = new(60, 160, 180); //dark color
                color2 = new(150, 240, 255); //mid color
                color3 = new(162, 253, 255); //main color
            }
            Color color4 = Color.White * num3 * 0.5f;
            color4.A = (byte)(color4.A * (1f - fromValue));
            Color color5 = color4 * fromValue * 0.5f;
            color5.G = (byte)(color5.G * fromValue);
            color5.B = (byte)(color5.R * (0.25f + fromValue * 0.75f));

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 0), color * fromValue * num3, proj.rotation, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 2), color5 * 0.3f, proj.rotation + 0.4f, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 2), color3 * fromValue * num3 * 0.5f, proj.rotation + 0.1f, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 2), color2 * fromValue * num3 * 0.75f, proj.rotation - 0.2f, origin, num * num4, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 3), Color.White * 0.6f * num3, proj.rotation, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 3), Color.White * 0.5f * num3, proj.rotation, origin, num * 0.8f, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 3), Color.White * 0.4f * num3, proj.rotation, origin, num * 0.6f, effects, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            float dir = Owner.direction * -Projectile.ai[0];
            for (float num5 = 0f; num5 < 8f; num5 += 1f)
            {
                float num6 = proj.rotation + dir * num5 * MathF.PI * -2f * 0.025f + Utils.Remap(num2, 0f, 1f, MathF.PI / 4f, 0) * dir;
                float num7 = num5 / 9f;
                Vector2 drawpos = pos + num6.ToRotationVector2() * (asset.Width() * 0.5f - 6f) * num;
                DrawPrettyStarSparkle(opacityAlt, 0, drawpos, new Color(255, 255, 255, 0) * num3 * num7, color3, num2, 0f, 0.5f, 0.5f, 1f, num6, new Vector2(0f, Utils.Remap(num2, 0f, 1f, 3f, 0f)) * num, Vector2.One * num);
            }
            Vector2 drawpos2 = pos + (proj.rotation + Utils.Remap(num2, 0f, 1f, 0f, MathF.PI / 4f) * dir).ToRotationVector2() * (asset.Width() * 0.5f - 4f) * num;
            DrawPrettyStarSparkle(opacityAlt, 0, drawpos2, new Color(255, 255, 255, 0) * num3 * 0.5f, color3, num2, 0f, 0.5f, 0.5f, 1f, 0f, new Vector2(2f, Utils.Remap(num2, 0f, 1f, 4f, 1f)) * num, Vector2.One * num);
        }
        public static void DrawPrettyStarSparkle(float opacity, SpriteEffects dir, Vector2 drawpos, Color drawColor, Color shineColor, float flareCounter, float fadeInStart, float fadeInEnd, float fadeOutStart, float fadeOutEnd, float rotation, Vector2 scale, Vector2 fatness)
        {
            Texture2D value = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Color color = shineColor * opacity * 0.5f;
            color.A = 0;
            Vector2 origin = value.Size() / 2f;
            Color color2 = drawColor * 0.5f;
            float num = Utils.GetLerpValue(fadeInStart, fadeInEnd, flareCounter, clamped: true) * Utils.GetLerpValue(fadeOutEnd, fadeOutStart, flareCounter, clamped: true);
            Vector2 vector = new Vector2(fatness.X * 0.5f, scale.X) * num;
            Vector2 vector2 = new Vector2(fatness.Y * 0.5f, scale.Y) * num;
            color *= num;
            color2 *= num;
            Main.EntitySpriteDraw(value, drawpos, null, color, MathF.PI / 2f + rotation, origin, vector, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color, 0f + rotation, origin, vector2, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, MathF.PI / 2f + rotation, origin, vector * 0.6f, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, 0f + rotation, origin, vector2 * 0.6f, dir);
        }
    }
}
