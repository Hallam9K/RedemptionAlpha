using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class XenomiteSecespita : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<CystlingSummon>();
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(0, 4);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 32;
            Item.crit = 12;
            Item.knockBack = 6;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<XenomiteSecespita_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 66;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<XenomiteShard>(), 16)
                .AddIngredient(ItemType<LostSoul>(), 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class XenomiteSecespita_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float AttackState => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float Progress => ref Projectile.ai[2];

        public Vector2 playerCenter => Owner.RotatedRelativePoint(Owner.MountedCenter);

        public Vector2 startVector;

        public float startRotation;

        public const float maxLength = 60;

        public const float maxRange = 250;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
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

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.alpha = 255;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            InitializeTrail();
        }
        private int maxTime;

        public override bool PreAI()
        {
            if (maxTime <= 0)
                maxTime = CombinedHooks.TotalUseTime(Owner.itemTime, Owner, Owner.HeldItem);

            return true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write((short)maxTime);
            writer.WriteVector2(startVector);
            writer.Write(startRotation);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            maxTime = reader.ReadInt16();
            startVector = reader.ReadVector2();
            startRotation = reader.ReadSingle();
        }

        public override void AI()
        {
            if (maxTime > 0 || Owner.itemTime < 2)
            {
                Owner.itemTime = 2;
                Owner.itemAnimation = 2;
            }

            Owner.heldProj = Projectile.whoAmI;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Progress = Timer / (maxTime * Projectile.MaxUpdates);

            switch ((int)AttackState)
            {
                case 0:
                    if (Owner.whoAmI == Main.myPlayer)
                    {
                        Owner.direction = Main.MouseWorld.X > Owner.Center.X ? 1 : -1;
                        if (Owner.direction != Owner.oldDirection)
                            NetMessage.SendData(MessageID.PlayerControls, number: Owner.whoAmI);
                    }

                    if (Timer < maxTime / 2f)
                    {
                        if (Owner.whoAmI == Main.myPlayer)
                        {
                            startVector = RedeHelper.PolarVector(1, (Main.MouseWorld - playerCenter).ToRotation());
                            Projectile.velocity = startVector * 15;

                            Projectile.netUpdate = true;
                        }
                        Owner.itemRotation = MathHelper.ToRadians(-30f * Owner.direction);
                    }
                    else
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);

                        Timer = -1;
                        AttackState = 1;

                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (Progress <= 1)
                    {
                        var x = EaseFunction.EaseQuinticOut.Ease(Progress);
                        float modifiedProgress = BaseUtility.MultiLerp(x, 1, 1, 0);
                        float Length = MathF.Max(15, maxLength * modifiedProgress);
                        Projectile.velocity = startVector * Length;
                        Projectile.scale = MathHelper.Lerp(1, 1.5f, modifiedProgress);

                        var trailProgress = EaseFunction.EaseQuinticOut.Ease(Progress);
                        float trailLength = MathF.Max(15, maxLength * trailProgress);
                        trailPositionVector = startVector * trailLength;

                        Projectile.friendly = x < 0.98f;
                        if ((int)Timer == 3 && Owner.whoAmI == Main.myPlayer)
                        {
                            Vector2 pos = Projectile.Center + startVector * 50;
                            Vector2 vel = startVector * Main.rand.NextFloat(4, 6);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<XenomiteSecespita_Proj>(), (int)(Projectile.damage * .75f), Projectile.knockBack / 2, Projectile.owner);
                        }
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

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Center = playerCenter + Projectile.velocity;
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
            Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                RedeParticleManager.CreateDaggerSlashParticle(drawPos, Vector2.Zero, 1, Color.LightGreen, 298);
                RedeParticleManager.CreateSlashParticle(drawPos, startVector.RotatedByRandom(0.2f) * 60, .6f, Color.LightGreen, 8);
                for (int i = 0; i < 4; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                    float randomVel = Main.rand.NextFloat(2f, 4f);
                    Vector2 direction = lineStart.DirectionTo(lineEnd);
                    RedeParticleManager.CreateSpeedParticle(drawPos, direction.RotatedBy(randomRotation) * randomVel * 12, 0.8f, Color.LightGreen.WithAlpha(0), 0.91f, 14);
                }
                return true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            damageReduction += 0.1f;
            modifiers.FinalDamage *= (1 - damageReduction);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DaggerDraw(ref lightColor);
            if (AttackState is 1)
            {
                DrawTrail();
            }
            return false;
        }
        public void DaggerDraw(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/PreHM/Ritualist/XenomiteSecespita").Value;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            var drawOrigin = new Vector2(texture.Width, texture.Height) / 2f;
            Vector2 drawPos = Projectile.Center;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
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

            var dir = Projectile.velocity.SafeNormalize(default);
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
                float widthFunction = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(mult), 10, 1);
                return widthFunction;
            },
            factor =>
            {
                Color baseColor = new(70, 210, 140, 255);
                Color endColor = new(50, 150, 90, 255);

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

            Vector2 p = new(1, MathHelper.Clamp(-0f + Progress * 2f, 0, 1));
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
}
