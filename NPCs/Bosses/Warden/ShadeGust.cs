using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.NPCs.Soulless;
using Redemption.Particles;
using Terraria;
using Terraria.GameContent;

namespace Redemption.NPCs.Bosses.Warden
{
    public class ShadeGust_Tele : LaserProjectile
    {
        public override string Texture => "Redemption/Textures/DottedBeam";
        public override void SetDefaults()
        {
            Projectile.height = 44;
            Projectile.width = 19;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = 380;
            LaserScale = 0.5f;
            LaserSegmentLength = 44;
            LaserWidth = 19;
            LaserEndSegmentLength = 0;
            MaxLaserLength = 3000;
            NewCollision = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void AI()
        {
            if (Projectile.timeLeft < 320)
                redTimer++;
            if (Projectile.timeLeft < 60)
                Projectile.alpha += 20;
            else
            {
                if (Projectile.alpha > 0)
                    Projectile.alpha -= 5;
            }
            NPC host = Main.npc[(int)Projectile.ai[0]];
            if (!host.active || (host.type != NPCType<Warden>() && host.type != NPCType<Warden_Echo>() && host.type != NPCType<GustMask>()) || Projectile.ai[0] <= -1)
            {
                Projectile.Kill();
                return;
            }
            Player player = Main.player[(int)Projectile.ai[1]];

            float dir;
            if (host.type != NPCType<GustMask>())
                dir = (player.Center - new Vector2(0, 80) - (host.Center + new Vector2(10 * host.spriteDirection, -40))).ToRotation();
            else
                dir = (player.Center - new Vector2(0, 80) - (host.Center + new Vector2(0, 65))).ToRotation();


            Projectile.rotation = Projectile.velocity.ToRotation();
            if (host.type != NPCType<GustMask>())
                Projectile.Center = host.Center + new Vector2(8 * host.spriteDirection, -28);
            else
                Projectile.Center = host.Center + new Vector2(0, 65);
            Projectile.velocity = RedeHelper.PolarVector(1, dir);

            Projectile.localAI[0] -= MathHelper.Lerp(1f, 10f, redTimer / 90f);

            #region length

            // code from slr
            for (int k = 0; k < MaxLaserLength; k++)
            {
                Vector2 posCheck = host.Center + new Vector2(0, -40) + Vector2.UnitX.RotatedBy(dir) * k * 8;
                if (host.type == NPCType<GustMask>())
                    posCheck = host.Center + new Vector2(0, 65) + Vector2.UnitX.RotatedBy(dir) * k * 8;

                if (player.active && !player.dead)
                {
                    Rectangle posCheckRect = new((int)posCheck.X - 10, (int)posCheck.Y - 10, 20, 20);
                    if (posCheckRect.Intersects(new Rectangle(player.Hitbox.X, player.Hitbox.Y - 80, player.Hitbox.Width, player.Hitbox.Height)))
                    {
                        Vector2 dist = RedeHelper.PolarVector(Projectile.Center.Distance(player.Center - new Vector2(0, 80)), Projectile.velocity.ToRotation());
                        LaserLength = LengthSetting(Projectile, Projectile.Center - dist);
                        return;
                    }
                }
                if (MiscHelper.PointInTile(posCheck) || k == MaxLaserLength - 1)
                {
                    endPoint = posCheck;
                    break;
                }
            }
            LaserLength = LengthSetting(Projectile, endPoint);
            #endregion
        }
        #region Drawcode
        // The core function of drawing a Laser, you shouldn't need to touch this
        public void DrawLaser(Texture2D texture, Vector2 start, Vector2 unit, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default, int transDist = 1)
        {
            float r = unit.ToRotation() + rotation;
            // Draws the Laser 'body'
            for (float i = transDist; i <= (maxDist * (1 / LaserScale)); i += LaserSegmentLength)
            {
                var origin = start + i * unit;
                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle((int)(LaserWidth * Frame), LaserEndSegmentLength + (int)Projectile.localAI[0], LaserWidth, LaserSegmentLength), color * Projectile.Opacity, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            }
        }
        private int redTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointWrap, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale, -1.57f, LaserScale, LaserLength - LaserSegmentLength * 2 + 70, RedeColor.COLOR_WHITEFADE3 * .7f, (int)FirstSegmentDrawDist);
            if (Projectile.timeLeft < 320)
            {
                float opacity = MathHelper.Lerp(0f, 1f, redTimer / 90f);
                DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale, -1.57f, LaserScale, LaserLength - LaserSegmentLength * 2 + 70, Color.Red * opacity, (int)FirstSegmentDrawDist);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #endregion
    }
}