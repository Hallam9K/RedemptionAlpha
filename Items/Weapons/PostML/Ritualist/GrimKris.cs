using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Particles;
using Redemption.Rarities;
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

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class GrimKris : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<LightOfTheAbyss>();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
            Item.staff[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 38;
            Item.height = 38;
            Item.rare = RarityType<SoullessRarity>();
            Item.value = Item.sellPrice(0, 14);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 210;
            Item.damage = 220;
            Item.crit = 12;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<GrimKris_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<Spooked>());
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() >= 1f;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                DustHelper.DrawCircle(player.Center, DustType<VoidFlame>(), 2, 1, 1, 1, 2, nogravity: true);
                DustHelper.DrawCircle(player.Center, DustType<VoidFlame>(), 2, 2, 2, 3, 2, nogravity: true);
                SoundEngine.PlaySound(SoundID.Item103, player.position);
                Projectile.NewProjectile(source, position, velocity * 8, ProjectileType<GrimKris_Charge>(), damage * 6, knockback, player.whoAmI);
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-1);
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<GrimKris_Slash>(), damage, knockback, player.whoAmI, -1);
            }
            return false;
        }
        public override float UseSpeedMultiplier(Player player)
        {
            return player.altFunctionUse == 2 ? 0.333f : 1;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Item.noUseGraphic = false;
            }
            else
            {
                Item.noUseGraphic = true;
            }
        }
    }
    public class GrimKris_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;

        private float swingProgress;

        private float startRotation;

        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/GrimKris";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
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
            Projectile.extraUpdates = 5;
            Projectile.usesLocalNPCImmunity = true;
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

            Projectile.localNPCHitCooldown = (maxTime * Projectile.MaxUpdates);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            
            switch (SwingType)
            {
                case -1:
                    if (progress == 0)
                    {
                        startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                    }
                    else if (progress <= 1)
                    {
                        swingProgress = MathF.Min(3 * 0, 1);
                        float angle = (0.6f * swingProgress + -0.3f) * MathHelper.TwoPi;
                        Vector2 ellipse = new(350 * MathF.Cos(angle), 75 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        positionVector = ellipse;
                    }
                    else
                    {
                        Timer = -1;
                        SwingType++;

                        Projectile.netUpdate = true;
                    }
                    break;
                case 0:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);

                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                            Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);

                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                            Owner.SyncControls();
                            Projectile.netUpdate = true;
                        }
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float angle = (0.6f * swingProgress + -0.3f) * MathHelper.TwoPi;
                        Vector2 ellipse = new(370 * MathF.Cos(angle), 105 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;

                        positionVector = ellipse;
                    }
                    if (progress > 1)
                    {
                        if (Projectile.OwnedLocally)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<GrimKris_Slash>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, 1);
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 0.98f;
                    TrailSetUp();
                    break;
                case 1:
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        trailVector = new Vector2[trailLength];

                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                            Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);

                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                            Owner.SyncControls();
                            Projectile.netUpdate = true;
                        }
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float angle = (-0.75f * swingProgress + 0.3f) * MathHelper.TwoPi;
                        Vector2 ellipse = new(300 * MathF.Cos(angle), 300 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;

                        positionVector = ellipse;
                    }
                    if (progress > 1)
                    {
                        if (Projectile.OwnedLocally)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, playerCenter.DirectionTo(Main.MouseWorld), ProjectileType<GrimKris_Slash>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, 2);
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 0.98f;
                    TrailSetUp();
                    break;
                case 2:
                    // TODO: figure out MP trail offset bug
                    
                    if (progress == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                        trailVector = new Vector2[trailLength];

                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                            Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);

                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                            Owner.SyncControls();
                            Projectile.netUpdate = true;
                        }
                    }
                    if (progress <= 1)
                    {
                        swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                        float angle = (0.8f * swingProgress + -0.4f) * MathHelper.TwoPi;
                        Vector2 ellipse = new(420 * MathF.Cos(angle), 90 * MathF.Sin(angle));
                        ellipse = ellipse.RotatedBy(startRotation);
                        ellipse.X *= Owner.direction;
                        
                        positionVector = ellipse;
                    }
                    if (progress > 1)
                    {
                        Projectile.Kill();
                    }
                    Projectile.friendly = swingProgress < 0.98f;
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
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Pitch = 0.4f, Volume = 1 }, Projectile.position);

            float rotation = Owner.direction == 1 ? MathHelper.ToRadians(25) : MathHelper.ToRadians(-25);
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Color c = Color.GhostWhite with { A = 0 };
            for (int i = 0; i < 6; i++)
            {
                float dir = i >= 3 ? 1 : -1;
                float randRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                float randVelocity = Main.rand.Next(20, 40) * dir * 1.5f;
                Vector2 p = drawPos - direction.RotatedBy(-rotation + randRotation) * 60 * dir;
                int duration = Main.rand.Next(12, 16);
                RedeParticleManager.CreateSharpParticle(p, direction.RotatedBy(-rotation + randRotation) * randVelocity, 1f, c, duration, 0.88f, 10);
            }

            Vector2 randVel = direction.RotatedBy(rotation + Main.rand.NextFloat(-0.2f, 0.2f));
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 160, 1.5f, Color.Black, 8, 255);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 160, 2f, Color.GhostWhite, 8);
            int num = 3;
            for (int i = 0; i < num; i++)
            {
                RedeParticleManager.CreateDevilsPactParticle(drawPos + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5)), Vector2.Zero, 1.2f, Color.White.WithAlpha(0), 306);
            }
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
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset - Main.screenPosition;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 50;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Color alphaColor = progress >= 0.333f || SwingType == -1 ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos, rect, alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }

        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Ellipse trail2;
        private List<Vector2> trailCache2 = new();
        private Vector2[] trailVector;
        private int trailLength = 30;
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
                    trailCache2.Add(playerCenter + trailVector[i] * 0.5f);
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
                Color color = new(10, 10, 10, 255);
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
                Color color = new(255, 255, 255, 255);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
                return color * opacity;
            });
            trail2.SetPositions(trailCache2.ToArray(), playerCenter);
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
            effect.Parameters["squishToEdgeFactor"].SetValue(0);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.955f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(100);

            trail?.Render(effect);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(2);
            trail?.Render(effect);

            effect.Parameters["minimumDistanceFromCenter"].SetValue(1);
            effect.Parameters["squishToEdgeFactor"].SetValue(10);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.8f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(3);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion

    }
    public class GrimKris_Charge : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        public override string Texture => "Redemption/Textures/DarkSoulTex";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 122;
            Projectile.height = 122;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.timeLeft = 100;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;

            InitializeTrail();
        }

        public void DrawParticle()
        {
            Vector2 position = Player.Center;
            Vector2 direction = Projectile.velocity.SafeNormalize(default);
            for (int i = 0; i < 8; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.8f, 0.8f);
                float randomVel = Main.rand.NextFloat(40, 80);
                Vector2 drawPos = position + direction.RotatedBy(randomRotation) * 10;
                Vector2 velocity = direction.RotatedBy(randomRotation) * randomVel;
                RedeParticleManager.CreateSpeedParticle(drawPos, velocity, Main.rand.NextFloat(2, 3), Color.Black, 0.93f, 16, 60);
            }
            RedeParticleManager.CreatePulseParticle(Player.Center + direction * 30, direction * 2f, direction.ToRotation() + 1.57f, new Vector2(1, 0.3f) * 0.5f, Color.Black, 3, 0.3f, 10);
            RedeParticleManager.CreatePulseParticle(Player.Center + direction * 15, direction * 2f, direction.ToRotation() + 1.57f, new Vector2(1, 0.3f) * 0.3f, Color.Black, 3, 0.3f, 10);
        }
        public override void AI()
        {
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }
           
            RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Projectile.velocity * 2, 1f, Color.Black);
           
            if (Projectile.timeLeft == 100)
                DrawParticle();

            Projectile.alpha -= 50;
            Projectile.rotation += 0.3f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<Spooked>(), 180);
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 180);
            target.GetLifeStats(out int statLife, out int statLifeMax);
            if (damageDone >= statLife && statLifeMax > 5 && RitualistPlayer.MortalOrDummyExceptBossActive(target))
            {
                RitualistPlayer.SpawnRitSpirit(Mod, target, Player);
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f, newColor: Color.Black);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
        }

        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f, newColor: Color.Black);
                    Main.dust[dustIndex].velocity *= 0.6f;
                    Main.dust[dustIndex].noGravity = true;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer >= 120)
                Projectile.Kill();
        }
        private readonly int NUMPOINTS = 10;
        public Color baseColor = Color.Black;
        public Color endColor = Color.Black;
        public Color edgeColor = Color.Black;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail();
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value);
            effect.Parameters["time"].SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"].SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault();

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawOrigin = new(texture.Width * 0.5f, texture.Height * 0.5f);
            Color drawColor = Color.Black;
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + new Vector2(61, 61);
                Color color = drawColor * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                float scale = Projectile.scale * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color * 0.3f, Projectile.rotation, drawOrigin, scale * 1.4f, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), drawColor * 1, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), drawColor * 0.4f, -Projectile.rotation, origin, Projectile.scale * 1.4f, SpriteEffects.None, 0);
            return false;
        }
        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 48f * mult * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress);
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 48f * mult * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress);
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center);
            trail2.SetPositions(cache2.ToArray(), Projectile.Center);
        }
    }
}
