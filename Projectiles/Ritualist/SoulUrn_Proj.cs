using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class SoulUrn_Bomb : ModProjectile
    {
        private static Asset<Texture2D> soulBomb2Tex;
        private static Asset<Texture2D> soulBomb3Tex;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            soulBomb2Tex = Request<Texture2D>(Texture + "2");
            soulBomb3Tex = Request<Texture2D>(Texture + "3");
        }
        public override void Unload()
        {
            soulBomb2Tex = null;
            soulBomb3Tex = null;
        }

        public Vector2 origCenter;
        public ref float Level => ref Projectile.ai[0];

        public Vector2[] oldPos = new Vector2[8];
        public float[] oldScale = new float[8];
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjExplosive[Type] = true;

            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 60;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 10;
        }
        public override void AI()
        {
            if (Projectile.timeLeft == 60)
            {
                if (Level is 1)
                {
                    Projectile.scale = .2f;

                    origCenter = Projectile.Center;
                    Projectile.width = 26;
                    Projectile.height = 26;
                    Projectile.Center = origCenter;
                }
                if (Level >= 2)
                {
                    Projectile.scale = .2f;

                    origCenter = Projectile.Center;
                    Projectile.width = 38;
                    Projectile.height = 38;
                    Projectile.Center = origCenter;
                }
            }
            Lighting.AddLight(Projectile.Center, .4f, .4f, .7f);

            Projectile.rotation += Projectile.velocity.X / 10;
            Projectile.velocity *= 0.95f;

            if (Projectile.scale < 1)
                Projectile.scale += .05f;

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldScale[k] = oldScale[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldScale[0] = Projectile.scale;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            Projectile.velocity.Y *= 0.5f;
            Projectile.velocity.X *= 0.8f;
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = 1f, Pitch = 0.1f }, Projectile.position);
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<SoulUrn_Explosion>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Level);
            int radius = Level < 2 ? 100 : 200;
            RedeHelper.NPCRadiusDamage(Projectile.Center, radius, Projectile, Projectile.damage, Projectile.knockBack, Projectile.CritChance);

            SoundEngine.PlaySound(SoundID.Zombie53, Projectile.position);
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;

            for (int i = 0; i < 15; i++)
            {
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 1);
                Main.dust[dust].velocity *= 3;
                Main.dust[dust].noGravity = true;
                Color dustColor = Color.GhostWhite with { A = 0 };
                Main.dust[dust].color = dustColor;
            }
            if (Level >= 2)
            {
                origCenter = Projectile.Center;
                Projectile.width = 200;
                Projectile.height = 200;
                Projectile.Center = origCenter;
            }
            if (Level > 0)
            {
                int num = Level >= 2 ? 5 : 3;
                int rot = Main.rand.Next(2);
                float rand = Main.rand.NextFloatDirection();
                for (int i = 0; i < num; i++)
                {
                    Vector2 direction = RedeHelper.PolarVector(1, rand + MathHelper.TwoPi * i / num);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction, ProjectileType<SoulUrn_Shard>(),
                        Projectile.damage / 2, Projectile.knockBack, Main.myPlayer, rot, Level);
                }
            }

            for (int i = 0; i < 6; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                Main.dust[dust].noGravity = true;
                Color dustColor = Color.GhostWhite;
                Main.dust[dust].color = dustColor;
                int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                Main.dust[dust2].noGravity = true;
                Color dustColor2 = Color.GhostWhite;
                Main.dust[dust2].color = dustColor2;
            }
            for (int i = 0; i < 12; i++)
            {
                int dust2 = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.WhiteTorch, 0, 0, Scale: 2);
                Main.dust[dust2].velocity *= 5f;
                Main.dust[dust2].noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = new(Projectile.width / 2, 14);
            if (Level is 1)
            {
                texture = soulBomb2Tex;
                drawOrigin = new(Projectile.width / 2, 21);
            }
            if (Level >= 2)
            {
                texture = soulBomb3Tex;
                drawOrigin = new(Projectile.width / 2, 29);
            }

            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 drawPos = oldPos[i] - Main.screenPosition;
                Color color = Color.White * ((oldPos.Length - i) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, null, Projectile.GetAlpha(color.WithAlpha(0)) * .3f, Projectile.rotation + MathHelper.PiOver2, drawOrigin, oldScale[i], spriteEffects, 0);
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(.5f)), Projectile.rotation + MathHelper.PiOver2, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class SoulUrn_Explosion : ModProjectile
    {
        public float GlowTimer;
        public Vector2 origCenter;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 30;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1, 146 / 255, 245 / 255);
            GlowTimer += 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> teleportGlow = CommonTextures.SoftGlow;
            Vector2 origin2 = teleportGlow.Size() / 2;
            Vector2 position2 = Projectile.Center - Main.screenPosition;

            float opacity = Projectile.timeLeft / 30f;
            Color edge = Color.GhostWhite * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (GlowTimer + 1)) * opacity;

            float scale = Projectile.ai[0] >= 2 ? 1 : 0.5f;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(teleportGlow.Value, position2, null, edge with { A = 0 }, 0, origin2, 6 * scale, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(teleportGlow.Value, position2, null, core with { A = 0 }, 0, origin2, 3 * scale, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(teleportGlow.Value, position2, null, core with { A = 0 }, 0, origin2, 3 * scale, SpriteEffects.None, 0);
            }
            return false;
        }
    }
    public class SoulUrn_Shard : ModProjectile
    {
        public float progress;
        public Vector2 origDir;

        public Color baseColor;
        public int fakeTimer;
        public List<Vector2> cache;
        public List<Vector2> cache2;
        public DanTrail trail;
        public DanTrail trail2;
        public readonly int NUMPOINTS = 40;
        public readonly float thickness = 2.5f;
        public override string Texture => "Redemption/NPCs/Bosses/Keeper/KeeperSoulCharge";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.penetrate = 2;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.timeLeft = 120;
            Projectile.ArmorPenetration = 5;
        }
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                origDir = Projectile.velocity;
            }
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            if (fakeTimer > 0 || Projectile.damage == 0)
            {
                baseColor = Color.Transparent;
                FakeKill();
            }
            else
            {
                baseColor = Color.GhostWhite;
                progress = Projectile.timeLeft / 120f;

                if (Projectile.ai[0] is 0)
                    Projectile.velocity = RedeHelper.PolarVector(50 * (progress / 6), origDir.ToRotation() + (progress * 4) * MathHelper.Pi);
                else
                    Projectile.velocity = RedeHelper.PolarVector(50 * (progress / 6), origDir.ToRotation() - (progress * 4) * MathHelper.Pi);
            }
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * .4f, Projectile.Opacity * .4f, Projectile.Opacity * .4f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center, baseColor, baseColor, baseColor, thickness);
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

            Main.spriteBatch.BeginDefault();
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;

            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
        }
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 0) * Projectile.Opacity;
        public void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f);
                    Main.dust[dustIndex].velocity *= 0.6f;
                    Main.dust[dustIndex].noGravity = true;
                }
            }
            if (fakeTimer >= 60)
                Projectile.Kill();

            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
        }
    }
}
