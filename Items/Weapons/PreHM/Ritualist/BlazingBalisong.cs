using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Redemption.Globals.Players;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class BlazingBalisong : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 30;
            Item.height = 32;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 52;
            Item.crit = 12;
            Item.knockBack = 7;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<BlazingBalisong_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 100;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.3f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddIngredient(ItemType<ObsidianTecpatl>())
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class BlazingBalisong_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float AttackState => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];

        public Vector2 playerCenter;

        public Vector2 positionVector;

        public Vector2 startVector;

        public float startRotation;

        public float progress;

        public float maxLength = 60;

        public float maxRange = 250;

        public float extraSpin;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/BlazingBalisong";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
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

            Projectile.penetrate = 4;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            Utils.WriteVector2(writer, startVector);
            writer.Write(startRotation);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            startVector = Utils.ReadVector2(reader);
            startRotation = reader.ReadSingle();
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

            playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            switch (AttackState)
            {
                case 0:
                    if (Projectile.OwnedLocally)
                    {
                        Owner.direction = Main.MouseWorld.X > playerCenter.X ? 1 : -1;
                        Owner.SyncControls();
                    }
                    
                    if (Timer < maxTime * Projectile.MaxUpdates)
                    {
                        if (Projectile.OwnedLocally)
                        {
                            startVector = (Main.MouseWorld - playerCenter).SafeNormalize(Vector2.Zero);
                            Projectile.netUpdate = true;
                        }

                        positionVector = startVector.RotatedBy(startRotation) * 15f;
                        Owner.itemRotation = MathF.Atan2(startVector.Y * Projectile.direction, startVector.X * Projectile.direction);
                        extraSpin += 0.3f;
                    }
                    else
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);

                        Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);

                        extraSpin = 0;
                        Timer = -1;
                        AttackState = 1;

                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (progress <= 1)
                    {
                        float x = EaseFunction.EaseQuinticOut.Ease(progress);
                        float modifiedProgress = BaseUtility.MultiLerp(x, 1, 1, 0);
                        float Length = MathF.Max(15, maxLength * modifiedProgress);
                        positionVector = startVector * Length;
                        Projectile.scale = MathHelper.Lerp(1, 1.5f, modifiedProgress);

                        float trailProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float trailLength = MathF.Max(15, maxLength * trailProgress);
                        trailPositionVector = startVector * trailLength;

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
            Projectile.Center = playerCenter + positionVector;

            Lighting.AddLight(Projectile.Center, 0.5f, 0, 0);
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0.1f);
                Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 260);
            if (Main.rand.NextBool(2) && Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center, Vector2.Zero, ProjectileType<HellfireCharge_Proj>(), Projectile.damage / 3, Projectile.knockBack, Main.myPlayer, target.whoAmI);
            }

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2f, Color.OrangeRed.WithAlpha(0));

            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir * 70, .6f, Color.OrangeRed, 8);
            for (int i = 0; i < 4; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(32f, 48f);
                Vector2 direction = orthoDir * (i > 1 ? 1 : -1);
                RedeParticleManager.CreateSpeedParticle(drawPos - direction * 20, direction.RotatedBy(randomRotation) * randomVel, 0.75f, Color.OrangeRed.WithAlpha(0), 0.91f, 14);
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
            DrawDagger(ref lightColor);

            if (AttackState is 1)
            {
                DrawTrail(); 
                if(Timer > 2)
                    DrawSlash();
            }
            return false;
        }
        public void DrawSlash()
        {
            Texture2D texture = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Rectangle rect = texture.Frame(1, 1);
            Vector2 origin = rect.Size() / 2;
            Color slashColor = new Color(255, 150, 100);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (float i = 0; i <= 1f; i += 0.025f)
            {
                Vector2 lineStart = Vector2.Lerp(playerCenter, Projectile.Center, 0.5f);
                Vector2 lineEnd = Vector2.Lerp(playerCenter, Projectile.Center, maxRange / maxLength - 0.1f);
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
            trailAnchorPoint = playerCenter + trailPositionVector;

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
                return BaseUtility.MultiLerp(factor, 30, 0);
            },
            factor =>
            {
                Color trailColor = new Color(255, 200, 100, 255);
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
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/Spiral").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //c Trail_3 Trail_2 StreakLightning
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_8").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.03f);
            effect.Parameters["repeats"]?.SetValue(1);
            effect.Parameters["intensity"]?.SetValue(3);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
