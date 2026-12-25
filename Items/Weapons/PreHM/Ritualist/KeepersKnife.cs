using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Redemption.Globals.Players;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class KeepersKnife : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<SoulScepter>();
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 46;
            Item.height = 36;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 8);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 22;
            Item.useTime = 22;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 60;
            Item.damage = 21;
            Item.crit = 12;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<KeepersKnife_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<NecroticGougeDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<GrimShard>())
                .AddIngredient(ItemID.DemoniteBar, 8)
                .AddTile(TileID.Anvils)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<GrimShard>())
                .AddIngredient(ItemID.CrimtaneBar, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class KeepersKnife_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[2];

        public Vector2 spawnPos;

        public Vector2 positionVector;

        public float progress;

        public float swingProgress;

        public float startRotation;

        public float offset;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/KeepersKnife";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjBlood[Type] = true;
            ElementID.ProjShadow[Type] = true;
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
            Projectile.extraUpdates = 2;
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
            }
            
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            switch (SwingType)
            {
                case 0: //windup
                    if (progress == 0)
                    {
                        startRotation = MathHelper.ToRadians(90 - 90 * Owner.direction);
                        Projectile.netUpdate = true;
                    }
                    else if (progress <= .8f)
                    {
                        swingProgress = MathF.Pow(progress, 0.2f) * 0.4f;
                        float x = MathF.Cos(-1 * swingProgress * MathHelper.TwoPi * Projectile.spriteDirection);
                        float y = MathF.Sin(-1 * swingProgress * MathHelper.TwoPi * Projectile.spriteDirection);
                        Vector2 ellipse = new(x, y);
                        Vector2 result = ellipse.RotatedBy(startRotation);
                        positionVector = result * 50;
                        Projectile.alpha = 0;
                    }
                    else
                    {
                        SwingType = 1;
                        Timer = -1;
                    }
                    break;
                case 1: //slash down
                    if (progress == 0)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Slash2 with { Volume = .5f }, Projectile.position);

                        Owner.itemRotation = MathHelper.ToRadians(-90 * Owner.direction);
                        startRotation = MathHelper.ToRadians(180);
                        Projectile.netUpdate = true;
                    }
                    else if (progress <= 1)
                    {
                        Owner.itemRotation += MathHelper.ToRadians(15 * Owner.direction);

                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float initialRotation = 0;
                        float angle = (swingProgress * 0.75f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(100 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse * 1.2f;

                        if (progress > 0.01f && swingProgress < 0.96f)
                        {
                            Vector2 velocity = positionVector.SafeNormalize(default);
                            for (int i = 0; i < 2; i++)
                            {
                                Vector2 drawPos = Projectile.Center + positionVector * (i * 0.05f - 0.3f) + new Vector2(Main.rand.NextFloat(-25, 25), Main.rand.NextFloat(-25, 25));
                                Dust dust1 = Dust.NewDustPerfect(drawPos + startRotation.ToRotationVector2() * -25, DustID.Blood, velocity * 2f, 0, Color.White, Main.rand.NextFloat(1, 2));
                                dust1.noGravity = false;
                            }
                        }
                        if (swingProgress >= 0.96f)
                        {
                            offset += 1.5f;
                            if (Projectile.ai[1] == 0)
                            {
                                Projectile.ai[1] = 1;
                                Vector2 pos = Owner.Center + Vector2.UnitX * 90 * Owner.direction;
                                Vector2 vel = Vector2.UnitX * Owner.direction;
                                Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<KeepersKnife_AfterImage>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, Projectile.whoAmI);

                                Projectile.netUpdate = true;
                            }
                        }
                    }
                    else
                    {
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 1;
                    TrailSetUp();
                    break;
            }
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
            target.AddBuff(BuffType<NecroticGougeDebuff>(), 600);
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f) + Main.rand.NextVector2Square(-10, 0);
            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);
            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 80, 1f, new Color(139, 20, 20), 8, 255);
            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 80, 2f, new Color(35, 10, 10), 8, 255);
            for (int i = 0; i < 16; i++)
            {
                Dust dust = Dust.NewDustPerfect(drawPos, DustID.Blood, orthoDir * (i - 8), 0, Scale: Main.rand.NextFloat(1f, 2f));
                dust.noGravity = false;
            }
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (NPCLists.Undead.Contains(target.type) || NPCLists.Skeleton.Contains(target.type))
                modifiers.FinalDamage *= 2f;

            modifiers.FinalDamage *= 1 - damageReduction;
            damageReduction += 0.1f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawDagger(lightColor);
            return false;
        }
        public void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset;
            Vector2 handleOffset = positionVector.SafeNormalize(default).RotatedBy(MathHelper.PiOver2 * Owner.direction) * 6;
            Vector2 drawPos = drawAnchor + dirOffset + handleOffset + positionVector.SafeNormalize(default) * 55;

            Color alphaColor = Timer >= 1f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        #region draw trail
        public List<Vector2> cache = new();
        public DanTrail trail;
        public Color baseColor = new(20, 5, 10);
        public Color endColor = new(40, 10, 10);
        public int NumPoints = 200;
        public void TrailSetUp()
        {
            if (Main.netMode != NetmodeID.Server)
            {
                ManageCache();
                ManageTrail();
            }
        }
        public void ManageCache()
        {
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true) + new Vector2(Owner.direction, 0) * offset;

            if (Projectile.ai[0] == 1)
            {
                cache = new List<Vector2>();

                for (int i = 0; i < NumPoints; i++)
                {
                    cache.Add(armCenter);
                }
                for (float i = 0; i < NumPoints; i++)
                {
                    float internalDiv = i / (NumPoints - 1);
                    float modifiedProgress = internalDiv + EaseFunction.EaseQuinticOut.Ease(progress) * .75f - .75f;
                    float initialRotation = 0.15f;
                    float angle = (modifiedProgress * 0.6f + initialRotation) * MathHelper.TwoPi;

                    Vector2 ellipse = new(100 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                    ellipse = ellipse.RotatedBy(startRotation);
                    ellipse.X *= Owner.direction;

                    cache.Add(armCenter + ellipse);
                }
                while (cache.Count > NumPoints)
                {
                    cache.RemoveAt(0);
                }

            }
        }

        public void InitializeTrail()
        {
            float thickness = 120;
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float p = EaseFunction.Linear.Ease(mult);
                float widthFunction = p * (1 - p);
                return widthFunction * thickness;
            },
            factor =>
            {
                Color color1 = new(20, 5, 10);
                Color color2 = new(40, 15, 10);

                float lerpProgress = MathF.Pow(1 - factor.X, 1f);
                Color lerpColor = Color.Lerp(color1 * 2, color1 * 4, lerpProgress);

                float cp = 1 - factor.X;
                float tp = BaseUtility.MultiLerp(swingProgress, 0, 2, 2);
                Color resultColor = BaseUtility.MultiLerpColor(tp + cp - 1f, Color.Transparent, lerpColor);

                float opacity = 1;
                return resultColor * opacity;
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

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_2").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["noiseTexture"]?.SetValue(noise);
            effect.Parameters["flip"]?.SetValue(Projectile.spriteDirection);

            Vector2 p = new(1, MathHelper.Clamp(-0.5f + progress * 1.25f, 0, 1));
            effect.Parameters["progress"]?.SetValue(p);
            effect.Parameters["sharpness"]?.SetValue(3);
            effect.Parameters["outlineWidth"]?.SetValue(1);
            effect.Parameters["opacityBorder"]?.SetValue(0.5f);
            effect.Parameters["noiseRepeat"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["lineColor"]?.SetValue(new Vector4(1, 1, 1, 1));

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class KeepersKnife_AfterImage : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjBlood[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().SpiritScaleMult = 0.5f;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 60;
            Projectile.height = 160;
            Projectile.alpha = 255;

            Projectile.timeLeft = 10;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            Projectile.Center = Main.player[Projectile.owner].Center + Projectile.velocity * (120 - Projectile.timeLeft * 3);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<NecroticGougeDebuff>(), 600);
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (NPCLists.Undead.Contains(target.type) || NPCLists.Skeleton.Contains(target.type))
                modifiers.FinalDamage *= 2f;

            modifiers.FinalDamage *= 1 - damageReduction;
            damageReduction += 0.1f;
        }
    }
}

