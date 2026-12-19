using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Projectiles;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_Spotlight : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/Spotlight";
        public override void SetDefaults()
        {
            Projectile.width = 162;
            Projectile.height = 162;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.scale = 2;
            Projectile.tileCollide = false;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public Vector2[] lightPos = new Vector2[4];
        public override void AI()
        {
            Projectile.rotation += 0.05f;
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.type != NPCType<VoidVentriloquist>() || host.ai[0] >= 12)
            {
                Projectile.Kill();
                return;
            }

            Player player = Main.player[host.target];
            if (player == null || !player.active || player.dead)
            {
                Projectile.velocity *= 0.5f;
                return;
            }

            Projectile.timeLeft = 600;
            Projectile.MoveToVector2(player.MountedCenter, 20);

            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.localAI[1] += 2;
                    Projectile.localAI[0] += 6;
                    for (int i = 0; i < 4; i++)
                        lightPos[i] = Projectile.Center + Vector2.One.RotatedBy(MathHelper.ToRadians((360 / 4 * i) + Projectile.localAI[0])) * (300 - Projectile.localAI[1]);

                    Projectile.scale = MathHelper.Lerp(2, 1, Projectile.localAI[1] / 300);
                    Projectile.alpha = (int)MathHelper.Lerp(255, 0, Projectile.localAI[1] / 300);
                    if (Projectile.localAI[1] >= 300)
                    {
                        Projectile.alpha = 0;
                        Projectile.scale = 1;
                        Projectile.localAI[1] = 0;
                        Projectile.ai[1] = 1;
                    }
                    break;
                case 1:
                    for (int i = 0; i < 4; i++)
                        lightPos[i] = Projectile.Center;
                    break;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int i = 0; i < 4; i++)
            {
                var c = i switch
                {
                    1 => Color.IndianRed,
                    2 => Color.LightGreen,
                    3 => Color.LightPink,
                    _ => Color.LightBlue,
                };
                Main.EntitySpriteDraw(texture.Value, lightPos[i] - Main.screenPosition, null, Projectile.GetAlpha(c) * 0.25f, Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}