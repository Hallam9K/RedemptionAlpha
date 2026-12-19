using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class BloodLetter : ModItem
    {
        public bool alt;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 75);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.channel = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 28;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<BloodLetter_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 50;
            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() > 0f;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<BloodLetter_Proj>(), damage, knockback, player.whoAmI, -1);
            }
            else
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = -.2f, MaxInstances = 0 }, player.position);

                SoundEngine.PlaySound(SoundID.NPCHit13, player.position);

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
            }
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.4f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CrimtaneBar, 10)
                .AddIngredient(ItemID.TissueSample, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class BloodLetter_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;

        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/BloodLetter";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjBlood[Type] = true;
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
            switch (SwingType)
            {
                case -1:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                        Projectile.netUpdate = true;
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float initialRotation = 0.4f;
                        float angle = (swingProgress * -0.75f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(160 * MathF.Cos(angle), 70 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;

                        if (swingProgress < 0.95f)
                        {
                            Vector2 velocity = positionVector.SafeNormalize(default);
                            for (int i = 0; i < 3; i++)
                            {
                                Vector2 drawPos = Projectile.Center + positionVector * (i * 0.05f - 0.25f) + new Vector2(Main.rand.NextFloat(-15, 15), Main.rand.NextFloat(-15, 15));
                                Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.Blood, velocity * 2f, 0, Color.White, 1f);
                                dust1.noGravity = false;
                            }
                        }
                    }
                    if (progress >= 1f)
                    {
                        Projectile.Kill();
                    }
                    TrailSetUp();
                    break;
                case 1:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (Timer == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                        Projectile.netUpdate = true;
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float initialRotation = 0.6f;
                        float angle = (swingProgress * 0.75f + initialRotation) * MathHelper.TwoPi;

                        Vector2 ellipse = new(160 * MathF.Cos(angle), 70 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;

                        if (swingProgress < 0.95f)
                        {
                            Vector2 velocity = positionVector.SafeNormalize(default);
                            for (int i = 0; i < 4; i++)
                            {
                                Vector2 drawPos = Projectile.Center + positionVector * (i * 0.05f - 0.25f) + new Vector2(Main.rand.NextFloat(-15, 15), Main.rand.NextFloat(-15, 15));
                                Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.Blood, velocity * 2f, 0, Color.White, 1f);
                                dust1.noGravity = false;
                            }
                        }
                    }
                    if (progress >= 1f)
                    {
                        Projectile.Kill();
                    }
                    TrailSetUp();
                    break;
            }
            Projectile.friendly = swingProgress < 1;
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

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.01f) + Main.rand.NextVector2Square(-10, 0);
            Vector2 dir = positionVector.SafeNormalize(default);
            Vector2 orthoDir = dir.RotatedBy(1.57f);
            orthoDir = orthoDir.RotatedByRandom(0.2f);
            RedeParticleManager.CreateSlashParticle(drawPos, orthoDir * 40, 1f, new Color(85, 20, 20), 8, 255);
            for (int i = 0; i < 8; i++)
            {
                Dust dust = Dust.NewDustPerfect(drawPos, DustID.Blood, orthoDir * (i - 4), 0, Scale: Main.rand.NextFloat(1f, 2f));
                dust.noGravity = false;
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
        private void DrawDagger(Color lightColor)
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
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private int trailLength = 20;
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
                Color color = new(75, 0, 0);
                float opacity = MathHelper.Clamp(3 - 3 * progress, 0, 1);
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
            effect.Parameters["brightTip"].SetValue(false);
            effect.Parameters["squishToEdge"].SetValue(1.5f);
            effect.Parameters["tipColor"].SetValue(new Vector4(0.5f, 0, 0, 1));
            effect.Parameters["interpolantStart"].SetValue(0.8f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(4);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class BloodLetter_Proj : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/BloodLetter";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Blood Letter");
        }
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
        }
        public float newX = 20;
        public float newX2 = 1;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(newX);
            writer.Write(newX2);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            newX = reader.ReadSingle();
            newX2 = reader.ReadSingle();
        }

        public override void AI()
        {
            if (Projectile.OwnedLocally && (!Main.mouseRight || Owner.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() == 0))
            {
                Projectile.ai[2] = 1;
                Projectile.netUpdate = true;
            }

            if (Projectile.ai[2] > 0)
                Projectile.Kill();

            Projectile.ai[0]++;
            if (Projectile.ai[0] >= 20 && newX != 0 && Projectile.ai[0] < 30)
            {
                newX += -2f + newX2;
                newX2 *= 1.02f;
            }
            Player.CompositeArmStretchAmount arm = Player.CompositeArmStretchAmount.Full;
            if (Projectile.ai[0] > 20 && Projectile.ai[0] <= 30)
            {
                arm = Player.CompositeArmStretchAmount.ThreeQuarters;
            }
            else if (Projectile.ai[0] > 30)
            {
                arm = Player.CompositeArmStretchAmount.Quarter;
                for (int i = 0; i < 2; i++)
                {
                    int dustIndex = Dust.NewDust(Projectile.position + (Owner.direction == 1 ? Vector2.Zero : new Vector2(Projectile.width - 2, 0)), 2, Projectile.height, DustID.Blood);
                    Main.dust[dustIndex].velocity.X = 3f * Owner.direction;
                }

                if (Projectile.OwnedLocally && Projectile.ai[0] % 8 == 0 && Owner.statLife < Owner.statLifeMax2)
                {
                    Owner.Heal(1);
                }

                Owner.crimsonRegen = true;

                if (Projectile.ai[0] % 4 == 0)
                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.03f);
            }

            if ((int)Projectile.ai[0] == 30)
            {
                for (int i = 0; i < 10; i++)
                {
                    int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, 0f, 0f, 100, default, 2f);
                    Main.dust[dustIndex].velocity.X *= -6f * Owner.direction;
                }
                SoundEngine.PlaySound(SoundID.NPCDeath19, Projectile.position);
            }

            Owner.SetCompositeArmFront(true, arm, (Owner.Center - Projectile.Center).ToRotation() + MathHelper.PiOver2);
            Projectile.rotation = MathHelper.ToRadians(225) * Owner.direction;
            Projectile.direction = Owner.direction;
            Projectile.spriteDirection = Owner.direction;
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Projectile.position.X = Owner.Center.X - Projectile.width / 2f + newX * Owner.direction;
            Projectile.position.Y = Owner.Center.Y - Projectile.height / 2f;
        }
    }
}
