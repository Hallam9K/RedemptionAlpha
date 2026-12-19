using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class WanderingSoulLantern : ModProjectile
    {
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 34;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.scale = 1;
        }
        public override void AI()
        {
            Player Player = Main.player[Projectile.owner];
            Projectile.LookByVelocity();
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.6f, Projectile.Opacity * 0.3f, Projectile.Opacity * 0.4f);

            if (Projectile.DistanceSQ(Player.Center) > 50 * 50)
                Projectile.Move(Player.Center, 10, 30);
            else
                Projectile.velocity *= 0.96f;

            if (Player.GetModPlayer<RitualistPlayer>().wanderingSoulLantern)
            {
                Player.GetModPlayer<RitualistPlayer>().wanderingSoulLantern = false;
                Projectile.timeLeft = 300;
            }

            if (++Projectile.localAI[0] % 50 == 0 && Projectile.timeLeft > 50)
                RedeDraw.SpawnCirclePulse(Projectile.Center, Color.LightGoldenrodYellow, 0.6f, Projectile);

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead || Projectile.DistanceSQ(player.Center) > 200 * 200)
                    continue;

                player.AddBuff(BuffType<WanderingSoulLanternBuff>(), 4);
            }
        }

        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = lightColor * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            }
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
}