using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class SacredDagger : ModItem
    {
        public bool alt;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<Bindeklinge>();
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 32;
            Item.value = Item.sellPrice(0, 0, 54, 0);
            Item.rare = ItemRarityID.Blue;

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 45;
            Item.damage = 16;
            Item.knockBack = 4;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<SacredDagger_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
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
    }
    public class SacredDagger_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[2];
        public float Progress => Timer / (maxTime * Projectile.MaxUpdates);

        public Vector2 positionVector;

        public float swingProgress;

        public float startRotation;

        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/SacredDagger";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            trailVector = new Vector2[trailLength];
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(positionVector);
            writer.Write(swingProgress);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = reader.ReadVector2();
            swingProgress = reader.ReadSingle();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = .1f, MaxInstances = 0 }, Projectile.position);

                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                Projectile.spriteDirection = Owner.direction;

                maxTime = Owner.TotalUseTime;

                Projectile.netUpdate = true;
            }

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            switch (SwingType)
            {
                case -1:
                    if (Progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(Progress);
                        float initialRotation = 0.4f;
                        float angle = (swingProgress * -0.7f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(100 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;

                        if (swingProgress < 0.95f)
                        {
                            Vector2 velocity = positionVector;
                            Vector2 drawPos = Projectile.Center + positionVector * -0.1f + new Vector2(Main.rand.NextFloat(-5, 5));
                            Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.FireworksRGB, velocity * 0.01f, 100, Color.White, 0.75f);
                            dust1.noGravity = true;
                        }
                    }
                    else
                    {
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 1;
                    TrailSetUp();
                    break;
                case 1:
                    if (Progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(Progress);
                        float initialRotation = 0.6f;
                        float angle = (swingProgress * 0.75f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(150 * MathF.Cos(angle), 40 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;

                        if (swingProgress < 0.95f)
                        {
                            Vector2 velocity = positionVector;
                            Vector2 drawPos = Projectile.Center + positionVector * -0.1f + new Vector2(Main.rand.NextFloat(-5, 5));
                            Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.FireworksRGB, velocity * 0.01f, 100, Color.White, 0.75f);
                            dust1.noGravity = true;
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
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            if (Owner.whoAmI == Main.myPlayer && Owner.GetModPlayer<RitualistPlayer>().daggerEffect > 0)
            {
                for(int i = 0; i < 3; i++)
                {
                    Vector2 spawnOffset = Vector2.UnitY.RotatedBy(i * 6.28 / 3f) * -120;
                    Vector2 spawnDirection = Vector2.UnitY.RotatedBy(i * 6.28 / 3f) * 15f;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center + spawnOffset, spawnDirection, ProjectileType<SacredDagger_Proj>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                }
                Owner.GetModPlayer<RitualistPlayer>().daggerEffect--;
            }

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f) + Main.rand.NextVector2Square(-10, 0);
            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);
            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 40, .6f, Color.LightGoldenrodYellow, 12);
            for (int i = 0; i < 4; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(32f, 48f);
                Vector2 direction = orthoDir * (i > 1 ? 1 : -1);
                RedeParticleManager.CreateSpeedParticle(drawPos - direction * 20, direction.RotatedBy(randomRotation) * randomVel, 0.75f, Color.LightYellow.WithAlpha(0), 0.91f, 14);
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
            DrawDagger(lightColor);
            return false;
        }
        public void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 40;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        #region draw trail
        public Ellipse trail;
        public List<Vector2> trailCache = new();
        public Vector2[] trailVector;
        public int trailLength = 14;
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
            trailVector[0] = positionVector;

            trailCache = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(playerCenter + trailVector[i]);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new(220, 220, 50, 255);
                var opacity = MathHelper.Clamp(2 - 2f * Progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/DaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["squishToEdge"].SetValue(1.5f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.8f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(4);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
