using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PreHM;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class AncientTrepinine : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 22;
            Item.height = 22;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 25);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 22;
            Item.useTime = 22;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 24;
            Item.knockBack = 5;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<AncientTrepinine_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 50;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player)
        {
            return player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() >= 1;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<AncientTrepinine_SelfStab>(), damage, knockback, player.whoAmI);
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            }
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FossilOre, 8)
                .AddIngredient<LostSoul>(2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class AncientTrepinine_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[1];

        private float progress;

        private float startRotation;

        private int directionLock;

        private Vector2 positionVectorDraw;

        private Vector2 spawnPoint;

        private Vector2 anchorPoint;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/AncientTrepinine";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().IsSpear = true;

            Projectile.ownerHitCheck = true;
            Projectile.tileCollide = false;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 1;

            InitializeTrail();
        }
        private int maxTime;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(anchorPoint);
            writer.WriteVector2(spawnPoint);
            writer.Write(startRotation);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            anchorPoint = reader.ReadVector2();
            spawnPoint = reader.ReadVector2();
            startRotation = reader.ReadSingle();
        }

        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                directionLock = Owner.direction;
                spawnPoint = Owner.Center;
            }
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.direction = directionLock;
            Projectile.spriteDirection = Owner.direction;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            switch (Projectile.ai[0])
            {
                case 0: //windup
                    progress = Timer / (maxTime * Projectile.MaxUpdates / 2f);
                    if (Timer++ == 0)
                    {
                        startRotation = MathHelper.ToRadians(70);

                        Projectile.netUpdate = true;
                    }
                    else if (progress <= 1)
                    {
                        var modifiedProgress = MathF.Pow(progress, 0.2f) * 0.6f * MathHelper.TwoPi;
                        var x = MathF.Cos(modifiedProgress * -1);
                        var y = MathF.Sin(modifiedProgress * -1);
                        Vector2 ellipse = new(x, y);
                        var result = ellipse.RotatedBy(startRotation);
                        result.X *= Owner.direction;
                        positionVectorDraw = result * 45;
                    }
                    else
                    {
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.2f }, Projectile.position);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.5f, Pitch = -.1f, MaxInstances = 0 }, Projectile.position);

                        Projectile.ai[0] = 1;
                        startRotation = MathHelper.ToRadians(210);
                        Timer = 0;

                        if (Projectile.OwnedLocally)
                        {
                            directionLock = Owner.Center.X - Main.MouseWorld.X < 0 ? 1 : -1;
                            Owner.ChangeDir(directionLock);
                            Owner.SyncControls();
                        }

                        Projectile.netUpdate = true;
                    }

                    if ((int)Timer == 4) Projectile.alpha = 0;
                    break;
                case 1: //slash down
                    TrailSetUp();
                    progress = Timer / (maxTime * Projectile.MaxUpdates * 0.625f);
                    if (Timer++ == 0 && Projectile.OwnedLocally)
                    {
                        var dir = playerCenter.DirectionTo(Main.MouseWorld);
                        spawnPoint = playerCenter + dir.RotatedBy(MathHelper.PiOver2 * -Owner.direction) * 50;
                        Projectile.velocity = spawnPoint.DirectionTo(Main.MouseWorld);
                        DrawParticle(spawnPoint + Projectile.velocity * -100);
                        Projectile.netUpdate = true;
                    }

                    if ((int)Timer == 3 && !Projectile.OwnedLocally)
                        DrawParticle(spawnPoint + Projectile.velocity * -100);

                    if (progress <= 1)
                    {
                        var projectileProgress = MathF.Min(1, progress * 3);
                        anchorPoint = spawnPoint + Projectile.velocity * 100 * (projectileProgress - 0.75f);
                        Projectile.Center = anchorPoint + Projectile.velocity * 150 * projectileProgress;

                        var modifiedProgress = MathF.Min(1, progress * 3f);
                        var angle = modifiedProgress * 0.6f * MathHelper.TwoPi;
                        var x = MathF.Cos(angle);
                        var y = MathF.Sin(angle);
                        Vector2 ellipse = new(x, y);
                        var result = ellipse.RotatedBy(startRotation);
                        result.X *= Owner.direction;
                        positionVectorDraw = result * 45;
                    }

                    if (progress >= 0.05f && progress <= 0.5f)
                        Projectile.friendly = true;
                    else
                        Projectile.friendly = false;
                    if (progress >= 1f) Projectile.Kill();
                    break;
            }
            
            Projectile.rotation = positionVectorDraw.ToRotation();
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVectorDraw.ToRotation() + MathHelper.ToRadians(90) * -1);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.5f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1.0f);
            float width = Projectile.height * Projectile.scale * (3 - 2 * progress);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, width, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.75f) + Main.rand.NextVector2Square(0, 10);
            Vector2 direction = Projectile.velocity.SafeNormalize(default);
            RedeParticleManager.CreateSlashParticle(drawPos, direction * 50, .75f, Color.DarkOrange);
            for (int i = 0; i < 6; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.225f, 0.225f);
                float randomVel = Main.rand.NextFloat(1f, 4f) * -5;
                RedeParticleManager.CreateSharpParticle(drawPos, direction.RotatedBy(randomRotation) * randomVel, 0.65f, Color.DarkOrange.WithAlpha(0), 14, 0.87f, 10, 0.25f);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 basicOffset = centerToHand.RotatedBy(positionVectorDraw.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 dir = positionVectorDraw.SafeNormalize(default);
            Vector2 extraOffset = dir * 25 + dir.RotatedBy(1.57f * Projectile.spriteDirection) * 20;
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 drawPos = drawAnchor + basicOffset + extraOffset - Main.screenPosition;

            float projRotation = Projectile.rotation;
            float rotation = Projectile.spriteDirection == 1 ? projRotation + 3 * MathHelper.PiOver4 : projRotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(Color.White), rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void DrawParticle(Vector2 spawnPos)
        {
            Vector2 direction = Projectile.velocity.SafeNormalize(default);
            for (int i = -1; i < 2; i += 2)
            {
                for (int j = 0; j < 3; j++)
                {
                    float randomRotation = Main.rand.NextFloat(0, 0.25f) * i;
                    float randomVel = Main.rand.NextFloat(1f, 3f) * 10;
                    int time = Main.rand.Next(9, 13);
                    RedeParticleManager.CreateSharpParticle(spawnPos + direction.RotatedBy(randomRotation) * 50, direction.RotatedBy(randomRotation) * randomVel, 0.925f, Color.DarkOrange.WithAlpha(0), time, 0.91f, 10);
                }
            }
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 40;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 dir = Projectile.velocity.SafeNormalize(default);

            if (Projectile.ai[0] == 1)
            {
                cache = new List<Vector2>();

                for (int i = 0; i < NumPoints; i++)
                {
                    cache.Add(anchorPoint);
                }
                for (float i = 0; i < NumPoints; i++)
                {
                    float internalDiv = i / (NumPoints - 1);
                    float modifiedProgress = EaseFunction.EaseCubicOut.Ease(internalDiv);
                    float widthFunction = 60 * modifiedProgress * (1 - modifiedProgress);
                    Vector2 offset = dir.RotatedBy(-0.87f * Projectile.spriteDirection) * widthFunction;
                    Vector2 result = dir * 150 * internalDiv + offset;

                    cache.Add(anchorPoint + result);
                }
                while (cache.Count > NumPoints)
                {
                    cache.RemoveAt(0);
                }
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float widthFunction = BaseUtility.MultiLerp(mult, 15, 0);
                float thickness = 1;
                return widthFunction * thickness;
            },
            factor =>
            {
                Color baseColor = new(255, 140, 1, 255);
                Color endColor = new(255, 140, 1, 255);

                float cp = 1 - factor.X;
                float lp = MathF.Min(2, progress * 3);
                Color lerpColor = BaseUtility.MultiLerpColor(lp + cp - 1, baseColor, endColor, baseColor);

                float opacity = 1;
                if (factor.X <= 0.1f)
                    opacity = factor.X * 10;

                return lerpColor * opacity;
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

            Effect effect = Request<Effect>("Redemption/Effects/TrailNoisyFadeInOut").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Owner.direction);

            Vector2 p = new(1, MathHelper.Clamp(-0.5f + progress * 1.5f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(3);
            effect.Parameters["outlineWidth"]?.SetValue(2);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            Vector2 p2 = new(1, MathHelper.Clamp(-0f + progress * 1f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p2);
            effect.Parameters["flip"]?.SetValue(-Owner.direction);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class AncientTrepinine_SelfStab : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private float progress;

        private float startRotation;

        private float swingProgress;

        private Vector2 positionVector;

        private bool stabbed;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/AncientTrepinine";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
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
            }
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + positionVector;
            Projectile.spriteDirection = Owner.direction;
            progress = Timer / (maxTime * Projectile.MaxUpdates);

            switch (SwingType)
            {
                case 0:
                    if (Timer == 0)
                    {
                        startRotation = MathHelper.ToRadians(0);
                        Projectile.netUpdate = true;
                    }
                    else if (progress <= 1)
                    {
                        swingProgress = MathF.Pow(progress, 0.2f) * 0.25f;
                        var angle = -1 * swingProgress * MathHelper.TwoPi;
                        Vector2 ellipse = new(50 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Projectile.spriteDirection;
                        positionVector = ellipse;
                    }
                    else
                    {
                        SwingType = 1;
                        Timer = -1;
                        Projectile.netUpdate = true;
                    }

                    break;
                case 1:
                    if (progress <= 1)
                    {
                        swingProgress = MathF.Min(progress * 4, 1);
                        var angle = (-0.25f + swingProgress * 0.25f) * MathHelper.TwoPi;
                        Vector2 ellipse = new(50 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Projectile.spriteDirection;
                        positionVector = ellipse;
                    }

                    if (progress >= 1) Projectile.Kill();
                    if (swingProgress >= 1 && !stabbed)
                    {
                        stabbed = true;
                        SelfStab();
                    }

                    break;
            }
            Projectile.rotation = positionVector.ToRotation();
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Timer++;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 handleOffset = positionVector.SafeNormalize(default).RotatedBy(MathHelper.PiOver2 * Owner.direction) * 6;

            float length = SwingType == 0 ? 20 : 5 + 15 * (1 - swingProgress);
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * length;

            float dir = SwingType == 0 ? 4 * MathHelper.PiOver4 : 5 * MathHelper.PiOver4;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + dir : Projectile.rotation + MathHelper.Pi - dir;
            Color alphaColor = Timer >= 1f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale * 0.75f, spriteEffects, 0);
            return false;
        }
        public void SelfStab()
        {
            var direction = positionVector.SafeNormalize(Vector2.UnitX);
            Vector2 drawPos = Owner.RotatedRelativePoint(Owner.MountedCenter);
            for (int i = 0; i < 8; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(2f, 4f);
                Vector2 pos = drawPos - direction.RotatedBy(randomRotation) * 10;
                Vector2 vel = direction.RotatedBy(randomRotation) * randomVel * 24;
                RedeParticleManager.CreateSpeedParticle(pos, vel, 1, new(50, 10, 20, 255), 0.81f, 14);
            }
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(drawPos, DustID.Blood, Scale: 2f);
                d.velocity = direction.RotateRandom(1) * Main.rand.NextFloat(1, 6);
            }
            SoundEngine.PlaySound(SoundID.NPCDeath19, Projectile.position);
            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-1f);

            if (Projectile.OwnedLocally)
            {
                var p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, RedeHelper.SpreadUp(2), ProjectileID.BookOfSkullsSkull, Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                Main.projectile[p].DamageType = GetInstance<RitualistDaggerClass>();
                Main.projectile[p].netUpdate = true;
            }
        }
    }
}