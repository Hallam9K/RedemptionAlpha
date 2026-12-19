using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Redemption.Globals.Players;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class Incisor : ModItem
    {
        public bool alt;
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("On hit, temporarily reduces the enemy's defense by 5 times the player's Spirit Level");
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 36;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 1);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 28;
            Item.knockBack = 6;
            Item.noMelee = true;
            Item.noUseGraphic = false;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<Incisor_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().TechnicallySkewer = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<IncisorDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override bool MeleePrefix() => false;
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
                .AddIngredient(ItemID.Bone, 14)
                .AddIngredient(ItemID.Cobweb, 18)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
    public class Incisor_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];

        public Vector2 positionVector;

        public Vector2 startToEnd;

        public float progress;

        public float swingProgress;

        public float startRotation;

        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().IsSpear = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 10;
            Projectile.height = 10;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            InitializeTrail();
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

                if (Projectile.OwnedLocally)
                {
                    Owner.ChangeDir(Main.MouseWorld.X > Owner.Center.X ? 1 : -1);
                    Owner.SyncControls();
                }
            }
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (Timer == 0)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = .1f, MaxInstances = 0 }, Projectile.position);

                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                Projectile.netUpdate = true;
            }
            else if (progress <= 1)
            {
                swingProgress = MathHelper.Min(progress * 2, 1);
                Vector2 startPosition = Vector2.UnitX.RotatedBy(2.7f * SwingType) * 100;
                Vector2 endPosition = Vector2.UnitX.RotatedBy(-0.1f * SwingType) * 180;
                Vector2 result = Vector2.Lerp(startPosition, endPosition, swingProgress);
                result = result.RotatedBy(startRotation) * 1.35f;
                result.X *= Owner.direction;
                positionVector = result;
                startToEnd = (endPosition - startPosition).RotatedBy(startRotation);
                startToEnd.X *= Owner.direction;

                if (progress >= 0.01f && progress <= 0.45f)
                {
                    float width = Projectile.height * Projectile.scale * (2 - 2f * progress);
                    Vector2 drawPos = Projectile.Center + positionVector.SafeNormalize(default) * width;
                    Vector2 randomPos = new(Main.rand.NextFloat(-width, width), Main.rand.NextFloat(-width, width));
                    Dust dust = Dust.NewDustPerfect(drawPos + randomPos, DustID.SilverCoin, startToEnd.SafeNormalize(Vector2.Zero) * 5f, 0, Scale: Main.rand.NextFloat(.75f, 1f));
                    dust.noGravity = true;
                }
            }
            else
            {
                Projectile.Kill();
            }
            TrailSetUp();
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
            if (Timer++ >= 2)
                Projectile.friendly = true;
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            Vector2 lineStart = Vector2.Lerp(Projectile.Center, Projectile.Center - startToEnd, 0.05f);
            Vector2 lineEnd = Projectile.Center;
            float width = Projectile.height * Projectile.scale * (2 - 1 * progress);
            Utils.PlotTileLine(lineStart, lineEnd, width, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Projectile.Center, Projectile.Center - startToEnd, 0.05f);
            Vector2 lineEnd = Projectile.Center;
            float width = Projectile.height * Projectile.scale * (2 - 1 * progress);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, width, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<IncisorDebuff>(), 300);

            Vector2 direction = startToEnd.SafeNormalize(default);
            Vector2 velocity = direction.RotatedBy(startRotation);

            Vector2 drawPos = Projectile.Center;
            RedeParticleManager.CreateSlashParticle(drawPos, direction * 80, 0.5f, new(200, 200, 200, 255));
            for (int i = 0; i < 8; i++)
            {
                Vector2 randomPos = new(Main.rand.NextFloat(-10, 10), Main.rand.NextFloat(-10, 10));
                Dust dust = Dust.NewDustPerfect(drawPos + randomPos, DustID.SilverCoin, velocity * 6f, 0, Scale: Main.rand.NextFloat(.75f, 1f));
                dust.noGravity = true;
            }
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            damageReduction += 0.1f;
            modifiers.FinalDamage *= (1 - damageReduction);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            return false;
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        public Color baseColor = new(245, 245, 245);
        public Color endColor = new(245, 245, 245);
        private float thickness = 0f;
        private int NumPoints = 40;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
            float x = (progress - 0.9f) * 5;
            float modifiedProgress = 1 / (1 + MathF.Pow(3, -x));
            thickness = MathHelper.Lerp(40f, 30f, modifiedProgress);
        }
        public void ManageCache()
        {
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true) + startToEnd * 0.5f * (swingProgress - 1f);

            cache = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                Vector2 startPosition = Vector2.UnitX.RotatedBy(2.7f * SwingType) * 100;
                Vector2 endPosition = Vector2.UnitX.RotatedBy(-0.1f * SwingType) * 180;
                Vector2 result = Vector2.Lerp(startPosition, endPosition, internalDiv);
                result = result.RotatedBy(startRotation) * 1.35f;
                result.X *= Owner.direction;

                cache.Add(armCenter + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float p = EaseFunction.Linear.Ease(mult);
                float widthFunction = 1 - p;
                return widthFunction * thickness;
            },
            factor =>
            {
                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(baseColor, Color.Transparent, lerpProgress * 1.1f);

                float fadeOut = 0.1f;
                float colorProgress = progress <= fadeOut ? MathF.Pow(1 - factor.X, 1f) : MathF.Pow(factor.X, 1f);
                float alphaProgress = progress <= fadeOut ? progress * 10 - 1 : -progress * 2 + 1;
                float alpha = MathHelper.Clamp(colorProgress + alphaProgress, 0, 1);
                Color resultColor = Color.Lerp(Color.Transparent, lerpColor, alpha);

                return resultColor * 1;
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

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;

            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["uTime"].SetValue(2);
            effect.Parameters["repeats"].SetValue(-1);
            effect.Parameters["verticalFlip"].SetValue(SwingType * Projectile.spriteDirection == 1);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}

