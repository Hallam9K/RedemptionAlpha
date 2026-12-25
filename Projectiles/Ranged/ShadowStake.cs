using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;


namespace Redemption.Projectiles.Ranged
{
    public class ShadowStake : ModProjectile
    {
        public ref float Timer => ref Projectile.ai[1];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;
            Projectile.tileCollide = true;

            Projectile.penetrate = 12;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.extraUpdates = 4;
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[0] is 1)
                Projectile.penetrate = 1;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (++Timer >= 75 && !stab && !stuck)
                Projectile.Kill();

            if (stab)
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                {
                    RedeParticleManager.CreateSpiritParticle(Projectile.Center + RedeHelper.PolarVector(-18f, oldDir) + Vector2.UnitY * 12, RedeHelper.PolarVector(-3f, MathHelper.PiOver2), .5f, Main.rand.Next(20, 30));
                }
                Projectile.friendly = false;
                Projectile.hide = true;
                stuck = false;
                Projectile.rotation = oldDir;
                Projectile.Center += stabbed.velocity;
                if (!stabbed.active || (Projectile.Center - stabbed.Center).Length() > 30f || Timer >= 300)
                    Projectile.Kill();
            }
            if (stuck)
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                {
                    RedeParticleManager.CreateSpiritParticle(Projectile.Center + RedeHelper.PolarVector(-18f, oldDir) + Vector2.UnitY * 12, RedeHelper.PolarVector(-2f, MathHelper.PiOver2), .5f, Main.rand.Next(20, 30));
                }
                Projectile.friendly = false;
                Projectile.hide = true;
                stab = false;
                Projectile.rotation = oldDir;
                Projectile.velocity = Vector2.Zero;
                if (Timer >= 300)
                    Projectile.Kill();
            }

            if (Timer == 4 && !stab && !stuck)
            {
                for (int k = 0; k < 10; k += 1)
                {
                    Vector2 vel = Projectile.rotation.ToRotationVector2();
                    Dust.NewDustPerfect(Projectile.Center - vel * 50f, DustID.Shadewood, vel.RotateRandom(0.25f) * Main.rand.NextFloat(6, 12), 0, default, 1).noGravity =true ;
                }
            }

        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return true;
        }
        public float oldDir;
        public bool stuck;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.penetrate = -1;
            oldDir = Projectile.rotation;
            if (!stuck)
                Projectile.Center += Projectile.velocity * 0.5f;
            stuck = true;
            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
                targetHitbox.Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
            return projHitbox.Intersects(targetHitbox);
        }

        public bool stab;
        NPC stabbed;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.penetrate == 2)
            {
                Projectile.penetrate = -1;
                oldDir = Projectile.rotation;
                Projectile.velocity *= 0;
                stab = true;
                stabbed = target;
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (stab)
            {
                if (stabbed != null && stabbed.active)
                {
                    if (stabbed.behindTiles)
                        behindNPCsAndTiles.Add(index);
                    else
                        behindNPCs.Add(index);
                    return;
                }
            }
            if (stuck)
            {
                behindNPCsAndTiles.Add(index);
            }
        }
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 3f;
        private readonly int NUMPOINTS = 10;
        public void DrawTrail()
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                Color projColor = Color.Black;
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity * 0.5f, projColor, projColor, projColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Color color = BaseUtility.MultiLerpColor(Timer / 600f, Color.Black, Color.GhostWhite);
            int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (stuck || stab)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<ShadowStakeExplosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, stuck ? 0 : 1, oldDir);
            else
            {
                oldDir = Projectile.rotation;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<ShadowStakeExplosion>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner, 0, oldDir);
            }
        }
    }
    public class ShadowStakeExplosion : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        private float GlowTimer;
        private bool Glow;
        public Color color = Color.White;
        public int dustID = DustID.BoneTorch;
        public int dustAmount = 5;
        public float dustScale = 0.25f;
        public float scale = 1f;
        public Vector2 dir;
        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[0] == 1)
            {
                Projectile.width = Projectile.height = 100;
                Projectile.Center -= new Vector2(25);
                dustScale = 0.25f;
                scale = 2f;
                dustID = DustID.BoneTorch;
            }
            dir = Projectile.ai[1].ToRotationVector2();
            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode with { Volume = 1f, Pitch = 0f, MaxInstances = 0 }, Projectile.position);
        }
        public override void AI()
        {
            if (Glow)
            {
                GlowTimer += 3;
                if (GlowTimer > 20)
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
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 3;
                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), -dir.X * 5, -dir.Y * 5, Scale: dustScale);
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(color.R, color.G, color.B) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
                for (int i = 0; i < dustAmount; i++)
                {
                    int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dustID, -dir.X * 5, -dir.Y * 5, Scale: dustScale);
                    Main.dust[dust].velocity *= 5;
                    Main.dust[dust].noGravity = true;
                }
                for (int i = 0; i < dustAmount; i++)
                {
                    int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f, Scale: dustScale);
                    Main.dust[dust].velocity *= 15;
                    Main.dust[dust].noGravity = true;
                }
            }
            if (Projectile.localAI[0] >= 20)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DreamsongBuff>(), 300);
        }
        public override void PostDraw(Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D GlowTex = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            Rectangle rect = new(0, 0, GlowTex.Width, GlowTex.Height);
            Vector2 origin = new(GlowTex.Width / 2, GlowTex.Height / 2);
            Vector2 position = Projectile.Center - Main.screenPosition;

            Texture2D teleportGlow = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Rectangle rect2 = new(0, 0, teleportGlow.Width, teleportGlow.Height);
            Vector2 origin2 = new(teleportGlow.Width / 2, teleportGlow.Height / 2);
            Vector2 position2 = Projectile.Center - Main.screenPosition;
            Color colour2 = Color.Lerp(color, color, 1f / GlowTimer * 10f) * (1f / GlowTimer * 10f);
            if (Glow)
            {
                Main.spriteBatch.Draw(GlowTex, position, new Rectangle?(rect), colour2 * 0.5f, Projectile.rotation, origin, scale * 0.5f, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2, Projectile.rotation, origin2, scale, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2 * 0.4f, Projectile.rotation, origin2, scale, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2 * 1.2f, Projectile.rotation, origin2, scale, SpriteEffects.None, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}
