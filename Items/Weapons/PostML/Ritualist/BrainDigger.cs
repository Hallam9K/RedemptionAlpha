using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Redemption.Globals.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class BrainDigger : ModItem
    {
        public bool alt;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 44;
            Item.height = 44;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 11);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 12;
            Item.useTime = 12;
            Item.UseSound = SoundID.Item15;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 150;
            Item.damage = 300;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<BrainDigger_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<Vlitched>());
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() >= 0.5f;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<BrainDigger_Lunge>(), damage * 2, knockback, player.whoAmI);
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.5f);
            }
            else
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
            }
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<RoboBrain>())
                .AddIngredient(ItemType<OmegaPowerCell>(), 4)
                .AddIngredient(ItemType<CorruptedXenomite>(), 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class BrainDigger_Slash : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private Vector2 anchorPoint;

        private float progress;

        private float swingProgress;

        private float startRotation;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/BrainDigger";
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

            Projectile.penetrate = 7;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.extraUpdates = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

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
            anchorPoint = Owner.RotatedRelativePoint(Owner.MountedCenter) + Projectile.velocity * 50;
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (progress == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
            }
            if (progress <= 1)
            {
                swingProgress = EaseFunction.EaseQuinticInOut.Ease(progress);
                float initialRotation = 0.35f * -SwingType;
                float angle = (swingProgress * 0.7f * SwingType + initialRotation) * MathHelper.TwoPi;

                Vector2 ellipse = new(300 * MathF.Cos(angle), 80 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Owner.direction;
                positionVector = ellipse;

                Projectile.friendly = swingProgress < 1;
                if (Timer != 0 && progress < 1)
                {
                    Vector2 velocity = positionVector;
                    Vector2 drawPos = Projectile.Center + positionVector * -0.05f;

                    Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.TheDestroyer, velocity * 0.01f, 0, Color.White, 1);
                    dust1.noGravity = true;
                }
            }
            else
            {
                Projectile.Kill();
            }
            TrailSetUp();
            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = anchorPoint + positionVector;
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
            {
                float angle = MathHelper.Lerp(0, 1.1f, point / 360);
                float rotation = angle * Owner.direction;
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                Vector2 direction = lineStart.DirectionTo(lineEnd);
                Vector2 randVel = direction.RotatedBy(rotation + Main.rand.NextFloat(-0.1f, 0.1f));
                RedeParticleManager.CreateSlashParticle(drawPos, randVel * 120, 2f, Color.Salmon);
                RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 3, Color.Salmon);
                for (int i = 0; i < 6; i++)
                {
                    float dir = i >= 3 ? 1 : -1;
                    float randomRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                    float randomVel = Main.rand.NextFloat(2f, 4f) * dir * 10;
                    RedeParticleManager.CreateSharpParticle(drawPos - direction.RotatedBy(-rotation + randomRotation) * 60 * dir, direction.RotatedBy(-rotation + randomRotation) * randomVel, 1f, Color.Salmon.WithAlpha(0), 14, 0.91f, 20);
                }
                return true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawDagger(lightColor);
            return false;
        }
        private void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == SwingType ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset - Main.screenPosition;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 50;

            float rotation = Projectile.spriteDirection * SwingType == -1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Color alphaColor = Timer >= 2 ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos, rect, alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }
        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Ellipse trail2;
        private List<Vector2> trailCache2 = new();
        private Vector2[] trailVector;
        private int trailLength = 40;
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
                    trailCache.Add(anchorPoint + trailVector[i]);
                    trailCache2.Add(anchorPoint + trailVector[i] * 0.65f);
                }
            }
        }
        public void ManageTrail()
        {
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new(255, 20, 20);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), anchorPoint);

            trail2 = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new(30, 30, 30, 255);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
                return color * opacity;
            });
            trail2.SetPositions(trailCache2.ToArray(), anchorPoint);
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
            effect.Parameters["squishToEdgeFactor"].SetValue(1.5f);
            effect.Parameters["squishPowerInverse"].SetValue(0.9f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.8f);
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


            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }

    public class BrainDigger_Lunge : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.localAI[0];

        private Vector2 startVector;

        private Vector2 vector;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/BrainDigger";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(startVector);
            writer.WriteVector2(vector);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            startVector = reader.ReadVector2();
            vector = reader.ReadVector2();
        }

        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + vector;

            Projectile.spriteDirection = Owner.direction;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - playerCenter).ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = (Projectile.Center - playerCenter).ToRotation() + 3 * MathHelper.PiOver4;

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (playerCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            if (Timer++ < 10 && Timer > 1)
            {
                SoundEngine.PlaySound(SoundID.Item1, Owner.position);

                if (Projectile.OwnedLocally)
                {
                    startVector = RedeHelper.PolarVector(1, (Main.MouseWorld - playerCenter).ToRotation());
                    vector = startVector * (20 - Timer);
                    Owner.direction = Main.MouseWorld.X > Owner.Center.X ? 1 : -1;

                    Owner.SyncControls();
                    Projectile.netUpdate = true;
                }
            }

            if (Timer > 2)
                Projectile.alpha = 0;

            if ((int)Timer == 10)
            {
                SoundEngine.PlaySound(CustomSounds.Slice3 with { Pitch = .2f, Volume = .6f }, Owner.position);

                Owner.immune = true;
                Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 10);
                Projectile.friendly = true;

                if (Projectile.OwnedLocally)
                {
                    Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld) * 5;
                    vector = startVector * 30;
                    Projectile.netUpdate = true;
                }
            }

            if (Timer > 12 && Timer < 22)
            {
                Owner.GetModPlayer<PlatformPlayer>().fallSpeedIncrease += 40;
                Owner.velocity = Projectile.velocity * 5;
                Owner.position += Projectile.velocity * 5;
                if (Collision.SolidCollision(Owner.position, Owner.width, Owner.height))
                    Owner.position -= Projectile.velocity * 5;

                var c = new Color(255, 100, 100);

                for (var i = -1; i < 2; i += 2)
                for (var j = 0; j < 5; j++)
                {
                    var pos = Projectile.Center + Projectile.velocity * (2 + j * 2) + Projectile.velocity.RotatedBy(1.57f * i);
                    var vel = Projectile.velocity.RotatedBy(i * 2.85f) * 3;
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(1.6f, 0.2f) * 1, c, 12, 0.91f);
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(1.6f, 0.2f) * 1, c, 12, 0.91f);
                }

                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Owner.Hitbox), -Owner.velocity, .75f, Color.Red.WithAlpha(0));
            }

            if (Timer >= 22)
            {
                Owner.velocity *= 0.1f;
                if (Projectile.OwnedLocally)
                    Owner.SyncControls();
            }

            if (Timer >= 23)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            for (int i = 0; i < 3; i++)
            {
                Vector2 pos = Projectile.Center + RedeHelper.PolarVector(200, Main.rand.NextFloat(MathHelper.ToRadians(120 * i), MathHelper.ToRadians(120 * i + 120)));
                Vector2 vel = pos.DirectionTo(target.Center) * 30;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<BrainDigger_Holo>(), Projectile.damage, 0, Projectile.owner, i);
            }

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.1f);
            RedeParticleManager.CreateDevilsPactParticle(drawPos + Main.rand.NextVector2Square(0, 10), Vector2.Zero, 1.5f, Color.Red.WithAlpha(0), DustID.LifeDrain);
        }

        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            //blade property
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 1);
            Vector2 origin = rect.Size() / 2f;
            Vector2 v = Projectile.Center;

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, v - Main.screenPosition, rect, Projectile.GetAlpha(Color.DarkRed), Projectile.rotation, origin, Projectile.scale, spriteEffects);
            Main.EntitySpriteDraw(texture, v - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class BrainDigger_Holo : ModProjectile
    {
        public bool stab;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.alpha = 255;
        }
        public override bool ShouldUpdatePosition()
        {
            return Projectile.timeLeft <= 60;
        }

        private bool spawned;
        public override void AI()
        {
            if (!spawned)
            {
                Projectile.timeLeft = 60 + (int)(Projectile.ai[0] * 5);
                spawned = true;
            }
            
            Lighting.AddLight(Projectile.Center, 0.7f, 0f, 0f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            if(Projectile.timeLeft == 60)
            {
                Projectile.alpha = 0;
                Projectile.friendly = true;
            }
            if (Projectile.timeLeft < 50 && !stab)
            {
                Projectile.friendly = false;
                Projectile.velocity *= 0.8f;
                Projectile.alpha += 7;
            }
            if (stab)
            {
                Projectile.friendly = false;
                Projectile.velocity *= 0.8f;
                Projectile.alpha += 7;
            }
            if (Projectile.alpha >= 255 && Projectile.timeLeft < 50)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<Vlitched>(), 600);
            stab = true;

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            RedeParticleManager.CreateSlashParticle(drawPos, rotation.ToRotationVector2() * 90, 1f, Color.Red, 8, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Firework_Red);
                Main.dust[dust].velocity *= .7f;
                Main.dust[dust].noGravity = true;
            }
        }
    }
}
