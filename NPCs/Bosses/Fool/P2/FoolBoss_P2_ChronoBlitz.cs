using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_ChronoBlitz : ModRedeProjectile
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
            Projectile.scale = 8f;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1800;
            Projectile.alpha = 255;
        }
        private float timer;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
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

            Projectile.alpha -= 5;
            Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 100);

            int maxTime = 80;
            float p = MathF.Min(timer / maxTime, 1);
            Projectile.scale = BaseUtility.MultiLerp(EaseFunction.EaseCubicOut.Ease(p), 8, 1);

            int radius = 80;
            foreach (Player player in Main.ActivePlayers)
            {
                if (Projectile.Distance(player.Center) > radius * Projectile.scale)
                {
                    Vector2 movement = Projectile.Center - player.Center;
                    float difference = movement.Length() - radius * Projectile.scale;
                    movement.Normalize();
                    movement *= difference < 17f ? difference : 17f;
                    player.position += movement;
                }

                if (timer == maxTime)
                {
                    SoundEngine.PlaySound(CustomSounds.ClockBreak, player.position);
                    RedeDraw.SpawnExplosion(Projectile.Center, new(255, 255, 255), 0, 0, noDust: true, scale: 8, tex: "Redemption/Textures/TransitionTex", rot: 0);
                    player.AddBuff(BuffType<TimeFrozenDebuff>(), 120);
                }
            }

            if (timer >= maxTime && timer < maxTime + 90)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustType<TimeDistortionDust>(), Scale: Projectile.scale * 10);
                d.fadeIn = 10;
            }

            if (timer++ >= maxTime + 120)
                Projectile.Kill();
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
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
    }
}