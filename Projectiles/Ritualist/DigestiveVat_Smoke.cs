using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Helpers;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class DigestiveVat_Smoke : ModProjectile
    {
        private ref float Level => ref Projectile.ai[0];

        private int maxTime;

        private float noiseOffset;

        public override string Texture => "Redemption/Textures/Smoke";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjPoison[Type] = true;
            ElementID.ProjWind[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.alpha = 255;
            Projectile.rotation = RedeHelper.RandomRotation();

            Projectile.hostile = false;
            Projectile.friendly = true;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.penetrate = -1;

            noiseOffset = Main.rand.NextFloat();
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.tileCollide = Level < 4;
            Projectile.timeLeft = 180;
            if (Level >= 2)
                Projectile.timeLeft = 240;
            maxTime = Projectile.timeLeft;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, new Vector3(0.1f, 0.2f, 0.1f));

            Projectile.scale = 0.25f + 0.85f * Utils.GetLerpValue(maxTime, maxTime - 60, Projectile.timeLeft, true);

            Projectile.Opacity = Utils.GetLerpValue(maxTime, maxTime - 10, Projectile.timeLeft, true) * Utils.GetLerpValue(0f, 60, Projectile.timeLeft, true);
            Projectile.rotation += 0.01f;
            Projectile.velocity.X *= 0.98f;
            Projectile.velocity.Y -= MathF.Max(0.03f, Projectile.velocity.Y * 0.025f);

            Projectile.friendly = Projectile.Opacity > 0.5f;

            if (Level >= 3)
            {
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, !Projectile.tileCollide))
                    Projectile.Move(target.Center, 6, 20);
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return MiscHelper.CheckCircularCollision(Projectile.Center, (int)(32 + 24 * Projectile.scale), targetHitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Level >= 1)
                target.AddBuff(BuffType<BileDebuff>(), 60);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            //Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D texture = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            Color color = Color.DarkOliveGreen * Projectile.Opacity;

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
        public void DrawSmoke()
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.DarkOliveGreen), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}
