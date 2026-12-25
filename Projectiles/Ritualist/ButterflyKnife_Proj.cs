using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class ButterflyKnife_Scale : ModProjectile
    {
        private Vector2 pos;
        public override string Texture => "Terraria/Images/Item_1995";
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }
        public override void OnSpawn(IEntitySource source)
        {
            NPC npc = Main.npc[(int)Projectile.ai[0]];
            Projectile.rotation = Main.rand.NextFloatDirection();
            pos = new Vector2(Main.rand.Next(0, npc.width), Main.rand.Next(0, npc.height));
        }
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[0]];
            if (!npc.active)
                Projectile.Kill();

            Projectile.velocity *= 0;
            Projectile.Center = npc.position + pos;

            if (Projectile.ai[1] == 1)
                Projectile.Kill();

            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.3f, Projectile.Opacity * 0.1f, Projectile.Opacity * 0.3f);
        }
        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[1] == 1)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<ButterflyKnife_Explosion>(), Projectile.damage, Projectile.knockBack, Main.myPlayer);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale * 0.5f, effects, 0);
            return false;
        }
    }
    public class ButterflyKnife_Explosion : ModProjectile
    {
        private float GlowTimer;
        private float Rot;
        private float scale = 0.5f;
        private bool Glow;
        private Color color = Color.Violet;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            GlowTimer += 3;

            if (Projectile.localAI[0] == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(8, 12), MathHelper.ToRadians(Main.rand.Next(80, 140)) * i);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction, ProjectileType<Butterfly_Gas>(), Projectile.damage, 0, Projectile.owner);

                    RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, direction.RotateRandom(0.1f), Main.rand.NextFloat(0.15f, 0.3f), Color.BlueViolet.WithAlpha(0), 0.75f, 0.91f, 80);
                    RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, direction.RotateRandom(0.1f), Main.rand.NextFloat(0.15f, 0.3f), Color.LightBlue.WithAlpha(0), 0.75f, 0.91f, 80);
                }

                Projectile.alpha = 255;
                Rot = Main.rand.NextFloat(MathHelper.PiOver4, 3 * MathHelper.PiOver4);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 1;
                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 1);
                    Main.dust[dust].velocity *= 2;
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(color.R, color.G, color.B) { A = 0 };
                    Main.dust[dust].color = dustColor;

                    Dust dust8 = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(47, 47), DustID.HallowedTorch, Projectile.velocity * 0.2f, 0, Scale: 1.5f);
                    dust8.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                    dust8.noGravity = true;
                }
            }
            if (Projectile.localAI[0]++ >= 20)
                Projectile.Kill();
        }
        public override void PostDraw(Color lightColor)
        {
            Texture2D teleportGlow = Request<Texture2D>("Redemption/Textures/Shockwave").Value;
            Rectangle rect2 = new(0, 0, teleportGlow.Width, teleportGlow.Height);
            Vector2 origin2 = new(teleportGlow.Width / 2, teleportGlow.Height / 2);
            Vector2 position2 = Projectile.Center - Main.screenPosition;
            Color colour2 = Color.Lerp(color, color, 1f / GlowTimer * 10f) * (1f / GlowTimer * 10f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2, Rot, origin2, scale, SpriteEffects.None, 0);
            Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2 * 0.4f, Rot, origin2, scale, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class Butterfly_Gas : ModProjectile
    {
        public override string Texture => "Redemption/Textures/IceMist";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjNature[Type] = true;
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.scale = 1;
            Projectile.penetrate = 4;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.rotation = RedeHelper.RandomRotation();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            noiseOffset = Main.rand.NextFloat();
        }
        public override void AI()
        {
            Vector3 light = new Vector3(0.6f, 0.3f, 0.6f) * Projectile.Opacity;
            Lighting.AddLight(Projectile.Center, light.X, light.Y, light.Z);

            Projectile.rotation += Projectile.velocity.Length() / 40 * Projectile.spriteDirection;
            Projectile.velocity *= .92f;

            Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, Projectile.timeLeft / 60f);
            if (Projectile.alpha >= 100)
                Projectile.friendly = false;
        }
        private float noiseOffset;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            Color color = Color.BlueViolet * Projectile.Opacity;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);

            Effect effect = Request<Effect>("Redemption/Effects/Mist").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/noise").Value;

            float progress = Utils.GetLerpValue(30, 0, Projectile.timeLeft, true);
            float opacity = EaseFunction.EaseQuadIn.Ease(progress);
            effect.Parameters["uImageSize0"]?.SetValue(texture.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["noiseIntensity"]?.SetValue(0.25f);
            effect.Parameters["noiseOffset"]?.SetValue(new Vector2(noiseOffset));
            effect.Parameters["progress"]?.SetValue(0.5f + 0.25f * opacity);
            effect.Parameters["fadeoutFactor"]?.SetValue(2);

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, rect, color, Projectile.rotation, drawOrigin, Projectile.scale * 3, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
