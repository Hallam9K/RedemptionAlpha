using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class WeightOfRegrets : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS);
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 600;
            Item.DamageType = DamageClass.Melee;
            Item.width = 92;
            Item.height = 84;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 55, 0, 0);
            Item.UseSound = null;
            Item.autoReuse = true;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shoot = ProjectileType<WeightOfRegrets_Proj>();
            Item.shootSpeed = 10;
            Item.rare = RarityType<SoullessRarity>();
            Item.Redemption().TechnicallyHammer = true;
            Item.Redemption().HideElementTooltip[ElementID.Arcane] = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<StunnedDebuff>());
        }
        public override bool MeleePrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, ProjectileType<WeightOfRegrets_Proj>(), damage, knockback, player.whoAmI);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<ArtifactFragment2>())
                .AddIngredient(ItemType<VesselFragment>(), 4)
                .AddCondition(RedeConditions.RepairedByFallen)
                .DisableDecraft()
                .Register();
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
    }
    public class WeightOfRegrets_Proj : TrueMeleeProjectile
    {
        public ref float Timer => ref Projectile.localAI[0];
        public Vector2 positionVector;
        public Vector2 startVector;
        private float Rot;
        private float Length;
        private float progress;
        private bool landed;
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/WeightOfRegrets";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 60;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 24;
            Projectile.Redemption().IsHammer = true;
            Projectile.noEnchantmentVisuals = true;

            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            Utils.WriteVector2(writer, startVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            startVector = Utils.ReadVector2(reader);
        }
        private Player Owner => Main.player[Projectile.owner];
        public int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = SetUseTime(Owner.HeldItem.useTime);
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
            }
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Lighting.AddLight(Projectile.Center, 1, 1, 1);

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Projectile.spriteDirection = Owner.direction;
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (!landed)
            {
                if (Timer++ == 0)
                {
                    Length = 90 * Projectile.scale;
                    startVector = RedeHelper.PolarVector(1, Projectile.spriteDirection * MathHelper.PiOver2 + MathHelper.PiOver2);
                }
                if (Timer == (int)(maxTime / 2 * Projectile.MaxUpdates))
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.6f }, Owner.position);
                }
                if (progress < 0.3f)
                {
                    Rot = -MathHelper.ToRadians(120 + 100f * MathF.Atan(5 * MathHelper.Pi * (progress - 0.5f))) * Projectile.spriteDirection;
                    positionVector = startVector.RotatedBy(Rot) * Length;
                }
                else if (progress < 1f)
                {
                    Projectile.friendly = true;
                    Rot = MathHelper.ToRadians(120 + 100f * MathF.Atan(5 * MathHelper.Pi * (progress - 0.5f))) * Projectile.spriteDirection;
                    positionVector = startVector.RotatedBy(Rot) * Length;
                }
                else
                    Projectile.Kill();

                Point tileBelow = new Vector2(Projectile.Bottom.X, Projectile.Bottom.Y).ToTileCoordinates();
                Tile tile = Framing.GetTileSafely(tileBelow.X, tileBelow.Y);

                if (progress > 0.53f && progress < 0.6f)
                {
                    if (Collision.SolidCollision(Projectile.position + new Vector2(0, Projectile.height / 2), Projectile.width, 4 + (Projectile.height / 2)) || tile is { HasUnactuatedTile: true } && Main.tileSolid[tile.TileType])
                    {
                        float volume = MathHelper.Lerp(0.5f, 1f, Projectile.velocity.Y / 40);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom with { Volume = volume }, Owner.Center);

                        for (int i = 0; i < 10; i++)
                            Dust.NewDust(new Vector2(Projectile.position.X, Projectile.Bottom.Y), Projectile.width, 2, DustID.Stone, 0f, -10f, Scale: 2);

                        if (Main.myPlayer == Projectile.owner)
                            Projectile.NewProjectile(Owner.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileType<WeightOfRegrets_Explosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);

                        float amt = Main.rand.Next(6, 9);
                        for (int i = 0; i < amt; i++)
                        {
                            if (Main.myPlayer == Projectile.owner)
                                Projectile.NewProjectile(Owner.GetSource_FromThis(), Projectile.Center, RedeHelper.PolarVector(-Main.rand.Next(10, 15), MathHelper.ToRadians(Main.rand.NextFloat(60, 150))), ProjectileType<Echo_Friendly>(), Projectile.damage / 3, 0, Projectile.owner);
                        }

                        Owner.RedemptionScreen().ScreenShakeIntensity += 4;
                        landed = true;
                    }
                }
            }
            else
            {
                Projectile.friendly = false;
                if (Projectile.ai[0]++ > maxTime / 2 * Projectile.MaxUpdates)
                    Projectile.Kill();
            }
            Projectile.Center = armCenter + positionVector;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + 3 * MathHelper.PiOver4;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            if (Timer == 2)
            {
                Projectile.alpha = 0;
                for (int i = 0; i < oldDirVector.Length; i++)
                    oldDirVector.SetValue(positionVector, i);
            }

            for (int k = oldDirVector.Length - 1; k > 0; k--)
            {
                oldDirVector[k] = oldDirVector[k - 1];
            }
            oldDirVector[0] = positionVector;

            if (Main.netMode != NetmodeID.Server && progress > 0.35f)
            {
                TrailHelper.ManageSwordTrailPosition(oldDirVector.Length, armCenter, oldDirVector, ref directionVectorCache, ref positionCache, 1.125f);
                ManageTrail();
            }

            if (++Projectile.ai[1] % (5 * Projectile.MaxUpdates) == 0)
            {
                RedeParticleManager.CreateSpiritParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-3f, 3f)), new Vector2(0, -1), 0.2f, RedeParticleManager.soulColors, Main.rand.Next(90, 121));
                RedeParticleManager.CreateSpiritParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-3f, 3f)), new Vector2(0, -1), 0.2f, Main.rand.Next(90, 121));
            }
        }

        public override bool? CanCutTiles() => true;

        bool firstHit;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);

            if (!firstHit)
            {
                float volume = MathHelper.Lerp(0.5f, 1f, Projectile.velocity.Y / 40);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom with { Volume = volume }, Owner.Center);

                for (int i = 0; i < 10; i++)
                    Dust.NewDust(new Vector2(Projectile.position.X, Projectile.Bottom.Y), Projectile.width, 2, DustID.Stone, 0f, -10f, Scale: 2);

                if (Main.myPlayer == Projectile.owner)
                    Projectile.NewProjectile(Owner.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileType<WeightOfRegrets_Explosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);

                float amt = Main.rand.Next(6, 9);
                for (int i = 0; i < amt / 2; i++)
                {
                    if (Main.myPlayer == Projectile.owner)
                        Projectile.NewProjectile(Owner.GetSource_FromThis(), Projectile.Center, RedeHelper.PolarVector(-Main.rand.Next(10, 15), MathHelper.ToRadians(Main.rand.NextFloat(60, 150))), ProjectileType<Echo_Friendly>(), Projectile.damage / 3, 0, Projectile.owner);
                }

                Owner.RedemptionScreen().ScreenShakeIntensity += 4;
                firstHit = true;
            }
        }
        #region slash trail property
        private Vector2[] oldDirVector = new Vector2[140];
        private List<Vector2> directionVectorCache = new();
        private List<Vector2> positionCache = new();
        private DanTrail trail;
        private Color baseColor = Color.GhostWhite;
        private Color endColor = RedeColor.SoullessColour;
        #endregion

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 14f * MathF.Pow(mult, 0.2f) * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity;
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

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/CrystalTrail").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            //trail?.Render(effect);
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;

            Effect effect2 = Request<Effect>("Redemption/Effects/GlowTrail").Value;
            effect2.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect2.Parameters["sampleTexture"]?.SetValue(texture);
            effect2.Parameters["uTime"]?.SetValue(1);
            effect2.Parameters["repeats"]?.SetValue(-Owner.direction);
            effect2.Parameters["verticalFlip"]?.SetValue(Owner.direction == -1);
            effect2.Parameters["horizontalFlip"]?.SetValue(Owner.direction == -1);

            trail?.Render(effect2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = Projectile.spriteDirection == 1 ? new(texture.Height / 2, texture.Height / 2) : new(texture.Width - texture.Height / 2, texture.Height / 2);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector * 0.8f;

            DrawTrail();
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale * 1.1f, spriteEffects, 0);
            return false;
        }
    }
    public class WeightOfRegrets_Explosion : ModProjectile
    {
        private float GlowTimer;

        private bool Glow;

        public float dustScale = 2f;

        public float scale = 1f;

        public float glowScale = 2.5f;

        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Explosion");
        }
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            if (Glow)
            {
                GlowTimer += 3;
                if (GlowTimer > 60)
                {
                    Glow = false;
                    GlowTimer = 0;
                }
            }
            if (Projectile.localAI[0]++ == 0)
            {
                Glow = true;
                Projectile.alpha = 255;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 8;
                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), 0f, -2f, Scale: 1);
                    Main.dust[dust].velocity *= 3;
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].color = new Color(255, 255, 255, 0);
                }
            }
            if (Projectile.localAI[0] >= 20)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!target.boss)
                target.AddBuff(BuffType<StunnedDebuff>(), (int)(240 * target.knockBackResist));
            else
                target.AddBuff(BuffType<StunnedDebuff>(), (int)(20 * target.knockBackResist));
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 30f;
            Color edge = Color.GhostWhite * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (GlowTimer + 1)) * opacity;

            Vector2 position = Projectile.Center - Main.screenPosition;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * glowScale * 0.15f;
            Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge with { A = 0 }, 0, origin, shockwaveScale, 0, 0);
            return false;
        }
    }
}
