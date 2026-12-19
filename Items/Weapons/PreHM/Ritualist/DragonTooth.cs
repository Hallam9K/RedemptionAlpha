using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.PreHM;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class DragonTooth : ModItem
    {
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 24;
            Item.height = 40;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(0, 1);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 50;
            Item.damage = 40;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<DragonTooth_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1);
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<DragonLeadAlloy>(), 10)
                .AddIngredient(ItemType<LostSoul>(), 3)
                .AddIngredient(ItemID.Bone, 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class DragonTooth_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float SlashType => ref Projectile.ai[0];
        public ref float AttackState => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];

        public Vector2 positionVector;

        public float progress;

        public float swingProgress;

        public float startRotation;

        public int origDamage;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/DragonTooth";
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

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.alpha = 255;

            Projectile.penetrate = 4;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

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
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
                origDamage = Projectile.damage;

                if (Projectile.OwnedLocally)
                {
                    Projectile.velocity = Owner.Center.DirectionTo(Main.MouseWorld);
                    Owner.SyncControls();

                    Projectile.netUpdate = true;
                }
            }
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            switch (AttackState)
            {
                case 0:
                    if (progress == 0)
                    {
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        swingProgress = 0;
                        float initialRotation = 0.5f;
                        float angle = (swingProgress + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(150 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;

                        Projectile.netUpdate = true;
                    }
                    if (progress >= 1f)
                    {
                        Timer = -1;
                        AttackState = 1;

                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Owner.position);
                        SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, Owner.position);
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        if ((int)SlashType == -1)
                        {
                            float initialRotation = 0.325f;
                            float angle = (swingProgress * -0.65f + initialRotation) * MathHelper.TwoPi;

                            Vector2 ellipse = new(220 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation + 0.2f);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse;
                        }
                        else
                        {
                            float initialRotation = -0.25f;
                            float angle = (swingProgress * 0.6f + initialRotation) * MathHelper.TwoPi;

                            Vector2 ellipse = new(180 * MathF.Cos(angle), 150 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation - 0.2f);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse;
                        }
                        if (Timer != 0 && swingProgress < 0.99f)
                        {
                            Vector2 velocity = positionVector.SafeNormalize(default);
                            Vector2 drawPos = Projectile.Center;
                            Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.Torch, velocity * 0.01f, 0, Color.White, 1.5f);
                            dust1.noGravity = true;
                        }
                    }
                    else
                    {
                        if (Projectile.OwnedLocally)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<DragonTooth_Slash>(), origDamage, Projectile.knockBack, Owner.whoAmI, SlashType, 2);
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 0.98f;
                    TrailSetUp();
                    break;
                case 2:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Owner.position);
                        SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, Owner.position);

                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                            Projectile.netUpdate = true;
                        }

                        Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        trailVector = new Vector2[trailLength];
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        if ((int)SlashType == -1)
                        {
                            float initialRotation = -0.325f;
                            float angle = (swingProgress * 0.65f + initialRotation) * MathHelper.TwoPi;

                            Vector2 ellipse = new(220 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation - 0.2f);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse;
                        }
                        else
                        {
                            float initialRotation = 0.25f;
                            float angle = (swingProgress * -0.6f + initialRotation) * MathHelper.TwoPi;

                            Vector2 ellipse = new(180 * MathF.Cos(angle), 150 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation + 0.2f);
                            ellipse.X *= Owner.direction;
                            positionVector = ellipse;
                        }
                        if (Timer != 0 && swingProgress < 0.99f)
                        {
                            Vector2 velocity = positionVector.SafeNormalize(default);
                            Vector2 drawPos = Projectile.Center;
                            Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.Torch, velocity * 0.01f, 0, Color.White, 1.5f);
                            dust1.noGravity = true;
                        }
                    }
                    else
                    {
                        Projectile.Kill();
                    }

                    Projectile.friendly = swingProgress < 0.98f;
                    TrailSetUp();
                    break;
            }
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
            if ((int)SlashType == 1)
            {
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            }
            else
            {
                Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            }
            if (Timer++ > 1)
                Projectile.alpha = 0;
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
            if (Owner.RedemptionPlayerBuff().dragonLeadBonus)
                target.AddBuff(BuffType<DragonblazeDebuff>(), 300);

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f) + Main.rand.NextVector2Square(-10, 0);
            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);
            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 80, 1.5f, Color.OrangeRed, 12);
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (NPCLists.Dragonlike.Contains(target.type))
                modifiers.FinalDamage *= 4;

            modifiers.FinalDamage *= (1 - damageReduction);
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
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = new(rect.Size().X * (Projectile.spriteDirection == 1 ? 0.9f : 0.1f), rect.Size().Y * 0.9f);
            Vector2 drawPos = Owner.RotatedRelativePoint(Owner.MountedCenter) + positionVector.SafeNormalize(default) * 16;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        #region draw trail
        public Ellipse trail;
        public List<Vector2> trailCache = new();
        public Vector2[] trailVector;
        public int trailLength = 30;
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
                Color color = new(224, 195, 178);
                float opacity = MathHelper.Clamp(2 - 2 * progress, 0, 1);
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

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_2").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(1);
            effect.Parameters["squishToEdgeFactor"].SetValue(2);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.75f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(2);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
