using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.Alrok
{
    public class EmeraldKnight_SlashWave : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 106;
            Projectile.height = 60;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
        }
        public float squish;
        public override void AI()
        {
            Projectile.LookByVelocity();
            squish += 0.04f;
            Projectile.velocity *= 0.9f;
            Projectile.Opacity = EaseFunction.EaseQuinticIn.Ease(Utils.GetLerpValue(0, 30, Projectile.timeLeft, true));
        }
        public override bool CanHitPlayer(Player target) => Projectile.alpha <= 200 && Projectile.velocity.Length() > 4;
        public override bool? CanHitNPC(NPC target) => Projectile.alpha <= 200 && Projectile.velocity.Length() > 4 ? null : false;
        public override bool? CanCutTiles() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 scale = new(Projectile.scale + squish, Projectile.scale - squish - 0.5f);
            Color c = new(155, 255, 155, 0);

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = c * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.position + drawOrigin - Main.screenPosition, null, Projectile.GetAlpha(c), Projectile.rotation, drawOrigin, scale, effects, 0);
            return false;
        }
    }
    public class EmeraldKnight_SlashWave_Alt : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Kingdom/Alrok/EmeraldKnight_SlashWave";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 106;
            Projectile.height = 60;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
        }
        public float squish;
        public override void AI()
        {
            Projectile.LookByVelocity();
            Projectile.velocity *= 0.96f;
            Projectile.Opacity = EaseFunction.EaseQuinticIn.Ease(Utils.GetLerpValue(0, 30, Projectile.timeLeft, true));
        }
        public override bool CanHitPlayer(Player target) => Projectile.alpha <= 200 && Projectile.velocity.Length() > 4;
        public override bool? CanHitNPC(NPC target) => Projectile.alpha <= 200 && Projectile.velocity.Length() > 4 ? null : false;
        public override bool? CanCutTiles() => false;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Color c = new(155, 255, 155, 255);

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = c * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.position + drawOrigin - Main.screenPosition, null, Projectile.GetAlpha(c), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            DrawSparkle();
            return false;
        }
        private void DrawSparkle()
        {
            Texture2D texture = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() / 2;
            Color col = new Color(200, 255, 200, 0) * 1;
            Vector2 scale = new Vector2(1, 3) * 0.35f * Projectile.scale;
            float p = Utils.GetLerpValue(30, 0, Projectile.timeLeft, true);
            Vector2 pos = Projectile.Center + new Vector2((30 + 20 * MathF.Sin(p * 3.14f)) * Projectile.spriteDirection, -30 + 60 * p);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, Projectile.GetAlpha(col), 0, origin, scale, 0, 0);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, Projectile.GetAlpha(col), 1.57f, origin, scale, 0, 0);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, Projectile.GetAlpha(col), 0, origin, scale, 0, 0);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, Projectile.GetAlpha(col), 1.57f, origin, scale, 0, 0);
        }
    }

}