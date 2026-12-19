using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class ScorchedCoalTile : ModTile
    {
        private Asset<Texture2D> flameTexture;
        private Asset<Texture2D> glowTexture;
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileLighted[Type] = false;
            Main.tileBlockLight[Type] = false;
            TileID.Sets.CanPlaceNextToNonSolidTile[Type] = true;
            TileID.Sets.Falling[Type] = true;
            TileID.Sets.FallingBlockProjectile[Type] = new TileID.Sets.FallingBlockProjectileInfo(ProjectileType<ScorchedCoalBall>(), 0);
            DustType = DustID.Torch;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(28, 28, 35));
            if (!Main.dedServ)
            {
                flameTexture = Request<Texture2D>(Texture + "_Glow2");
                glowTexture = Request<Texture2D>(Texture + "_Glow");
            }
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer && !Main.gamePaused && Main.rand.NextBool(40))
            {
                RedeParticleManager.CreateEmberParticle(new Vector2(i * 16, j * 16) + new Vector2(Main.rand.Next(0, 16), Main.rand.Next(0, 16)), RedeHelper.SpreadUp(1), 1, Main.rand.Next(90, 121));
            }
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            spriteBatch.Draw(glowTexture.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), RedeColor.HeatColour, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(flameTexture.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), RedeColor.HeatColour * .3f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }
    public class ScorchedCoalBall : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FallingBlockDoesNotFallThroughPlatforms[Type] = true;
            ProjectileID.Sets.ForcePlateDetection[Type] = true;
            ProjectileID.Sets.FallingBlockTileItem[Type] = new(TileType<ScorchedCoalTile>(), ItemType<ScorchingCoal>());
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.AshBallFalling);
            Projectile.damage = 0;
        }
    }
}