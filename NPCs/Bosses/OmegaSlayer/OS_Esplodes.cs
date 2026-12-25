using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Projectiles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_Esplodes : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 99999999;
            ElementID.ProjThunder[Type] = true;
        }
        private int maxTime;
        private int maxTimer;
        private int rotationDir;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            maxTime = 600;
            maxTimer = 30;
            rotationDir = Main.rand.NextBool() ? 1 : -1;

            InitializeTrail();
        }
        private ref float Timer => ref Projectile.ai[0];
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not OS || !npc.HasValidTarget)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = new Vector2(npc.Center.X + 4 * npc.spriteDirection, npc.Center.Y - 16);

            if (Projectile.timeLeft >= maxTime - 70)
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(Utils.GetLerpValue(maxTime - 60, maxTime, Projectile.timeLeft, true) * 0.02f * rotationDir);
            }
            else
            {
                thickness = 1500;
                Projectile.hostile = Timer == 0;
                if (Timer == 0)
                    SoundEngine.PlaySound(CustomSounds.Laser1, Projectile.position);
                if (Timer++ > maxTimer)
                    Projectile.Kill();
            }

            Projectile.Opacity = Timer > 0 ? BaseUtility.MultiLerp(EaseFunction.EaseQuinticOut.Ease(Timer / maxTimer), 1, 0) : 0;
            TrailSetUp();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            Texture2D glow = Request<Texture2D>("Redemption/Textures/RedEyeFlare").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float glowScale = 1f;
            Color edge = Projectile.GetAlpha(Color.Red);
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), Projectile.GetAlpha(edge), 0, origin2, glowScale * 2, 0, 0);
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), Projectile.GetAlpha(edge), 0, origin2, glowScale * 2, 0, 0);
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), Projectile.GetAlpha(edge), 0, origin2, glowScale * 2, 0, 0);
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), Projectile.GetAlpha(Color.White), 0, origin2, glowScale * 1.5f, 0, 0);
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), Projectile.GetAlpha(Color.White), 0, origin2, glowScale * 1.5f, 0, 0);
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), Projectile.GetAlpha(Color.White), 0, origin2, glowScale * 1.5f, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #region draw trail
        private DanTrail trail;
        private DanTrail trail2;
        private List<Vector2> cache = new();
        private List<Vector2> cache2 = new();
        private int NumPoints = 300;
        private float thickness = 20;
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
            cache2 = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float internalDiv = i / (NumPoints - 1);
                float modifiedProgress = internalDiv;
                Vector2 result = Projectile.velocity.RotatedBy(Utils.GetLerpValue(maxTime - 60, maxTime, Projectile.timeLeft, true) * 0.25f) * length * modifiedProgress;
                cache.Add(anchorPoint + result);

                result = Projectile.velocity.RotatedBy(Utils.GetLerpValue(maxTime - 60, maxTime, Projectile.timeLeft, true) * -0.25f) * length * modifiedProgress;
                cache2.Add(anchorPoint + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float widthFunc = Timer > 0 ? EaseFunction.EaseQuinticOut.Ease(factor) : 1;
                float flashFunc = Timer > 0 ? Projectile.Opacity : 1;
                return thickness * widthFunc * flashFunc;
            },
            factor =>
            {
                Color c = Color.Red;
                float opacity = Timer > 0 ? Projectile.Opacity : Utils.GetLerpValue(maxTime, maxTime - 60, Projectile.timeLeft, true) * Utils.GetLerpValue(maxTime - 70, maxTime - 60, Projectile.timeLeft, true) * 0.5f;
                return c * opacity;
            });

            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float widthFunc = Timer > 0 ? EaseFunction.EaseQuinticOut.Ease(factor) * 0.2f : 1;
                float flashFunc = Timer > 0 ? Projectile.Opacity : 1;
                return thickness * widthFunc * flashFunc;
            },
            factor =>
            {
                Color c = Timer > 0 ? Color.White : Color.Red;
                float opacity = Timer > 0 ? Projectile.Opacity : Utils.GetLerpValue(maxTime, maxTime - 60, Projectile.timeLeft, true) * Utils.GetLerpValue(maxTime - 70, maxTime - 60, Projectile.timeLeft, true) * 0.5f;
                return c * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
            trail2.SetPositions(cache2.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //Trail_6
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/Trail_4").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["uTime"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(1);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }

        #endregion
        #region Collisions
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = Projectile.velocity.SafeNormalize(default);
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + unit * length, 16, ref point))
                return true;
            else
                return false;
        }
        #endregion
    }
}
