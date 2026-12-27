using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.Particles;
using Redemption.Rarities;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class OmegaGrenadeLauncher : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ThunderS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<OmegaTechBlaster>();

            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");

            ElementID.ItemFire[Type] = true;
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.damage = 1000;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 72;
            Item.height = 42;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 4;
            Item.value = Item.sellPrice(0, 30, 0, 0);
            Item.rare = RarityType<GirusRarity>();
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.shootSpeed = 30;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.useAmmo = AmmoID.Rocket;
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 2;
            return true;
        }
        public override bool CanConsumeAmmo(Item ammo, Player player) => player.ItemUsesThisAnimation != 0;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ProjectileType<OmegaGrenadeLauncher_Held>();
        }
    }
    public class OmegaGrenadeLauncher_Held : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 8;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 72;
            Projectile.height = 42;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
        }
        public override bool ShouldUpdatePosition() => false;
        private int rocket = 1;
        private int maxTime;
        public override void AI()
        {
            Player Owner = Main.player[Projectile.owner];

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);
            maxTime = Owner.TotalUseTime;

            Projectile.Center = playerCenter;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            float num = 0;
            if (Projectile.spriteDirection == -1)
                num = MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;

            Vector2 gunPos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -4 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;

            if (!Owner.channel)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.localAI[2]++ < maxTime * 4)
                return;
            if (Projectile.localAI[0]++ >= maxTime && Projectile.localAI[1] < 4)
            {
                Projectile.frame = 2;
                if (Owner.PickAmmo(Owner.HeldItem, out rocket, out float shootSpeed, out int weaponDamage, out float weaponKnockback, out int usedAmmoId))
                {
                    SoundEngine.PlaySound(SoundID.Item61 with { Pitch = 0.2f }, Projectile.position);
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.ShotgunBlast1 with { Volume = 0.5f, Pitch = 0.2f }, Projectile.position);

                    shootSpeed *= Main.rand.NextFloat(0.7f, 1.3f);

                    if (Projectile.OwnedLocally)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, (Projectile.velocity.SafeNormalize(default) * shootSpeed).RotatedByRandom(.8f), ProjectileType<OmegaGrenadeLauncher_Bomb>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, 0, Main.rand.Next(2));
                }
                Projectile.localAI[0] = 0;
                Projectile.localAI[1]++;
            }
            if (Projectile.localAI[0] >= maxTime * 6)
            {
                Projectile.localAI[0] = 0;
                Projectile.localAI[1] = 0;
            }
            if (Projectile.frame >= 2 && ++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 7)
                    Projectile.frame = 0;
            }
        }
        Asset<Texture2D> glow;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            Rectangle rect = texture.Frame(1, 8, 0, Projectile.frame);
            Vector2 drawOrigin = Projectile.spriteDirection == 1 ? new(0, rect.Height / 2) : new(rect.Width, rect.Height / 2);
            Vector2 v = RedeHelper.PolarVector(20, Projectile.velocity.ToRotation());
            Vector2 pos = Projectile.Center;

            Main.EntitySpriteDraw(texture.Value, pos - v - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            Main.EntitySpriteDraw(glow.Value, pos - v - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class OmegaGrenadeLauncher_Bomb : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/OmegaSlayer/OSXBomb1";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1400;
        }
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.alpha = 0;
            Projectile.timeLeft = 600;
        }
        private ref float Timer => ref Projectile.ai[0];

        // 0 = x, 1 = +
        private ref float Variant => ref Projectile.ai[1];

        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
            }
            Projectile.velocity *= .9f;
            if (Projectile.velocity.Length() < 4)
            {
                Projectile.rotation.SlowRotation(0, MathHelper.Pi / 80);

                if ((int)Timer == 20)
                {
                    SoundEngine.PlaySound(CustomSounds.ShieldActivate, Projectile.position);
                    SoundEngine.PlaySound(CustomSounds.FocusBeam with { Pitch = -1f, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest, MaxInstances = 8 }, Projectile.position);
                }

                if (Timer > 20)
                {
                    var progress = MathHelper.SmoothStep(0, 1, (Timer - 50) / 40f);
                    for (int i = 0; i < MathHelper.Lerp(1, 3, progress); i++)
                    {
                        var position = Projectile.Center + Main.rand.NextVector2CircularEdge(200, 200) * Main.rand.NextFloat(0.75f, 2 - progress);
                        var color = Color.Lerp(Color.Red with { A = 0 } * 0.5f, Color.White with { A = 0 }, progress);
                        RedeParticleManager.CreateSharpParticle(position, position.DirectionTo(Projectile.Center) * Main.rand.NextFloat(10, 20), Main.rand.NextFloat(0.7f, 1.2f), color);
                    }
                }

                if (Timer > 75)
                    Projectile.localAI[0] = MathHelper.Lerp(Projectile.localAI[0], 0.75f, 0.15f);

                if (Timer++ >= 90)
                {
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;

                    for (int i = 0; i < 4; i++)
                    {
                        var rotation = Variant == 0 ? 1.57f / 2 + 1.57f * i : 1.57f * i;

                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitX.RotatedBy(rotation), ProjectileType<OmegaGrenadeLauncher_Laser>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }

                    Projectile.Kill();
                }
            }
            else
                Projectile.rotation += Projectile.velocity.X / 40 * Projectile.direction;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode.WithPitchOffset(-0.3f), Projectile.position);

            RedeDraw.SpawnFancyExplosion(Projectile.Center, Color.Red, 6, .85f, 15, 2, 10, .5f, RedeHelper.RandomRotation());

            for (int i = 0; i < 12; i++)
                RedeParticleManager.CreateSharpParticle(Projectile.Center, Vector2.UnitX.RotatedBy(MathF.Tau * (i / 12f) + Main.rand.NextFloat(-0.25f, 0.25f)) * Main.rand.NextFloat(20, 30), 1f, Color.Red with { A = 0 });
        }
        public override bool PreDraw(ref Color lightColor)
        {
            for (int k = 0; k < 4; k += 1)
            {
                var rotation = Variant == 0 ? 1.57f / 2 + 1.57f * k : 1.57f * k;

                Vector2 vel = Vector2.UnitX.RotatedBy(rotation);
                DrawTelegraph(vel);
            }

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

            if (Variant != 0)
	            texture = OSXBomb.AltTexture.Value;

            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, 0);
            return false;
        }
        private void DrawTelegraph(Vector2 v)
        {
            Vector2 pos = Projectile.Center + v - Main.screenPosition;
            float rotation = -v.ToRotation();
            Vector2 scale = new Vector2(Timer / 3f * MathF.Pow(1f - Projectile.localAI[0], 2), (1f - Projectile.localAI[0]) * 0.2f);

            Main.EntitySpriteDraw(OSXBomb.TelegraphTexture.Value, pos, new Rectangle(0, 0, 64, 128), Color.DarkRed with { A = 0 } * (Projectile.Opacity + Projectile.localAI[0] * 2), rotation, new Vector2(0, 64), scale, SpriteEffects.None, 0);

            var flicker = MathF.Sin(Main.GlobalTimeWrappedHourly * 6);
            Main.EntitySpriteDraw(OSXBomb.TelegraphTexture.Value, pos, new Rectangle(0, 0, 64, 128), Color.DarkRed with { A = 0 } * Projectile.Opacity * flicker, rotation, new Vector2(0, 64), scale * new Vector2(1 - flicker, 1 + flicker), SpriteEffects.None, 0);

            Main.EntitySpriteDraw(OSXBomb.TelegraphCapTexture.Value, pos, new Rectangle(0, 0, 64, 128), Color.DarkRed with { A = 0 } * Projectile.Opacity, -rotation, new Vector2(0, 64), scale.Y, SpriteEffects.None, 0);
        }
    }
    public class OmegaGrenadeLauncher_Laser : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1400;
            ElementID.ProjFire[Type] = true;
        }
        private float rand;
        public override void SetDefaults()
        {
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = 90;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            rand = Main.rand.NextFloat();

            InitializeTrail();
        }
        private Color c;
        public override void AI()
        {
            TrailSetUp();

            if (Projectile.timeLeft > 30)
            {
                Projectile.alpha -= 5;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 200, 255);

                if (Projectile.alpha <= 200)
                    Projectile.friendly = true;

                thickness = 30;

                Vector2 vel = Vector2.One.RotateRandom(6.28f);
                Vector2 pos = Projectile.Center;
                c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(255, 10, 80), new Color(255, 80, 10));
                ParticleSystem.NewParticle(pos, vel, new FlameParticle(20, 0.5f, 0.91f, 1, 1), c * 0.3f, 0.15f);
                RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, Vector2.One * 2, c, 20);
            }
            if (Projectile.timeLeft <= 30)
            {
                FadeOut();
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
	        var glow = OSXBomb.SoftGlowTexture.Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float glowScale = 0.15f + 0.05f * MathF.Sin(-Main.GameUpdateCount * 0.125f);
            Color edge = Projectile.GetAlpha(c);
            Color core = Projectile.GetAlpha(Color.LightSalmon);
            Vector2 position = Projectile.Center - Main.screenPosition;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, glowScale * 1.5f, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
            }
            position = Projectile.Center + RedeHelper.PolarVector(length, Projectile.velocity.ToRotation()) - Main.screenPosition;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, glowScale * 1.5f * 10, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale * 10, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale * 10, 0, 0);
            }
        }
        public int fadeOutTimer;
        private void FadeOut()
        {
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.timeLeft = 2;
            Projectile.alpha += 20;

            if (Projectile.alpha >= 255)
                Projectile.Kill();
            fadeOutTimer++;
        }
        #region draw trail
        private DanTrail trail;
        private DanTrail trail2;
        private List<Vector2> cache = new();
        private int NumPoints = 30;
        private float thickness = 15;
        private float length = 2000;
        public void TrailSetUp()
        {
            ManageCache();
            ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 anchorPoint = Projectile.Center;
            cache = new List<Vector2>();

            for (int i = 0; i < NumPoints; i++)
            {
                cache.Add(anchorPoint);
            }
            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv;
                Vector2 result = Projectile.velocity.SafeNormalize(default) * length * modifiedProgress;

                cache.Add(anchorPoint + result);
            }
        }
        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float wave = MathF.Sin(factor * MathHelper.Pi * 8 - Main.GameUpdateCount * .125f);
                float widthFunc = wave * 0.1f + 1;
                return widthFunc * thickness;
            },
            factor =>
            {
                float opacity = Projectile.Opacity;
                return c * opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float wave = MathF.Sin(factor * MathHelper.Pi * 8 - Main.GameUpdateCount * .125f);
                float widthFunc = wave * 0.1f + 0.5f;
                return widthFunc * thickness;
            },
            factor =>
            {
                float opacity = Projectile.Opacity;
                return Color.White * opacity;
            });
        }
        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
            trail2.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);

            var effect = OSXBomb.LaserEffect.Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);

            //Trail_4 EnergyVertical FlameVertical Trail_2 Trails
            var tex0 = OSXBomb.GlowTrailTexture.Value;
            //Texture2D tex1 = Request<Texture2D>(Redemption.EMPTY_TEXTURE).Value;
            var tex1 = OSXBomb.SwirlNoiseTexture.Value;

            Color c = Color.White;
            c *= Projectile.Opacity;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTexture1"]?.SetValue(tex1);
            effect.Parameters["uColor"]?.SetValue(c.ToVector4());
            effect.Parameters["uTime"]?.SetValue(rand + Main.GameUpdateCount * 0.01f);
            effect.Parameters["strength"]?.SetValue(2);
            effect.Parameters["repeats"]?.SetValue(-3);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }

        #endregion
        #region Collisions
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = Projectile.velocity.SafeNormalize(default);
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + unit * length, thickness, ref point))
                return true;
            else
                return false;
        }
        #endregion
    }
}