using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.Alrok
{
    public class AlrokEyeBolt : ModProjectile, IDrawAdditive
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 300;
            Projectile.alpha = 255;
        }

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft < 80;
        public override bool? CanHitNPC(NPC target) => target.friendly && Projectile.timeLeft < 80 ? null : false;
        public override bool ShouldUpdatePosition() => Projectile.timeLeft < 80;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[0]];
            if (Projectile.ai[0] < 0 || !npc.active || npc.type != NPCType<EmeraldKnight_Head>())
            {
                Projectile.Kill();
                return;
            }
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Lighting.AddLight(Projectile.Center, .3f * Projectile.Opacity, .7f * Projectile.Opacity, .3f * Projectile.Opacity);

            if (Projectile.timeLeft == 80)
                SoundEngine.PlaySound(SoundID.Item42, Projectile.position);
            if (Projectile.timeLeft >= 80)
            {
                Projectile.Center = npc.Center + new Vector2(Projectile.ai[1], 8);
                Projectile.alpha--;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);
            }
            else if (Projectile.timeLeft <= 30)
            {
                if (Projectile.timeLeft > 30)
                    Projectile.timeLeft = 30;

                Projectile.alpha += 10;
            }
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 4;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact, Projectile.position);
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SightDust>(), -Projectile.velocity.X * 0.6f, -Projectile.velocity.Y * 0.6f);
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White with { A = 0 } * Projectile.Opacity;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 74)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                Texture2D flare = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
                Vector2 origin2 = new(flare.Width / 2, flare.Height / 2);
                Main.EntitySpriteDraw(flare, Projectile.Center - Main.screenPosition, null, Color.LightGreen * Projectile.Opacity * 1.4f, 0, origin2, 1f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(flare, Projectile.Center - Main.screenPosition, null, Color.LightGreen * Projectile.Opacity * 0.8f, MathHelper.PiOver4, origin2, 1f, SpriteEffects.None, 0);
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
                return false;
            }
            Vector2 drawOrigin = new(TextureAssets.Projectile[Type].Value.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            }
            return true;
        }
        private float BeamSize;
        private float BeamStrength;
        public void AdditiveCall(SpriteBatch sB, Vector2 screenPos)
        {
            if (Projectile.timeLeft < 80)
                return;
            int maxSize = 20;
            BeamSize = Math.Min(BeamSize + 1, maxSize);
            BeamStrength = BeamSize / maxSize;
            DrawTether(Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation - MathHelper.PiOver2) * 200, screenPos, new Color(242, 245, 191), new Color(61, 255, 110), BeamSize, BeamStrength * Projectile.Opacity);
        }
        public void DrawTether(Vector2 End, Vector2 screenPos, Color color1, Color color2, float Size, float Strength)
        {
            Effect effect = Request<Effect>("Redemption/Effects/Beam").Value;
            effect.Parameters["uTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value);
            effect.Parameters["progress"]?.SetValue(Main.GlobalTimeWrappedHourly / 3);
            effect.Parameters["uColor"]?.SetValue(color1.ToVector4());
            effect.Parameters["uSecondaryColor"]?.SetValue(color2.ToVector4());

            Vector2 dist = End - Projectile.Center;

            TrianglePrimitive tri = new()
            {
                TipPosition = Projectile.Center - screenPos,
                Rotation = dist.ToRotation(),
                Height = Size + 20 + dist.Length() * 1.5f,
                Color = Color.White * Strength,
                Width = Size + 10
            };

            PrimitiveRenderer.DrawPrimitiveShape(tri, effect);
        }
    }
}