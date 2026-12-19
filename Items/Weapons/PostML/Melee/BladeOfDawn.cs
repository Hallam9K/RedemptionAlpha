using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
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
using Terraria.Localization;
using Terraria.ModLoader;
using static tModPorter.ProgressUpdate;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class BladeOfDawn : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 90;
            Item.height = 90;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 30);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 80;
            Item.useTime = 80;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 1000;
            Item.crit = 26;
            Item.knockBack = 11f;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 20f;
            Item.shoot = ProjectileType<BladeOfDawn_Proj>();

            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(16)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
        public override bool MeleePrefix() => true;
        private int swing;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale2 = player.GetAdjustedItemScale(Item);
            if (swing++ % 2 == 0)
                Projectile.NewProjectile(source, position, velocity, ProjectileType<BladeOfDawn_Proj>(), damage, knockback, player.whoAmI, 0, 0, adjustedItemScale2);
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<BladeOfDawn_Proj>(), damage, knockback, player.whoAmI, 1, 0, adjustedItemScale2);
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.BladeOfDawn.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line);
            }
            else
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line);
            }
        }
    }
    public class BladeOfDawn_Proj : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/BladeOfDawn";
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        private float startRotation;
        private Vector2 positionVector;
        public float length;
        public float rot;
        public float progress;
        public ref float Timer => ref Projectile.localAI[0];
        public ref float HitDelay => ref Projectile.localAI[1];
        public float pauseTimer;
        public float SwingSpeed;
        public float MaxLength = 500f;
        public Vector2 endPoint;
        public Vector2 teleportPos;
        public Vector2 originalPos;
        public Vector2 staticVel;
        public float opacityAlt;
        public int uuid;
        public Player Owner => Main.player[Projectile.owner];
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;

            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;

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
        public int maxTime;
        private bool parried;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                Projectile.spriteDirection = Owner.direction;
                maxTime = Owner.TotalUseTime;
                Projectile.scale = 1.5f * Owner.GetAdjustedItemScale(Owner.HeldItem);
                Projectile.width = (int)(100 * Projectile.scale);
                Projectile.height = (int)(100 * Projectile.scale);
            }
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            opacityAlt = MathF.Sin(MathHelper.Pi * progress);

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            Projectile.spriteDirection = Owner.direction;
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (--pauseTimer <= 0 && --HitDelay <= 0)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        if (Timer++ == 0)
                        {
                            staticVel = Projectile.velocity.SafeNormalize(Vector2.Zero) * 30f;
                            length = 130 * Projectile.scale;
                            startRotation = Projectile.velocity.ToRotation();
                        }
                        if (Timer == (int)(maxTime / 2 * Projectile.MaxUpdates))
                        {
                            float numberProjectiles = 5;
                            float rotation = MathHelper.ToRadians(40);
                            if (Main.myPlayer == Projectile.owner)
                            {
                                for (int i = 0; i < numberProjectiles; i++)
                                {
                                    Vector2 perturbedSpeed = staticVel.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1)));
                                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, 0.8f * perturbedSpeed.SafeNormalize(Vector2.One * perturbedSpeed.ToRotation()), ProjectileType<DawnRay>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, Projectile.scale);
                                }
                            }
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = -.3f }, Owner.position);
                        }
                        if (progress < 1f)
                        {
                            Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), MathHelper.ToRadians(150), MathHelper.ToRadians(-150));
                            positionVector = Projectile.rotation.ToRotationVector2() * length;
                        }
                        else
                            Projectile.Kill();
                        TrailSetUp();
                        break;
                    case 1:
                        if (Timer++ == 0)
                        {
                            length = 130 * Projectile.scale;
                            startRotation = Projectile.velocity.ToRotation();
                        }
                        if (Timer == (int)(maxTime / 2 * Projectile.MaxUpdates))
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = -.3f }, Owner.position);
                        }
                        if (progress < 1f)
                        {
                            Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), MathHelper.ToRadians(-150), MathHelper.ToRadians(150));
                            positionVector = Projectile.rotation.ToRotationVector2() * length;
                        }
                        else
                            Projectile.Kill();
                        break;

                }
            }
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - MathHelper.PiOver2);
           
            Projectile.Center = armCenter + positionVector;
            Projectile.friendly = EaseFunction.EaseQuinticInOut.Ease(progress) > 0.1f;

            if (Projectile.spriteDirection == 1)
                Projectile.rotation = positionVector.ToRotation() + 3 * MathHelper.PiOver4;
            else
                Projectile.rotation = positionVector.ToRotation() + MathHelper.PiOver4;

            if (progress > 0.4f && progress < 0.65f && --pauseTimer <= 0 && --HitDelay <= 0)
            {
                MakeDust(80 - Main.rand.NextFloat() * 20);
                MakeDust(110 - Main.rand.NextFloat() * 20);
                MakeDust(140 - Main.rand.NextFloat() * 20);
            }
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.3f, Projectile.Opacity * 0.6f, Projectile.Opacity * 0.3f);

            bool parryActive = false;
            if (Projectile.friendly)
            {
                parryActive = true;
                ClashHitbox();
                ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
            }
            Owner.Redemption().CreateParryWindow(Projectile.Redemption().swordHitbox, ref parryActive);
        }
        public void ClashHitbox()
        {
            int width = (int)(Projectile.width * Projectile.scale);
            int height = (int)(Projectile.height * Projectile.scale);
            int x = (int)(Owner.Center.X + positionVector.X * 0.5f - width / 2);
            int y = (int)(Owner.Center.Y + positionVector.Y * 0.5f - height / 2);
            Projectile.Redemption().swordHitbox = new(x, y, width, height);
        }
        public void MakeDust(float pos)
        {
            float rotation = (Projectile.Center - Owner.Center).ToRotation();
            float swing = Projectile.ai[0] == 0 ? 1 : -1;
            float dir = Projectile.spriteDirection == 1 ? 1 : -1;
            Dust dust8 = Dust.NewDustPerfect(Owner.Center + RedeHelper.PolarVector(pos * Projectile.scale, rotation), DustID.FireworksRGB, RedeHelper.PolarVector(1, rotation), 100, Color.Lerp(Color.Gold, Color.White, Main.rand.NextFloat() * 0.3f), 0.4f);
            dust8.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
            dust8.noGravity = true;
            Dust.NewDustPerfect(Owner.Center + RedeHelper.PolarVector(pos * Projectile.scale, rotation), DustID.TintableDustLighted, RedeHelper.PolarVector(1.5f, rotation + MathHelper.PiOver2 * swing * dir), 100, Color.White * opacityAlt, 1.2f * opacityAlt);
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 lineEnd = Projectile.Center;
            float height = Projectile.height * Projectile.scale;
            Utils.PlotTileLine(lineStart, lineEnd, height, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 lineEnd = Projectile.Center;
            float height = Projectile.height * Projectile.scale;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, height, ref point))
                return true;
            return false;
        }
        public bool strike = false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            if (!strike)
            {
                strike = true;
                SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = 1f, Pitch = -.2f }, Projectile.position);
                Owner.RedemptionScreen().ScreenShakeIntensity += 10;
                if (Projectile.ai[0] == 1)
                    pauseTimer = maxTime / 8 * Projectile.MaxUpdates;
            }

            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector.SafeNormalize(default) * 64 * Projectile.scale;

            DrawTrail();
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            Color color3 = new(255, 253, 162);
            float dir = Projectile.spriteDirection == 1 ? -3 * MathHelper.PiOver4 : -MathHelper.PiOver4;
            float num3 = Utils.Remap(progress, 0f, 0.6f, 0f, 1f) * Utils.Remap(progress, 0.6f, 1f, 1f, 0f);
            Vector2 drawpos2 = Projectile.Center;
            DrawPrettyStarSparkle(opacityAlt, SpriteEffects.None, drawpos2 - Main.screenPosition, new Color(255, 255, 255, 0) * num3 * 0.8f, color3, progress, 0f, 0.5f, 0.5f, 1f, 0f, new Vector2(2f, Utils.Remap(progress, 0f, 1f, 4f, 1f)) * Projectile.scale, Vector2.One * Projectile.scale);
            return false;
        }
        public static void DrawPrettyStarSparkle(float opacity, SpriteEffects dir, Vector2 drawpos, Color drawColor, Color shineColor, float flareCounter, float fadeInStart, float fadeInEnd, float fadeOutStart, float fadeOutEnd, float rotation, Vector2 scale, Vector2 fatness)
        {
            Texture2D value = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Color color = shineColor * opacity * 0.5f;
            color.A = 0;
            Vector2 origin = value.Size() / 2f;
            Color color2 = drawColor * 0.5f;
            float num = Utils.GetLerpValue(fadeInStart, fadeInEnd, flareCounter, clamped: true) * Utils.GetLerpValue(fadeOutEnd, fadeOutStart, flareCounter, clamped: true);
            Vector2 vector = new Vector2(fatness.X * 0.5f, scale.X * 2) * num;
            Vector2 vector2 = new Vector2(fatness.Y * 0.5f, scale.Y) * num;
            color *= num;
            color2 *= num;
            Main.EntitySpriteDraw(value, drawpos, null, color, MathF.PI / 2f + rotation, origin, vector, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, MathF.PI / 2f + rotation, origin, vector * 0.6f, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color, rotation, origin, vector2, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, rotation, origin, vector2 * 0.6f, dir);
        }
        #region draw trail
        private Color baseColor = Color.LightYellow;
        private Color endColor = Color.LightSkyBlue;

        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private readonly int trailLength = 40;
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
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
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
                    trailCache.Add(armCenter + trailVector[i] * 1);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = BaseUtility.MultiLerpColor(factor.X, baseColor, endColor);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), armCenter);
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
            effect.Parameters["minimumDistanceFromCenter"].SetValue(1f);
            effect.Parameters["squishToEdgeFactor"].SetValue(1);
            effect.Parameters["squishPowerInverse"].SetValue(0.75f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(0.5f);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        #endregion
    }
    public class DawnRay : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteFlare";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Light Orb");
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 840;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float Acc => ref Projectile.ai[1];
        private Vector2 origVel;
        private Vector2 backupVel;
        private float origDamage;
        private float progress;
        private bool launched;
        private bool parried;
        public int maxTime;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.noItems || player.dead || !player.active)
                Projectile.Kill();

            Rectangle proj = Projectile.getRect();
            bool parryActive = false;
            player.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);

            Projectile.rotation = Projectile.velocity.ToRotation();
            maxTime = Owner.TotalUseTime;
            progress = Timer / (maxTime);

            float launchSpeed = MathHelper.Clamp(player.velocity.Length(), 2, 4);

            if (Timer++ == 0)
            {
                origDamage = Projectile.damage;
                backupVel = Projectile.velocity;
            }
            else
            {
                origDamage *= 0.999f;
                Projectile.damage = (int)origDamage;
            }

            Projectile.alpha -= 25;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;

            if (!launched)
            {
                float dist = 180f + (float)Math.Sin(Projectile.localAI[1]++ / 30) * 10;
                Projectile.Center = player.MountedCenter + backupVel * dist * MathF.Sqrt(Projectile.ai[2]);
            }

            if (!launched && progress > 1f)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile Blade = Main.projectile[i];
                    if (!Blade.active || !(Blade.type == ProjectileType<BladeOfDawn_Proj>()) || Blade.ai[0] == 0)
                        continue;

                    if (proj.Intersects(Blade.getRect()))
                    {
                        launched = true;
                        origVel = backupVel * launchSpeed;
                        Blade.localAI[1] = 20;
                        break;
                    }
                }
            }
            if (launched)
            {
                parryActive = true;
                ProjHelper.SwordClashFriendly(Projectile, player, ref parried);

                if (Projectile.localAI[0]++ == 0)
                    SoundEngine.PlaySound(CustomSounds.ChainHit with { Volume = .5f, Pitch = .5f }, Projectile.position);

                Projectile.timeLeft = 2;
                if (--pauseTimer <= 0)
                {
                    Acc++;
                    Projectile.velocity = origVel * MathF.Pow(1.15f, Acc);
                }
                else
                    Projectile.velocity = origVel * 0.01f;
                if (Acc > 120)
                    Projectile.Kill();
            }
        }
        public override bool? CanCutTiles() => false;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!launched)
            {
                modifiers.FinalDamage *= .4f;
                modifiers.DisableCrit();
            }
            else
                modifiers.FinalDamage *= 2f;
        }
        private float pauseTimer;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (launched)
            {
                SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = 1f, Pitch = -.2f }, Projectile.position);
                player.RedemptionScreen().ScreenShakeIntensity += 1;
                pauseTimer = 3;
            }
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = new Vector2(1.5f, 0).RotatedBy(Projectile.rotation);
            float point = 0f;
            // Run an AABB versus Line check to look for collisions
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - unit * 24,
                Projectile.Center + unit * 24, 16, ref point))
                return true;
            else
                return false;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 1.3f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0;
                Color dustColor = new(255, 255, 255) { A = 0 };
                Main.dust[dust].color = dustColor;
            }
        }
        private readonly int NUMPOINTS = 8;
        public Color baseColor = new(255, 242, 117);
        public Color endColor = Color.White;
        public Color edgeColor = new(236, 189, 34);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 3f;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, edgeColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value);
            effect.Parameters["time"].SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"].SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Asset<Texture2D> glow = TextureAssets.Projectile[927];
            Vector2 drawOrigin = texture.Size() / 2;
            Vector2 origin2 = glow.Size() / 2;
            Vector2 scale = new(Projectile.scale * 2.5f, Projectile.scale * 0.5f);
            if (!launched)
            {
                float dist = (float)Math.Cos(Projectile.localAI[1]++ / 30) / 4;
                scale -= new Vector2(dist);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(Color.LightYellow), Projectile.rotation, drawOrigin, scale, 0, 0);
            Main.EntitySpriteDraw(glow.Value, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(Color.LightYellow), Projectile.rotation, origin2, scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}
