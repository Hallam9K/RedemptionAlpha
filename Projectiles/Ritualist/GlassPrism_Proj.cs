using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class GlassPrism_Lightmass : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];

        private int level;

        private float random;

        private float homingSpeed;

        private float turnResistance;
        public override string Texture => "Terraria/Images/Projectile_931";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public float[] oldrot = new float[10];
        public Vector2[] oldPos = new Vector2[10];
        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
        }
        public NPC target;
        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                level = Player.GetModPlayer<RitualistPlayer>().SpiritLevel;
                random = Main.rand.NextFloat(-0.2f, 0.2f);
                homingSpeed = 30f;
                homingSpeed = 50f;
                turnResistance = 10f;
            }
            if (Projectile.localAI[0]++ > 30)
            {
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center))
                {
                    Projectile.timeLeft = 30;
                    Projectile.friendly = true;
                    Projectile.Move(target.Center, homingSpeed, turnResistance);
                }
                else
                {
                    Projectile.friendly = false;
                    Projectile.velocity *= 0.96f;
                }
            }
            else
            {
                Projectile.velocity *= 0.96f;
                Projectile.velocity = Projectile.velocity.RotatedBy(random);
            }

            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
            }
            oldrot[0] = Projectile.rotation;
            oldPos[0] = Projectile.Center;
            Projectile.Opacity = Utils.GetLerpValue(240f, 220f, Projectile.timeLeft, clamped: true);
            Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2f;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 3; i++)
                RedeParticleManager.CreateRainbowParticle(Projectile.Center, RedeHelper.Spread(1), Main.rand.NextFloat(.2f, .25f) * Projectile.Opacity, Projectile.Opacity, Main.rand.Next(20, 40));
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 1);
            Vector2 origin = rect.Size() / 2f;
            Vector2 v = Projectile.Center + Vector2.UnitY * Projectile.gfxOffY;
            Color color = Main.DiscoColor;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY;
                color *= ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(color) * 0.5f, oldrot[k], origin, Projectile.scale, 0, 0);
            }
            Main.EntitySpriteDraw(texture, v - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, 0, 0);

            Texture2D flare = CommonTextures.RainbowParticle2.Value;
            Rectangle flareRect = flare.Frame(1, 1);
            Vector2 flareOrigin = flareRect.Size() / 2f;
            Vector2 scale = new(2, 1);
            Vector2 scale2 = new(1, 2);
            float pulse = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 20 / 20f, 0.8f, 1.2f, 0.8f, 1.2f, 0.8f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            color = Main.DiscoColor;
            Main.EntitySpriteDraw(flare, v - Main.screenPosition, flareRect, Projectile.GetAlpha(color), Projectile.rotation + 1.57f, flareOrigin, scale * pulse * 0.2f, 0, 0);
            Main.EntitySpriteDraw(flare, v - Main.screenPosition, flareRect, Projectile.GetAlpha(color), Projectile.rotation, flareOrigin, scale2 * pulse * 0.2f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class GlassPrism_Lance : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];

        private int level;

        private float randomSpawn;
        public override string Texture => "Terraria/Images/Projectile_932";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public float[] oldrot = new float[10];
        public Vector2[] oldPos = new Vector2[10];
        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 360;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public NPC target;
        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                level = Player.GetModPlayer<RitualistPlayer>().SpiritLevel;
                randomSpawn = Main.rand.NextFloat(80, 120);
                Projectile.rotation = Projectile.velocity.ToRotation();
            }
            if (Projectile.localAI[0]++ < 30)
            {
                Projectile.Center = Player.Center + RedeHelper.PolarVector(randomSpawn, Projectile.velocity.ToRotation());
                Projectile.Opacity = MathHelper.Lerp(0, 1, Projectile.localAI[0] / 30);
                if (level >= 4)
                    if (RedeHelper.ClosestNPC(ref target, 600, Main.MouseWorld, true))
                        Projectile.rotation.SlowRotation(Projectile.Center.DirectionTo(target.Center).ToRotation(), 0.3f);
            }
            else
            {
                for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                    oldrot[k] = oldrot[k - 1];
                }
                oldrot[0] = Projectile.rotation;
                oldPos[0] = Projectile.Center;

                Projectile.velocity = RedeHelper.PolarVector(30, Projectile.rotation);
                Projectile.friendly = true;
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 3; i++)
                RedeParticleManager.CreateRainbowParticle(Projectile.Center + Projectile.velocity, RedeHelper.Spread(1), Main.rand.NextFloat(.2f, .25f) * Projectile.Opacity, Projectile.Opacity, Main.rand.Next(20, 40));
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 1);
            Vector2 origin = new(rect.Width, rect.Height / 2);
            Vector2 v = Projectile.Center;
            Color color = Main.DiscoColor;

            if (Projectile.localAI[0] > 30)
            {
                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos = oldPos[k] - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY;
                    color *= ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(color) * 0.5f, oldrot[k], origin, Projectile.scale, spriteEffects, 0);
                }
            }
            Color color2 = Color.White with { A = 0 };
            Main.EntitySpriteDraw(texture, v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, rect, Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale * 1.1f, spriteEffects, 0);
            Main.EntitySpriteDraw(texture, v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, rect, Projectile.GetAlpha(color2), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class GlassPrism_Slash : ModProjectile
    {
        private ref float Timer => ref Projectile.ai[0];
        private ref float SwingType => ref Projectile.ai[1];
        private Player Owner => Main.player[Projectile.owner];

        private Vector2 spawnPoint;

        private Vector2 positionVector;

        private float progress;

        private float startRotation;
        public override string Texture => "Terraria/Images/Projectile_946";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 70;
            Projectile.height = 70;
            Projectile.scale = 1.5f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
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
                maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
                SoundEngine.PlaySound(SoundID.Item71 with { Volume = .5f, Pitch = 1f }, Projectile.position);
                spawnPoint = Main.MouseWorld + Main.rand.NextVector2Square(-20, 20);

                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 200, spawnPoint, true))
                    spawnPoint = target.Center + new Vector2(-Owner.direction * 120, 0) + Main.rand.NextVector2Square(-20, 20);

                Projectile.spriteDirection = Owner.direction;
                SwingType = Main.rand.NextBool() ? 1 : -1;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Projectile.Center = spawnPoint + positionVector;
            Projectile.rotation = positionVector.ToRotation();

            float offset = SwingType == 1 ? -0.08f : 0.08f;
            float extraUpdate = Projectile.extraUpdates + 1;
            Projectile.localNPCHitCooldown = (int)(maxTime * extraUpdate);
            progress = Timer / (maxTime * 2 * extraUpdate);

            if (progress == 0)
            {
                startRotation = 0;
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
            }
            if (progress <= 1f)
            {
                float swingProgress = EaseFunction.EaseQuinticOut.Ease(progress);
                float initialRotation = 0.3f;
                float angle = (swingProgress * -0.65f + initialRotation) * MathHelper.TwoPi * SwingType;

                Vector2 ellipse = new(150 * MathF.Cos(angle), 150 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Projectile.spriteDirection;
                positionVector = ellipse;
            }
            else
                Projectile.Kill();

            if (progress < 0.33f)
            {
                Projectile.friendly = true;
            }
            else
            {
                Projectile.alpha = (int)(MathHelper.Lerp(0, 255, progress));
                Projectile.friendly = false;
            }

            TrailSetUp();
            Timer++;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            float rotation = Owner.direction == 1 ? MathHelper.ToRadians(55) : MathHelper.ToRadians(-55);
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 randVel = direction.RotatedBy(rotation + Main.rand.NextFloat(-1, 1));
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 150, 1.5f, Main.DiscoColor, 12);
        }

        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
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
                    trailCache.Add(spawnPoint + trailVector[i] * 1.5f);
                }
            }
        }
        public void ManageTrail()
        {
            trail = new Ellipse(RedeGraphics.Instance.Primitives, factor => 1,
            factor =>
            {
                Color color = Main.DiscoColor;
                float opacity = MathHelper.Clamp(2 - 2 * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), spawnPoint);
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
            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["horizontalFlip"]?.SetValue(false);
            effect.Parameters["tipColor"]?.SetValue(new Vector4(1, 1, 1, 0));
            effect.Parameters["minimumDistanceFromCenter"]?.SetValue(1f);
            effect.Parameters["squishPowerInverse"]?.SetValue(1);
            effect.Parameters["interpolantStart"]?.SetValue(0.9f);
            effect.Parameters["interpolantEnd"]?.SetValue(0.95f);
            effect.Parameters["squishToEdgeFactor"]?.SetValue(2);
            effect.Parameters["intensity"]?.SetValue(2);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 1);
            Vector2 origin = new(rect.Width / 2, rect.Height / 2);
            Vector2 v = Projectile.Center;

            float alpha = Timer >= 2 ? 1 : 0; 
            Color color = Main.DiscoColor * alpha;
            Color color2 = Color.White with { A = 0 } * alpha;
            Main.EntitySpriteDraw(texture, v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, rect, Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale * 1.1f, 0, 0);
            Main.EntitySpriteDraw(texture, v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, rect, Projectile.GetAlpha(color2), Projectile.rotation, origin, Projectile.scale, 0, 0);
            return false;
        }
    }
}
