using Microsoft.Build.Construction;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.DamageClasses;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class OrichalcumSpork_Petal : ModProjectile
    {
        public ref float Timer => ref Projectile.ai[0];

        public bool slowFall;

        public float random;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FlowerPetal;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjNature[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1200;
            Projectile.tileCollide = true;
            Projectile.rotation = RedeHelper.RandomRotation();
            random = Main.rand.NextFloat(1, 3);
            slowFall = Main.rand.NextBool();
        }
        //public override bool? CanCutTiles() => false;
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, .2f, 0, .2f);

            Projectile.rotation += Projectile.velocity.X / 40;
            Projectile.velocity.Y += 0.1f;
            Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y, 1);

            if (slowFall)
                Projectile.velocity.X += 0.1f * MathF.Sin(MathHelper.ToRadians(Timer));
            else
                Projectile.velocity.X -= 0.1f * MathF.Sin(MathHelper.ToRadians(Timer));

            Projectile.velocity.X = MathHelper.Clamp(Projectile.velocity.X, -3, 3);

            if (tileCollide)
            {
                Projectile.velocity *= 0.9f;
                Projectile.alpha += 15;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
            for (int k = oldRot.Length - 1; k > 0; k--)
                oldRot[k] = oldRot[k - 1];
            oldRot[0] = Projectile.rotation;

            Timer += random;
        }
        private bool tileCollide;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            tileCollide = true;
            return false;
        }
        private float[] oldRot = new float[10];
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 3);
            Vector2 drawOrigin = rect.Size() * 0.5f;
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + new Vector2(11) ;
                Color color = Color.Purple * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, rect, color.WithAlpha(0), oldRot[k], drawOrigin, Projectile.scale * 1.25f, 0, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor with { A = 0 }), Projectile.rotation, drawOrigin, Projectile.scale * (1.25f + MathF.Sin(Timer / 20f) * 0.1f), SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
