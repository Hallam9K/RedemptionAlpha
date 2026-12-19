using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class KeepChapelBigWallTile : ModWall
    {
        private Asset<Texture2D> Texture2;
        private Asset<Texture2D> glowTexture;
        public override void Load()
        {
            Texture2 = Request<Texture2D>(Texture + "2");
            glowTexture = Request<Texture2D>(Texture + "_Glow");
        }
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(27, 30, 37));
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Asset<Texture2D> texture = TextureAssets.Wall[Type];
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new(Main.offScreenRange);
            int width = 60;
            int height = 21;
            float yOffset = Main.screenPosition.Y - 1000;
            Rectangle frame = new((int)(i * 16 - Main.screenPosition.X / 8f) % (width * 16), (int)(j * 16 - yOffset / 10f) % (height * 16), 16, 16);
            Main.spriteBatch.Draw(texture.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, frame, Lighting.GetColor(i, j), 0f, Vector2.Zero, 1f, 0, 0f);
            // Glow
            Main.spriteBatch.Draw(glowTexture.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, frame, RedeColor.COLOR_GLOWPULSE * .5f, 0f, Vector2.Zero, 1f, 0, 0f);
            // Pillars
            frame = new((int)(i * 16 - Main.screenPosition.X / 12f) % (width * 16), (int)(j * 16 - yOffset / 10f) % (height * 16), 16, 16);
            Main.spriteBatch.Draw(Texture2.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, frame, Lighting.GetColor(i, j), 0f, Vector2.Zero, 1f, 0, 0f);
            return false;
        }
    }
    public class KeepChapelBigWall : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/KeepChapelBigWall";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createWall = WallType<KeepChapelBigWallTile>();
        }
    }
}