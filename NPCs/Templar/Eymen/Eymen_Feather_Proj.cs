using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Templar.Eymen
{
    public class Eymen_Feather_Proj : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[20];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;

            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjWind[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.penetrate = 1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 2;
            Projectile.scale = Main.rand.NextFloat(.8f, 1.2f);
            Projectile.usesLocalNPCImmunity = true;
            Projectile.Redemption().friendlyHostile = true;
        }

        bool showShockwave;
        public float progress;
        Vector2 shockwavePos;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = texture.Size() / 2;
            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 drawPos = oldPos[i] - Main.screenPosition;
                Color color = Color.White * ((oldPos.Length - i) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, null, Projectile.GetAlpha(color.WithAlpha(0)) * .3f, Projectile.rotation, origin, Projectile.scale * ((oldPos.Length - i) / (float)oldPos.Length), spriteEffects, 0);
            }
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

            if (showShockwave)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                texture = CommonTextures.Shockwave;
                Vector2 drawOrigin = texture.Size() / 2;
                Vector2 v = shockwavePos + RedeHelper.OffsetWithRotation(Projectile, 0, 20);
                Vector2 scale = new(1, 0.3f);
                scale *= MathF.Pow(progress, 0.3f);
                float opacity = 1 - progress;
                Color color = Color.White * .5f;

                for (int i = 0; i < 3; i++)
                {
                    Main.EntitySpriteDraw(texture.Value, v - Main.screenPosition, null, Projectile.GetAlpha(color) * opacity, Projectile.rotation, drawOrigin, scale * .6f, spriteEffects, 0);
                    Main.EntitySpriteDraw(texture.Value, v - Main.screenPosition, null, Projectile.GetAlpha(color) * opacity, Projectile.rotation, drawOrigin, scale * 0.3f, spriteEffects, 0);
                }
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }

            return false;
        }

        public ref float AIState => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, .5f * Projectile.Opacity, .5f * Projectile.Opacity, .5f * Projectile.Opacity);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            switch (AIState)
            {
                case 0:
                    showShockwave = true;
                    shockwavePos = Projectile.Center;

                    for (int i = 0; i < 10; i++)
                    {
                        int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.AncientLight);
                        Main.dust[dust].noGravity = true;
                    }

                    Timer = 0;
                    AIState = 1;
                    break;
                case 1:
                    progress = Timer++ / 60;

                    Projectile.velocity *= 0.999f;
                    break;
            }
            if (Projectile.timeLeft <= 60)
                Projectile.alpha = (int)MathHelper.Lerp(255, 0, Projectile.timeLeft / 60f);


            if (Projectile.localAI[0]++ % 2 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                    oldPos[k] = oldPos[k - 1];
                oldPos[0] = Projectile.Center;
            }
        }
        public override void OnKill(int timeLeft)
        {

        }
    }
}