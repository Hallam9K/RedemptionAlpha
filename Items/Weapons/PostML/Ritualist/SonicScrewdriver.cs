using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Items.Materials.PreHM;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Redemption.Globals.Players;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class SonicScrewdriver : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 20);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 6;
            Item.useTime = 6;
            Item.UseSound = SoundID.Item1 with { Pitch = -0.5f };
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 75;
            Item.damage = 90;
            Item.knockBack = 3;
            Item.noUseGraphic = false;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<SonicScrewdriver_Slash>();
            
            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool MeleePrefix() => false;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int dir = Main.rand.NextBool() ? 1 : -1;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, dir);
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
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient<LostSoul>(6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class SonicScrewdriver_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public ref float SlashType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];
        private Vector2 spawnPos;
        private Vector2 positionVector;

        private float progress;

        private float startRotation;

        private float slashDir;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/SonicScrewdriver";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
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
            Projectile.extraUpdates = 2;

            trailVector = new Vector2[NumPoints];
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
        private float randDist;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                spawnPos = Owner.RotatedRelativePoint(Owner.MountedCenter);
                slashDir = Main.rand.NextFloat(-MathHelper.PiOver4 * 0.5f, MathHelper.PiOver4 * 0.5f);
                randDist = Main.rand.Next(50);

                Projectile.spriteDirection = Owner.direction;
                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
            }
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 anchorPoint = Owner.RotatedRelativePoint(Owner.MountedCenter) + Projectile.velocity * 100;
            progress = Timer / (maxTime * 5 * Projectile.MaxUpdates);

            if (progress <= 1)
            {
                var modifiedProgress = EaseFunction.EaseQuadOut.Ease(progress);
                var angle = (1 * modifiedProgress + 0.6f) * MathHelper.TwoPi * SlashType;
                var x = (300 - randDist) * MathF.Cos(angle);
                var y = (50 + randDist) * MathF.Sin(angle);

                Vector2 ellipse = new(x, y);
                ellipse = ellipse.RotatedBy(startRotation + slashDir);
                ellipse.X *= Projectile.spriteDirection;
                positionVector = ellipse;
                Projectile.friendly = modifiedProgress < 0.6f;
            }

            if (progress > 1)
            {
                Projectile.Kill();
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = anchorPoint + positionVector;

            Timer++;

            TrailSetUp();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, randVel, 3, Color.LightGreen.WithAlpha(0));
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 120, 1.25f, Color.LightGreen, 12);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 drawPos = Projectile.Center - positionVector * 0.15f;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            float alphaProgress = MathHelper.Lerp(1, 0, MathHelper.Min(progress * 4f - 1, 1));
            Color alphaColor = Timer > 2 ? Projectile.GetAlpha(Color.White) with { A = 0 } * alphaProgress : Color.Transparent;

            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, rect, alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #region Trail
        private List<Vector2> cache = new();
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private Ellipse trail;
        private int NumPoints = 30;
        public void ManageCache()
        {
            Vector2 anchorPoint = Owner.RotatedRelativePoint(Owner.MountedCenter) + Projectile.velocity * 100;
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
                    trailCache.Add(anchorPoint + trailVector[i]);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 anchorPoint = Owner.RotatedRelativePoint(Owner.MountedCenter) + Projectile.velocity * -100;
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color1 = new(150, 255, 255, 255);
                Color color2 = new(0, 0, 0, 0);
                float lerpProgress = MathF.Pow(factor.X, 1f);
                Color lerpColor = Color.Lerp(color1, color2, EaseFunction.EaseQuinticIn.Ease(lerpProgress));

                Color color = new(150, 255, 255, 255);
                float opacity = MathHelper.Clamp(2 - 3f * progress, 0, 1);

                float colorFunction = factor.X >= progress * 2f ? 0 : 1 - progress * 2f + factor.X;
                Color resultColor = Color.Lerp(Color.Transparent, lerpColor, colorFunction);
                if (factor.X <= 0.01f)
                    opacity = 0;
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), anchorPoint);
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
            effect.Parameters["minimumDistanceFromCenter"].SetValue(0.5f + progress * 1.5f);
            effect.Parameters["squishToEdgeFactor"].SetValue(1.5f + progress);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.5f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(1.5f);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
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
        #endregion
    }
}
