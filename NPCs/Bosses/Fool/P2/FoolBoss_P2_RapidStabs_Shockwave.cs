using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_RapidStabs_Shockwave : ModRedeProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 88;
            Projectile.height = 70;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 48;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.alpha < 120 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.alpha < 120;
        public override void AI()
        {
            if (++Projectile.frameCounter > 24)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 1)
                    Projectile.Kill();
            }
            if (Projectile.timeLeft < 40)
            {
                float distance = 600f;
                for (int p = 0; p < Main.maxPlayers; p++)
                {
                    Player target = Main.player[p];
                    if (!target.active || target.dead || target.invis)
                        continue;

                    if (target.Center.DistanceSQ(Projectile.Center) < distance * distance)
                        Projectile.Move(target.Center, 15, 40, speedMultiplier: 2);
                }
                NPC host = Main.npc[(int)Projectile.ai[2]];
                if (host.HasNPCTarget)
                {
                    NPC npc = Main.npc[host.TranslatedTargetIndex];
                    if (npc.active && npc.whoAmI != Projectile.ai[2] && !npc.Redemption().invisible && npc.chaseable)
                    {
                        if (npc.Center.DistanceSQ(Projectile.Center) < distance * distance)
                            Projectile.Move(npc.Center, 15, 40, speedMultiplier: 2);
                    }
                }
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Opacity = EaseFunction.EaseCubicOut.Ease(Projectile.timeLeft / 48f);

            if(Projectile.alpha < 120)
            {
                for (int i = 0; i < 1; i++)
                {
                    Vector2 dir = Projectile.velocity.SafeNormalize(default);
                    Vector2 pos = Projectile.Center + dir.RotatedBy(1.57f) * Main.rand.NextFloat(-20, 20);
                    Dust d = Dust.NewDustPerfect(pos, DustID.Sandnado, dir * 2);
                    d.noGravity = true;
                }
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public Vector2[] oldPos = new Vector2[6];
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(lightColor) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, rect, color, Projectile.rotation, origin, Projectile.scale, effects, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}