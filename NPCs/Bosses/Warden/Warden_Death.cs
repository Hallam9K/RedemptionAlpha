using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Globals;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class Warden_Death : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/Warden_FacesFront";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
        }
        public Vector2 origin;
        public int glowAlpha = 255;
        public float teleGlowTimer = 0;
        public bool teleGlow;
        public override void AI()
        {
            Projectile.frame = (int)Projectile.ai[0];
            switch (Projectile.ai[1])
            {
                case 0:
                    origin = Projectile.Center;
                    Projectile.ai[1] = 1;
                    break;
                case 1:
                    Projectile.velocity *= 0.94f;
                    Projectile.localAI[0]++;
                    if (Projectile.localAI[0] > 120)
                    {
                        Projectile.ai[1] = 2;
                        Projectile.localAI[0] = 0;
                    }
                    break;
                case 2:
                    Projectile.Move(origin, 5, 1);
                    glowAlpha -= 4;
                    if (teleGlowTimer < .4f)
                        teleGlowTimer += .01f;
                    if (teleGlowTimer >= .4f)
                    {
                        Projectile.velocity.X = 0;
                        Projectile.velocity.Y = 4;
                        Projectile.ai[1] = 3;
                    }
                    break;
                case 3:
                    Projectile.velocity.Y -= 0.5f;
                    Projectile.localAI[0]++;
                    if (Projectile.localAI[0] > 300)
                        Projectile.Kill();
                    break;
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, lightColor, Color.GhostWhite, lightColor);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Texture2D white = Request<Texture2D>(Texture + "_White").Value;
            int height = texture.Height / 5;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(white, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White) * ((255 - glowAlpha) / 255f), Projectile.rotation, origin, Projectile.scale, 0, 0);
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
            Texture2D teleportGlow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            Rectangle rect2 = new(0, 0, teleportGlow.Width, teleportGlow.Height);
            Vector2 origin2 = new(teleportGlow.Width / 2, teleportGlow.Height / 2);
            Vector2 position3 = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k];
                Main.EntitySpriteDraw(teleportGlow, drawPos + Projectile.Size / 2f - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(Color.White) * teleGlowTimer, Projectile.rotation, origin2, Projectile.scale, 0, 0f);
            }
            Main.EntitySpriteDraw(teleportGlow, position3, new Rectangle?(rect2), Color.White * teleGlowTimer, Projectile.rotation, origin2, 2f, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}