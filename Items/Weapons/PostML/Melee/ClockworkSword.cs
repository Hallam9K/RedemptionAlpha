using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Tooltips;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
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
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class ClockworkSword : ModItem
    {
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Item.damage = 1000;
            Item.DamageType = DamageClass.Melee;
            Item.width = 52;
            Item.height = 54;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 20, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.UseSound = null;
            Item.autoReuse = true;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shoot = ProjectileType<ClockworkSword_Hold>();
            Item.shootSpeed = 10;

            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ParryTooltipBuff>());
            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
        }
        public override bool MeleePrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player Player)
        {
            return Player.ownedProjectileCounts[ProjectileType<ClockworkSword_Hold>()] <= 0;
        }
        public bool Parried;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, player.position);
                Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkSword_Parry>(), damage, knockback, player.whoAmI);
            }
            else
            {
                if (Parried)
                {
                    Parried = false;
                    SoundEngine.PlaySound(CustomSounds.Swing1, player.position);
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkSword_Hold>(), damage, knockback, player.whoAmI, 1);
                }
                else
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkSword_Hold>(), damage, knockback, player.whoAmI);
            }
            return false;
        }
        public override void AddRecipes()
        {
        }
    }
    public class ClockworkSword_Hold : TrueMeleeProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[2];
        public float[] oldrot = new float[10];
        public Vector2[] oldPos = new Vector2[10];
        public float startRotation;
        public Vector2 positionVector;
        public float progress;
        private float length;
        private float origScale;
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/ClockworkSword_Proj";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 110;
            Projectile.height = 110;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;

            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 600f;
            Projectile.usesOwnerMeleeHitCD = true;

            Projectile.noEnchantmentVisuals = true;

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
        public bool parried;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                Projectile.spriteDirection = Owner.direction;
                maxTime = SetUseTime(Owner.HeldItem.useTime);
                Projectile.scale = Owner.GetAdjustedItemScale(Owner.HeldItem);
                origScale = Projectile.scale;
            }

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            if (Projectile.ai[1] == 0)
            {
                progress = MathHelper.Clamp(Timer / (maxTime * Projectile.MaxUpdates), 0, 1);
                if (Projectile.ai[0] == 1)
                {
                    Projectile.frame = 6;
                    progress = 1;
                }
                if (Projectile.OwnedLocally)
                {
                    Projectile.velocity = armCenter.DirectionTo(Main.MouseWorld);
                    Projectile.netUpdate = true;
                }

                if (++Projectile.frameCounter > 2 * Projectile.MaxUpdates)
                {
                    Projectile.frameCounter = 0;
                    SoundEngine.PlaySound(CustomSounds.WindUpShort.WithVolumeScale(0.2f), Owner.position);
                    if (++Projectile.frame >= 6)
                        Projectile.frame = 6;
                }

                startRotation = Projectile.velocity.ToRotation();
                Owner.ChangeDir(Projectile.velocity.X > 0 ? 1 : -1);
                Projectile.spriteDirection = Owner.direction;

                Projectile.scale = origScale;
                length = 70f * Projectile.scale * (1 + Projectile.frame / 12f) * (1f + Projectile.ai[0] * 0.5f);

                Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuadOut.Ease(progress), MathHelper.ToRadians(140), MathHelper.ToRadians(160));
                positionVector = Projectile.rotation.ToRotationVector2() * length;

                if (!Owner.channel || progress >= 1)
                {
                    Projectile.alpha = 0;
                    Projectile.ai[1] = 1;
                    Timer = -1;

                    Projectile.netUpdate = true;
                }
                Timer++;
            }

            if ((int)Projectile.ai[1] == 1)
            {
                var startAngle = MathHelper.Lerp(140, 160, Projectile.frame / 6f);
                progress = Timer / (maxTime * Projectile.MaxUpdates);

                Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseCubicOut.Ease(progress), MathHelper.ToRadians(startAngle), MathHelper.ToRadians(-160));
                positionVector = Projectile.rotation.ToRotationVector2() * length;

                Projectile.friendly = progress <= .8f;

                if (Projectile.friendly)
                {
                    if (Timer % 2 == 0)
                    {
                        Vector2 tip = armCenter + positionVector * (0.4f + (0.6f + Projectile.ai[0] * 0.5f) * Main.rand.NextFloat());
                        Vector2 vel = positionVector.SafeNormalize(default).RotatedBy(1.57f * Projectile.spriteDirection);

                        Dust d = Dust.NewDustPerfect(tip, DustID.FireworksRGB, vel * 3, 100, Color.Lerp(Color.Gold, Color.White, Main.rand.NextFloat() * 0.3f), 0.4f);
                        d.fadeIn = 0.3f + Main.rand.NextFloat() * 0.15f;
                        d.noGravity = true;
                    }
                    if (Projectile.ai[0] == 1)
                    {
                        Vector2 pos = armCenter + positionVector * 1.1f;
                        Vector2 vel = positionVector.SafeNormalize(default).RotatedBy(1.57f * Projectile.spriteDirection);
                        Dust d2 = Dust.NewDustPerfect(pos, DustType<DustSpark2>(), vel.RotatedBy(-0.2f * Projectile.spriteDirection) * 3, 255, Color.OrangeRed, 1.5f);
                        d2.fadeIn = 5;
                    }
                }

                if ((int)Timer == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item71, Owner.position);
                    if (Projectile.OwnedLocally && Projectile.ai[0] == 1)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), armCenter, Projectile.velocity * 10, ProjectileType<CogworkSword_Slash>(), Projectile.damage * 3, Projectile.knockBack, Projectile.owner);
                }
                if (progress >= 1)
                {
                    if (parried && Owner.HeldItem.ModItem is ClockworkSword sword)
                        sword.Parried = true;

                    Projectile.Kill();
                }
                if (Projectile.OwnedLocally && Main.mouseRight && Main.mouseRightRelease)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, Owner.position);
                    Projectile.NewProjectile(Owner.GetSource_ItemUse(Owner.HeldItem), Owner.Center, Vector2.Zero, ProjectileType<ClockworkSword_Parry>(), 0, 0, Owner.whoAmI);
                    Projectile.Kill();
                }
                TrailSetUp();
                Timer++;
            }
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - MathHelper.PiOver2);

            Projectile.Center = armCenter + positionVector * 0.5f;

            if (Timer == 2)
            {
                Projectile.alpha = 0;
                for (int k = oldPos.Length - 1; k >= 0; k--)
                {
                    oldPos[k] = positionVector;
                    oldrot[k] = Projectile.rotation;
                }
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
            }
            oldPos[0] = positionVector;
            oldrot[0] = Projectile.rotation;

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
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 hitboxPos = armCenter + positionVector * 0.6f;
            float hitboxLength = length * 2 * 0.4f;
            Projectile.Redemption().swordHitbox = new((int)(hitboxPos.X - hitboxLength / 2), (int)(hitboxPos.Y - hitboxLength / 2), (int)hitboxLength, (int)hitboxLength);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[0] == 1)
            {
                modifiers.ScalingBonusDamage += !Owner.HasBuff(BuffID.ParryDamageBuff) ? 4f : 1f;
                return;
            }
            if (Projectile.frame > 0 && !Owner.HasBuff(BuffID.ParryDamageBuff))
                modifiers.FinalDamage *= 1 + (Projectile.frame / 4f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotatedBy(1.57f * Owner.direction) * 80, 1f, Color.LightYellow, 12);
            for (int i = 0; i < 5; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.4f, 0.4f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(Owner.Center);
                Vector2 position = target.Center - direction * 30;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 16, .8f, Color.LightYellow.WithAlpha(0));
            }
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Owner.Center;
                Vector2 lineEnd = Owner.Center + positionVector;
                Utils.PlotTileLine(lineStart, lineEnd, 30 * Projectile.scale, cut);
            }
        }
        public override bool? CanCutTiles() => true;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Owner.Center;
            Vector2 lineEnd = Owner.Center + positionVector;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 90 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 7, 0, Projectile.frame);
            Vector2 drawOrigin = Projectile.spriteDirection == 1 ? new(rect.Height / 2, rect.Height / 2) : new(rect.Width - rect.Height / 2, rect.Height / 2);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + Projectile.rotation.ToRotationVector2() * 90f * Projectile.scale;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);

            if (Projectile.ai[0] == 1)
            {
                DrawTrail();

                Texture2D glow = Request<Texture2D>(Texture + "2").Value;
                Rectangle glowRect = glow.Frame();
                Vector2 glowOrigin = Projectile.spriteDirection == 1 ? new(glowRect.Height / 2, glowRect.Height / 2) : new(glowRect.Width - glowRect.Height / 2, glowRect.Height / 2);
                drawPos = armCenter + Projectile.rotation.ToRotationVector2() * 100f * Projectile.scale;
                rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
                float opacity = BaseUtility.MultiLerp(progress, 1, 1, 0);
                Main.EntitySpriteDraw(glow, drawPos - Main.screenPosition, null, Projectile.GetAlpha(lightColor) * opacity * Projectile.ai[0], rotation, glowOrigin, Projectile.scale, effects, 0);
            }
            return false;
        }
        public void MakeDust()
        {
        }
        #region draw trail
        private Color baseColor = Color.Orange;
        private Color endColor = Color.OrangeRed;

        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private readonly int trailLength = 20;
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
                    trailCache.Add(armCenter + trailVector[i] * 1.1f);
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
                float opacity = BaseUtility.MultiLerp(EaseFunction.EaseCubicOut.Ease(progress), 0, 1, 0);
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
            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["horizontalFlip"]?.SetValue(false);
            effect.Parameters["minimumDistanceFromCenter"]?.SetValue(2f);
            effect.Parameters["squishToEdgeFactor"]?.SetValue(1);
            effect.Parameters["squishPowerInverse"]?.SetValue(0.75f);
            effect.Parameters["tipColor"]?.SetValue(new Vector4(1, 1, 1, 0));
            effect.Parameters["interpolantStart"]?.SetValue(0);
            effect.Parameters["interpolantEnd"]?.SetValue(1f);
            effect.Parameters["intensity"]?.SetValue(0.5f);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        #endregion
    }
    public class ClockworkSword_Parry : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];

        private float glow = 1;
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/ClockworkSword";
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 90;
            Projectile.noEnchantmentVisuals = true;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.timeLeft = 40;
        }
        public override bool? CanHitNPC(NPC target) => false;
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Projectile.spriteDirection = Owner.direction;
            bool parryActive = false;
            if (Owner.whoAmI == Projectile.owner)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        if (Owner.immune)
                            Projectile.ai[1] = 100;

                        if (Projectile.ai[1]++ <= Owner.Redemption().parryDuration)
                        {
                            parryActive = true;
                            ProjHelper.Parry(Projectile, Owner);
                        }
                        else if (glow > 0)
                            glow -= 0.3f;

                        if (Owner.Redemption().parried && Projectile.ai[1] < 100)
                        {
                            Owner.channel = false;
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 60);
                            glow = 1;
                            Projectile.timeLeft = 40;
                            Projectile.ai[0] = 1;
                            Projectile.ai[1] = 0;
                        }
                        break;
                    case 1:
                        if (Projectile.ai[1]++ == 0)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Reflect, Owner.position);

                            Owner.RedemptionScreen().ScreenShakeIntensity = 6;
                            Owner.AddBuff(BuffID.ParryDamageBuff, 120);
                            RedeDraw.SpawnExplosion(Vector2.Lerp(Owner.Center, Projectile.Center, 2), Color.White, shakeAmount: 0, scale: 1f, noDust: true, rot: Main.rand.NextFloat(MathHelper.PiOver4, 3 * MathHelper.PiOver4), tex: "Redemption/Textures/SwordClash");
                            DustHelper.DrawCircle(Vector2.Lerp(Owner.Center, Projectile.Center, 2), DustID.SilverCoin, 1, 4, 4, nogravity: true);
                        }
                        if (Projectile.ai[1] >= 5)
                        {
                            if (Owner.HeldItem.ModItem is ClockworkSword sword)
                                sword.Parried = true;
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + new Vector2(20 * Owner.direction, -8);
            Projectile.rotation = -0.1f * Owner.direction;

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = 0;
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, null, Color.LightBlue * Projectile.Opacity * glow, Projectile.rotation, origin, Projectile.scale, spriteEffects, Projectile.Opacity * glow);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
        }
    }
    public class CogworkSword_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.localAI[0];
        public float maxTime;
        public float opacityAlt;
        public override string Texture => "Redemption/Textures/BladeSwing";
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.localNPCHitCooldown = -1;

            Projectile.timeLeft = 60;
            maxTime = 60;
            Projectile.extraUpdates = 2;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            float progress = Timer / maxTime;
            opacityAlt = MathF.Sin(MathHelper.Pi * progress);
            if (progress < 0.5f)
            {
                if (Main.rand.NextBool())
                {
                    Vector2 unitVel = Projectile.velocity.SafeNormalize(default) * Projectile.scale;
                    Vector2 position = Projectile.Center + unitVel * 200 * Main.rand.NextFloat() + unitVel.RotatedBy(1.57f) * 200f * Main.rand.NextFloat();
                    int dustId = Projectile.ai[1] == 0 ? DustID.Sandnado : DustID.MushroomSpray;
                    Dust dust = Dust.NewDustPerfect(position, dustId, Projectile.velocity * 2, Scale: 2);
                    dust.noGravity = true;
                    position = Projectile.Center + unitVel * 200 * Main.rand.NextFloat() + unitVel.RotatedBy(-1.57f) * 200f * Main.rand.NextFloat();
                    dust = Dust.NewDustPerfect(position, dustId, Projectile.velocity * 2, Scale: 2);
                    dust.noGravity = true;
                }
            }
            if (progress > 0.5f)
            {
                Projectile.velocity *= 0.94f;
            }
            Timer++;
        }
        public override void CutTiles()
        {
            Vector2 vector2 = (Projectile.rotation - (float)Math.PI / 4f).ToRotationVector2() * 60f * Projectile.scale;
            Vector2 vector3 = (Projectile.rotation + (float)Math.PI / 4f).ToRotationVector2() * 60f * Projectile.scale;
            float num2 = 60f * Projectile.scale;
            Utils.PlotTileLine(Projectile.Center + vector2, Projectile.Center + vector3, num2, DelegateMethods.CutTiles);
        }
        public override bool? CanCutTiles() => true;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float coneLength = 300 * Projectile.scale;
            float maximumAngle = 2;
            if (targetHitbox.IntersectsConeSlowMoreAccurate(Projectile.Center, coneLength, Projectile.rotation, maximumAngle))
            {
                return true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 120, 2, Color.OrangeRed, 8);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel.RotatedBy(1.57f) * 120, 2, Color.OrangeRed, 8);
            for (int i = 0; i < 5; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.4f, 0.4f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 position = target.Center - direction * 30;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 16, .8f, Color.OrangeRed.WithAlpha(0));
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawProj_Excalibur(Projectile);
            return false;
        }
        public void DrawProj_Excalibur(Projectile proj)
        {
            SpriteEffects effects = Owner.direction == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            Asset<Texture2D> asset = TextureAssets.Projectile[proj.type];
            Rectangle rectangle = asset.Frame(1, 4);
            Vector2 origin = rectangle.Size() / 2f;
            Vector2 pos = proj.Center - Main.screenPosition;
            float num = proj.scale * 3;
            float num2 = Timer / maxTime;
            float num3 = Utils.Remap(num2, 0f, 0.4f, 0f, 1f) * Utils.Remap(num2, 0.4f, 1f, 1f, 0f);
            float num4 = 0.975f;
            float fromValue = 0.5f;
            Color color = new(180, 60, 20); //dark color
            Color color2 = new(255, 140, 50); //mid color
            Color color3 = new(255, 153, 62); //main color
            Color color4 = Color.White * num3 * 0.5f;
            color4.A = (byte)(color4.A * (1f - fromValue));
            Color color5 = color4 * fromValue * 0.5f;
            color5.G = (byte)(color5.G * fromValue);
            color5.B = (byte)(color5.R * (0.25f + fromValue * 0.75f));

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 0), color * fromValue * num3, proj.rotation, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 2), color5 * 0.3f, proj.rotation + 0.4f, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 2), color3 * fromValue * num3 * 0.5f, proj.rotation + 0.1f, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 2), color2 * fromValue * num3 * 0.75f, proj.rotation - 0.2f, origin, num * num4, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 3), Color.White * 0.6f * num3, proj.rotation, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 3), Color.White * 0.5f * num3, proj.rotation, origin, num * 0.8f, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, pos, asset.Frame(1, 4, 0, 3), Color.White * 0.4f * num3, proj.rotation, origin, num * 0.6f, effects, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            float dir = Owner.direction * -Projectile.ai[0];
            for (float num5 = 0f; num5 < 8f; num5 += 1f)
            {
                float num6 = proj.rotation + dir * num5 * MathF.PI * -2f * 0.025f + Utils.Remap(num2, 0f, 1f, MathF.PI / 4f, 0) * dir;
                float num7 = num5 / 9f;
                Vector2 drawpos = pos + num6.ToRotationVector2() * (asset.Width() * 0.5f - 6f) * num;
                DrawPrettyStarSparkle(opacityAlt, 0, drawpos, new Color(255, 255, 255, 0) * num3 * num7, color3, num2, 0f, 0.5f, 0.5f, 1f, num6, new Vector2(0f, Utils.Remap(num2, 0f, 1f, 3f, 0f)) * num, Vector2.One * num);
            }
            Vector2 drawpos2 = pos + (proj.rotation + Utils.Remap(num2, 0f, 1f, 0f, MathF.PI / 4f) * dir).ToRotationVector2() * (asset.Width() * 0.5f - 4f) * num;
            DrawPrettyStarSparkle(opacityAlt, 0, drawpos2, new Color(255, 255, 255, 0) * num3 * 0.5f, color3, num2, 0f, 0.5f, 0.5f, 1f, 0f, new Vector2(2f, Utils.Remap(num2, 0f, 1f, 4f, 1f)) * num, Vector2.One * num);
        }
        public static void DrawPrettyStarSparkle(float opacity, SpriteEffects dir, Vector2 drawpos, Color drawColor, Color shineColor, float flareCounter, float fadeInStart, float fadeInEnd, float fadeOutStart, float fadeOutEnd, float rotation, Vector2 scale, Vector2 fatness)
        {
            Texture2D value = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Color color = shineColor * opacity * 0.5f;
            color.A = 0;
            Vector2 origin = value.Size() / 2f;
            Color color2 = drawColor * 0.5f;
            float num = Utils.GetLerpValue(fadeInStart, fadeInEnd, flareCounter, clamped: true) * Utils.GetLerpValue(fadeOutEnd, fadeOutStart, flareCounter, clamped: true);
            Vector2 vector = new Vector2(fatness.X * 0.5f, scale.X) * num;
            Vector2 vector2 = new Vector2(fatness.Y * 0.5f, scale.Y) * num;
            color *= num;
            color2 *= num;
            Main.EntitySpriteDraw(value, drawpos, null, color, MathF.PI / 2f + rotation, origin, vector, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color, 0f + rotation, origin, vector2, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, MathF.PI / 2f + rotation, origin, vector * 0.6f, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, 0f + rotation, origin, vector2 * 0.6f, dir);
        }
    }
}
