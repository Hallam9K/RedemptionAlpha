using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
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
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class HoloWrench : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<LightningRod>();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 30;
            Item.height = 32;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4, 50);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 200;
            Item.damage = 72;
            Item.crit = 12;
            Item.knockBack = 8;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<HoloWrench_Slash>();
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() >= 0.5f && player.ownedProjectileCounts[ProjectileType<HoloWrench_Sentry>()] < 4;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                SoundEngine.PlaySound(SoundID.Item149, player.position);
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-1);
                Projectile.NewProjectile(source, position, Vector2.Zero, ProjectileType<HoloWrench_Sentry>(), damage, knockback, player.whoAmI);
            }
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<HoloWrench_Slash>(), damage, knockback, player.whoAmI);
            return false;
        }
        public override float UseSpeedMultiplier(Player player)
        {
            return player.altFunctionUse == 2 ? 2 : 1;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                Item.noUseGraphic = true;
            }
            else
            {
                Item.noUseGraphic = false;
            }
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line2 = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.HoloWrench.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line2);
            }
            else
            {
                TooltipLine line2 = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.Items.Hacksaw.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line2);
            }
        }
    }
    public class HoloWrench_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[0];

        private float progress;

        private float startRotation;

        private Vector2 positionVector;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/HoloWrench";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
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
            Projectile.penetrate = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 2;

            trailVector = new Vector2[trailLength];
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

            Projectile.spriteDirection = Owner.direction;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            switch (Projectile.ai[1])
            {
                case 0: //windup
                    progress = Timer * 2 / (maxTime * Projectile.MaxUpdates);
                    if (Timer++ == 0)
                    {
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        float modifiedProgress = MathF.Pow(progress, 0.2f) * -0.4f * MathHelper.TwoPi;
                        float x = 50 * MathF.Cos(modifiedProgress);
                        float y = 50 * MathF.Sin(modifiedProgress);
                        Vector2 ellipse = new(x, y);
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Projectile.spriteDirection;
                        positionVector = ellipse;

                        float dramaticScaleFluc = 0.5f + EaseFunction.EaseQuarticOut.Ease(progress);
                        Projectile.scale = 1 * dramaticScaleFluc;
                    }
                    else
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                        Projectile.ai[1] = 1;
                        Timer = 0;
                    }
                    break;
                case 1: //slash down
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (Timer++ == 0)
                    {
                        Owner.direction = playerCenter.DirectionTo(Main.MouseWorld).X > 0 ? 1 : -1;
                        Owner.itemRotation = MathHelper.ToRadians(-90 * Owner.direction);
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress <= 1)
                    {
                        Owner.itemRotation += MathHelper.ToRadians(15 * Owner.direction);

                        float modifiedProgress = EaseFunction.EaseCubicOut.Ease(progress);
                        float initialRotation = -0.4f;
                        float angle = (modifiedProgress * 0.75f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(210 * MathF.Cos(angle), 100 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;

                        float dramaticScaleFluc = 1.5f - 0.5f * EaseFunction.EaseCubicOut.Ease(progress);
                        Projectile.scale = dramaticScaleFluc;

                        if (modifiedProgress < 0.99f)
                        {
                            Vector2 velocity = positionVector.SafeNormalize(default);
                            Dust dust2 = Dust.NewDustPerfect(Projectile.Center + positionVector * -0.05f, DustID.Electric, velocity * 2, 100, Color.White, 0.75f);
                            dust2.noGravity = true;
                        }
                        Projectile.friendly = modifiedProgress < 0.99f;
                    }
                    if (progress >= 1)
                    {
                        Projectile.Kill();
                    }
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
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 30 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Zap2 with { Volume = .5f }, Projectile.position);

            Color c = new(161, 255, 253, 0);
            Vector2 intersect = Vector2.Lerp(target.Center, Projectile.Center, 0.1f);
            RedeParticleManager.CreateDevilsPactParticle(intersect, Vector2.Zero, 2f, c);
            for (int i = -1; i < 2; i++)
            {
                float maxLength  = Main.rand.Next(50, 200);
                int maxTime = Main.rand.Next(20, 30);
                Vector2 direction = Owner.Center.DirectionTo(target.Center).RotatedBy(i * 0.5f);
                ParticleSystem.NewParticle(intersect, direction * maxLength, new ElectricParticle(maxTime, 120, 0.5f), Color.LightCyan, 1);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 drawPos = drawAnchor + (positionVector.SafeNormalize(default) * 35) * Projectile.scale;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3* MathHelper.PiOver4;
            Color alphaColor = Timer > 1f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Ellipse trail2;
        private List<Vector2> trailCache2 = new();
        private Vector2[] trailVector;
        private int trailLength = 16;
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
            trailCache2 = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(playerCenter + trailVector[i]);
                    trailCache2.Add(playerCenter + trailVector[i] * 0.65f);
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
                Color color = new(10, 30, 50, 255);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);

            trail2 = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new(10, 10, 10, 255);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
                return color * opacity;
            });
            trail2.SetPositions(trailCache2.ToArray(), playerCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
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
            effect.Parameters["minimumDistanceFromCenter"].SetValue(1);
            effect.Parameters["squishToEdgeFactor"].SetValue(1);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.5f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(15);
            trail?.Render(effect);

            texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_2").Value;
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(1);
            effect.Parameters["squishToEdgeFactor"].SetValue(1);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.8f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(3);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault(true);
        }
        #endregion
    }
}

