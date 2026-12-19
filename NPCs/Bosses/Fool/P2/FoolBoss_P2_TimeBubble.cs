using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Projectiles;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_TimeBubble : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/BubbleShield2";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.scale = 0.75f;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.timeLeft == 600)
            {
                float top = BaseWorldGen.GetFirstTileCeiling((int)Projectile.Center.X / 16, (int)Projectile.Center.Y / 16) * 16;
                float bottom = BaseWorldGen.GetFirstTileFloor((int)Projectile.Center.X / 16, (int)Projectile.Center.Y / 16) * 16;
                Projectile.Center = new Vector2(Projectile.Center.X, Main.rand.NextFloat(top + 100, bottom - 100));
            }

            if (Projectile.frameCounter++ >= 3)
            {
                Projectile.frameCounter = 0;
                bubbleFrameX++;
                if (bubbleFrameX > (bubbleFrameY is 4 ? 1 : 4))
                {
                    bubbleFrameX = 0;
                    if (bubbleFrameY >= 4)
                        bubbleFrameY = 0;
                    else
                        bubbleFrameY++;

                    if (bubbleFrameY2 >= 4)
                        bubbleFrameY2 = 0;
                    else
                        bubbleFrameY2++;

                    if (bubbleFrameY3 >= 4)
                        bubbleFrameY3 = 0;
                    else
                        bubbleFrameY3++;
                }
            }

            if (Projectile.timeLeft <= 60)
            {
                Projectile.alpha = (int)MathHelper.Lerp(255, 0, Projectile.timeLeft / 60f);
            }
            else
            {
                Projectile.alpha -= 5;
                Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 0);
            }

            Dust d = Dust.NewDustPerfect(Projectile.Center, DustType<TimeDistortionDust>(), Scale: Projectile.scale * 0.5f);
            d.alpha = Projectile.alpha;
            d.fadeIn = 5;

            if (Projectile.alpha <= 0)
            {
                foreach (Player player in Main.ActivePlayers)
                {
                    if (!MiscHelper.CheckCircularCollision(Projectile.Center, (int)(100 * Projectile.scale), player.Hitbox) || player.CCed)
                        continue;

                    player.AddBuff(BuffType<TimeFrozenDebuff>(), 60);
                    SoundEngine.PlaySound(CustomSounds.ClockRing, player.position);
                    Projectile.timeLeft = 59;
                }
            }
        }
        int bubbleFrameX;
        int bubbleFrameY;
        int bubbleFrameY2 = 2;
        int bubbleFrameY3 = 4;
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Asset<Texture2D> radial = TextureAssets.Projectile[Type];
            Rectangle radialRect = radial.Frame(5, 5, bubbleFrameX, bubbleFrameY);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radialRect, new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radial.Frame(5, 5, bubbleFrameX, bubbleFrameY2), new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radial.Frame(5, 5, bubbleFrameX, bubbleFrameY3), new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}