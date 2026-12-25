using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Particles;
using Redemption.Projectiles.Ranged;
using Redemption.Rarities;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class EmeraldJavelin : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<EmeraldCutter>();

            ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;

            ElementID.ItemFire[Type] = true;

            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 66;
            Item.height = 66;
            Item.value = Item.sellPrice(0, 20, 0, 0);
            Item.rare = RarityType<KingdomRarity>();

            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.reuseDelay = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = DamageClass.Ranged;
            Item.damage = 750;
            Item.knockBack = 7;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useTurn = true;
            Item.channel = true;

            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<EmeraldJavelin_Proj>();

            Item.Redemption().HideElementTooltip[ElementID.Fire] = true;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 2;
            return true;
        }

    }
    public class EmeraldJavelin_Proj : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Charge => ref Projectile.ai[0];
        public ref float AttackState => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
            ProjectileLists.ProjSpear[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.tileCollide = false;
            Projectile.penetrate = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        private int maxTime;
        public bool charged;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
            }
            maxTime = (int)MathF.Min(Owner.TotalUseTime, maxTime);
            Owner.ChangeDir(Projectile.direction);
            if (AttackState == 0)
            {
                if (Owner.channel)
                {
                    Vector2 rrp = Owner.RotatedRelativePoint(Owner.MountedCenter);
                    ProjHelper.HoldOutProjBasics(Projectile, Owner, rrp);
                    Projectile.Center = rrp + new Vector2(0, -8);
                    Projectile.spriteDirection = Projectile.direction;
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                    Projectile.timeLeft = 300;

                    Owner.heldProj = Projectile.whoAmI;
                    Owner.itemTime = 2;
                    Owner.itemAnimation = 2;
                    Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
                    Owner.bodyFrame.Y = 5 * Owner.bodyFrame.Height;

                    maxTime = (int)MathF.Min(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem), maxTime);
                    float speedBonus = 20f / maxTime;
                    Charge += 0.03f * speedBonus;
                    Charge = MathHelper.Clamp(Charge, 0, 1f);
                    if (Charge >= 1 && !charged)
                    {
                        SoundEngine.PlaySound(SoundID.Item88, Projectile.position);
                        Vector2 unitVel = Projectile.velocity.SafeNormalize(default);
                        Vector2 pos = Projectile.Center + unitVel * 60;
                        for (int i = 0; i < 3; i++)
                        {
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, Vector2.Zero, new(2, .2f), Color.LightGreen, 12);
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, Vector2.Zero, new(.2f, 1f), Color.LightGreen, 12);
                        }
                        charged = true;
                    }
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.Item19, Projectile.position);

                    Projectile.extraUpdates = 10;
                    Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld) * 16;
                    Projectile.tileCollide = true;
                    Projectile.friendly = true;
                    AttackState = 1;
                }
            }
            if (AttackState is 1)
            {
                Owner.itemRotation = MathHelper.Lerp(Owner.itemRotation, MathHelper.ToRadians(90f * Owner.direction), 0.02f);

                Color c = new Color(150, 255, 150);
                for (int i = -1; i < 2; i += 2)
                {
                    Vector2 pos = Projectile.Center + Projectile.velocity * 2 + Projectile.velocity.RotatedBy(1.57f * i) * 0.5f;
                    Vector2 vel = Projectile.velocity.RotatedBy(i * 2.85f);
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(1.6f, 0.1f) * 1, c, 12, 0.5f);
                }
            }
            if (AttackState == 3)
            {
                if (!impaled.active || impaled.dontTakeDamage || impaled.friendly || impaled.lifeMax <= 5 || impaled.Redemption().invisible || impaled.immortal)
                    Projectile.Kill();

                if (charged)
                {
                    if (Timer++ % 10 == 0)
                    {
                        Vector2 pos = Projectile.Center + new Vector2(Main.rand.Next(-200, 200), Main.rand.Next(-1200, -1000));
                        Vector2 vel = pos.DirectionTo(Projectile.Center) * 16;
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<EmeraldJavelin_Meteor>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                        Projectile.penetrate++;
                    }
                }
                Projectile.Center = impaled.Center + impaledPos + Projectile.velocity;
            }
            Projectile.hide = AttackState == 2 || AttackState == 3;
        }
        private NPC impaled;
        private Vector2 impaledPos;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.extraUpdates = 0;
            if (AttackState == 1)
            {
                Projectile.timeLeft = 120;
                AttackState = 3;
                impaled = target;
                impaledPos = Projectile.Center - target.Center;

                Vector2 drawPos = Projectile.Center + Projectile.velocity * 2;
                Vector2 direction = Projectile.velocity.SafeNormalize(default);
                RedeParticleManager.CreateSlashParticle(drawPos, direction * 40, 1.5f, new(110, 250, 50, 255), 8);
            }
        }
        public override bool ShouldUpdatePosition() => AttackState == 0 || AttackState == 1;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.extraUpdates = 0;
            if (AttackState == 1)
            {
                Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
                SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
                if (charged)
                {
                    if (Projectile.DistanceSQ(Main.LocalPlayer.Center) < 3000 * 3000)
                    {
                        SoundEngine.PlaySound(CustomSounds.FlameRise2.WithVolumeScale(.7f), Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.GigaFlame.WithPitchOffset(.6f).WithVolumeScale(.5f), Projectile.position);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 12;
                    }

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Bottom, new Vector2(0, -1), ProjectileType<EmeraldJavelin_Eruption>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    Projectile.friendly = false;
                    AttackState = 2;
                }
                Projectile.timeLeft = 120;
                Projectile.penetrate = 1;
            }
            AttackState = 2;
            Projectile.velocity = oldVelocity;
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 16;
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = Projectile.Center + Projectile.velocity * 2;
            particleOrchestraSettings.MovementVector = Projectile.velocity;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TerraBlade, settings, Projectile.owner);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void DrawStar()
        {
            Texture2D value = CommonTextures.BigFlare.Value;
            Vector2 origin = value.Size() / 2f;
            Color color = Color.LightGreen with { A = 0 };
            float pulse = BaseUtility.MultiLerp(Main.GameUpdateCount % 30 / 30f, 0.9f, 1.1f, 0.9f);
            Vector2 scale = new Vector2(0.5f, 1) * 0.2f;
            Vector2 drawPos = Projectile.Center + new Vector2(0, -8) + Projectile.velocity * 9 - Main.screenPosition;

            Main.EntitySpriteDraw(value, drawPos, null, color, 0, origin, scale * pulse, 0);
            Main.EntitySpriteDraw(value, drawPos, null, color, 1.57f, origin, scale * pulse, 0);
        }
    }
    public class EmeraldJavelin_Eruption : ModProjectile
    {
        private ref float Timer => ref Projectile.ai[2];

        private float thickness;

        private float length;

        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2400;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.width = 160;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;

            thickness = 60;
            length = 100;
            InitializeTrail();
        }
        public override void AI()
        {
            length = MathF.Min(100 * Timer, 1000);
            TrailSetUp();

            if (Timer++ > 180)
            {
                FadeOut();
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 spawnPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                    float distToRatio = 3 - 2f * MathF.Abs(spawnPos.X - Projectile.Center.X) / 80f;
                    Dust dust = Dust.NewDustPerfect(spawnPos, DustType<GlowDust>(), new Vector2(0, -15 * distToRatio), 0, Color.Salmon with { A = 0 }, 1.5f);
                    dust.noGravity = true;

                    Dust dust1 = Dust.NewDustPerfect(spawnPos, DustType<NoitaBombDust>(), new Vector2(0, -25 * distToRatio), 0, Color.Salmon with { A = 0 }, 1.5f);
                    dust1.noGravity = true;
                }

                Projectile.alpha -= 20;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);

                if (Projectile.alpha <= 0)
                    Projectile.friendly = true;

                Projectile.ai[1]++;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();

            Asset<Texture2D> tex = CommonTextures.SoftGlow;
            Rectangle rect = tex.Frame();
            Vector2 origin = rect.Size() / 2f;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i <= 16; i++)
            {
                Vector2 pos = Projectile.Center + new Vector2(10 * i - 80, 0);
                Main.EntitySpriteDraw(tex.Value, pos - Main.screenPosition, rect, Projectile.GetAlpha(Color.OrangeRed), 0, origin, 1, 0, 0f);
                Main.EntitySpriteDraw(tex.Value, pos - Main.screenPosition, rect, Projectile.GetAlpha(Color.OrangeRed), 0, origin, 1, 0, 0f);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        private void FadeOut()
        {
            Projectile.friendly = false;
            Projectile.alpha += 15;

            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }
        #region draw trail
        private DanTrail trail;
        private List<Vector2> cache = new();
        private readonly int NumPoints = 100;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                ManageTrail();
            }
        }
        public void ManageCache()
        {
            Vector2 anchorPoint = Projectile.Center;
            cache = new List<Vector2>();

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
                float widthFunc = EaseFunction.EaseCubicIn.Ease(1 - factor) + 0.5f;
                return widthFunc * thickness;
            },
            factor =>
            {
                Color color1 = Color.OrangeRed;
                Color color2 = Color.Yellow;
                Color color3 = Color.White;

                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);
                lerpColor = Color.Lerp(lerpColor, Color.Transparent, EaseFunction.EaseQuadIn.Ease(lp));
                float opacity = Projectile.Opacity;
                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/Laser").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);

            //Trail_4 EnergyVertical FlameVertical Trail_2 Trails
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_2").Value;
            Texture2D tex1 = Request<Texture2D>("Redemption/Textures/Noise/swirlnoiseharsh").Value;

            Color c = Color.LightYellow;
            c *= Projectile.Opacity;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTexture1"]?.SetValue(tex1);
            effect.Parameters["uColor"]?.SetValue(c.ToVector4());
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.025f);
            effect.Parameters["strength"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(-2);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }

        #endregion
        #region Collisions
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 unit = Projectile.velocity.SafeNormalize(default);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + unit * length * 0.33f, 160, ref point))
                return true;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + unit * length * 0.33f, Projectile.Center + unit * length * 0.66f, 120, ref point))
                return true;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + unit * length * 0.66f, Projectile.Center + unit * length, 80, ref point))
                return true;

            return false;
        }
        #endregion
    }
}
