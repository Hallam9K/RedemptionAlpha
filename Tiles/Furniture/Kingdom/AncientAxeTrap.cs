using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Placeable.Furniture.Kingdom;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class AncientAxeTrap : ModProjectile // Thanks to Dan Yami for the code
    {
        public Tile Parent;
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Ancient Axe Trap");
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.trap = true;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(swingCounter);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            swingCounter = reader.ReadSingle();
        }
        //AI 0 is chain length in pixels
        //AI 1 is swinging speed
        float swingCounter = 0f;
        public override void AI()
        {
            if (!Parent.HasTile || Parent.TileType != TileType<AncientAxeTrapTile>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.ai[0] = 100 * (1 + (Parent.TileFrameX / 18));
            Projectile.ai[1] = 0.04f - (0.01f * (Parent.TileFrameX / 18));

            Projectile.timeLeft = 10;
            swingCounter += Projectile.ai[1];

            float angleMod = (float)Math.Sin(swingCounter);

            Projectile.rotation = MathHelper.ToRadians(60f * angleMod);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!TileDrawing.IsVisible(Parent))
                return false;

            Texture2D axeTexture = TextureAssets.Projectile[Type].Value;
            Vector2 anchorPos = Projectile.Center;
            Texture2D chainTexture = Request<Texture2D>(Texture + "_Chain").Value;
            Vector2 axeHeadPos = Projectile.Center + new Vector2(0f, Projectile.ai[0]).RotatedBy(Projectile.rotation);
            Rectangle? sourceRectangle = new Microsoft.Xna.Framework.Rectangle?();
            Vector2 origin = new(chainTexture.Width * 0.5f, chainTexture.Height * 0.5f);
            float num1 = chainTexture.Height;
            Vector2 vector2_4 = anchorPos - axeHeadPos;
            float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
            bool flag = true;
            if (float.IsNaN(axeHeadPos.X) && float.IsNaN(axeHeadPos.Y))
                flag = false;
            if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                flag = false;
            while (flag)
            {
                if (vector2_4.Length() < num1 + 1.0)
                    flag = false;
                else
                {
                    Vector2 vector2_1 = vector2_4;
                    vector2_1.Normalize();
                    axeHeadPos += vector2_1 * num1;
                    vector2_4 = anchorPos - axeHeadPos;
                    Color color2 = Lighting.GetColor((int)axeHeadPos.X / 16, (int)(axeHeadPos.Y / 16.0));
                    color2 = Projectile.GetAlpha(color2);
                    Main.spriteBatch.Draw(chainTexture, axeHeadPos - Main.screenPosition, sourceRectangle, color2, rotation, origin, 1f, SpriteEffects.None, 0.0f);
                }
            }
            axeHeadPos = Projectile.Center + new Vector2(0f, Projectile.ai[0]).RotatedBy(Projectile.rotation);
            Color color = Lighting.GetColor((int)axeHeadPos.X / 16, (int)(axeHeadPos.Y / 16.0));
            Main.EntitySpriteDraw(axeTexture, axeHeadPos - Main.screenPosition, null, color, Projectile.rotation, new Vector2(axeTexture.Width / 2, axeTexture.Height / 2), 1f, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 axeHeadPos = Projectile.Center + new Vector2(0f, Projectile.ai[0]).RotatedBy(Projectile.rotation);
            if (targetHitbox.Intersects(new Rectangle((int)axeHeadPos.X - 15, (int)axeHeadPos.Y - 15, 30, 30)))
                return true;
            return false;
        }
    }
}