using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Melee
{
    public class AnglonicLongsword : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 24;
            Item.DamageType = DamageClass.Melee;
            Item.width = 46;
            Item.height = 46;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 0, 35, 0);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = false;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.channel = true;

            Item.shootSpeed = 3.7f;
            Item.shoot = ProjectileType<AnglonicLongsword_Proj>();

            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
        }
        public override bool MeleePrefix() => true;
        private int swingType;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale2 = player.GetAdjustedItemScale(Item);
            switch (swingType)
            {
                default:
                    swingType = 0;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, 0, adjustedItemScale2);
                    break;
                case 0:
                    swingType++;
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 2, 0, adjustedItemScale2);
                    break;
            }
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
    }
    public class AnglonicLongsword_Proj : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PreHM/Melee/AnglonicLongsword";

        private float startRotation;
        public ref float Timer => ref Projectile.localAI[0];
        public ref float ArmRange => ref Projectile.localAI[1];
        private Player Owner => Main.player[Projectile.owner];
        public float progress;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 30;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 46;
            Projectile.height = 46;
            Projectile.friendly = false;
            Projectile.penetrate = 6;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.ownerHitCheck = true;
            Projectile.usesOwnerMeleeHitCD = true;
            Projectile.extraUpdates = 4;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;

            InitializeTrail();
        }

        private bool parried;
        const short UPSWING = 2;
        public int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            bool parryActive = false;

            switch (Projectile.ai[0])
            {
                default:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (Timer++ == 0)
                    {
                        startRotation = Projectile.velocity.ToRotation() - MathHelper.PiOver4;
                        Projectile.scale *= Projectile.ai[2];
                    }
                    if (progress < 1f)
                    {
                        Projectile.rotation = startRotation - MathHelper.Lerp(MathHelper.ToRadians(-90) * Owner.direction, MathHelper.ToRadians(-360) * Owner.direction, EaseFunction.EaseQuarticOut.Ease(progress));
                    }
                    else
                        Projectile.Kill();

                    if (progress > 0.1f && progress < 0.3f)
                    {
                        parryActive = true;
                        ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
                    }

                    if (Timer == 30)
                    {
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = .5f }, Owner.position);
                    }

                    Projectile.friendly = progress >= 0.1f && progress < 0.5f;
                    break;
                case UPSWING:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (Timer++ == 0)
                    {
                        startRotation = Projectile.velocity.ToRotation() - MathHelper.PiOver4;
                        Projectile.scale *= Projectile.ai[2];
                    }
                    if (progress < 1f)
                    {
                        Projectile.rotation = startRotation - MathHelper.Lerp(MathHelper.ToRadians(-320) * Owner.direction, MathHelper.ToRadians(-30) * Owner.direction, EaseFunction.EaseCubicOut.Ease(progress));
                    }
                    else
                        Projectile.Kill();

                    if (progress > 0.1f && progress < 0.3f)
                    {
                        parryActive = true;
                        ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
                    }
                    if (Timer == 30)
                    {
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = .3f }, Owner.position);
                    }
                    Projectile.friendly = progress >= 0.1f && progress < 0.5f;
                    break;
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);

            ArmRange = 28 * Projectile.scale;
            Projectile.Center = armCenter + RedeHelper.OffsetWithRotation(Projectile, -ArmRange, -ArmRange);

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            Vector2 tipOffset = RedeHelper.OffsetWithRotation(Projectile, -30, -30);

            if (Timer == 1)
            {
                for (int i = 0; i < oldDirVector.Length; i++)
                    oldDirVector.SetValue(tipOffset, i);
            }

            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
                oldDirVector[k] = oldDirVector[k - 1];

            oldDirVector[0] = tipOffset;

            if (progress < 0.2f)
                opacity = 0;
            else if (progress < 0.6f)
                opacity = 1;
            else
                opacity = MathHelper.Lerp(1, 0, progress + .3f);

            if (Main.netMode != NetmodeID.Server)
            {
                TrailHelper.ManageSwordTrailPosition(oldDirVector.Length, armCenter, oldDirVector, ref directionVectorCache, ref positionCache, Projectile.scale);
                ManageTrail();
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Player player = Main.player[Projectile.owner];

            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.SilverBulletSparkle, new ParticleOrchestraSettings
            {
                PositionInWorld = RedeHelper.RandAreaInEntity(target),
                MovementVector = Vector2.Zero
            });


            SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .1f, Pitch = .7f }, Projectile.position);

            Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 60, .6f, Color.White, 8);
        }

        #region draw trail
        private readonly Vector2[] oldDirVector = new Vector2[30];
        private List<Vector2> directionVectorCache = new();
        private List<Vector2> positionCache = new();
        private DanTrail trail;
        private Color baseColor = new(102, 102, 102);
        private Color endColor = new(51, 51, 51);
        private readonly float thickness = 20f;
        private float opacity;

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float delay = 0;
                if (mult < 0.98f)
                    delay = 1;
                return thickness * MathF.Pow(mult, 0.2f) * Projectile.scale * delay;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(positionCache.ToArray(), Projectile.Center);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrailShader").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_0").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["time"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(-1);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion

        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            DrawTrail();

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true) + new Vector2(-Owner.direction * 2, -2);
            Vector2 dir = RedeHelper.PolarVector(1, (armCenter - Projectile.Center).ToRotation());
            Vector2 Center = Projectile.Center + dir * 10;

            Main.EntitySpriteDraw(texture.Value, Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            //Main.spriteBatch.Draw(TextureAssets.BlackTile.Value, Projectile.Hitbox.TopLeft() - Main.screenPosition, Projectile.Hitbox, Color.Red * .5f);
            return false;
        }
    }
}