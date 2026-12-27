using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class RenderCard_Proj : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float ReturnDelay => ref Projectile.ai[1];
        private ref float Level => ref Projectile.ai[2];

        public float progress;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/RenderCard";
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 42;
            Projectile.height = 42;
            Projectile.rotation = Main.rand.NextFloatDirection() * 2;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
            Projectile.extraUpdates = 2;
        }
        public override void AI()
        {
            if (Timer == 0)
            {
                Player.itemRotation = MathHelper.ToRadians(-90f * Player.direction);
                Projectile.spriteDirection = Player.direction;

                ReturnDelay = 30 * Projectile.MaxUpdates;
                if (Player.GetModPlayer<RitualistPlayer>().SpiritLevel >= 1)
                {
                    ReturnDelay = 40 * Projectile.MaxUpdates;
                }
                if (Player.GetModPlayer<RitualistPlayer>().SpiritLevel >= 3)
                {
                    ReturnDelay = 50 * Projectile.MaxUpdates;
                }

                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<RenderCard_Sword>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI, 0, Player.GetModPlayer<RitualistPlayer>().SpiritLevel);
                if (Level >= 2)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<RenderCard_Sword>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI, 1, Player.GetModPlayer<RitualistPlayer>().SpiritLevel);
                }
            }
            Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0f);

            if (Timer < 16)
                Player.itemRotation -= MathHelper.ToRadians(-5f * Player.direction);

            Projectile.rotation += 0.5f * Projectile.spriteDirection;

            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);

            if (Timer >= 15 * Projectile.MaxUpdates)
            {
                if (ReturnDelay > 0)
                {
                    Projectile.velocity *= 0.9f;
                }
                else
                {
                    Projectile.Move(playerCenter, 10, 2);
                    Projectile.tileCollide = false;
                    if (playerCenter.Distance(Projectile.Center) < 50)
                        Projectile.Kill();
                }
                ReturnDelay--;
            }
            Timer++;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 16;
            height = 16;
            return true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Timer = 15 * Projectile.MaxUpdates;
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 1 - damageReduction;
            damageReduction += 0.05f;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation + MathHelper.PiOver2, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class RenderCard_Sword : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private Projectile HostIndex => Main.projectile[(int)Projectile.ai[0]];
        private ref float Direction => ref Projectile.ai[1];
        private ref float Level => ref Projectile.ai[2];
        private ref float Timer => ref Projectile.localAI[0];

        private Vector2 hostCenter;

        private Vector2 positionVector;

        private float startRotation;
        public override string Texture => "Terraria/Images/Projectile_946";
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override bool ShouldUpdatePosition() => true;
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 70;
            Projectile.height = 70;
            Projectile.alpha = 255;
            Projectile.scale = 0.5f;

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 45;
            Projectile.extraUpdates = 2;

            trailVector = new Vector2[trailLength];
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            if (!HostIndex.active)
                Projectile.Kill();

            if (Timer == 0)
            {
                Projectile.spriteDirection = Player.direction;
                Projectile.velocity = Vector2.UnitY.RotatedBy(3.14f * Direction);
                startRotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                if (Level >= 4)
                    Projectile.scale = 0.75f;
            }
            hostCenter = HostIndex.Center;
            Projectile.Center = hostCenter + positionVector;
            Projectile.rotation = (Projectile.Center - hostCenter).ToRotation();

            float angle = Timer / 480f;
            float modifiedProgress = angle;
            float x = MathF.Cos(modifiedProgress * MathHelper.TwoPi * Projectile.spriteDirection * 12);
            float y = MathF.Sin(modifiedProgress * MathHelper.TwoPi * Projectile.spriteDirection * 12);
            Vector2 ellipse = new(x, y);
            positionVector = ellipse.RotatedBy(startRotation) * 150f * Projectile.scale;

            if (HostIndex.ai[0] < 15)
            {
                Projectile.friendly = false;
                Projectile.Opacity = 0;
            }
            else
            {
                if (HostIndex.ai[1] > 0)
                {
                    Projectile.friendly = true;
                    Projectile.Opacity = Utils.GetLerpValue(15, 30, HostIndex.ai[0]);

                    if (Main.rand.NextBool(6))
                        MakeDust(1 * Projectile.scale);
                }
                else
                {
                    Projectile.Opacity = Utils.GetLerpValue(-15, 0, HostIndex.ai[1]);
                    if(Projectile.Opacity < 0.1f)
                        Projectile.friendly = false;
                }
            }
            Timer++;
            TrailSetUp();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(HostIndex.Center, Projectile.Center, 0);
            Vector2 lineEnd = Vector2.Lerp(HostIndex.Center, Projectile.Center, 1);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.95f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(3) * 120, 1.25f, Color.LightYellow);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2, Color.LightYellow.WithAlpha(1));
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            damageReduction += 0.05f;
            modifiers.FinalDamage *= (1 - damageReduction);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawSword();
            return false;
        }
        public void MakeDust(float pos)
        {
            float rotation = positionVector.ToRotation();
            Vector2 drawPos = Projectile.Center + RedeHelper.PolarVector(pos, rotation) + new Vector2(Main.rand.NextFloat(-4, 4));
            Vector2 vel = RedeHelper.PolarVector(4, rotation + MathHelper.PiOver2 * Projectile.spriteDirection);
            Color c = Color.LightGoldenrodYellow;
            c.A = 0;
            RedeParticleManager.CreateSimpleStarParticle(drawPos, vel, 0.25f, c, 1, 0.9f, 20);
        }
        public void DrawSword()
        {
            Texture2D texture = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Vector2 origin = texture.Size() / 2f;
            Color c = new(220, 150, 50, 0);
            float rot = Projectile.rotation + MathHelper.PiOver2;
            for (float i = 0f; i <= 0.9f; i += 0.05f)
            {
                Vector2 drawPos = Vector2.Lerp(hostCenter, Projectile.Center, i);
                Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, null, c * Projectile.Opacity * 0.75f, rot, origin, Projectile.scale, 0);
            }
        }

        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private int trailLength = 12;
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
                    trailCache.Add(hostCenter + trailVector[i]);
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
                Color color = new(220, 150, 120, 255);
                float opacity = Projectile.Opacity;
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), hostCenter);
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
            effect.Parameters["minimumDistanceFromCenter"]?.SetValue(0.1f);
            effect.Parameters["squishToEdgeFactor"]?.SetValue(1);
            effect.Parameters["squishPowerInverse"]?.SetValue(0.75f);
            effect.Parameters["tipColor"]?.SetValue(new Vector4(1, 1, 1, 0));
            effect.Parameters["interpolantStart"]?.SetValue(0.5f);
            effect.Parameters["interpolantEnd"]?.SetValue(1f);
            effect.Parameters["intensity"]?.SetValue(4);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
