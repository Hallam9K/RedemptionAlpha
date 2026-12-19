using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Misc
{
    public class AquaductWaterfall : ModProjectile
    {
        public Tile Parent;
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Waterfall");
            Main.projFrames[Projectile.type] = 8;
        }
        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        int waterCheck;
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 8)
                    Projectile.frame = 0;
            }

            if (!Parent.HasTile || Parent.TileType != TileType<AquaductWaterfallTile>())
                Projectile.Kill();
            if (Parent.TileFrameX != 0)
                Projectile.alpha += 10;
            else
                Projectile.alpha -= 10;
            Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 150, 255);
            Projectile.timeLeft = 10;

            if (Projectile.alpha > 200)
                return;
            Rectangle waterHitbox = new((int)Projectile.position.X, (int)Projectile.position.Y, Projectile.width, 16 * waterCheck);
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.Hitbox.Intersects(waterHitbox))
                {
                    player.wet = true;
                    player.RedemptionSubworld().candleDie = true;
                    player.velocity *= .5f;
                }
            }

            for (int i = 0; i < 6; i++)
            {
                int d = Dust.NewDust(Projectile.position + new Vector2(0, (waterCheck * 16) - 32), Projectile.width, Projectile.height, DustID.Water_Cavern, Scale: 3);
                Main.dust[d].noGravity = false;
                Main.dust[d].velocity *= .7f;
                Main.dust[d].velocity.Y -= 2f;
            }
            Color color2 = Lighting.GetColor((int)(Projectile.position.X + 24) / 16, (int)(Projectile.position.Y + (waterCheck * 16) - 26) / 16);
            for (int i = 0; i < 3; i++)
            {
                int d = Dust.NewDust(Projectile.position + new Vector2(0, (waterCheck * 16) - 20), Projectile.width, Projectile.height, DustType<GlowDust>(), Scale: .8f);
                Main.dust[d].noGravity = false;
                Main.dust[d].noLight = true;
                Color dustColor = color2;
                Main.dust[d].color = dustColor;
                Main.dust[d].velocity *= .7f;
                Main.dust[d].velocity.Y -= 2f;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int height = texture.Height / 8;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, height / 2);

            waterCheck = 0;
            Tile tile = Framing.GetTileSafely((int)(Projectile.position.X / 16), waterCheck + (int)(Projectile.position.Y / 16));
            while (waterCheck < 100 && tile.LiquidAmount < 200)
            {
                tile = Framing.GetTileSafely((int)(Projectile.position.X / 16), waterCheck + (int)(Projectile.position.Y / 16));
                waterCheck++;
            }

            for (int i = 0; i < waterCheck - 1; i++)
            {
                Color color2 = Lighting.GetColor((int)(Projectile.position.X / 16), i + (int)(Projectile.position.Y / 16));
                color2 = Projectile.GetAlpha(color2);
                Main.EntitySpriteDraw(texture, Projectile.Center + new Vector2(0, i * 16) - Main.screenPosition, new Rectangle?(rect), color2, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            }
            return false;
        }
    }
}