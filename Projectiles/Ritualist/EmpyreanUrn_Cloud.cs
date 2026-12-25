using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class EmpyreanUrn_Cloud : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_751";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            ElementID.ProjWind[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 22;
            Projectile.height = 22;

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 60;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            InitializeTrail();
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            Projectile.rotation = Main.rand.NextFloatDirection();
        }
        public override void AI()
        {
            TrailSetUp();
            Projectile.rotation += 1f;
            for (int i = 0; i < 3; i++)
            {
                Vector2 glowPos = Projectile.Center + Main.rand.NextVector2Square(-8, 8);
                Vector2 glowVel = Projectile.velocity;
                Color c = new Color(100, 100, 100, 255) * 0.5f;
                float scale = Main.rand.NextFloat(0.2f, 0.4f);
                int duration = Main.rand.Next(16, 24);
                RedeParticleManager.CreateAdditiveGlowParticle(glowPos, glowVel, new Vector2(1f, 1f) * scale, c, duration, 0.8f);
            }
            if (!Projectile.friendly)
            {
                Projectile.velocity *= 0.75f;
            }
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 8;
            height = 8;
            return true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.friendly = false;
            Projectile.timeLeft = 10;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.Knockback *= 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail(); 
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() / 2;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
            return false;
        }
        #region draw trail
        private List<Vector2> trailCache = new();
        private DanTrail trail;
        private int NumPoints = 6;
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
            trailCache.Add(Projectile.Center + Projectile.velocity);
            while (trailCache.Count > NumPoints)
                trailCache.RemoveAt(0);
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(12),
            factor =>
            {
                float widthFunction = 16;
                return widthFunction;
            },
            factor =>
            {
                Color color1 = Color.LightSkyBlue;
                Color color2 = Color.LightBlue;
                Color color3 = Color.White;

                float lp = factor.X;
                Color lerpColor = BaseUtility.MultiLerpColor(lp, color1, color2, color3);
                lerpColor = Color.Lerp(Color.Transparent, lerpColor, EaseFunction.EaseQuadIn.Ease(lp));
                float opacity = 1;
                return lerpColor * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(trailCache.ToArray(), Projectile.Center + Projectile.velocity * 2);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //Trail_6
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["uTime"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(1);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
