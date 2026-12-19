using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Placeable.Tiles;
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
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class OnyxwoodSword : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.DamageType = DamageClass.Melee;
            Item.width = 70;
            Item.height = 70;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 7;
            Item.value = Item.sellPrice(0, 0, 10, 0);
            Item.rare = RarityType<SoullessRarity>();
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = false;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            Item.shootSpeed = 3.7f;
            Item.shoot = ProjectileType<OnyxwoodSword_Proj>();

            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
        }
        public override bool MeleePrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int swingType = player.HasBuff(BuffID.ParryDamageBuff) ? 2 : 0;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, swingType);
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Onyxwood>(), 7)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
    public class OnyxwoodSword_Proj : TrueMeleeProjectile
    {
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public Player Owner => Main.player[Projectile.owner];
        public float length;
        public float startRotation;
        public Vector2 positionVector;
        public float progress;
        public bool parried;
        public float[] oldrot = new float[30];
        public Vector2[] oldPos = new Vector2[30];
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/OnyxwoodSword";
        public override void SetStaticDefaults()
        {
            ElementID.ProjNature[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 30;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.ignoreWater = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 90;
            Projectile.height = 90;
            Projectile.scale = 1.5f;
            Projectile.alpha = 255;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;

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
        public override void AI()
        {
            if(maxTime <= 0)
            {
                Projectile.spriteDirection = Owner.direction;
                length = 70 / 1.3f * Projectile.scale;
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
                maxTime = SetUseTime(Owner.HeldItem.useTime);
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.heldProj = Projectile.whoAmI;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            switch (SwingType)
            {
                case 0:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (Timer == 0)
                    {
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress < 1f)
                    {
                        float swingProgress = EaseFunction.EaseCubicOut.Ease(progress);
                        float initialRotation = -0.4f;
                        float angle = (swingProgress * 0.8f + initialRotation) * MathHelper.TwoPi;

                        Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                        v = v.RotatedBy(startRotation);
                        v.X *= Owner.direction;
                        positionVector = v * length;
                    }
                    else
                        Projectile.Kill();

                    if (Timer == (int)(maxTime / 3 * Projectile.MaxUpdates))
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = .3f }, Owner.position);
                    }
                    break;
                case 2:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (Timer == 0)
                    {
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    if (progress < 1f)
                    {
                        float swingProgress = EaseFunction.EaseCubicOut.Ease(progress);
                        float initialRotation = 0.4f;
                        float angle = (swingProgress * -0.8f + initialRotation) * MathHelper.TwoPi;

                        Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                        v = v.RotatedBy(startRotation);
                        v.X *= Owner.direction;
                        positionVector = v * length;
                    }
                    else
                        Projectile.Kill();

                    if (Timer == (int)(maxTime / 3 * Projectile.MaxUpdates))
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = .5f }, Owner.position);
                    }
                    break;
            }
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - MathHelper.PiOver2);

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = armCenter + positionVector;
            Projectile.friendly = progress < 0.8f;
            TrailSetUp();

            if (Timer++ == 1)
            {
                Projectile.alpha = 0;
                for (int k = Projectile.oldPos.Length - 1; k >= 0; k--)
                {
                    oldPos[k] = positionVector;
                    oldrot[k] = Projectile.rotation;
                }
            }
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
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
                ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
                Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 2f);
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (SwingType == 0 || SwingType == 2)
            {
                if (progress < 0.8f)
                {
                    float point = 0f;
                    Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
                    Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 2f);
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 30 * Projectile.scale, ref point))
                        return true;
                }
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .1f, Pitch = .7f }, Projectile.position);

            Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 90, 1, new Color(99, 101, 105), 8, 255);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawBlade(lightColor);
            return false;
        }
        public void DrawBlade(Color lightColor)
        {
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector - Main.screenPosition;
            float rotation = Projectile.spriteDirection == -1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
        }
        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private readonly int trailLength = 14;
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
            trailVector[0] = positionVector * 2;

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
                Color color = new(10, 10, 20, 255);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), playerCenter);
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
            effect.Parameters["minimumDistanceFromCenter"].SetValue(0.1f);
            effect.Parameters["squishToEdgeFactor"].SetValue(4);
            effect.Parameters["squishPowerInverse"].SetValue(0.75f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.25f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(4);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
