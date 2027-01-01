using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class ButterflyKnife : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemNature[Type] = true;
            ElementID.ItemPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 36;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(0, 6, 76);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 36;
            Item.useTime = 36;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 150;
            Item.crit = 20;
            Item.knockBack = 7;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<ButterflyKnife_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 140;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.2f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ButterflyDust)
                .AddIngredient(ItemID.ChlorophyteBar, 9)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class ButterflyKnife_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float AttackState => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public Vector2 PlayerCenter => Owner.RotatedRelativePoint(Owner.MountedCenter);
        public Vector2 positionVector;
        public Vector2 aimVector;
        public float startRotation;
        public float progress;
        public float maxLength = 50;
        public float maxRange = 400;
        public float extraSpin;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/ButterflyKnife";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjNature[Type] = true;
            ElementID.ProjPoison[Type] = true;
        }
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

            Projectile.width = 30;
            Projectile.height = 30;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(startRotation);
            writer.WriteVector2(aimVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            startRotation = reader.ReadSingle();
            aimVector = reader.ReadVector2();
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

            switch (AttackState)
            {
                case 0:
                    if (Timer < maxTime * Projectile.MaxUpdates / 2)
                    {
                        if (Projectile.OwnedLocally)
                        {
                            aimVector = (Main.MouseWorld - PlayerCenter).SafeNormalize(Vector2.Zero);
                            Owner.direction = Main.MouseWorld.X > PlayerCenter.X ? 1 : -1;
                            Owner.itemRotation = MathF.Atan2(aimVector.Y * Projectile.direction, aimVector.X * Projectile.direction);
                            Owner.SyncControls();
                            Projectile.netUpdate = true;
                        }
                        positionVector = aimVector.RotatedBy(startRotation) * 15f;
                        extraSpin += 0.3f;
                    }
                    else
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);

                        extraSpin = 0;
                        Timer = -1;
                        AttackState = 1;
                        Projectile.friendly = true;
                        Projectile.netUpdate = true;
                        for (int i = 1; i < 5; i++)
                        {
                            Vector2 pos = Projectile.Center + positionVector * i * Main.rand.NextFloat(5, 6);
                            Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(2, 4), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                            float scale = Main.rand.NextFloat(0.15f, 0.3f);
                            float opacity = Main.rand.NextFloat(0.7f, 8f);
                            float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                            int maxTime = Main.rand.Next(40, 60);
                            RedeParticleManager.CreateSimpleStarParticle(pos, direction.RotateRandom(0.1f), scale, Color.BlueViolet.WithAlpha(0), opacity, slowdown, maxTime);

                            direction = RedeHelper.PolarVector(Main.rand.Next(2, 4), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                            scale = Main.rand.NextFloat(0.15f, 0.3f);
                            opacity = Main.rand.NextFloat(0.7f, 0.8f);
                            slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                            maxTime = Main.rand.Next(40, 60);
                            RedeParticleManager.CreateSimpleStarParticle(pos, direction.RotateRandom(0.1f), scale, Color.LightBlue.WithAlpha(0), opacity, slowdown, maxTime);
                        }
                    }
                    break;
                case 1:
                    progress = Timer / (maxTime * Projectile.MaxUpdates * 0.75f);
                    if (progress <= 1)
                    {
                        float x = EaseFunction.EaseQuinticOut.Ease(progress);
                        float modifiedProgress = BaseUtility.MultiLerp(x, 1, 1, 0);
                        float Length = MathF.Max(15, maxLength * modifiedProgress);
                        positionVector = aimVector * Length;
                        Projectile.scale = MathHelper.Lerp(1, 1.5f, modifiedProgress);

                        float trailProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float trailLength = MathF.Max(15, maxLength * trailProgress);
                        trailPositionVector = aimVector * trailLength;

                        Projectile.friendly = x < 0.98f;
                    }
                    else
                    {
                        Projectile.Kill();
                    }
                    Owner.itemRotation -= MathHelper.ToRadians(-15f * Owner.direction);
                    TrailSetUp();
                    break;
            }
            if (Timer++ > 1)
                Projectile.alpha = 0;

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = PlayerCenter + positionVector;
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Vector2.Lerp(PlayerCenter, Projectile.Center, 0.1f);
                Vector2 lineEnd = Vector2.Lerp(PlayerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(PlayerCenter, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(PlayerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                Color col = new Color(150, 50, 255);
                RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2f, col.WithAlpha(0));

                Vector2 dir = positionVector.SafeNormalize(default);
                Vector2 orthoDir = dir.RotatedBy(1.57f);
                orthoDir = orthoDir.RotatedByRandom(0.2f);
                RedeParticleManager.CreateSlashParticle(drawPos, dir * 120, .8f, col, 8);
                for (int i = 0; i < 4; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                    float randomVel = Main.rand.NextFloat(32f, 48f);
                    Vector2 direction = orthoDir * (i > 1 ? 1 : -1);
                    RedeParticleManager.CreateSpeedParticle(drawPos - direction * 20, direction.RotatedBy(randomRotation) * randomVel, 1.5f, col.WithAlpha(0), 0.91f, 14);
                }
                return true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.OwnedLocally)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Main.rand.NextVector2FromRectangle(target.Hitbox), Vector2.Zero, ProjectileType<ButterflyKnife_Scale>(), (int)(Projectile.damage * .6f), Projectile.knockBack, Projectile.owner, target.whoAmI);
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 1 - damageReduction;
            damageReduction += 0.1f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawDagger(ref lightColor);

            if (AttackState is 1)
            {
                DrawTrail();
                if (Timer > 2)
                    DrawSlash();
            }
            return false;
        }
        public void DrawSlash()
        {
            Texture2D texture = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Rectangle rect = texture.Frame(1, 1);
            Vector2 origin = rect.Size() / 2;
            Color slashColor = new Color(255, 150, 220);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (float i = 0; i <= 1f; i += 0.025f)
            {
                Vector2 lineStart = Vector2.Lerp(PlayerCenter, Projectile.Center, 0.5f);
                Vector2 lineEnd = Vector2.Lerp(PlayerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
                Vector2 drawPos = Vector2.Lerp(lineStart, lineEnd, i);

                float x = EaseFunction.EaseQuinticOut.Ease(progress);
                float fadeOut = BaseUtility.MultiLerp(x, 1, 0);
                Vector2 scale = new Vector2(0.5f, 0.5f) * Projectile.scale;

                Main.spriteBatch.Draw(texture, drawPos - Main.screenPosition, null, slashColor * fadeOut * 0.3f, Projectile.rotation + MathHelper.PiOver2, origin, scale * 2, 0, 0);
                Main.spriteBatch.Draw(texture, drawPos - Main.screenPosition, null, slashColor * fadeOut, Projectile.rotation + MathHelper.PiOver2, origin, scale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        private void DrawDagger(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = texture.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            float rotation = extraSpin + (Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4);
            Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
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
            trailAnchorPoint = PlayerCenter + trailPositionVector;

            Vector2 dir = positionVector.SafeNormalize(default);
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
                return BaseUtility.MultiLerp(factor, 50, 0);
            },
            factor =>
            {
                Color trailColor = new Color(200, 100, 220, 255);
                float x = EaseFunction.EaseQuinticOut.Ease(progress);
                float modifiedProgress = BaseUtility.MultiLerp(x, 1, 0);
                float opacity = modifiedProgress;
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
            Effect effect = Request<Effect>("Redemption/Effects/Spiral").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //c Trail_3 Trail_2 StreakLightning
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_8").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1);
            effect.Parameters["intensity"]?.SetValue(3);
            trail?.Render(effect);

            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
