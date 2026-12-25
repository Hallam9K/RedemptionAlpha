using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class ClockworkTuningFork : ModItem
    {
        public bool alt;
        public float gearCrank;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 32;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 30, 0, 0);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 700;
            Item.crit = 12;
            Item.knockBack = 3;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 12;
            Item.shoot = ProjectileType<ClockworkTuningFork_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 320;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => false;
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.useStyle = ItemUseStyleID.Swing;
                Item.noUseGraphic = false;
            }
            else
            {
                Item.useStyle = ItemUseStyleID.Shoot;
                Item.noUseGraphic = true;
            }
            return true;
        }
        public override float UseSpeedMultiplier(Player player)
        {
            return player.altFunctionUse == 2 ? 2f : 1f;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                SoundEngine.PlaySound(CustomSounds.ShootChange, player.position);
                gearCrank++;
            }
            else
            {
                if (!alt)
                {
                    alt = true;
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkTuningFork_Slash>(), damage, knockback, player.whoAmI, -1);
                }
                else
                {
                    alt = false;
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkTuningFork_Slash>(), (int)(damage * 0.4f), knockback, player.whoAmI, 1);
                }

                if (gearCrank != 0)
                {
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkTuningFork_Gear>(), damage, knockback, player.whoAmI, 0, 0, gearCrank);
                    gearCrank = 0;
                }
            }
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.05f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(5)
                .AddIngredient<AncientAlloy>(7)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
    public class ClockworkTuningFork_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        private ref float GearCrank => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float daggerLength;

        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/ClockworkTuningFork_Proj";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().IsSpear = true;
            Projectile.Redemption().SpiritScaleMult = 0.25f;

            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.alpha = 255;

            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 9;
            Projectile.usesLocalNPCImmunity = true;

            InitializeTrail();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                SoundEngine.PlaySound(CustomSounds.ChainHit with { Volume = .25f }, Projectile.position);
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);

                Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
                Projectile.spriteDirection = Owner.direction;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation -= MathHelper.ToRadians(-1f * Owner.direction);

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            float maxLength = 350;

            switch (SwingType)
            {
                case -1: //normal
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (progress >= 0)
                    {
                        float x = (progress - 0.5f) * 2;
                        float modifiedProgress = MathHelper.Clamp(-MathF.Pow(x, 4) + 1, 0, 1);
                        daggerLength = MathHelper.Clamp(maxLength * modifiedProgress, 25, maxLength);
                        positionVector = Projectile.velocity.SafeNormalize(default) * daggerLength;

                        Projectile.scale = MathHelper.Lerp(1, 2, modifiedProgress);
                    }
                    if (progress > 1 && daggerLength <= 25)
                    {
                        Projectile.Kill();
                    }
                    Projectile.localNPCHitCooldown = (int)(maxTime * Projectile.MaxUpdates);
                    Projectile.friendly = progress > 0.01f && progress < 0.3f;
                    TrailSetUp();
                    break;
                case 1: //screw
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (progress >= 0)
                    {
                        float x = (progress - 0.5f) * 1.5f;
                        float modifiedProgress = MathHelper.Clamp(-MathF.Pow(x, 4) + 1, 0, 1);
                        daggerLength = MathHelper.Clamp(maxLength * modifiedProgress, 25, maxLength);
                        positionVector = Projectile.velocity.SafeNormalize(default) * daggerLength;

                        Projectile.scale = MathHelper.Lerp(1, 2, modifiedProgress);
                    }
                    if (progress > 1 && daggerLength <= 25)
                    {
                        Projectile.Kill();
                    }
                    if (++Projectile.frameCounter >= 20)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 1)
                            Projectile.frame = 0;
                    }
                    Projectile.localNPCHitCooldown = (int)(maxTime * Projectile.MaxUpdates * 0.1f);
                    Projectile.friendly = progress > 0.01f && progress < 1f;
                    TrailSetUp();
                    break;
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;

            if(--hitstop < 0)
                Timer++;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 direction = positionVector.SafeNormalize(default);
            Vector2 lineStart = Projectile.Center - direction * 120;
            Vector2 lineEnd = Projectile.Center + direction * (SwingType is -1 ? 40 : 100);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                Vector2 directionTo = lineStart.DirectionTo(lineEnd);
                for (int i = 0; i < 5; i++)
                {
                    Dust.NewDustPerfect(drawPos, DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 2f);
                }
                RedeParticleManager.CreateDaggerSlashParticle(drawPos, Vector2.Zero, 1.5f, new Color(200, 150, 100, 255), 307);
                return true;
            }
            return false;
        }
        private int hitstop;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (SwingType is 1)
            {
                hitstop = Projectile.localNPCHitCooldown / 2;
                SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact with { Volume = .3f, Pitch = -1f }, Projectile.position);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawDagger(ref lightColor);

            if (SwingType is 1)
                DrawTrail();

            return false;
        }
        public override bool PreDrawExtras()
        {
            Texture2D chainTexture = Request<Texture2D>("Redemption/Items/Weapons/PreHM/Melee/ChompingChains_Proj_Chain").Value;

            Vector2 handleCenter = Owner.Center;
            Vector2 center = Projectile.Center;
            Vector2 directionToHandle = handleCenter - Projectile.Center;
            float chainRotation = directionToHandle.ToRotation() - MathHelper.PiOver2;
            float distanceToHandle = directionToHandle.Length();

            while (distanceToHandle > 20f && !float.IsNaN(distanceToHandle))
            {
                directionToHandle /= distanceToHandle; //get unit vector
                directionToHandle *= chainTexture.Height; //multiply by chain link length

                center += directionToHandle; //update draw position
                directionToHandle = handleCenter - center; //update distance
                distanceToHandle = directionToHandle.Length();

                Color drawColor = Lighting.GetColor((int)center.X / 16, (int)(center.Y / 16));

                //Draw chain
                Main.EntitySpriteDraw(chainTexture, center - Main.screenPosition,
                    chainTexture.Bounds, drawColor, chainRotation,
                    chainTexture.Size() * 0.5f, 1f, SpriteEffects.None, 0);
            }
            return false;
        }
        public float ridingTimer;
        public void RideGear()
        {
            if (ridingTimer % 10 == 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact with { Volume = 1f, Pitch = -1f }, Projectile.position);

                Vector2 vel = Owner.Center.DirectionTo(Projectile.Center);
                Vector2 drawPos = Projectile.Center + vel * 40;
                for (int i = 0; i < 5; i++)
                {
                    float speed = Main.rand.NextFloat(2, 4);
                    Dust.NewDustPerfect(drawPos, DustType<DustSpark>(), vel.RotateRandom(1) * speed, 0, new Color(255, 230, 60) * 0.8f, 2f);
                }
            }
            if (ridingTimer < 15 * Projectile.MaxUpdates)
            {
                Owner.velocity = Projectile.velocity.SafeNormalize(default) * 6f;
            }
            else
                Owner.velocity *= 0.5f;

            ridingTimer++;
        }
        public void DrawDagger(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(2, 1);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 direction = positionVector.SafeNormalize(default);
            Vector2 drawPos = Projectile.Center + direction * -10f;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, texture.Frame(2, 1, Projectile.frame, 0), lightColor, rotation, drawOrigin, Projectile.scale, effects, 0);
        }

        #region draw trail
        private List<Vector2> trailCache = new();
        private DanTrail trail;
        private int NumPoints = 200;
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
            Vector2 direction = Projectile.velocity.SafeNormalize(default);
            Vector2 anchorPoint = Owner.RotatedRelativePoint(Owner.MountedCenter, true) + positionVector * 0.575f;

            trailCache = new List<Vector2>();
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                Vector2 result = Vector2.Lerp(Vector2.Zero, direction * 250, internalDiv);

                trailCache.Add(anchorPoint + direction.RotatedBy(1.57f) * 0 + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                return BaseUtility.MultiLerp(factor, 50, 0);
            },
            factor =>
            {
                Color trailColor = new Color(200, 150, 100, 255);
                float opacity = MathHelper.Clamp(2 - 2 * progress, 0, 1);
                return trailColor * opacity;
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

            Effect effect = Request<Effect>("Redemption/Effects/Spiral").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //c Trail_3 Trail_2 StreakLightning
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.075f);
            effect.Parameters["repeats"]?.SetValue(2);
            effect.Parameters["intensity"]?.SetValue(3);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
