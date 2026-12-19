using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Pets;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Pets
{
    public class TinyWarden_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.CharacterPreviewAnimations[Projectile.type] = ProjectileID.Sets.SimpleLoop(0, Main.projFrames[Projectile.type], 5)
                .WithOffset(2, -20f).WithSpriteDirection(1)
                .WithCode(DelegateMethods.CharacterPreview.Float);
        }
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 62;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            wearingMask = Main.rand.Next(4);
        }
        private int wearingMask;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            CheckActive(player);

            Projectile.rotation = Projectile.velocity.X * 0.05f;
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;

                if (Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }
            if (Projectile.velocity.X < -1 || Projectile.velocity.X > 1)
                Projectile.LookByVelocity();

            Vector2 movePos = new(player.Center.X + (80 * -player.direction), player.Center.Y - 60);
            if (Projectile.DistanceSQ(movePos) > 60 * 60)
                Projectile.Move(movePos, 10, 40);
            else
                Projectile.velocity *= .97f;

            if (Projectile.ai[1] >= 580)
                maskOpacity -= .05f;
            else
                maskOpacity += .05f;
            maskOpacity = MathHelper.Clamp(maskOpacity, 0, 1);
            if (Projectile.ai[1]++ >= 600)
            {
                int oldMask = wearingMask;
                while (wearingMask == oldMask)
                    wearingMask = Main.rand.Next(4);
                Projectile.ai[1] = 0;
            }

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }

            for (int i = 0; i < 3; i++)
            {
                if (i == wearingMask)
                {
                    maskYOffset[i] = 0;
                    maskYPos[i] = Vector2.Zero;
                }
                else
                {
                    maskYOffset[i] = (float)(Math.Sin((Projectile.ai[0]++ / 60) + (i * .8f)) * 10);
                    maskYPos[i] = i switch
                    {
                        1 => new Vector2(-18, 30),
                        2 => new Vector2(24, 20),
                        _ => new Vector2(-34, -6),
                    };
                }
            }
        }
        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff(BuffType<TinyWardenPetBuff>()))
                Projectile.timeLeft = 2;
        }
        private readonly float[] maskYOffset = new float[3];
        private readonly Vector2[] maskYPos = new Vector2[3];
        private float maskOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D mask = Request<Texture2D>(Texture + "_Mask").Value;
            int height = texture.Height / 4;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            int heightMask = mask.Height / 3;
            Vector2 drawOriginMask = new(mask.Width / 2, heightMask / 2);
            for (int i = 0; i < 3; i++)
            {
                Rectangle rectMask = new(0, i * heightMask, mask.Width, heightMask);
                if (i == wearingMask)
                {
                    drawOriginMask = drawOrigin + new Vector2(Projectile.spriteDirection == -1 ? -20 : -23, 0);
                }
                Main.EntitySpriteDraw(mask, Projectile.Center - maskYPos[i] + new Vector2(0, maskYOffset[i]) - Main.screenPosition, new Rectangle?(rectMask), Projectile.GetAlpha(lightColor) * maskOpacity, Projectile.rotation, drawOriginMask, Projectile.scale, effects, 0);
            }
            return false;
        }
    }
}