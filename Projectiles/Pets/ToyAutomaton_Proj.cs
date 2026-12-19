using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Pets;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Pets
{
    public class ToyAutomaton_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 9;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.CharacterPreviewAnimations[Projectile.type] = ProjectileID.Sets.SimpleLoop(2, 9, 5)
                .WithOffset(2, 0).WithSpriteDirection(1);
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.BabyDino);
            Projectile.width = 52;
            Projectile.height = 38;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            AIType = ProjectileID.BabyDino;
        }
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            player.dino = false;

            CheckActive(player);

            if (Projectile.ai[0] == 1)
            {
                rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
                if (frameY < 9)
                    frameY = 9;
                if (++frameCounter >= 5)
                {
                    frameCounter = 0;
                    if (++frameY > 11)
                        frameY = 9;
                }
            }
            else
            {
                rotation = 0;
                if (Projectile.velocity.X > -1 && Projectile.velocity.X < 1)
                {
                    if (++frameCounter >= 5)
                    {
                        frameCounter = 0;
                        if (++frameY > 2)
                            frameY = 0;
                    }
                }
                else
                {
                    if (frameY < 3)
                        frameY = 3;

                    frameCounter += (int)(Projectile.velocity.X * 0.5f);
                    if (frameCounter >= 2 || frameCounter <= -2)
                    {
                        frameCounter = 0;
                        if (++frameY >= 9)
                            frameY = 3;
                    }
                }
            }
            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
            return true;
        }
        private int frameY;
        private int frameCounter;
        private float rotation;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D drilling = Request<Texture2D>(Texture + "_Drilling").Value;
            Rectangle rect = texture.Frame(1, 9, 0, frameY);
            Vector2 drawOrigin = new(texture.Width / 2, rect.Height / 2);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (frameY < 9)
                Main.EntitySpriteDraw(texture, Projectile.Center - new Vector2(0, 0) - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
            else
            {
                rect = drilling.Frame(1, 3, 0, frameY - 9);
                drawOrigin = new(drilling.Width / 2, rect.Height / 2);
                Main.EntitySpriteDraw(drilling, Projectile.Center - new Vector2(0, 0) - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            return false;
        }
        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff(BuffType<ToyCogBuff>()))
                Projectile.timeLeft = 2;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.penetrate == 0)
                Projectile.Kill();
            return false;
        }
    }
}